using System;
using System.Collections.Generic;
using System.Text;

namespace ProTools.SaveCore
{

    public class SaveEncoder : ISaveEncoder 
    {
        ISaveDeliminator deliminator;
        ISaveableCollection saveableCollection;

        public int SaverUpdateThreshold { get; set; }
        public SaveEncoder(ISaveDeliminator delimator, ISaveableCollection saveableCollection)
        {
            this.deliminator = delimator;
            this.saveableCollection = saveableCollection;
        }

        public int CollectionAddToSaveableThreshold 
        { 
            get => saveableCollection.CollectionAddToSaveableThreshold;
            set => saveableCollection.CollectionAddToSaveableThreshold = value; 
        }

        public int SaveableCount => saveableCollection.SaveableCount;
       
        public void AddSaveable(ISaveableWrapper saveable)
            => saveableCollection.AddSaveable(saveable);

        public void AddSaveable(ISaveable initializer, string variableId, Type variableType, object variable, Type atType) 
            => saveableCollection.AddSaveable(initializer, variableId, variableType, variable, atType);
 
        public void ClearSaveables()
            => saveableCollection.ClearSaveables();

        public bool ContainsSaveable(string saveId)
            => saveableCollection.ContainsSaveable(saveId);
        public string[] ReturnAllSaveIds() => saveableCollection.ReturnAllSaveIds();

        public bool SaveableEncoded(string saveId) => saveableCollection.SaveableEncoded(saveId);

        public void RemoveSaveable(string saveableId)
            => saveableCollection.RemoveSaveable(saveableId);


        public ISaveableWrapper ReturnISaveable(string saveId)
            => saveableCollection.ReturnISaveable(saveId);


        public void EncodeSaveable(string saveableId, StringBuilder prefixBuilder, StringBuilder stringBuilder)
        {
            if (saveableCollection.ContainsSaveable(saveableId))
                saveableCollection.ReturnISaveable(saveableId)?.AddDataToSave(prefixBuilder, stringBuilder, deliminator, this);
     
            else
                throw new Exception("save id " + saveableId + " not found");
        }

        public string[] ReturnSortedList(IComparer<ISaveableWrapper> saveableComp)
            => saveableCollection.ReturnSortedList(saveableComp);

        public string ReturnFullSaveableId(ISaveable initializer, string personalVarSnipper)
            => saveableCollection.ReturnFullSaveableId(initializer, personalVarSnipper);

    }
}