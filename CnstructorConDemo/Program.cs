namespace CnstructorConDemo
{
    class Program
    {
        static void Main()
        {
            // Create Book
            Book book = new Book
            {
                Title = "C# in Depth",
                Author = "Jon Skeet",
                ISBN = "9781617294532"
            };

            // Create DVD
            DVD dvd = new DVD
            {
                Title = "Inception",
                Director = "Christopher Nolan",
                LengthInMinutes = 148
            };

            // Create CD
            CD cd = new CD
            {
                Title = "Thriller",
                Artist = "Michael Jackson",
                NumberOfTracks = 9
            };

            // Print Info
            book.Print();
            dvd.Print();
            cd.Print();

            Console.WriteLine();

            // Borrow Items
            book.Borrow("Alice");
            dvd.Borrow("Bob");
            cd.Borrow("Charlie");

            Console.WriteLine();

            // Return Items
            book.Return();
            dvd.Return();
            cd.Return();

            Console.ReadKey();
        }
    }
}
