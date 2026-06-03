using Microsoft.EntityFrameworkCore;
using SocialForum.Api.Infrastructure;

namespace SocialForum.Api.Features.Topics;

public static class GetAllTopics
{
    public static void MapGetAllTopics(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("/topics", async (ForumContext ctx) =>
        {
            var topics = await ctx.Topics.ToListAsync();
            return Results.Ok(topics);
        })
        .AllowAnonymous()
        .WithName("GetAllTopics");
    }
}