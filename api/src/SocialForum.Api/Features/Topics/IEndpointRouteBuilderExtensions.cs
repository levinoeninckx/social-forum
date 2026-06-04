namespace SocialForum.Api.Features.Topics;

public static class IEndpointRouteBuilderExtensions
{
    public static void MapTopicEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCreatePost();
        endpoints.MapCreateTopic();
        endpoints.MapGetTopicById();
        endpoints.MapGetAllTopics();
    }
}