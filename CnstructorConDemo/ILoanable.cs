using System;

public interface ILoanable
{
    int LoanPeriod { get; }
    string Borrower { get; set; }

    void Borrow(string borrowerName);
    void Return();
}

public interface IPrintable
{
    void Print();
}
