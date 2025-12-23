using ExpenseTracker.Models;
using ExpenseTracker.Models.Enums;
using ExpenseTracker.Service.Base;
using ExpenseTracker.Service.Utility;

namespace ExpenseTracker.Service;

public abstract class TagService : BaseService<Tag>
{
    private static readonly string AppTagsFilePath = UtilityService.GetAppTagsFilePath();
    private static readonly string AppDataDirectoryPath = UtilityService.GetAppDirectoryPath();

    public static List<Tag> GetAll()
    {
        return GetAll(AppTagsFilePath);
    }

    public static Tag GetById(int tagId)
    {
        var tags = GetAll(AppTagsFilePath);

        var tagModel = tags.FirstOrDefault(x => x.Id == tagId);

        if (tagModel == null)
        {
            throw new Exception("A tag with the respective identifier could not be found.");
        }

        return tagModel;
    }
    
    public static void Create(Tag tag)
    {
        if (string.IsNullOrEmpty(tag.Title) || tag.Type == TransactionType.None)
        {
            throw new Exception("Please insert correct and valid input for each of the fields.");
        }

        var tags = GetAll(AppTagsFilePath);

        var tagModel = new Tag
        {
            Id = GetIdValue(tags),
            Title = tag.Title,
            Type = tag.Type
        };

        tags.Add(tagModel);

        SaveAll(tags, AppDataDirectoryPath, AppTagsFilePath);
    }
    
    public static void Update(Tag tag)
    {
        var tags = GetAll(AppTagsFilePath);

        var tagModel = tags.FirstOrDefault(x => x.Id == tag.Id);

        if (tagModel == null)
        {
            throw new Exception("A tag with the respective identifier could not be found.");
        }

        tagModel.Title = tag.Title;
        tagModel.Type = tag.Type;

        SaveAll(tags, AppDataDirectoryPath, AppTagsFilePath);
    }

    public static void Delete(int tagId)
    {
        var tags = GetAll(AppTagsFilePath);

        var tagModel = tags.FirstOrDefault(x => x.Id == tagId);
        
        if (tagModel == null)
        {
            throw new Exception("A tag with the respective identifier could not be found.");
        }

        tags.Remove(tagModel);
        
        SaveAll(tags, AppDataDirectoryPath, AppTagsFilePath);
    }
}