namespace SocialForum.Api.Domain.Models;

public class Topic
{
    public Guid Id { get; private set; }
    public string Title { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public User? User { get; set; }
    public List<Post> Posts { get; init; } = [];
    public bool IsArchived { get; init; }
}