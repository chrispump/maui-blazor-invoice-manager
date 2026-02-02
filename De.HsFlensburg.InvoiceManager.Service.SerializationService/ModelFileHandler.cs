using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

namespace De.HsFlensburg.InvoiceManager.Services.SerializationService
{

    public class ModelFileHandler
    {
        public T ReadModelFromFile<T>(string path) where T : class
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
#pragma warning disable SYSLIB0011
            var obj = formatter.Deserialize(stream) as T;
            stream.Close();
            return obj;
        }

        public void WriteModelToFile<T>(string path, T model) where T : class
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
#pragma warning disable SYSLIB0011
            formatter.Serialize(stream, model);
            stream.Close();
        }
    }
}