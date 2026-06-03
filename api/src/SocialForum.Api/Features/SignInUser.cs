using Microsoft.AspNetCore.Identity;
using SocialForum.Api.Domain.Models;

namespace SocialForum.Api.Features;

public static class SignInUser
{
    private record SignInUserRequest(string Username, string Password);

    public static void MapSignInEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/signin", async (SignInUserRequest request, SignInManager<User> signInManager) =>
        {
            var result = await signInManager.PasswordSignInAsync(
                request.Username,
                request.Password,
                false, 
                false
            );
            return result.Succeeded ? Results.Ok() : Results.Unauthorized();
        })
        .WithName("SignInUser");
    }
}