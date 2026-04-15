namespace ProTools.SaveCore
{
    public interface ISerializerWriter
    {
        void Serialize(string data);
        string Deserialize();
    }
}
