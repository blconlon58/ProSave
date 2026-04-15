using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;


namespace ProTools.SaveCore
{


    public class SaveDecoder : ISaveDecoder 
    {
        
        public int LoadUpdateThreshold {get; set; }
        public ISaveDeliminator Deliminator {get; private set;}
        ISaveableCollection saveableCollection;
        Dictionary<string, int> loadedIndicies = new Dictionary<string, int>();
        Dictionary<int, string> loadedData = new Dictionary<int, string>();

        public string[] ReturnLoadedVardIds() => loadedIndicies.Keys.ToArray();  
        public int ReturnLoadedIndex(string saveableId) 
        {
            if(loadedIndicies.ContainsKey(saveableId))
                return loadedIndicies[saveableId];
            else 
                throw new Exception("saveableId not found!");
        }
        public int CollectionAddToSaveableThreshold 
        { 
            get => saveableCollection.CollectionAddToSaveableThreshold;
            set => saveableCollection.CollectionAddToSaveableThreshold = value; 
        }
        
        public int SaveableCount => saveableCollection.SaveableCount;
       
        public SaveDecoder(ISaveDeliminator deliminators, ISaveableCollection saveableCollection)
        {
            this.Deliminator = deliminators;
            this.saveableCollection = saveableCollection;
        }
        public bool ContainsSaveable(string saveId) => saveableCollection.ContainsSaveable(saveId);
        public bool SaveableEncoded(string saveId) => saveableCollection.SaveableEncoded(saveId);
        public string[] ReturnAllSaveIds() => saveableCollection.ReturnAllSaveIds();
        public ISaveableWrapper ReturnISaveable(string saveId) => saveableCollection.ReturnISaveable(saveId);

        public void AddSaveable(ISaveableWrapper saveable)
            => saveableCollection.AddSaveable(saveable);

        public void AddSaveable(ISaveable initializer, string variableId, Type variableType, object variable, Type atType)
            => saveableCollection.AddSaveable(initializer, variableId, variableType, variable, atType);
    
        public void RemoveSaveable(string saveableId)
            => saveableCollection.RemoveSaveable(saveableId);


        public void ClearSaveables()
            => saveableCollection.ClearSaveables();

        int fracNum = 0;
  
        public bool DecodeSaveable(string saveableId)
        {
            string data = null;
            
            if(saveableId.Contains(Deliminator.CollectionFractionDeliminator))
            {
                if(ContainsSaveable(saveableId))
                {
                    if(loadedIndicies.Keys.Contains(saveableId))
                    {
                        data = loadedData[loadedIndicies[saveableId]];

                        string[] split = saveableId.Split(new string[] {Deliminator.CollectionFractionDeliminator}, StringSplitOptions.RemoveEmptyEntries);
                        string basicId = split[0];
                        int frac = Convert.ToInt32(split[1]);

                        ReturnISaveable(saveableId).LoadData(data, frac, Deliminator, this);
                    }
                }
            }
            else
            {
                if (ContainsSaveable(saveableId))
                {
                    if(loadedIndicies.Keys.Contains(saveableId))
                    {
                        data = loadedData[loadedIndicies[saveableId]];
                    }
                    else
                    {
                        StringBuilder stb = new StringBuilder();
                        stb.Append(saveableId);
                        stb.Append(Deliminator.CollectionFractionDeliminator);
                        stb.Append(fracNum);

                        string compoundId = stb.ToString();



                        if(loadedIndicies.Keys.Contains(compoundId))
                        {
                            data = loadedData[loadedIndicies[compoundId]];
                            ReturnISaveable(saveableId).LoadData(data, fracNum, Deliminator, this);
                            fracNum ++;


                            stb.Clear();
                            stb.Append(saveableId);
                            stb.Append(Deliminator.CollectionFractionDeliminator);
                            stb.Append(fracNum);

                            if(loadedIndicies.Keys.Contains(stb.ToString()))
                                return false;
                            else
                            {                               
                                fracNum = 0;
                                return true;
                            }
                        }
                    }

                    ReturnISaveable(saveableId).LoadData(data, null, Deliminator, this);
                }
            }



            return true;
        }
        
        public void DecodeRawData(string rawData)
        {
            string[] prefixAndData = rawData.Split(new string[] { Deliminator.PrefixHasher }, StringSplitOptions.RemoveEmptyEntries);

            if(prefixAndData.Length > 1)
            {
                DecodePefix(prefixAndData[0]);
                DecodeGameData(prefixAndData[1]);
            }
        }

        private void DecodePefix(string prefix)
        {
            loadedIndicies.Clear();
            string[] idIndexPairs = prefix.Split(new string[] { Deliminator.PrexfixElementDeliminator}, StringSplitOptions.RemoveEmptyEntries );

            foreach(string s in idIndexPairs)
            {
                string[] varIdAndIndex = s.Split(new string[] {Deliminator.PrefixVariableNameIndexDeliminator }, StringSplitOptions.RemoveEmptyEntries);
                
                string varId = varIdAndIndex[0];
                int indexId = int.Parse(varIdAndIndex[1]);

                loadedIndicies.Add(varId, indexId);
            }
        }



        private void DecodeGameData(string data)
        {

            string[] indiciesAndData = data.Split(new string[] { Deliminator.DataEntryDeliminator}, StringSplitOptions.RemoveEmptyEntries); 
            
            foreach(string s in indiciesAndData)
            {
                string[] indexAndObjData = s.Split(new string[] { Deliminator.IndicesAndDataDeliminator},  StringSplitOptions.RemoveEmptyEntries);
                loadedData.Add(int.Parse(indexAndObjData[0]), indexAndObjData[1]);
            }
        }

        public string[] ReturnSortedList(IComparer<ISaveableWrapper> saveableComp)
            => saveableCollection.ReturnSortedList(saveableComp);

        
        public string ReturnFullSaveableId(ISaveable initializer, string personalVarSnipper)
            => saveableCollection.ReturnFullSaveableId(initializer, personalVarSnipper);


    }

}