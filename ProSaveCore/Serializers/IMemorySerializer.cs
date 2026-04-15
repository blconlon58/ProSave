namespace ProTools.SaveCore
{
    public interface IMemoryWriter : ISerializerWriter
    {
        byte[] Data { get ;}
    }
}