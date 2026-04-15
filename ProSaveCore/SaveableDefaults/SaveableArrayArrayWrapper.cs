using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableArrayArrayWrapper : ISaveableWrapper
    {
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }

        public string FullVarId { get; }

        public object Variable { get ;}

        Array[] arrArr;
        Type type;
        Type elementType;
        InstanceRetuner decoder;
        Type atType;

        public SaveableArrayArrayWrapper(int idIndex, ISaveable initializer, string variableName, int extraWeight, Type type, Array[] arrArr, Type atType)
        {
            SaveGameWeight = initializer.SaveGameWeight + 1 + extraWeight;
            LoadGameWeight = initializer.LoadGameWeight + 1 + extraWeight;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = variableName;
            Variable = arrArr;
            this.type = type;
            elementType = type.GetElementType().GetElementType();
            this.arrArr = arrArr;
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
                Array a = Array.CreateInstance(type.GetElementType(), 0);
                fi.SetValue(initObject, a);
            }

            Type listArrType = typeof(List<>).MakeGenericType(type.GetElementType());    
            IList listArr = (IList)Activator.CreateInstance(listArrType);

            string[] arrayElementsData = data.Split( new string[] { deliminator.CollectionEntryDeliminator }, StringSplitOptions.RemoveEmptyEntries);

            int ilength = arrayElementsData.Length;

            for(int i = 0; i < ilength; i ++)
            {
                string s = arrayElementsData[i];
                if(s == deliminator.NullValue)
                {
                    listArr.Add(null);
                    continue;
                }
   
                Type listType = typeof(List<>).MakeGenericType(elementType);
                IList list = (IList)Activator.CreateInstance(listType);

                string[] elementOfElement = s.Split( new string[] { deliminator.CollectionEntryOfEntryDeliminator}, StringSplitOptions.RemoveEmptyEntries);
                
                int length = elementOfElement.Length;
                for(int j = 0; j < length; j ++)
                {
                    var v = decoder.ConvertData(elementOfElement[j], deliminator, elementType);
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
                                stb.Append(j);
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

                Array arr = Array.CreateInstance(elementType, list.Count);
                for(int k = 0; k < list.Count; k ++)
                    arr.SetValue(list[k], k);
                
                listArr.Add(arr);
            }

            if(fracNum == null || fracNum == 0)
            {
                var arr = Array.CreateInstance(type.GetElementType(), listArr.Count);

                for(int i = 0; i < listArr.Count; i ++)
                    arr.SetValue(listArr[i], i);

                fi.SetValue(initObject, arr);
            }
            else 
            {
                var currentArrArr = fi.GetValue(initObject);
                IList aList = Enumerable.Range(0, ((Array)currentArrArr).Length).Select(i => ((Array)currentArrArr).GetValue(i)).ToList();

                for(int i = 0; i < listArr.Count; i ++)
                    aList.Add(listArr[i]);
               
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

            if(arrArr == null)
            {
                dataBuilder.Append(deliminator.NullValue);
            }
            else if(arrArr.Length == 0)
            {
                dataBuilder.Append(deliminator.EmptyValue);
            }
            else 
            {
                int ilength = arrArr.Length;
                for(int i = 0; i < ilength; i ++)
                {
                    Array arr = arrArr[i];
                    dataBuilder.Append(deliminator.CollectionEntryDeliminator);

                    if(arr == null)
                    {
                        dataBuilder.Append(deliminator.NullValue);
                    }
                    else 
                    {
                        int jlength = arr.Length;
                        for(int j = 0; j < jlength; j ++)
                        {
                            dataBuilder.Append(deliminator.CollectionEntryOfEntryDeliminator);
                            dataBuilder.Append(decoder.ConvertObjectToData(arr.GetValue(j), elementType, deliminator));

                            if(arr.GetValue(j) != null)
                            {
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
                                            stb.Append(j);
                                            stb.Append(deliminator.VariableIndexDeliminator);
                                            stb.Append(saveMeQ.FieldId);

                                            SaveableFacade facade = new SaveableFacade(arr.GetValue(j), FullVarId);
                                            facade.LoadGameWeight = LoadGameWeight + 1;
                                            facade.SaveGameWeight = SaveGameWeight + 1;

                                            collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(arr.GetValue(j)), atType);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
            return new SaveableArrayArrayWrapper(idIndex, Initializer, variableName, extraWeight, type, arrArr, atType);
        }
    }
}