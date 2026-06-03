using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Identity;

namespace SocialForum.Api.Domain.Models;

public sealed class User : IdentityUser<Guid>
{
    public ICollection<IdentityRole<Guid>> Roles { get; set; } = [];
    public ICollection<Post> Posts { get; private set; } = [];
    public ICollection<Topic> Topics { get; private set; } = [];
}