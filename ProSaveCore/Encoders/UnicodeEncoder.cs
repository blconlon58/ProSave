using System.Text;

namespace ProTools.SaveCore
{
    public class UnicodeEncoder : IByteEncoder
    {
        public byte[] EncodedData { get; private set; }

        public void  Encode(string data)
            => EncodedData = Encoding.Unicode.GetBytes(data);
        public string Decode(byte[] data)
            => Encoding.Unicode.GetString(data);
      
    }

}