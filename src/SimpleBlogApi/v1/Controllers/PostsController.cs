using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SimpleBlogApi.Application.Commands.BlogPosts;
using SimpleBlogApi.Application.Commands.Comments;
using SimpleBlogApi.Application.DTOs.BlogPosts;
using SimpleBlogApi.Application.DTOs.Comments;
using SimpleBlogApi.Application.DTOs.Common;
using SimpleBlogApi.Application.Extensions;
using SimpleBlogApi.Application.Mappers.BlogPosts;
using SimpleBlogApi.Application.Mappers.Comments;

namespace SimpleBlogApi.v1.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class PostsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Retrieves a paged list of posts, each including its comment count.
    /// </summary>
    /// <param name="request">Pagination filters.</param>
    /// <returns>A paged list of posts.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponseDTO<GetBlogPostResponseDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<PagedResponseDTO<GetBlogPostResponseDTO>>> GetAsync(
        [FromQuery] GetBlogPostRequestDTO request)
    {
        var result = await mediator.Send(request.ToCommand());

        if (!result.Items.AnySafe())
            return NoContent();

        return Ok(new PagedResponseDTO<GetBlogPostResponseDTO>(
            result.Items.ToDTO(),
            result.Total,
            request.Page,
            request.Size)
        );
    }

    /// <summary>
    /// Retrieves a post by its ID, including its content and comments.
    /// </summary>
    /// <param name="id">The post identifier.</param>
    /// <returns>The post detail.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetBlogPostDetailResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetBlogPostDetailResponseDTO>> GetAsync(
        [FromRoute] int id)
    {
        var post = await mediator.Send(new GetBlogPostDetailCommand(id));

        if (post is null)
            return NotFound();

        return Ok(post.ToDTO());
    }

    /// <summary>
    /// Creates a new post.
    /// </summary>
    /// <param name="dto">The post data.</param>
    /// <returns>The created post id.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CreateBlogPostResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateBlogPostResponseDTO>> PostAsync(
        [FromBody] CreateBlogPostRequestDTO dto)
    {
        var result = await mediator.Send(dto.ToCommand());

        return CreatedAtAction(nameof(GetAsync), new { id = result.Id }, result.ToDTO());
    }

    /// <summary>
    /// Adds a comment to a post.
    /// </summary>
    /// <param name="id">The target post identifier.</param>
    /// <param name="dto">The comment data.</param>
    /// <returns>The created comment id.</returns>
    [HttpPost("{id}/comments")]
    [ProducesResponseType(typeof(CreateCommentResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreateCommentResponseDTO>> PostCommentAsync(
        [FromRoute] int id,
        [FromBody] CreateCommentRequestDTO dto)
    {
        var result = await mediator.Send(dto.ToCommand(id));

        return Created(string.Empty, result.ToDTO());
    }
}
