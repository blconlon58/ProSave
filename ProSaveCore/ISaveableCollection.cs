using System;
using System.Collections.Generic;

namespace ProTools.SaveCore
{
    public interface ISaveableCollection
    {
        int CollectionAddToSaveableThreshold { get; set; }
        int SaveableCount { get; }
        bool ContainsSaveable(string saveId);
        bool SaveableEncoded(string saveId);
        ISaveableWrapper ReturnISaveable(string saveId);       
        void AddSaveable(ISaveable initializer, string personalVarSnippet, Type variableType, object variable, Type atType);
        void AddSaveable(ISaveableWrapper saveable);
        string ReturnFullSaveableId(ISaveable initializer, string personalVarSnipper);

        void RemoveSaveable(string saveableId);
        void ClearSaveables();
        string[] ReturnSortedList(IComparer<ISaveableWrapper> saveableComp);
        string[] ReturnAllSaveIds();
    }
}