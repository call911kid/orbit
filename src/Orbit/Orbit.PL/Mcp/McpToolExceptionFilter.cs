using FluentValidation;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Orbit.BLL.Exceptions;

namespace Orbit.PL.Mcp;

public static class McpToolExceptionFilter
{
    public static McpRequestHandler<CallToolRequestParams, CallToolResult> Wrap(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next) =>
        async (request, cancellationToken) =>
        {
            try
            {
                return await next(request, cancellationToken);
            }
            catch (ValidationException ex)
            {
                var message = string.Join(" ", ex.Errors.Select(e => e.ErrorMessage));
                return ErrorResult(message);
            }
            catch (Exception ex) when (ex is EntityNotFoundException or ArgumentException)
            {
                return ErrorResult(ex.Message);
            }
        };

    private static CallToolResult ErrorResult(string message) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = message }]
    };
}
