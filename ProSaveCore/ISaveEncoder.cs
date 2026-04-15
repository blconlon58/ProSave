using System.Text;

namespace ProTools.SaveCore
{
    public interface ISaveEncoder : ISaveableCollection
    {      
        int SaverUpdateThreshold { get; }
        void EncodeSaveable(string saveableId, StringBuilder prefixBuilder, StringBuilder stringBuilder); 
    }

}