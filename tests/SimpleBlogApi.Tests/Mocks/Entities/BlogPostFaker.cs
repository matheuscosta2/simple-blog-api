using Bogus;
using SimpleBlogApi.Domain.Entities;

namespace SimpleBlogApi.Tests.Mocks.Entities;

public class BlogPostFaker : Faker<BlogPost>
{
    public BlogPostFaker(int commentsCount = 3)
    {
        RuleFor(b => b.Id, f => f.Random.Int(1, 10000));
        RuleFor(b => b.Title, f => f.Lorem.Sentence(5, 5));
        RuleFor(b => b.Content, f => f.Lorem.Paragraphs(1, 3));
        RuleFor(b => b.CreatedAt, f => f.Date.RecentOffset());
        RuleFor(b => b.Comments, f =>
            new Faker<Comment>()
                .RuleFor(c => c.Id, cf => cf.Random.Int(1, 10000))
                .RuleFor(c => c.Content, cf => cf.Lorem.Sentence())
                .RuleFor(c => c.Author, cf => cf.Person.FullName)
                .RuleFor(c => c.CreatedAt, cf => cf.Date.RecentOffset())
                .Generate(commentsCount)
        );
    }
}
