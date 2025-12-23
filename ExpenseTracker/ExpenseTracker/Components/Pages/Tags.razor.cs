using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service;

namespace ExpenseTracker.Components.Pages;

public partial class Tags
{
    protected override void OnInitialized()
    {
        GetAllTags();
    }

    #region Filter and Sorting
    private string _sortBy = "Id";
    private string _tabFilter = "All";
    private string _sortDirection = "up";
    private string _search = string.Empty;

    private void TabFilterHandler(string status)
    {
        _tabFilter = status;

        GetAllTags();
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

        GetAllTags();
    }
    #endregion

    #region Tag Details
    private int _allTagsCount;

    private int _inflowTagsCount;

    private int _outflowTagsCount;
    
    private List<Tag> TagModels { get; set; } = new();

    private void GetAllTags()
    {
        TagModels = TagService.GetAll();

        TagModels = string.IsNullOrEmpty(_search)
            ? TagModels
            : TagModels.Where(x => x.Title.ToLower().Contains(_search.ToLower())).ToList();
        
        _allTagsCount = TagModels.Count;
        _inflowTagsCount = TagModels.Count(x => x.Type == TransactionType.Inflows);
        _outflowTagsCount = TagModels.Count(x => x.Type == TransactionType.Outflows);
        
        if (string.IsNullOrEmpty(_tabFilter) || _tabFilter == "All")
        {
            TagModels = TagModels;
        }
        else
        {
            TagModels = _tabFilter switch
            {
                "Inflows" => TagModels.Where(x => x.Type == TransactionType.Inflows).ToList(),
                "Outflows" => TagModels.Where(x => x.Type == TransactionType.Outflows).ToList(),
                _ => TagModels
            };
        }

        if (!string.IsNullOrEmpty(_sortBy))
        {
            TagModels = _sortBy switch
            {
                "Id" => _sortDirection == "up"
                    ? TagModels.OrderBy(x => x.Id).ToList()
                    : TagModels.OrderByDescending(x => x.Id).ToList(),
                "Title" => _sortDirection == "up"
                    ? TagModels.OrderBy(x => x.Title).ToList()
                    : TagModels.OrderByDescending(x => x.Title).ToList(),
                _ => TagModels
            };
        }
    }
    #endregion

    #region Tag Creation
    private string _errorMessage = "";
    
    private bool IsAddTagModalOpen { get; set; }
    
    private Tag Tag { get; set; } = new();

    private void OpenCloseTagModal()
    {
        IsAddTagModalOpen = !IsAddTagModalOpen;

        Tag = new Tag();

        StateHasChanged();
    }

    private void AddTag()
    {
        try
        {
            TagService.Create(Tag);

            OpenCloseTagModal();

            GetAllTags();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            _errorMessage = ex.Message;
        }
    }
    #endregion
}