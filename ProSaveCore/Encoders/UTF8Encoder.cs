using System.Text;

namespace ProTools.SaveCore
{
    public class UTF8Encoder : IByteEncoder
    {
        public byte[] EncodedData { get; private set; }

        public void Encode(string data)
            => EncodedData = Encoding.UTF8.GetBytes(data);

        public string Decode(byte[] data)
            => Encoding.UTF8.GetString(data);

    }

}