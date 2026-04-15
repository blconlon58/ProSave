using System.IO;
using System.IO.Compression;

namespace ProTools.SaveCore
{
    
    public class BinarySerializerHelper : ISerializerHelper
    {
        BinarySerializer binarySerializer;

        public BinarySerializerHelper(ISaveDeliminator delimators)
        {
            binarySerializer = new BinarySerializer(delimators);
        }

        public void Serialize(string data, string filePath)
        {
            var bytes = binarySerializer.Serialize(data);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                using (var gzipStream = new GZipStream(stream, CompressionMode.Compress))
                {
                    gzipStream.Write(bytes, 0, bytes.Length);
                }
            }
        }

        public string Deserialize(string filePath)
        {
            byte[] bytes;
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                using (var gzipStream = new GZipStream(stream, CompressionMode.Decompress))
                {
                    bytes = new byte[1024];
                    using (var ms = new MemoryStream())
                    {
                        int count;
                        while ((count = gzipStream.Read(bytes, 0, 1024)) != 0)
                        {
                            ms.Write(bytes, 0, count);
                        }
                        bytes = ms.ToArray();
                    }
                }  
            }
            string data = binarySerializer.Deserialize<string>(bytes);
            return data;
        }
    }
}
