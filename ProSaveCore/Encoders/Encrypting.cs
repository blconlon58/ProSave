using System.IO;
using System.Security.Cryptography;

namespace ProTools.SaveCore
{
    public static class Encrypting 
    {
        static public byte[] Encrypt(string data, Aes myAes)
        {
            byte[] encrypted;
            using (Aes altAes = Aes.Create())
            {
                altAes.Key = myAes.Key;
                altAes.IV = myAes.IV;
                altAes.Padding = myAes.Padding;
                ICryptoTransform encryptor = altAes.CreateEncryptor(altAes.Key, altAes.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(data);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            return encrypted;
        }

        static public string Decyrpt(byte[] cipherText, Aes myAes)
        {
            string data = "";

             using (Aes altAes = Aes.Create())
            {
                altAes.Key = myAes.Key;
                altAes.IV = myAes.IV;
                altAes.Padding = myAes.Padding;
                ICryptoTransform decryptor = altAes.CreateDecryptor(altAes.Key, altAes.IV);
                
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            data = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return data;
        }

    }

}