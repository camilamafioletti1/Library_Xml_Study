using System.Collections.Generic;
using System.Xml.Serialization;

[XmlRoot("library")]
public class Library
{
    [XmlElement("book")]
    public List<Book> Books { get; set; } = new List<Book>();
}
