using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LegacyHR.Web.Services
{
    public class DocumentService
    {
        public byte[] SerializeAttachmentData(byte[] attachmentData)
        {
            using (var stream = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(stream, attachmentData);
                return stream.ToArray();
            }
        }

        public byte[] DeserializeAttachmentData(byte[] payload)
        {
            using (var stream = new MemoryStream(payload))
            {
                var formatter = new BinaryFormatter();
                return (byte[])formatter.Deserialize(stream);
            }
        }
    }
}
