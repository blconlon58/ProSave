using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ProTools.SaveCore
{
    public class BinarySerializer
    {
        ISaveDeliminator deliminator;
        
        public BinarySerializer(ISaveDeliminator deliminator)
        {
            this.deliminator = deliminator;
        }
        public byte[] Serialize(object obj)
        {
            using (var stream = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(stream, obj);
                return stream.ToArray();
            }
        }
        public string Deserialize<T>(byte[] data)
        {
            using (var stream = new MemoryStream(data))
            {
                var formatter = new BinaryFormatter();
                var obj = formatter.Deserialize(stream);
                if (obj is string result)
                {
                    // Validate deserialized data
                    if (IsValid(result))
                    {
                        return result;
                    }
                    else
                    {
                        throw new Exception("Deserialized data is not valid.");
                    }
                }
                else
                {
                    throw new Exception("Deserialized object is not of the expected type.");
                }
            }
        }
        private bool IsValid(string data)
        {
            if(!string.IsNullOrWhiteSpace(data))
                if(data.Contains(deliminator.PrefixHasher))
                    return true;
            
            return false;
        }
    }

}
