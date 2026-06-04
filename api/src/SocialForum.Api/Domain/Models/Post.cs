namespace SocialForum.Api.Domain.Models;

public class Post
{
    public Guid Id { get; private set; }
    public Guid TopicId { get; init; }
    public string UserId { get; init; } = string.Empty;
    public User? User { get; set; }
    public string Content { get; init; } = string.Empty;
}