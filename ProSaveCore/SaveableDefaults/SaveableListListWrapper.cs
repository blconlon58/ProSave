using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableListListWrapper : ISaveableWrapper
    {
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get; }
        public object Variable { get; }
        IList listList;
        Type type;
        Type baseListType; 
        Type genericType;
        InstanceRetuner decoder;
        Type atType;

        public SaveableListListWrapper(int idIndex, ISaveable initializer, string variableName, int extraWeight, Type type, IList listList, Type atType)
        {
            SaveGameWeight = initializer.SaveGameWeight + 1 + extraWeight;
            LoadGameWeight = initializer.LoadGameWeight + 1 + extraWeight;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = variableName;
            Variable = listList;
            this.listList = listList;
            this.type = type;
            this.atType = atType;
            baseListType = type.GetGenericArguments()[0];
            genericType = baseListType.GetGenericArguments()[0];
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

            IList listList = (IList)Activator.CreateInstance(type);

            if(data == deliminator.EmptyValue)
            {
                fi.SetValue(initObject, listList);
                return;
            }

            string[] arrayElementsData = data.Split( new string[] { deliminator.CollectionEntryDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            int ilength = arrayElementsData.Length;
            for(int i = 0; i < ilength; i ++)
            {
                string s = arrayElementsData[i];
                if(s == deliminator.NullValue)
                {
                    listList.Add(null);
                    continue;
                }

                IList list = (IList)Activator.CreateInstance(baseListType);;

                string[] elementOfElement = s.Split( new string[] { deliminator.CollectionEntryOfEntryDeliminator}, StringSplitOptions.RemoveEmptyEntries);
                
                int jlength = elementOfElement.Length;
                for(int j = 0; j < jlength; j ++)
                {
                    var v = decoder.ConvertData(elementOfElement[j], deliminator, genericType);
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

                listList.Add(list);
            }


            if(fracNum == null || fracNum == 0)
            {
                fi.SetValue(initObject, listList);
            }
            else 
            {
                IList currentListList = (IList)fi.GetValue(initObject);
                IList aList = Enumerable.Range(0, currentListList.Count).Select(i => currentListList[i]).ToList();

                for(int i = 0; i < listList.Count; i ++)
                    aList.Add(listList[i]);

                fi.SetValue(initObject, aList);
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

            if(listList == null)
            {
                dataBuilder.Append(deliminator.NullValue);
            }
            else if(listList.Count == 0)
            {
                dataBuilder.Append(deliminator.EmptyValue);
            }
            else 
            {
                int ilength = listList.Count;
                
                for(int i = 0; i < ilength; i ++)
                {
                    IList list = (IList)listList[i];

                    dataBuilder.Append(deliminator.CollectionEntryDeliminator);

                    if(list == null)
                    {
                        dataBuilder.Append(deliminator.NullValue);
                    }
                    else
                    {
                        int jlength = list.Count;
                        for(int j = 0; j < jlength; j ++)
                        {
                            dataBuilder.Append(deliminator.CollectionEntryOfEntryDeliminator);
                            dataBuilder.Append(decoder.ConvertObjectToData(list[j], genericType, deliminator));
             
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
                                        stb.Append(j);
                                        stb.Append(deliminator.VariableIndexDeliminator);
                                        stb.Append(saveMeQ.FieldId);

                                        SaveableFacade facade = new SaveableFacade(list[j], FullVarId);
                                        facade.LoadGameWeight = LoadGameWeight + 1;
                                        facade.SaveGameWeight = SaveGameWeight + 1;


                                        collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(list[j]), atType);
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
            return new SaveableListListWrapper(idIndex, Initializer, variableName, extraWeight, type, listList, atType);
        }
    }
}