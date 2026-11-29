using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using Orbit.Common.Enums;
using Orbit.PL.Mcp;

namespace Orbit.PL.Extensions;

public static class McpExtensions
{
    private static readonly JsonSerializerOptions McpToolJsonOptions = new(McpJsonUtilities.DefaultOptions)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static IServiceCollection AddOrbitMcp(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services
            .AddMcpServer()
            .WithHttpTransport(options => options.Stateless = true)
            .WithToolsFromAssembly(typeof(JobPostingMcpTools).Assembly, McpToolJsonOptions)
            .WithRequestFilters(filters => filters.AddCallToolFilter(McpToolExceptionFilter.Wrap));

        return services;
    }

    public static IEndpointConventionBuilder MapOrbitMcp(this WebApplication app) =>
        app.MapMcp("/mcp")
            .RequireAuthorization(policy => policy.RequireRole(Roles.Agent));
}
