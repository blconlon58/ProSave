namespace ProTools.SaveCore
{
    public interface ISerializerHelper
    {
        void Serialize(string data, string filePath);
        string Deserialize(string filePath);
    }
}
