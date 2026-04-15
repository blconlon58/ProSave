using System;
using System.Text;
using System.Reflection;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveablePrimiativeWrapper : ISaveableWrapper
    {
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public int IdIndex { get; }
        public ISaveable Initializer { get; }
        public string FullVarId { get; }
        public object Variable { get; }

        Type type;
      
        InstanceRetuner decoder;
        Type atType;

        public SaveablePrimiativeWrapper(int idIndex, ISaveable initializer, string varId, Type type, object variable,  Type atType)
        {
            SaveGameWeight = initializer.SaveGameWeight + 1;
            LoadGameWeight = initializer.LoadGameWeight + 1;
            IdIndex = idIndex;
            Initializer = initializer;
            FullVarId = varId;
            decoder = new InstanceRetuner(Initializer, FullVarId, atType);
            this.type = type;
            this.atType = atType;
            Variable = variable;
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

            object initObject = Initializer is SaveableFacade ? ((SaveableFacade)Initializer).Variable : Initializer;
            FieldInfo fi = decoder.ReturnFieldInfo(deliminator);   
            fi.SetValue(initObject, decoder.ConvertData(data, deliminator, type));
        }
 
        public void AddDataToSave(StringBuilder prefixBuilder, StringBuilder dataBuilder, ISaveDeliminator deliminator, ISaveableCollection collection)
        {
            prefixBuilder.Append(deliminator.PrexfixElementDeliminator);
            prefixBuilder.Append(FullVarId);
            prefixBuilder.Append(deliminator.PrefixVariableNameIndexDeliminator);
            prefixBuilder.Append(IdIndex);

            BuildData(dataBuilder, deliminator);
        }

        private void BuildData(StringBuilder dataBuilder, ISaveDeliminator deliminator)
        {
            dataBuilder.Append(deliminator.DataEntryDeliminator);
            dataBuilder.Append(IdIndex.ToString());
            dataBuilder.Append(deliminator.IndicesAndDataDeliminator);
            dataBuilder.Append(decoder.ConvertObjectToData(Variable, type, deliminator));
        }

        public ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight)
        {
            return new SaveablePrimiativeWrapper(idIndex, Initializer, variableName, type, Variable, atType);
        }
    }
}