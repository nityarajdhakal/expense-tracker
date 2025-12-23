using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service;

namespace ExpenseTracker.Components.Pages;

public partial class Debts
{
    protected override void OnInitialized()
    {
        GetAllDebts();
    }

    #region Filter and Sorting
    private string _search = string.Empty;
    private string _errorMessage = string.Empty;
    
    private string _sortBy = "Id";
    private string _tabFilter = "All";
    private string _sortDirection = "up";
    
    private DateOnly? _startDate;
    private DateOnly? _endDate;

    private decimal _totalPendingDue = 0;
    
    private void TabFilterHandler(string status)
    {
        _tabFilter = status;

        GetAllDebts();
    }

    private void SortByHandler(string sortByName)
    {
        if (_sortBy == sortByName)
        {
            _sortDirection = _sortDirection == "up" ? "down" : "up";
        }
        else
        {
            _sortBy = sortByName;

            _sortDirection = "up";
        }

        GetAllDebts();
    }

    #endregion

    #region GetAllDebt Details
    private int _allDebtsCount;
    private int _pendingDebtsCount;
    private int _clearedDebtsCount;
    private int _pastDueDebtsCount;
    
    private List<Debt> DebtModels { get; set; } = new();

    private void GetAllDebts()
    {
        DebtModels = DebtService.GetAll();

        _totalPendingDue = DebtModels.Where(x => x.Status == DebtStatus.Due || x.Status == DebtStatus.Overdue)
            .Sum(x => x.Amount);
        
        DebtModels = string.IsNullOrEmpty(_search)
            ? DebtModels
            : DebtModels.Where(x =>
                    x.Title.ToLower().Contains(_search.ToLower()) || x.Source.ToLower().Contains(_search.ToLower()))
                .ToList();

        DebtModels = _startDate == null
            ? DebtModels
            : DebtModels.Where(x => x.DueDate >= _startDate).ToList();

        DebtModels = _endDate == null
            ? DebtModels
            : DebtModels.Where(x => x.DueDate <= _endDate).ToList();

        _allDebtsCount = DebtModels.Count;
        _pendingDebtsCount = DebtModels.Count(x => x.Status == DebtStatus.Due);
        _clearedDebtsCount = DebtModels.Count(x => x.Status == DebtStatus.Cleared);
        _pastDueDebtsCount = DebtModels.Count(x => x.Status == DebtStatus.Overdue);

        if (string.IsNullOrEmpty(_tabFilter) || _tabFilter == "All")
        {
            DebtModels = DebtModels;
        }
        else
        {
            DebtModels = _tabFilter switch
            {
                "Cleared" => DebtModels.Where(x => x.Status == DebtStatus.Cleared).ToList(),
                "Pending" => DebtModels.Where(x => x.Status == DebtStatus.Due).ToList(),
                "Past Due" => DebtModels.Where(x => x.Status == DebtStatus.Overdue).ToList(),
                _ => DebtModels
            };
        }

        if (!string.IsNullOrEmpty(_sortBy))
        {
            DebtModels = _sortBy switch
            {
                "Id" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.Id).ToList()
                    : DebtModels.OrderByDescending(x => x.Id).ToList(),
                "Title" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.Title).ToList()
                    : DebtModels.OrderByDescending(x => x.Title).ToList(),
                "Amount" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.Amount).ToList()
                    : DebtModels.OrderByDescending(x => x.Amount).ToList(),
                "Source" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.Source).ToList()
                    : DebtModels.OrderByDescending(x => x.Source).ToList(),
                "Due Date" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.DueDate).ToList()
                    : DebtModels.OrderByDescending(x => x.DueDate).ToList(),
                "Cleared Date" => _sortDirection == "up"
                    ? DebtModels.OrderBy(x => x.ClearedDate).ToList()
                    : DebtModels.OrderByDescending(x => x.ClearedDate).ToList(),
                _ => DebtModels
            };
        }
    }
    #endregion

    #region Debt Creation
    private bool IsAddDebtModalOpen { get; set; }
    
    private Debt Debt { get; set; } = new();

    private void OpenCloseDebtModal()
    {
        _errorMessage = string.Empty;

        IsAddDebtModalOpen = !IsAddDebtModalOpen;

        Debt = new Debt();

        StateHasChanged();
    }

    private void AddDebt()
    {
        try
        {
            DebtService.Create(Debt);

            OpenCloseDebtModal();

            GetAllDebts();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            _errorMessage = ex.Message;
        }
    }

    #endregion

    #region Clear Debts
    private Debt DebtModel { get; set; } = new();
    
    private bool IsClearDebtModalOpen { get; set; }

    private void OpenCloseClearDebtModal(int debtId)
    {
        _errorMessage = string.Empty;

        IsClearDebtModalOpen = !IsClearDebtModalOpen;

        DebtModel = DebtService.GetById(debtId);

        StateHasChanged();
    }

    private void ClearDebt()
    {
        try
        {
            var transactions = TransactionService.GetAll();

            var balance = transactions.Where(x => x.Type == TransactionType.Inflows).Sum(x => x.Amount) -
                          transactions.Where(x => x.Type == TransactionType.Outflows).Sum(x => x.Amount);

            if (balance < DebtModel.Amount)
            {
                _errorMessage =
                    "You do not have sufficient balance to clear the respective debt, please add sufficient balance through incoming flow of cash transactions.";
                
                return;
            }
            
            DebtService.Clear(DebtModel.Id);

            OpenCloseClearDebtModal(DebtModel.Id);

            GetAllDebts();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            _errorMessage = ex.Message;
        }
    }
    #endregion
}