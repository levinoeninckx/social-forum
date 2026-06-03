using Microsoft.AspNetCore.Identity;
using SocialForum.Api.Domain.Models;
using SocialForum.Api.Infrastructure;

namespace SocialForum.Api.Features.Topics;

public class CreateTopic
{
    private ForumContext _context;
    
    public CreateTopic(ForumContext context)
    {
        _context = context;
    }
}

public record CreateTopicCommand(string Title, string Content);

public static class CreateTopicEndpoint
{
    public static void MapCreateTopic(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("/topics", async (CreateTopicCommand command, HttpContext context, ForumContext ctx, UserManager<User> mgr) =>
        {
            var user = await mgr.GetUserAsync(context.User);
            if (user is null)
            {
                return Results.Unauthorized();
            }
            
            var topic = new Topic
            {
                Title = command.Title,
                UserId = user.Id,
            };

            var initialPost = new Post
            {
                Content = command.Content,
                UserId = user.Id,
            };
            
            topic.Posts.Add(initialPost);
            ctx.Topics.Add(topic);
            await ctx.SaveChangesAsync();
            
            return Results.Created($"/topics/{topic.Id}", topic);
        })
        .RequireAuthorization();
    }
}
