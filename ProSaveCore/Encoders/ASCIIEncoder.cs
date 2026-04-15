using System.Text;

namespace ProTools.SaveCore
{
    public class ASCIIEncoder : IByteEncoder
    {
        public byte[] EncodedData { get; private set; }

        public void Encode(string data) =>
            EncodedData = Encoding.ASCII.GetBytes(data);

        public string Decode(byte[] data) =>
            Encoding.ASCII.GetString(data);

    }

}