using FluentAssertions;
using SimpleBlogApi.Application.DTOs.BlogPosts;
using SimpleBlogApi.Application.DTOs.Comments;
using SimpleBlogApi.Application.DTOs.Common;
using SimpleBlogApi.IntegrationTests.Infrastructure;
using System.Net;
using System.Net.Http.Json;

namespace SimpleBlogApi.IntegrationTests;

public class PostsEndpointsTests(BlogApiFactory factory) : IClassFixture<BlogApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private const string PostsUrl = "/api/v1/posts";

    [Fact(DisplayName = "GET posts should return 204 when there are no posts")]
    public async Task GetPosts_ShouldReturnNoContent_WhenEmpty()
    {
        // Uses a dedicated factory (fresh in-memory database) so it is not
        // affected by posts other tests in this class create.
        using var isolatedFactory = new BlogApiFactory();
        var isolatedClient = isolatedFactory.CreateClient();

        var response = await isolatedClient.GetAsync(PostsUrl);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact(DisplayName = "POST posts should create a post and return 201")]
    public async Task CreatePost_ShouldReturnCreated()
    {
        var request = new CreateBlogPostRequestDTO("My first post", "Some content");

        var response = await _client.PostAsJsonAsync(PostsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateBlogPostResponseDTO>();
        created.Should().NotBeNull();
        created!.Id.Should().BeGreaterThan(0);
    }

    [Fact(DisplayName = "POST posts should return 400 for invalid payload")]
    public async Task CreatePost_ShouldReturnBadRequest_WhenInvalid()
    {
        var request = new CreateBlogPostRequestDTO("ab", string.Empty);

        var response = await _client.PostAsJsonAsync(PostsUrl, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponseDTO>();
        error.Should().NotBeNull();
        error!.Error.Should().Be("Invalid input data");
    }

    [Fact(DisplayName = "GET post by id should return 404 when not found")]
    public async Task GetPostById_ShouldReturnNotFound_WhenMissing()
    {
        var response = await _client.GetAsync($"{PostsUrl}/999999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "Full flow: create post, list it with comment count and read its detail")]
    public async Task FullFlow_ShouldExposePostWithComments()
    {
        // Create a post
        var createResponse = await _client.PostAsJsonAsync(
            PostsUrl, new CreateBlogPostRequestDTO("Flow post", "Flow content"));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<CreateBlogPostResponseDTO>();
        var postId = created!.Id;

        // Add two comments
        var firstComment = await _client.PostAsJsonAsync(
            $"{PostsUrl}/{postId}/comments", new CreateCommentRequestDTO("First!", "Alice"));
        firstComment.StatusCode.Should().Be(HttpStatusCode.Created);

        var secondComment = await _client.PostAsJsonAsync(
            $"{PostsUrl}/{postId}/comments", new CreateCommentRequestDTO("Second!", "Bob"));
        secondComment.StatusCode.Should().Be(HttpStatusCode.Created);

        // List should include the post with a comment count of 2
        var listResponse = await _client.GetAsync(PostsUrl);
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var paged = await listResponse.Content
            .ReadFromJsonAsync<PagedResponse<GetBlogPostResponseDTO>>();
        paged.Should().NotBeNull();
        var listedPost = paged!.Data!.Single(p => p.Id == postId);
        listedPost.CommentCount.Should().Be(2);

        // Detail should include both comments
        var detailResponse = await _client.GetAsync($"{PostsUrl}/{postId}");
        detailResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var detail = await detailResponse.Content.ReadFromJsonAsync<GetBlogPostDetailResponseDTO>();
        detail.Should().NotBeNull();
        detail!.Title.Should().Be("Flow post");
        detail.Comments.Should().HaveCount(2);
        detail.Comments.Select(c => c.Author).Should().Contain(["Alice", "Bob"]);
    }

    [Fact(DisplayName = "POST comment should return 404 when the post does not exist")]
    public async Task CreateComment_ShouldReturnNotFound_WhenPostMissing()
    {
        var response = await _client.PostAsJsonAsync(
            $"{PostsUrl}/999999/comments", new CreateCommentRequestDTO("Hello", "Nobody"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "POST comment should return 400 for invalid payload")]
    public async Task CreateComment_ShouldReturnBadRequest_WhenInvalid()
    {
        var createResponse = await _client.PostAsJsonAsync(
            PostsUrl, new CreateBlogPostRequestDTO("Post for invalid comment", "Content"));
        var created = await createResponse.Content.ReadFromJsonAsync<CreateBlogPostResponseDTO>();

        var response = await _client.PostAsJsonAsync(
            $"{PostsUrl}/{created!.Id}/comments", new CreateCommentRequestDTO(string.Empty, string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // Deserialization-friendly mirror of PagedResponseDTO, whose production
    // constructor takes a maxResult argument that has no backing property.
    private sealed record PagedResponse<T>(
        int TotalItems,
        int CurrentPage,
        int TotalPages,
        List<T>? Data);
}
