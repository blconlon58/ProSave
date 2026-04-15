using System;
using System.Text;
using System.Collections;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableArrayWrapper : ISaveableWrapper
    {

        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get; }

        public object Variable {get; }

        private Type type;
        Type elementType;
        private Array arr;
        InstanceRetuner decoder;
        Type atType;
        public SaveableArrayWrapper(int idIndex, ISaveable initializer, string variableName, int extraWeight, Type type, Array arr, Type atType)
        {
            SaveGameWeight = initializer.SaveGameWeight + 1 + extraWeight;
            LoadGameWeight = initializer.LoadGameWeight + 1 + extraWeight;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = variableName;
            this.type = type;
            elementType = type.GetElementType();
            Variable = arr;
            this.arr = arr;
            this.atType = atType;
            decoder = new InstanceRetuner(Initializer, FullVarId, atType);
        }
        public void LoadData(string data, int? fracNum, ISaveDeliminator deliminator, ISaveableCollection collection) 
        {
            // data can be null if the field was added to game after the game save
            if(data == null)
            {
                if(Application.isEditor)
                    Debug.LogWarning("No data found for field " + decoder.ReturnFieldInfo(deliminator).Name + " (" + decoder.ReturnVarId(deliminator) + ")");
                
                return;
            }

            FieldInfo fi = decoder.ReturnFieldInfo(deliminator);
            object initObject = Initializer is SaveableFacade ? ((SaveableFacade)Initializer).Variable : Initializer;


            if(data == deliminator.NullValue)
            {
                fi.SetValue(initObject, null);
                return;
            }

            if(data == deliminator.EmptyValue)
            {
                Array a = Array.CreateInstance(elementType, 0);
                fi.SetValue(initObject, a);
            }

            Type listType = typeof(List<>).MakeGenericType(elementType);
            IList list = (IList)Activator.CreateInstance(listType);;


            string[] arrayElementsData = data.Split( new string[] { deliminator.CollectionEntryDeliminator }, StringSplitOptions.RemoveEmptyEntries);

            int length = arrayElementsData.Length;
            for(int i = 0; i < length; i ++)
            {
                var v = decoder.ConvertData(arrayElementsData[i], deliminator, elementType);
                list.Add(v);

         
                if(!decoder.IsDefaultType(elementType))
                {
                    List<FieldInfo> fieldsQ = new List<FieldInfo>();
                    fieldsQ.AddRange(elementType.GetFields());
                    fieldsQ.AddRange(elementType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                    foreach(FieldInfo fiQ in fieldsQ)
                    {
                        object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                        if(arrsQ.Length > 0)
                        {                 
                            ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                            StringBuilder stb = new StringBuilder();
                            stb.Append(i);
                            stb.Append(deliminator.VariableIndexDeliminator);
                            stb.Append(saveMeQ.FieldId);

                            SaveableFacade facade = new SaveableFacade(v, FullVarId);
                            facade.LoadGameWeight = LoadGameWeight + 1;
                            facade.SaveGameWeight = SaveGameWeight + 1;


                            collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(v), atType);
                        }
                    }
                }
                
            }


            if(fracNum == null || fracNum == 0)
            {
                Array arr = Array.CreateInstance(elementType, list.Count);
                for(int i = 0; i < list.Count; i ++)
                    arr.SetValue(list[i], i);

                fi.SetValue(initObject, arr);
            }
            else 
            {
                Array currentArr = (Array)fi.GetValue(initObject);

                IList aList = Enumerable.Range(0, currentArr.Length).Select(i => currentArr.GetValue(i)).ToList();

                for(int i = 0; i < list.Count; i ++)
                    aList.Add(list[i]);

               
                var arr =  Array.CreateInstance(type.GetElementType(), aList.Count);
                
                 for(int i = 0; i < aList.Count; i ++)
                    arr.SetValue(aList[i], i);

                fi.SetValue(initObject, arr);
            }
        }
        public void AddDataToSave(StringBuilder prefixBuilder, StringBuilder dataBuilder, ISaveDeliminator deliminator, ISaveableCollection collection)
        {
            prefixBuilder.Append(deliminator.PrexfixElementDeliminator);
            prefixBuilder.Append(FullVarId);
            prefixBuilder.Append(deliminator.PrefixVariableNameIndexDeliminator);
            prefixBuilder.Append(IdIndex);

            BuildData(dataBuilder, deliminator, collection);
        }
        private void BuildData(StringBuilder dataBuilder, ISaveDeliminator deliminator,  ISaveableCollection collection)
        {
            dataBuilder.Append(deliminator.DataEntryDeliminator);
            dataBuilder.Append(IdIndex.ToString());
            dataBuilder.Append(deliminator.IndicesAndDataDeliminator);

            if(arr == null)
            {
                dataBuilder.Append(deliminator.NullValue);
            }
            else if(arr.Length == 0)
            {
                dataBuilder.Append(deliminator.EmptyValue);
            }
            else 
            {

                int length = arr.Length;
                for(int i = 0; i < length; i ++)
                {
                    dataBuilder.Append(deliminator.CollectionEntryDeliminator);
                    dataBuilder.Append(decoder.ConvertObjectToData(arr.GetValue(i), elementType, deliminator));

                
                    if(!decoder.IsDefaultType(elementType))
                    {
                        List<FieldInfo> fieldsQ = new List<FieldInfo>();
                        fieldsQ.AddRange(elementType.GetFields());
                        fieldsQ.AddRange(elementType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                        foreach(FieldInfo fiQ in fieldsQ)
                        {
                            object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                            if(arrsQ.Length > 0)
                            {                 
                                ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                                StringBuilder stb = new StringBuilder();
                                stb.Append(i);
                                stb.Append(deliminator.VariableIndexDeliminator);
                                stb.Append(saveMeQ.FieldId);

                                SaveableFacade facade = new SaveableFacade(arr.GetValue(i), FullVarId);
                                facade.LoadGameWeight = LoadGameWeight + 1;
                                facade.SaveGameWeight = SaveGameWeight + 1;


                                collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(arr.GetValue(i)), atType);
                            }
                        }
                    }
                    
                }
            }
        }
        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
            return new SaveableArrayWrapper(idIndex, Initializer, variableName, extraWeight, type, arr, atType);
        }
    }
}