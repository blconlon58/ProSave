using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace ProTools.SaveCore
{

    public class SaveableWrapper : ISaveableWrapper
    {

        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get;  }

        public object Variable { get; }

        InstanceRetuner decoder;
        Type type;
        Type atType;

        public SaveableWrapper(int idIndex, ISaveable initializer, string variableName, Type type, object variable, Type atType)
        {   

           Variable = variable;
           ISaveable mySaveable = (type.GetInterfaces().Contains(typeof(ISaveable)) || type == typeof(ISaveable)) ? (ISaveable)variable : null;

            if(variable != null)
            {
                if(mySaveable != null)
                {
                    SaveGameWeight = initializer.SaveGameWeight <= mySaveable.SaveGameWeight ? mySaveable.SaveGameWeight : initializer.SaveGameWeight + 1;
                    LoadGameWeight = initializer.LoadGameWeight <= mySaveable.LoadGameWeight ? mySaveable.LoadGameWeight : initializer.LoadGameWeight + 1;
                }
                else 
                {
                    SaveGameWeight = initializer.SaveGameWeight + 1;
                    LoadGameWeight = initializer.LoadGameWeight + 1;
                }
 
            }
            else
            {
                SaveGameWeight = initializer.SaveGameWeight + 1;
                LoadGameWeight =initializer.LoadGameWeight + 1;
            }

            IdIndex = idIndex;  
            Initializer = initializer;
            FullVarId = variableName;
            this.type = type;
            this.atType = atType;
            decoder = new InstanceRetuner(Initializer, FullVarId, atType);

        }

        public void AddDataToSave(StringBuilder prefixBuilder, StringBuilder dataBuilder, ISaveDeliminator deliminator, ISaveableCollection collection)
                => AddSaveableToCollection(prefixBuilder, dataBuilder, deliminator,  collection);

        public void LoadData(string data, int? fracNum, ISaveDeliminator deliminator, ISaveableCollection collection)
        {

          object initObject = Initializer is SaveableFacade ? ((SaveableFacade)Initializer).Variable : Initializer;

          if(data == deliminator.NullValue)
          {
              FieldInfo fi = decoder.ReturnFieldInfo(deliminator);
              fi.SetValue(initObject, null);
          }
          else 
          {
            AddSaveableToCollection(null, null, deliminator, collection);
          }
        }

        private void AddSaveableToCollection(StringBuilder prefixBuilder, StringBuilder dataBuilder,  ISaveDeliminator deliminator, ISaveableCollection collection)
        {
            object initObject = Initializer is SaveableFacade ? ((SaveableFacade)Initializer).Variable : Initializer;

            if(initObject == null)
            {
                if(Application.isEditor)
                {
                    if(Initializer is SaveableFacade)
                    {
                        SaveableFacade facade = (SaveableFacade)Initializer;
       
                        string vId = decoder.ReturnVarId(deliminator);
                        Debug.LogWarning("A variable you have marked with SaveMe["+ vId +"] lacks any varibales inside of it to save. Did you miss something?");

                    }
                    else
                    {
                        Debug.LogWarning("A class you added directly to save lacked anything marked to save. Make sure you mark fields you want to save with the SaveMeAttribute");
                    }
                }

                return;

            }
           
                
          

            Type initType = initObject.GetType();

            List<FieldInfo> fields = new List<FieldInfo>();
            fields.AddRange(initType.GetFields());
            fields.AddRange(initType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

            foreach(FieldInfo fi in fields)
            {

                object[] arrs = fi.GetCustomAttributes(atType, false);

                if(arrs.Length > 0)
                {
                   ISaveMe saveMe = (ISaveMe)arrs[0];

                   Type fieldType = fi.FieldType;

                   if(decoder.IsDefaultType(fieldType))
                   {
                        collection.AddSaveable(Initializer, saveMe.FieldId, fi.FieldType, fi.GetValue(initObject), atType);
                   }
                   else 
                   {

                        if(collection.SaveableEncoded(FullVarId))
                        {
                            bool varIsNull = false;

                            try
                            {
                                varIsNull = Variable == null ? true: false;
                            }
                            catch(Exception e)
                            {
                                Debug.LogWarning("An object you have set to save can not be retrieved. This lickely means you destroyed a gameObject you set to save...so it can't be saved.");
                                throw e;
                            }

                            if(varIsNull)
                            {
                                prefixBuilder.Append(deliminator.PrexfixElementDeliminator);
                                prefixBuilder.Append(FullVarId);
                                prefixBuilder.Append(deliminator.PrefixVariableNameIndexDeliminator);
                                prefixBuilder.Append(IdIndex);

                                dataBuilder.Append(deliminator.DataEntryDeliminator);
                                dataBuilder.Append(IdIndex.ToString());
                                dataBuilder.Append(deliminator.IndicesAndDataDeliminator);
                                dataBuilder.Append(deliminator.NullValue);
                            }
                            else 
                            {
                                SaveableFacade newSaveable = new SaveableFacade(fi.GetValue(initObject), FullVarId + deliminator.SaveableIdDeliminator + saveMe.FieldId);
                                collection.AddSaveable(newSaveable, saveMe.FieldId, fi.FieldType, (fi.GetValue(initObject)), atType);
                            }
                        }
                        else 
                        {
                            if(decoder.IsPartOfEnumeration(deliminator))
                            {
                                SaveableFacade newSaveable = new SaveableFacade(fi.GetValue(initObject), FullVarId + deliminator.SaveableIdDeliminator + saveMe.FieldId);
                                collection.AddSaveable(newSaveable, saveMe.FieldId, fi.FieldType, (fi.GetValue(initObject)), atType);
                            }
                            else 
                                collection.AddSaveable(Initializer, saveMe.FieldId, fi.FieldType, fi.GetValue(initObject), atType);
                        }
                   }
                } 
            }
        }

        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
           return new SaveableWrapper(idIndex, Initializer, variableName, type, variableName, atType);
        }
    }
}