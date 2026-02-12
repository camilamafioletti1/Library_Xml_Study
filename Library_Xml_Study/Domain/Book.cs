using System.Xml.Serialization;

[Serializable]
public class Book
{
    [XmlAttribute]
    public int Id { get; set; }

    public string? Title { get; set; }
    public string? Author { get; set; }
    public int Year { get; set; }
    public string? Category { get; set; }
    public bool IsAvailable { get; set; }
}
