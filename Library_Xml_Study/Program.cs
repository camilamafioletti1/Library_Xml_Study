using Library_Xml_Study.Application;

class Program
{
    static void Main()
    {
        var xmlService = new XmlService();

        var library = xmlService.Load();

        // Limpa a lista de livros para não duplicar
        library.Books.Clear();

        // Adiciona um novo livro
        library.Books.Add(new Book
        {
            Id = 1,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            Year = 2008,
            Category = "Technology",
            IsAvailable = true
        });
        library.Books.Add(new Book
        {
            Id = 5,
            Title = "The Hobbit",
            Author = "J.R.R. Tolkien",
            Year = 1937,
            Category = "Fantasy",
            IsAvailable = false
        });


        // Salva para XML
        xmlService.Save(library);

        Console.WriteLine("Library saved successfully!");

        // Mostra os livros
        foreach (var book in library.Books)
        {
            Console.WriteLine($"{book.Title} - {book.Author}");
        }
    }
}
