using Microsoft.AspNetCore.Identity;

namespace SocialForum.Api.Domain.Roles;

public class AdminRole : IdentityRole<Guid>
{
    public override string Name => "Admin";
    public override string NormalizedName => Name.Normalize();
}