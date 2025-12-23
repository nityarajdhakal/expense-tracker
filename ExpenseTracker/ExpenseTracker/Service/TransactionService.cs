using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service.Base;
using ExpenseTracker.Service.Utility;

namespace ExpenseTracker.Service;

public class TransactionService : BaseService<Transaction>
{
    private static readonly string AppDataDirectoryPath = UtilityService.GetAppDirectoryPath();
    private static readonly string AppTransactionsFilePath = UtilityService.GetAppTransactionsFilePath();
    
    public static List<Transaction> GetAll()
    {
        return GetAll(AppTransactionsFilePath);
    }

    public static Transaction GetById(int transactionId)
    {
        var transactions = GetAll(AppTransactionsFilePath);

        var transactionModel = transactions.FirstOrDefault(x => x.Id == transactionId);

        if (transactionModel == null)
        {
            throw new Exception("A transaction with the respective identifier could not be found.");
        }

        return transactionModel;
    }
    
    public static void Create(Transaction transaction)
    {
        if (string.IsNullOrEmpty(transaction.Title) || transaction.Type == TransactionType.None || transaction.TagId == 0)
        {
            throw new Exception("Please insert correct and valid input for each of the fields.");
        }

        var transactions = GetAll(AppTransactionsFilePath);

        if (transaction.Type == TransactionType.Outflows)
        {
            var inflows = transactions.Where(x => x.Type == TransactionType.Inflows).ToList();

            if (inflows.Sum(x => x.Amount) < transaction.Amount)
            {
                throw new Exception("You do not have sufficient transaction inflow funds to support the respective outflow transaction.");
            }
        }
        
        var transactionModel = new Transaction
        {
            Id = GetIdValue(transactions),
            Title = transaction.Title,
            Amount = transaction.Amount,
            Source = transaction.Source,
            Type = transaction.Type,
            TagId = transaction.TagId,
            Note = transaction.Note,
            TransactionDate = DateTime.Now
        };

        transactions.Add(transactionModel);

        SaveAll(transactions, AppDataDirectoryPath, AppTransactionsFilePath);
    }
    
    public static void Update(Transaction transaction)
    {
        var transactions = GetAll(AppTransactionsFilePath);

        var transactionModel = transactions.FirstOrDefault(x => x.Id == transaction.Id);

        if (transactionModel == null)
        {
            throw new Exception("A transaction with the respective identifier could not be found.");
        }

        transactionModel.Title = transaction.Title;
        transactionModel.Type = transaction.Type;
        transactionModel.TagId = transaction.TagId;
        transactionModel.Amount = transaction.Amount;
        transactionModel.Note = transaction.Note;
        transactionModel.Source = transaction.Source;

        SaveAll(transactions, AppDataDirectoryPath, AppTransactionsFilePath);
    }

    public static void Delete(int transactionId)
    {
        var transactions = GetAll(AppTransactionsFilePath);

        var transactionModel = transactions.FirstOrDefault(x => x.Id == transactionId);
        
        if (transactionModel == null)
        {
            throw new Exception("A transaction with the respective identifier could not be found.");
        }

        transactions.Remove(transactionModel);
        
        SaveAll(transactions, AppDataDirectoryPath, AppTransactionsFilePath);
    }
}