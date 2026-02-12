using System.Xml.Serialization;

namespace Library_Xml_Study.Application
{
    public class XmlService
    {
        private readonly string _filePath = "library.xml";

        public void Save(Library library)
        {
            var serializer = new XmlSerializer(typeof(Library));

            using (FileStream fs = new FileStream(_filePath, FileMode.Create))
            {
                serializer.Serialize(fs, library);
            }
        }

        public Library Load()
        {
            if (!File.Exists(_filePath))
                return new Library();

            var serializer = new XmlSerializer(typeof(Library));

            using (FileStream fs = new FileStream(_filePath, FileMode.Open))
            {
                return (Library)serializer.Deserialize(fs);
            }
        }
    }
}