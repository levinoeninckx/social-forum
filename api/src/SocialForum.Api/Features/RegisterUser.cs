using Microsoft.AspNetCore.Identity;
using SocialForum.Api.Domain.Models;
using SocialForum.Api.Infrastructure;

namespace SocialForum.Api.Features;

public static class RegisterUser
{
    private record RegisterUserRequest(string username, string password);

    public static void MapRegisterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (RegisterUserRequest request, ForumContext ctx, UserManager<User> mgr) =>
        {
            var user = new User()
            {
                UserName = request.username,
                NormalizedUserName = request.username.Normalize(),
            };

            await using var transaction = await ctx.Database.BeginTransactionAsync();
            var result = await mgr.CreateAsync(user, request.password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                return Results.BadRequest(result.Errors);
            }
            
            await transaction.CommitAsync();
            return Results.Ok();
        });
    }
}