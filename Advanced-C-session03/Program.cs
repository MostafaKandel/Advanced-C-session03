namespace Advanced_C_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
        {
            new Book("123", "C# Basics", new string[] { "Alice", "Bob" }, new DateTime(2020, 5, 1), 29.99m),
            new Book("456", "Advanced C#", new string[] { "Charlie" }, new DateTime(2021, 7, 15), 49.99m)
        };


            // use BCL 
            LibraryEngine.ProcessBook(books,BookFunctions.GetAuthors); // Alice, Bob /n Charlie

            //Anonymous Method (GetISBN)
            LibraryEngine.ProcessBook(books, delegate (Book b) { return b.ISBN; }); // 123 /n 456

            //Lambda Expression (GetPublicationDate)
            LibraryEngine.ProcessBook(books, b => b.PublicationDate.ToShortDateString()); // 5/1/2020 /n 7/15/2021

        }
    }
}
