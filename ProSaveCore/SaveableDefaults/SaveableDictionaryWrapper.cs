using System;
using System.Collections;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableDictionaryWrapper : ISaveableWrapper
    {
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get; }

        public object Variable {get;}

        Type type;
        Type keyType;
        Type valueType;
        IDictionary dic;
        InstanceRetuner decoder;
        Type atType;

        public SaveableDictionaryWrapper(int idIndex, ISaveable initializer, string variableName, int extraWeight, Type type, IDictionary dic, Type atType)
        {         
            SaveGameWeight = initializer.SaveGameWeight + 1 + extraWeight;
            LoadGameWeight = initializer.LoadGameWeight + 1 + extraWeight;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = variableName;
            Variable = dic;
            this.type = type;
            this.dic = dic;
            keyType = type.GetGenericArguments()[0];
            valueType = type.GetGenericArguments()[1];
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

            IDictionary dictionary = (IDictionary)Activator.CreateInstance(type);

            if(data == deliminator.EmptyValue)
            {
                fi.SetValue(initObject, dictionary);
                return;
            }


            string[] arrayElementsData = data.Split( new string[] { deliminator.CollectionEntryDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            int n = 0;


            foreach(string s in arrayElementsData)
            {
                string[] keyVal = s.Split( new string[] { deliminator.KeyValueDeliminator }, StringSplitOptions.RemoveEmptyEntries);
                Type[] generics = type.GetGenericArguments();

                var k = decoder.ConvertData(keyVal[0], deliminator, generics[0]);
                var v = decoder.ConvertData(keyVal[1], deliminator, generics[1]);
                
                dictionary.Add(k, v);


                if(!decoder.IsDefaultType(keyType))
                {
                    List<FieldInfo> fieldsQ = new List<FieldInfo>();
                    fieldsQ.AddRange(keyType.GetFields());
                    fieldsQ.AddRange(keyType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                    foreach(FieldInfo fiQ in fieldsQ)
                    {
                        object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                        if(arrsQ.Length > 0)
                        {                 

                            ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                            StringBuilder stb = new StringBuilder();
                            stb.Append(n);
                            stb.Append(deliminator.VariableIndexDeliminator);
                            stb.Append(saveMeQ.FieldId);

                            SaveableFacade facade = new SaveableFacade(k, FullVarId);
                            facade.LoadGameWeight = LoadGameWeight + 1;
                            facade.SaveGameWeight = SaveGameWeight + 1;


                            collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(k), atType);
                        }
                    }
                }
                
                if(!decoder.IsDefaultType(valueType))
                {
                    List<FieldInfo> fieldsQ = new List<FieldInfo>();
                    fieldsQ.AddRange(valueType.GetFields());
                    fieldsQ.AddRange(valueType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                    foreach(FieldInfo fiQ in fieldsQ)
                    {
                        object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                        if(arrsQ.Length > 0)
                        {                 

                            ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                            StringBuilder stb = new StringBuilder();
                            stb.Append(n);
                            stb.Append(deliminator.VariableIndexDeliminator);
                            stb.Append(saveMeQ.FieldId);

                            SaveableFacade facade = new SaveableFacade(v, FullVarId);
                            facade.LoadGameWeight = LoadGameWeight + 1;
                            facade.SaveGameWeight = SaveGameWeight + 1;


                            collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(v), atType);
                        }
                    }
                }
                
                n ++;
            }
               

            if(fracNum == null || fracNum == 0)
            {
                fi.SetValue(initObject, dictionary);
            }
            else 
            {

                IDictionary currentDictionary = (IDictionary)fi.GetValue(initObject);

                IDictionary aDictionary = (IDictionary)Activator.CreateInstance(type);

                foreach(var k in currentDictionary.Keys)
                    aDictionary.Add(k, currentDictionary[k]);

                foreach(var k in dictionary.Keys)
                    aDictionary.Add(k, dictionary[k]);

                fi.SetValue(initObject, aDictionary);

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

            if(dic == null)
            {
                dataBuilder.Append(deliminator.NullValue);
            }
            else if(dic.Keys.Count == 0)
            {
                dataBuilder.Append(deliminator.EmptyValue);
            }
            else 
            {
                ICollection keys = dic.Keys;
                int n = 0;
                foreach (var k in keys)
                {
                    string kVal =  decoder.ConvertObjectToData(k, keyType, deliminator);
                    string vVal = decoder.ConvertObjectToData(dic[k], valueType, deliminator);
                    dataBuilder.Append(deliminator.CollectionEntryDeliminator);
                    dataBuilder.Append(kVal);
                    dataBuilder.Append(deliminator.KeyValueDeliminator);
                    dataBuilder.Append(vVal);


                    if(!decoder.IsDefaultType(keyType))
                    {
                        List<FieldInfo> fieldsQ = new List<FieldInfo>();
                        fieldsQ.AddRange(keyType.GetFields());
                        fieldsQ.AddRange(keyType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                        foreach(FieldInfo fiQ in fieldsQ)
                        {
                            object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                            if(arrsQ.Length > 0)
                            {                 

                                ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                                StringBuilder stb = new StringBuilder();
                                stb.Append(n);
                                stb.Append(deliminator.VariableIndexDeliminator);
                                stb.Append(saveMeQ.FieldId);

                                SaveableFacade facade = new SaveableFacade(k, FullVarId);
                                facade.LoadGameWeight = LoadGameWeight + 1;
                                facade.SaveGameWeight = SaveGameWeight + 1;


                                collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(k), atType);
                            }
                        }
                    }
                

                    if(!decoder.IsDefaultType(valueType))
                    {
                        List<FieldInfo> fieldsQ = new List<FieldInfo>();
                        fieldsQ.AddRange(valueType.GetFields());
                        fieldsQ.AddRange(valueType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

                        foreach(FieldInfo fiQ in fieldsQ)
                        {
                            object[] arrsQ = fiQ.GetCustomAttributes(atType, false);
                            if(arrsQ.Length > 0)
                            {                 

                                ISaveMe saveMeQ = (ISaveMe)arrsQ[0];

                                StringBuilder stb = new StringBuilder();
                                stb.Append(n);
                                stb.Append(deliminator.VariableIndexDeliminator);
                                stb.Append(saveMeQ.FieldId);

                                SaveableFacade facade = new SaveableFacade(dic[k], FullVarId);
                                facade.LoadGameWeight = LoadGameWeight + 1;
                                facade.SaveGameWeight = SaveGameWeight + 1;


                                collection.AddSaveable(facade, stb.ToString(), fiQ.FieldType, fiQ.GetValue(dic[k]), atType);
                            }
                        }
                    }
                    n ++;
                }
            }           
        }

        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
            return new SaveableDictionaryWrapper(idIndex, Initializer, variableName, extraWeight, type, dic, atType);
        }
    }
}