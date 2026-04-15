using System.Security.Cryptography;
using System.Text;

namespace ProTools.SaveCore
{
    public class EncryptedUnicodeEncoder : IEncryptedByteEncoder
    {
        public byte[][] EncryptedEncodedData { get; private set; }


        public void Encode(string data)
        {
            byte[] b = Encoding.Unicode.GetBytes(data);
            string s =  System.Convert.ToBase64String(b);
            byte[][] byteArrs = new byte[3][];

            using (Aes myAes = Aes.Create())
            {
                byte[] ed = Encrypting.Encrypt(s, myAes);

                byteArrs[0] = ed;
                byteArrs[1] = myAes.Key;
                byteArrs[2] = myAes.IV;
            }

            EncryptedEncodedData = byteArrs;
        }

        public string Decode(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes myAes = Aes.Create())
            {
                myAes.Key = key;
                myAes.IV = iv;

                string decrypted = Encrypting.Decyrpt(data, myAes);
                byte[] b = System.Convert.FromBase64String(decrypted);
                string s = Encoding.Unicode.GetString(b);
                return s;
            }
        }

    }
}