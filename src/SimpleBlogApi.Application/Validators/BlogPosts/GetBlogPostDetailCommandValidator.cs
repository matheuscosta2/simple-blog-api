using FluentValidation;
using SimpleBlogApi.Application.Commands.BlogPosts;

namespace SimpleBlogApi.Application.Validators.BlogPosts;

public class GetBlogPostDetailCommandValidator
    : AbstractValidator<GetBlogPostDetailCommand>
{
    public GetBlogPostDetailCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Post ID must be greater than zero.");
    }
}
