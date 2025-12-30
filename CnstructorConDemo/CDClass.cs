using System;

public class CD : ILoanable, IPrintable
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public int NumberOfTracks { get; set; }

    public int LoanPeriod => 14;
    public string Borrower { get; set; }

    public void Borrow(string borrowerName)
    {
        Borrower = borrowerName;
        Console.WriteLine($"{Title} (CD) borrowed by {Borrower} for {LoanPeriod} days.");
    }

    public void Return()
    {
        Console.WriteLine($"{Title} (CD) returned by {Borrower}.");
        Borrower = null;
    }

    public void Print()
    {
        Console.WriteLine($"[CD] Title: {Title}, Artist: {Artist}, Tracks: {NumberOfTracks}");
    }
}
