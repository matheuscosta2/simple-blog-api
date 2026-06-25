using SimpleBlogApi.Application.Commands.Comments;
using SimpleBlogApi.Application.DTOs.Comments;
using SimpleBlogApi.Application.Results.Comments;
using SimpleBlogApi.Domain.Entities;

namespace SimpleBlogApi.Application.Mappers.Comments;

/// <summary>
/// Explicit, hand-written mappings between comment DTOs, commands,
/// entities and results. Manual mapping is preferred over a convention
/// based mapper so every field translation is compile-time checked and
/// easy to read, test and debug.
/// </summary>
public static class CommentMappers
{
    public static CreateCommentCommand ToCommand(this CreateCommentRequestDTO dto, int blogPostId)
        => new(blogPostId, dto.Content, dto.Author);

    public static Comment ToEntity(this CreateCommentCommand command)
        => new()
        {
            BlogPostId = command.BlogPostId,
            Content = command.Content,
            Author = command.Author
        };

    public static CreateCommentResult ToCreateResult(this Comment entity)
        => new(entity.Id);

    public static CreateCommentResponseDTO ToDTO(this CreateCommentResult result)
        => new(result.Id);

    public static GetCommentResult ToResult(this Comment entity)
        => new(entity.Id, entity.Content, entity.Author, entity.CreatedAt);

    public static List<GetCommentResult> ToResult(this IEnumerable<Comment> entities)
        => entities.Select(ToResult).ToList();

    public static GetCommentResponseDTO ToDTO(this GetCommentResult result)
        => new(result.Id, result.Content, result.Author, result.CreatedAt);

    public static List<GetCommentResponseDTO> ToDTO(this IEnumerable<GetCommentResult> results)
        => results.Select(ToDTO).ToList();
}
