using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Tags;
using WordCraft.Tags.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class TagsController : ControllerBaseExtended
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService)
    {
        _tagService = tagService;
    }

    /// <summary>
    /// Gets a list of all available tags.
    /// </summary>
    /// <returns>A list of tag data.</returns>
    /// <response code="200">OK - The list of tags was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpGet]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(List<TagDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTags()
    {
        return Ok(await _tagService.GetAllTagsAsync());
    }
    
    /// <summary>
    /// Adds a new tag.
    /// </summary>
    /// <param name="request">Contains the name of the new tag.</param>
    /// <returns>The newly created tag data.</returns>
    /// <response code="200">OK - The tag was added successfully.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., tag name already exists).</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddTag([FromBody] AddTagRequest request)
    {
        var newTag = await _tagService.AddTagAsync(request.Name);
        return Ok(newTag);
    }

    /// <summary>
    /// Removes a tag by ID.
    /// </summary>
    /// <param name="tagId">The ID of the tag to remove.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The tag was removed successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveTag([FromQuery] int tagId)
    {
        await _tagService.RemoveTag(tagId);
        return Ok();
    }
}