using System.IO;
using System.IO.Compression;

namespace ProTools.SaveCore
{
    public class XmlSerializerHelper : ISerializerHelper
    {
        public void Serialize(string data, string filePath)
        {

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                using (var gzipStream = new GZipStream(fileStream, CompressionMode.Compress))
                {
                    using (var stream = new StreamWriter(gzipStream))
                    {
                        var serializer = new System.Xml.Serialization.XmlSerializer(typeof(string));
                        serializer.Serialize(stream, data);
                    }
                }
            }
        }

        public string Deserialize(string filePath)
        {
            using (var stream = new StreamReader(new GZipStream(new FileStream(filePath, FileMode.Open), CompressionMode.Decompress)))
            {
                var serializer = new System.Xml.Serialization.XmlSerializer(typeof(string));
                string data = (string)serializer.Deserialize(stream);
                return data;
            }
        }
    }
}