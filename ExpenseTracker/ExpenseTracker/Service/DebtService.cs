using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service.Base;
using ExpenseTracker.Service.Utility;

namespace ExpenseTracker.Service;

public class DebtService : BaseService<Debt>
{
    private static readonly string AppDebtsFilePath = UtilityService.GetAppDebtsFilePath();
    private static readonly string AppDataDirectoryPath = UtilityService.GetAppDirectoryPath();
    
    public static List<Debt> GetAll()
    {
        var debts = GetAll(AppDebtsFilePath);

        foreach (var tag in debts.Where(tag => tag.Status != DebtStatus.Cleared))
        {
            tag.Status = DateOnly.FromDateTime(DateTime.Now) > tag.DueDate ? DebtStatus.Overdue : DebtStatus.Due;
        }

        SaveAll(debts, AppDataDirectoryPath, AppDebtsFilePath);

        return debts;
    }
    
    public static Debt GetById(int debtId)
    {
        var debts = GetAll(AppDebtsFilePath);

        var debtModel = debts.FirstOrDefault(x => x.Id == debtId);

        if (debtModel == null)
        {
            throw new Exception("A debt with the respective identifier could not be found.");
        }

        return debtModel;
    }
    
    public static void Create(Debt debt)
    {
        if (string.IsNullOrEmpty(debt.Title) || string.IsNullOrEmpty(debt.Source) || debt.DueDate < DateOnly.FromDateTime(DateTime.Now))
        {
            throw new Exception("Please insert correct and valid input for each of the fields.");
        }

        var debts = GetAll(AppDebtsFilePath);

        var debtModel = new Debt
        {
            Id = GetIdValue(debts),
            Title = debt.Title,
            Source = debt.Source,
            Amount = debt.Amount,
            DueDate = debt.DueDate,
            Status = DebtStatus.Due
        };

        debts.Add(debtModel);

        SaveAll(debts, AppDataDirectoryPath, AppDebtsFilePath);
    }
    
    public static void Update(Debt debt)
    {
        var debts = GetAll(AppDebtsFilePath);

        var debtModel = debts.FirstOrDefault(x => x.Id == debt.Id);

        if (debtModel == null)
        {
            throw new Exception("A debt with the respective identifier could not be found.");
        }

        if (debtModel.Status == DebtStatus.Cleared)
        {
            throw new Exception("You can not edit a cleared debt.");
        }

        debtModel.Title = debt.Title;
        debtModel.Source = debt.Source;
        debtModel.DueDate = debt.DueDate;

        SaveAll(debts, AppDataDirectoryPath, AppDebtsFilePath);
    }

    public static void Delete(int debtId)
    {
        var debts = GetAll(AppDebtsFilePath);

        var debtModel = debts.FirstOrDefault(x => x.Id == debtId);
        
        if (debtModel == null)
        {
            throw new Exception("A debt with the respective identifier could not be found.");
        }

        if (debtModel.Status == DebtStatus.Cleared)
        {
            throw new Exception("You can not delete a cleared debt.");
        }
        
        debts.Remove(debtModel);
        
        SaveAll(debts, AppDataDirectoryPath, AppDebtsFilePath);
    }
    
    public static void Clear(int debtId)
    {
        var debts = GetAll(AppDebtsFilePath);

        var debtModel = debts.FirstOrDefault(x => x.Id == debtId);
        
        if (debtModel == null)
        {
            throw new Exception("A debt with the respective identifier could not be found.");
        }

        if (debtModel.Status == DebtStatus.Cleared)
        {
            throw new Exception("You can not clear a cleared debt.");
        }

        debtModel.Status = DebtStatus.Cleared;
        debtModel.ClearedDate = DateOnly.FromDateTime(DateTime.Now);
        
        SaveAll(debts, AppDataDirectoryPath, AppDebtsFilePath);
    }
}