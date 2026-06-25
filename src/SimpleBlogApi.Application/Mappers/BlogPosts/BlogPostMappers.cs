using SimpleBlogApi.Application.Commands.BlogPosts;
using SimpleBlogApi.Application.DTOs.BlogPosts;
using SimpleBlogApi.Application.Mappers.Comments;
using SimpleBlogApi.Application.Results.BlogPosts;
using SimpleBlogApi.Domain.Entities;

namespace SimpleBlogApi.Application.Mappers.BlogPosts;

/// <summary>
/// Explicit, hand-written mappings between blog post DTOs, commands,
/// entities and results. See <see cref="CommentMappers"/> for the
/// rationale behind manual mapping.
/// </summary>
public static class BlogPostMappers
{
    public static CreateBlogPostCommand ToCommand(this CreateBlogPostRequestDTO dto)
        => new(dto.Title, dto.Content);

    public static GetBlogPostCommand ToCommand(this GetBlogPostRequestDTO dto)
        => new(dto.Page, dto.Size);

    public static BlogPost ToEntity(this CreateBlogPostCommand command)
        => new()
        {
            Title = command.Title,
            Content = command.Content
        };

    public static CreateBlogPostResult ToCreateResult(this BlogPost entity)
        => new(entity.Id);

    public static CreateBlogPostResponseDTO ToDTO(this CreateBlogPostResult result)
        => new(result.Id);

    public static GetBlogPostResult ToResult(this BlogPost entity)
        => new()
        {
            Id = entity.Id,
            Title = entity.Title,
            Content = entity.Content,
            CommentCount = entity.Comments.Count
        };

    public static List<GetBlogPostResult> ToResult(this IEnumerable<BlogPost> entities)
        => entities.Select(ToResult).ToList();

    public static GetBlogPostResponseDTO ToDTO(this GetBlogPostResult result)
        => new(result.Id, result.Title, result.Content, result.CommentCount);

    public static List<GetBlogPostResponseDTO> ToDTO(this IEnumerable<GetBlogPostResult> results)
        => results.Select(ToDTO).ToList();

    public static GetBlogPostDetailResult ToDetailResult(this BlogPost entity)
        => new(
            entity.Id,
            entity.Title,
            entity.Content,
            entity.Comments.ToResult(),
            entity.CreatedAt);

    public static GetBlogPostDetailResponseDTO ToDTO(this GetBlogPostDetailResult result)
        => new()
        {
            Id = result.Id,
            Title = result.Title,
            Content = result.Content,
            Comments = result.Comments.ToDTO(),
            CreatedAt = result.CreatedAt
        };
}
