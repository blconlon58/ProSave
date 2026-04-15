namespace ProTools.SaveCore
{
    
    public interface IByteEncoder : IEncoder
    {
        byte[] EncodedData { get; }
        string Decode(byte[] data);
    }
}
