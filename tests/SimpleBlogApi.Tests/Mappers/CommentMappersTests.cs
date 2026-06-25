using FluentAssertions;
using SimpleBlogApi.Application.Commands.Comments;
using SimpleBlogApi.Application.DTOs.Comments;
using SimpleBlogApi.Application.Mappers.Comments;
using SimpleBlogApi.Tests.Mocks.Entities;

namespace SimpleBlogApi.Tests.Mappers;

public class CommentMappersTests
{
    [Fact(DisplayName = "ToCommand should map request DTO and route id to command")]
    public void ToCommand_ShouldMapRequestDtoToCommand()
    {
        var dto = new CreateCommentRequestDTO("Nice post!", "Jane Doe");

        var command = dto.ToCommand(blogPostId: 42);

        command.BlogPostId.Should().Be(42);
        command.Content.Should().Be(dto.Content);
        command.Author.Should().Be(dto.Author);
    }

    [Fact(DisplayName = "ToEntity should map command to entity")]
    public void ToEntity_ShouldMapCommandToEntity()
    {
        var command = new CreateCommentCommand(7, "Great read", "John");

        var entity = command.ToEntity();

        entity.BlogPostId.Should().Be(7);
        entity.Content.Should().Be(command.Content);
        entity.Author.Should().Be(command.Author);
    }

    [Fact(DisplayName = "ToResult should map entity to result")]
    public void ToResult_ShouldMapEntityToResult()
    {
        var comment = new CommentFaker().Generate();

        var result = comment.ToResult();

        result.Id.Should().Be(comment.Id);
        result.Content.Should().Be(comment.Content);
        result.Author.Should().Be(comment.Author);
        result.CreatedAt.Should().Be(comment.CreatedAt);
    }

    [Fact(DisplayName = "ToCreateResult and ToDTO should preserve the comment id")]
    public void ToCreateResult_AndToDto_ShouldPreserveId()
    {
        var comment = new CommentFaker().Generate();

        var dto = comment.ToCreateResult().ToDTO();

        dto.Id.Should().Be(comment.Id);
    }
}
