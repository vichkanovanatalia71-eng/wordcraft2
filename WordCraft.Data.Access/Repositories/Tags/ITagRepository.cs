using WordCraft.Data.Models.Tags;

namespace WordCraft.Data.Access.Repositories.Tags;

public interface ITagRepository
{
    IQueryable<WcTag> GetAllTags();
    Task AddTagAsync(WcTag tag);
    Task RemoveTagAsync(WcTag tag);
    Task AddCompanyTagsAsync(List<CompanyTag> tags);
    Task RemoveCompanyTagsAsync(int companyId);
}