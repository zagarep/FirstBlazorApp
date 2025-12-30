using System;

public class Book : ILoanable, IPrintable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }

    public int LoanPeriod => 21;
    public string Borrower { get; set; }

    public void Borrow(string borrowerName)
    {
        Borrower = borrowerName;
        Console.WriteLine($"{Title} (Book) borrowed by {Borrower} for {LoanPeriod} days.");
    }

    public void Return()
    {
        Console.WriteLine($"{Title} (Book) returned by {Borrower}.");
        Borrower = null;
    }

    public void Print()
    {
        Console.WriteLine($"[Book] Title: {Title}, Author: {Author}, ISBN: {ISBN}");
    }
}