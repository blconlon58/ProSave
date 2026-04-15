using System.Text;

namespace ProTools.SaveCore
{
    public class UTF7Encoder : IByteEncoder
    {
        public byte[] EncodedData { get; private set; }

        public void Encode(string data)
            => EncodedData =  Encoding.UTF7.GetBytes(data);

        public string Decode(byte[] data)
            => Encoding.UTF7.GetString(data);

    }

}