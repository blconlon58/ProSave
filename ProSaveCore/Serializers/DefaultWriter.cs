
namespace ProTools.SaveCore
{
    public class DefaultWriter : ISerializerWriter
    {
        ISerializerHelper serializerHelper;
        ISavePather savePather;

        public DefaultWriter(ISerializerHelper serializerHelper, ISavePather savePather)
        {
            this.serializerHelper = serializerHelper;
            this.savePather = savePather;
        }
        public void Serialize(string data) => serializerHelper.Serialize(data, savePather.FullSaveFilePath);
        public string Deserialize() => serializerHelper.Deserialize(savePather.FullSaveFilePath);
 
    }

}