using System;
using System.Collections.Generic;

// Part 1: Interfaces
interface ILoanable
{
    int LoanPeriod { get; }
    string Borrower { get; set; }
    void Borrow(string borrower);
    void Return();
}

interface IPrintable
{
    void Print();
}

// Part 2: Item Classes
abstract class LibraryItem : ILoanable, IPrintable
{
    public string Title { get; set; }
    public string Borrower { get; set; } = null;
    public abstract int LoanPeriod { get; }

    public abstract void Print();

    public virtual void Borrow(string borrower)
    {
        if (Borrower == null)
        {
            Borrower = borrower;
            Console.WriteLine($"{Title} has been borrowed by {Borrower}.");
        }
        else
        {
            Console.WriteLine($"{Title} is already borrowed by {Borrower}.");
        }
    }

    public virtual void Return()
    {
        if (Borrower != null)
        {
            Console.WriteLine($"{Title} has been returned by {Borrower}.");
            Borrower = null;
        }
        else
        {
            Console.WriteLine($"{Title} is not currently borrowed.");
        }
    }
}

class Book : LibraryItem
{
    public string Author { get; set; }
    public string ISBN { get; set; }
    public override int LoanPeriod => 21;

    public override void Print()
    {
        Console.WriteLine($"Book: {Title} by {Author} (ISBN: {ISBN}){(Borrower != null ? $" (borrowed by {Borrower})" : "")}");
    }
}

class DVD : LibraryItem
{
    public string Director { get; set; }
    public int LengthInMinutes { get; set; }
    public override int LoanPeriod => 7;

    public override void Print()
    {
        Console.WriteLine($"DVD: {Title} directed by {Director} ({LengthInMinutes} min){(Borrower != null ? $" (borrowed by {Borrower})" : "")}");
    }
}

class CD : LibraryItem
{
    public string Artist { get; set; }
    public int NumberOfTracks { get; set; }
    public override int LoanPeriod => 14;

    public override void Print()
    {
        Console.WriteLine($"CD: {Title} by {Artist}{(Borrower != null ? $" (borrowed by {Borrower})" : "")}");
    }
}

// Part 3: Library Class
class Library
{
    public List<LibraryItem> Items { get; set; } = new List<LibraryItem>();

    public void AddItem(LibraryItem item)
    {
        Items.Add(item);
        Console.WriteLine($"Added: {item.Title}");
    }

    public void RemoveItem(LibraryItem item)
    {
        Items.Remove(item);
        Console.WriteLine($"Removed: {item.Title}");
    }

    public void PrintLibrary()
    {
        Console.WriteLine("\nLibrary Inventory:");
        foreach (var item in Items)
        {
            item.Print();
        }
    }
}

// Part 4: Testing
class Program
{
    static void Main()
    {
        Library library = new Library();

        Book book = new Book { Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling", ISBN = "9780747532743" };
        DVD dvd = new DVD { Title = "The Shawshank Redemption", Director = "Frank Darabont", LengthInMinutes = 142 };
        CD cd = new CD { Title = "Abbey Road", Artist = "The Beatles", NumberOfTracks = 17 };

        library.AddItem(book);
        library.AddItem(dvd);
        library.AddItem(cd);

        cd.Borrow("John Smith");
        book.Borrow("Jane Doe");
        dvd.Return(); // Not borrowed yet
        book.Return();

        library.PrintLibrary();
    }
}
