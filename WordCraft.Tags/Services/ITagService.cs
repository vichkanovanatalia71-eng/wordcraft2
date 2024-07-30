using WordCraft.Models.Tags;

namespace WordCraft.Tags.Services;

public interface ITagService
{
    Task<TagDto> AddTagAsync(string name);

    Task<List<TagDto>> GetAllTagsAsync();

    Task RemoveTag(int tagId);
}