using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableListWrapper : ISaveableWrapper
    {
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get; }
        public object Variable { get; }
        Type type;
        Type genericType;
        IList list;
        InstanceRetuner decoder;
        Type atType;
        public SaveableListWrapper(int idIndex, ISaveable initializer, string variableName, int extraWeight, Type type, IList list, Type atType)
        {
            SaveGameWeight = initializer.SaveGameWeight + 1 + extraWeight;
            LoadGameWeight = initializer.LoadGameWeight + 1 + extraWeight;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = variableName;
            Variable = list;
            this.type = type;
            this.list = list;
            this.atType = atType;
            genericType = type.GetGenericArguments()[0];
            decoder = new InstanceRetuner(Initializer, FullVarId, atType);
        }
        public void LoadData(string data,  int? fracNum, ISaveDeliminator deliminator, ISaveableCollection collection) 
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

            IList list = (IList)Activator.CreateInstance(type);

            if(data == deliminator.EmptyValue)
            {
                fi.SetValue(initObject, list);
                return;
            }



            string[] arrayElementsData = data.Split( new string[] { deliminator.CollectionEntryDeliminator }, StringSplitOptions.RemoveEmptyEntries);


            int length = arrayElementsData.Length;


            for(int i = 0; i < length; i ++)
            {
                var v = decoder.ConvertData(arrayElementsData[i], deliminator, genericType);
                list.Add(v);

                if(!decoder.IsDefaultType(genericType))
                {
                    List<FieldInfo> fieldsQ = new List<FieldInfo>();
                    fieldsQ.AddRange(genericType.GetFields());
                    fieldsQ.AddRange(genericType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));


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
                fi.SetValue(initObject, list);
            }
            else 
            {
                IList currentList = (IList)fi.GetValue(initObject);
                
                for(int i = 0; i < list.Count; i ++)
                    currentList.Add(list[i]);

                fi.SetValue(initObject, currentList);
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
        private void BuildData(StringBuilder dataBuilder, ISaveDeliminator deliminator, ISaveableCollection collection)
        {
            dataBuilder.Append(deliminator.DataEntryDeliminator);
            dataBuilder.Append(IdIndex.ToString());
            dataBuilder.Append(deliminator.IndicesAndDataDeliminator);

            if(list == null)
                dataBuilder.Append(deliminator.NullValue);
            else if(list.Count == 0)
            {
                dataBuilder.Append(deliminator.EmptyValue);
            }
            else
            {
                int length = list.Count;
                for(int i = 0; i < length; i ++)
                {
                    dataBuilder.Append(deliminator.CollectionEntryDeliminator);
                    dataBuilder.Append(decoder.ConvertObjectToData(list[i], genericType, deliminator));
 
                    if(!decoder.IsDefaultType(genericType))
                    {
                        List<FieldInfo> fieldsQ = new List<FieldInfo>();
                        fieldsQ.AddRange(genericType.GetFields());
                        fieldsQ.AddRange(genericType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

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

                                SaveableFacade facade = new SaveableFacade(list[i], FullVarId);
                                facade.LoadGameWeight = LoadGameWeight + 1;
                                facade.SaveGameWeight = SaveGameWeight + 1;


                                collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(list[i]), atType);
                            }
                        }
                    }          
                }
            }           
        }

        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
            return new SaveableListWrapper(idIndex, Initializer, variableName, extraWeight, type, list, atType);
        }
    }
}