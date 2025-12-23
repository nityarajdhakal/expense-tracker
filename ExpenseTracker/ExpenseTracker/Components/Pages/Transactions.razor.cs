using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service;

namespace ExpenseTracker.Components.Pages;

public partial class Transactions
{
    protected override void OnInitialized()
    {
        GetAllTransactions();
    }

    #region Filter and Sorting
    private int _tagId;
    private decimal _balance;

    private string _search = string.Empty;
    private string _errorMessage = string.Empty;
    
    private string _sortBy = "Id";
    private string _tabFilter = "All";
    private string _sortDirection = "up";
    
    private List<Tag> _tags = new();
    
    private DateTime? _startDate;
    private DateTime? _endDate;
    
    private void TabFilterHandler(string status)
    {
        _tabFilter = status;

        _tagId = 0;
        _tags = TagService.GetAll();
        
        switch (status)
        {
            case "Inflows":
                _tags = _tags.Where(x => x.Type == TransactionType.Inflows).ToList();
                break;
            case "Outflows":
                _tags = _tags.Where(x => x.Type == TransactionType.Outflows).ToList();
                break;
        }
        
        GetAllTransactions();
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

        GetAllTransactions();
    }
    #endregion
    
    #region Transaction Details
    private int _allTagsCount;

    private int _inflowTagsCount;

    private int _outflowTagsCount;
    
    private List<Transaction> TransactionModels { get; set; } = new();

    private void GetAllTransactions()
    {
        var debts = DebtService.GetAll();
        
        TransactionModels = TransactionService.GetAll();

        _balance = TransactionModels.Where(x => x.Type == TransactionType.Inflows).Sum(x => x.Amount) - 
                   TransactionModels.Where(x => x.Type == TransactionType.Outflows).Sum(x => x.Amount) 
                   - debts.Where(x => x.Status == DebtStatus.Cleared).Sum(x => x.Amount);
        
        TransactionModels = string.IsNullOrEmpty(_search)
            ? TransactionModels
            : TransactionModels.Where(x => x.Title.ToLower().Contains(_search.ToLower()) || x.Source.ToLower().Contains(_search.ToLower())).ToList();

        TransactionModels = _startDate == null
            ? TransactionModels
            : TransactionModels.Where(x => x.TransactionDate >= _startDate).ToList();
        
        TransactionModels = _endDate == null
            ? TransactionModels
            : TransactionModels.Where(x => x.TransactionDate <= _endDate).ToList();
        
        TransactionModels = _tagId == 0
            ? TransactionModels
            : TransactionModels.Where(x => x.TagId == _tagId).ToList();
        
        _allTagsCount = TransactionModels.Count;
        _inflowTagsCount = TransactionModels.Count(x => x.Type == TransactionType.Inflows);
        _outflowTagsCount = TransactionModels.Count(x => x.Type == TransactionType.Outflows);
        
        if (string.IsNullOrEmpty(_tabFilter) || _tabFilter == "All")
        {
            TransactionModels = TransactionModels;
        }
        else
        {
            TransactionModels = _tabFilter switch
            {
                "Inflows" => TransactionModels.Where(x => x.Type == TransactionType.Inflows).ToList(),
                "Outflows" => TransactionModels.Where(x => x.Type == TransactionType.Outflows).ToList(),
                _ => TransactionModels
            };
        }

        if (!string.IsNullOrEmpty(_sortBy))
        {
            TransactionModels = _sortBy switch
            {
                "Id" => _sortDirection == "up"
                    ? TransactionModels.OrderBy(x => x.Id).ToList()
                    : TransactionModels.OrderByDescending(x => x.Id).ToList(),
                "Title" => _sortDirection == "up"
                    ? TransactionModels.OrderBy(x => x.Title).ToList()
                    : TransactionModels.OrderByDescending(x => x.Title).ToList(),
                "Amount" => _sortDirection == "up"
                    ? TransactionModels.OrderBy(x => x.Amount).ToList()
                    : TransactionModels.OrderByDescending(x => x.Amount).ToList(),
                "Source" => _sortDirection == "up"
                    ? TransactionModels.OrderBy(x => x.Source).ToList()
                    : TransactionModels.OrderByDescending(x => x.Source).ToList(),
                "Date" => _sortDirection == "up"
                    ? TransactionModels.OrderBy(x => x.TransactionDate).ToList()
                    : TransactionModels.OrderByDescending(x => x.TransactionDate).ToList(),
                _ => TransactionModels
            };
        }
    }
    #endregion
    
    #region Transaction Creation
    private bool IsAddTransactionModalOpen { get; set; }
    
    private Transaction Transaction { get; set; } = new();

    private void OpenCloseTransactionModal()
    {
        _errorMessage = string.Empty;
        
        IsAddTransactionModalOpen = !IsAddTransactionModalOpen;

        Transaction = new Transaction();

        Transaction.Type = _tabFilter switch
        {
            "Inflows" => TransactionType.Inflows,
            "Outflows" => TransactionType.Outflows,
            _ => Transaction.Type
        };
        
        StateHasChanged();
    }

    private void AddTransaction()
    {
        try
        {
            TransactionService.Create(Transaction);

            OpenCloseTransactionModal();

            GetAllTransactions();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            _errorMessage = ex.Message;
        }
    }
    #endregion

    #region Transaction Tags
    private Transaction TransactionModel { get; set; } = new();

    private bool IsTransactionNoteModalOpen { get; set; }
    
    private void OpenCloseTransactionNoteModal(int transactionId)
    {
        _errorMessage = string.Empty;

        IsTransactionNoteModalOpen = !IsTransactionNoteModalOpen;

        TransactionModel = TransactionService.GetById(transactionId);
        
        StateHasChanged();
    }
    
    private void UpdateTransactionNote()
    {
        try
        {
            TransactionService.Update(TransactionModel);

            OpenCloseTransactionNoteModal(TransactionModel.Id);

            GetAllTransactions();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            _errorMessage = ex.Message;
        }
    }
    #endregion
}