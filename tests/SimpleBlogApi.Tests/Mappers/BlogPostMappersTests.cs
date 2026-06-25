using FluentAssertions;
using SimpleBlogApi.Application.Commands.BlogPosts;
using SimpleBlogApi.Application.DTOs.BlogPosts;
using SimpleBlogApi.Application.Mappers.BlogPosts;
using SimpleBlogApi.Tests.Mocks.Entities;

namespace SimpleBlogApi.Tests.Mappers;

public class BlogPostMappersTests
{
    [Fact(DisplayName = "ToEntity should map create command to entity")]
    public void ToEntity_ShouldMapCommandToEntity()
    {
        var command = new CreateBlogPostCommand("My title", "My content");

        var entity = command.ToEntity();

        entity.Title.Should().Be(command.Title);
        entity.Content.Should().Be(command.Content);
    }

    [Fact(DisplayName = "ToCommand should map request DTO to command")]
    public void ToCommand_ShouldMapRequestDtoToCommand()
    {
        var dto = new GetBlogPostRequestDTO { Page = 2, Size = 25 };

        var command = dto.ToCommand();

        command.Page.Should().Be(2);
        command.Size.Should().Be(25);
    }

    [Fact(DisplayName = "ToResult should map entity and compute the comment count")]
    public void ToResult_ShouldComputeCommentCount()
    {
        var post = new BlogPostFaker(commentsCount: 4).Generate();

        var result = post.ToResult();

        result.Id.Should().Be(post.Id);
        result.Title.Should().Be(post.Title);
        result.Content.Should().Be(post.Content);
        result.CommentCount.Should().Be(4);
    }

    [Fact(DisplayName = "ToDetailResult should map entity including comments")]
    public void ToDetailResult_ShouldMapEntityWithComments()
    {
        var post = new BlogPostFaker(commentsCount: 3).Generate();

        var result = post.ToDetailResult();

        result.Id.Should().Be(post.Id);
        result.Title.Should().Be(post.Title);
        result.Content.Should().Be(post.Content);
        result.CreatedAt.Should().Be(post.CreatedAt);
        result.Comments.Should().HaveCount(3);
        result.Comments[0].Author.Should().Be(post.Comments[0].Author);
        result.Comments[0].Content.Should().Be(post.Comments[0].Content);
    }

    [Fact(DisplayName = "ToDTO should map detail result to response DTO")]
    public void ToDTO_ShouldMapDetailResultToResponseDto()
    {
        var post = new BlogPostFaker(commentsCount: 2).Generate();
        var result = post.ToDetailResult();

        var dto = result.ToDTO();

        dto.Id.Should().Be(result.Id);
        dto.Title.Should().Be(result.Title);
        dto.Content.Should().Be(result.Content);
        dto.CreatedAt.Should().Be(result.CreatedAt);
        dto.Comments.Should().HaveCount(2);
    }
}
