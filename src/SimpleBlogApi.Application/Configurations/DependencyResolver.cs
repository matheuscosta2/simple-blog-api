using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimpleBlogApi.Application.Behaviors;
using SimpleBlogApi.Application.Commands.BlogPosts;
using SimpleBlogApi.Application.Commands.Comments;
using SimpleBlogApi.Application.Validators.BlogPosts;
using SimpleBlogApi.Application.Validators.Comments;
using SimpleBlogApi.Domain.Interfaces.Repositories;
using SimpleBlogApi.Infrastructure.Contexts;
using SimpleBlogApi.Infrastructure.Repositories;
using System.Reflection;

namespace SimpleBlogApi.Application.Configurations;

public static class DependencyResolver
{
    public static IServiceCollection ResolveDependencies(
        this IServiceCollection services)
    {
        services.ResolveRepositories();
        services.ResolveValidators();
        services.ResolveMediatR();

        return services;
    }

    private static void ResolveRepositories(this IServiceCollection services)
    {
        var connectionString = Environment.GetEnvironmentVariable("SQLSERVER_CONNECTION_STRING");

        ArgumentNullException.ThrowIfNull(
            connectionString,
            "Environment variable 'SQLSERVER_CONNECTION_STRING' is not set."
        );

        services.AddDbContext<BlogDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sql => sql.CommandTimeout(180)));

        services.AddScoped<IBlogPostRepository, PostRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
    }

    private static void ResolveValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateBlogPostCommand>, CreateBlogPostCommandValidator>();
        services.AddScoped<IValidator<GetBlogPostCommand>, GetBlogPostCommandValidator>();
        services.AddScoped<IValidator<GetBlogPostDetailCommand>, GetBlogPostDetailCommandValidator>();
        services.AddScoped<IValidator<CreateCommentCommand>, CreateCommentCommandValidator>();
    }

    private static void ResolveMediatR(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    }
}
