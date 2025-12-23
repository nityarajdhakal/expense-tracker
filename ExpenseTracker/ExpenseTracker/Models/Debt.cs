using ExpenseTracker.Models.Enums;

namespace ExpenseTracker.Models;

public class Debt
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string Source { get; set; }

    public decimal Amount { get; set; }

    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public DateOnly? ClearedDate { get; set; }
    
    public DebtStatus Status { get; set; }
}