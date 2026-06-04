using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialForum.Api.Domain.Models;
using SocialForum.Api.Infrastructure;

namespace SocialForum.Api.Features.Topics;

public static class CreatePost
{
    private record CreatePostRequest(string Content);

    public static void MapCreatePost(this IEndpointRouteBuilder builder)
    {
         builder.MapPost("/topics/{topicId:guid}/posts", async (
                [FromBody] CreatePostRequest request,
                [FromRoute]Guid topicId, 
                ForumContext ctx, 
                UserManager<User> mgr,
                HttpContext httpContext) =>
            {
                if (string.IsNullOrWhiteSpace(request.Content))
                {
                    return Results.BadRequest("Post content cannot be empty");
                }

                var user = await mgr.GetUserAsync(httpContext.User);
                if (user == null)
                {
                    return Results.Unauthorized();
                }
                
                var post = new Post
                {
                    Content = request.Content,
                    UserId = user.Id,
                    TopicId = topicId
                };

                ctx.Posts.Add(post);
                await ctx.SaveChangesAsync();
                return Results.Created($"/topics/{topicId}/posts/{post.Id}", post);
            })
            .RequireAuthorization()
            .WithName("CreatePost");
    }
}