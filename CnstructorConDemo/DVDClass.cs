using System;

public class DVD : ILoanable, IPrintable
{
    public string Title { get; set; }
    public string Director { get; set; }
    public int LengthInMinutes { get; set; }

    public int LoanPeriod => 7;
    public string Borrower { get; set; }

    public void Borrow(string borrowerName)
    {
        Borrower = borrowerName;
        Console.WriteLine($"{Title} (DVD) borrowed by {Borrower} for {LoanPeriod} days.");
    }

    public void Return()
    {
        Console.WriteLine($"{Title} (DVD) returned by {Borrower}.");
        Borrower = null;
    }

    public void Print()
    {
        Console.WriteLine($"[DVD] Title: {Title}, Director: {Director}, Length: {LengthInMinutes} mins");
    }
}