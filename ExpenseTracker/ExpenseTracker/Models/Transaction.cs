using ExpenseTracker.Models.Enums;

namespace ExpenseTracker.Models;

public class Transaction
{
    public int Id { get; set; }

    public string Title { get; set; }

    public decimal Amount { get; set; }

    public string Source { get; set; }

    public TransactionType Type { get; set; } 

    public int TagId { get; set; }

    public string Note { get; set; }

    public DateTime TransactionDate { get; set; }
}