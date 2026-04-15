
namespace ProTools.SaveCore
{
    public interface IEncryptedByteEncoder : IEncoder
    {
        byte[][] EncryptedEncodedData { get; }

        string Decode(byte[] data, byte[] key, byte[] iv);
    }
}
