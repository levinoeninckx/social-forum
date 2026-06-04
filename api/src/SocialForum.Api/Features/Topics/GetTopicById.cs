using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialForum.Api.Infrastructure;

namespace SocialForum.Api.Features.Topics;

public static class GetTopicById
{
    public static void MapGetTopicById(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("/topics/{id:guid}", async (ForumContext ctx, [FromRoute]Guid id) =>
        {
            if (id == Guid.Empty)
                return Results.BadRequest("Invalid topic ID");

            var topic = await ctx.Topics
                .Include(t => t.Posts)
                .ThenInclude(p => p.User)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
            
            if (topic == null)
                return Results.NotFound();

            return Results.Ok(topic);
        })
        .WithName("GetTopicById")
        .RequireAuthorization();
    }
}