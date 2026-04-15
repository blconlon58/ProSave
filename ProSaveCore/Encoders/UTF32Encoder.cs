using System.Text;

namespace ProTools.SaveCore
{
    public class UTF32Encoder : IByteEncoder
    {
        public byte[] EncodedData { get; private set; }

        public void Encode(string data)
            => EncodedData = Encoding.UTF32.GetBytes(data);

        public string Decode(byte[] data)
            => Encoding.UTF32.GetString(data);
    }

}