using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ProTools.SaveCore
{
    
    public class EncryptionWriter : ISerializerWriter
    {
        ISaveDeliminator deliminators;
        ISerializerHelper serializerHelper;
        ISavePather savePather;

        public EncryptionWriter(ISaveDeliminator delimators, ISerializerHelper serializerHelper, ISavePather savePather)
        {
            this.deliminators = delimators;
            this.serializerHelper = serializerHelper;
            this.savePather = savePather;
        }

        public void Serialize(string data)
        {
            string keyPath = savePather.FullEncryptionKeyFilePath;
            string filePath = savePather.FullSaveFilePath;

            using (Aes myAes = Aes.Create())
            {
                string k = EncodeAESKey(myAes);
                string key = k + deliminators.PrefixHasher;
                serializerHelper.Serialize(key, keyPath);

                byte[] encryptedData = Encrypting.Encrypt(data, myAes);
                string ed = System.Convert.ToBase64String(encryptedData);
                string enData = ed + deliminators.PrefixHasher;

                serializerHelper.Serialize(enData, filePath);
            }
        }

        public string Deserialize()
        {
            string keyPath = savePather.FullEncryptionKeyFilePath;
            string filePath = savePather.FullSaveFilePath;
            using (Aes myAes = Aes.Create())
            {
                string rawKey = serializerHelper.Deserialize(keyPath);
                byte[][] key = ReturnAESKey(rawKey);

                myAes.Key = key[0];
                myAes.IV = key[1];

               string encryptedData = serializerHelper.Deserialize(filePath);

                string[] eDataSplit = encryptedData.Split( new string[] { deliminators.PrefixHasher}, System.StringSplitOptions.RemoveEmptyEntries);
                
                encryptedData = eDataSplit[0];
                byte[] encryptedDataArray = System.Convert.FromBase64String(encryptedData);

                string decryptedData = Encrypting.Decyrpt(encryptedDataArray, myAes);

                return decryptedData;
            }
        }
        private string EncodeAESKey(Aes aes)
        {
            StringBuilder stb = new StringBuilder(); 
            byte[] key = aes.Key;
            byte[] iv = aes.IV;


            foreach(byte b in key)
            {
               stb.Append(b.ToString());
               stb.Append(deliminators.CollectionEntryDeliminator);
            } 
            stb.Append(deliminators.DataEntryDeliminator);

            foreach(byte b in iv)
            {
               stb.Append(b.ToString());
               stb.Append(deliminators.CollectionEntryDeliminator);
            } 

            return stb.ToString();
        }
        private byte[][] ReturnAESKey(string keyData)
        {

            string[] firstSplit = keyData.Split( new string[] { deliminators.PrefixHasher, deliminators.DataEntryDeliminator}, System.StringSplitOptions.RemoveEmptyEntries);

            string keyRaw = firstSplit[0];
            string ivRaw = firstSplit[1];

            List<byte> keyList = new List<byte>();
            List<byte> ivList = new List<byte>();


            string[] keyBytes = keyRaw.Split( new string [] { deliminators.CollectionEntryDeliminator}, System.StringSplitOptions.RemoveEmptyEntries);

            foreach(string s in keyBytes)
                keyList.Add(byte.Parse(s));
            
            string[] ivBytes = ivRaw.Split(new string [] { deliminators.CollectionEntryDeliminator}, System.StringSplitOptions.RemoveEmptyEntries );


            foreach(string s in ivBytes)
                ivList.Add(byte.Parse(s));
            
            byte[][] arr = new byte[2][] { keyList.ToArray(), ivList.ToArray() };

            return arr;
        }
    }
}