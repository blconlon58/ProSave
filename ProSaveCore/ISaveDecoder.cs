namespace ProTools.SaveCore
{
    public interface ISaveDecoder : ISaveableCollection 
    {
        ISaveDeliminator Deliminator {get; }
        int LoadUpdateThreshold { get; } 
        void DecodeRawData(string rawData);
        bool DecodeSaveable(string saveableId);

        string[] ReturnLoadedVardIds();
        int ReturnLoadedIndex(string saveableId);
    }

}