using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Tags;
using WordCraft.Data.Models.Tags;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Tags;

namespace WordCraft.Tags.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepository;
    private readonly IMapper _mapper;

    public TagService(ITagRepository tagRepository, IMapper mapper)
    {
        _tagRepository = tagRepository;
        _mapper = mapper;
    }

    public async Task<TagDto> AddTagAsync(string name)
    {
        var tag = await _tagRepository.GetAllTags()
            .Where(t => t.Name.ToLower() == name.ToLower())
            .FirstOrDefaultAsync();
        if (tag != null)
        {
            throw new BadRequestException("This tag already exist", "9001");
        }

        var newTag = new WcTag()
        {
            Name = name
        };

        await _tagRepository.AddTagAsync(newTag);
        return _mapper.Map<TagDto>(newTag);
    }

    public async Task<List<TagDto>> GetAllTagsAsync()
    {
        var tagList = await _tagRepository.GetAllTags().ToListAsync();
        return _mapper.Map<List<TagDto>>(tagList);
    }

    public async Task RemoveTag(int tagId)
    {
        var tag = await _tagRepository.GetAllTags()
            .Where(t => t.Id == tagId)
            .FirstOrDefaultAsync();
        if (tag != null)
        {
            await _tagRepository.RemoveTagAsync(tag);
        }
    }
}