using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Yijing.Hexagram;

var builder = Host.CreateApplicationBuilder(args);

// Standard output carries MCP messages. Send console logs to standard error.
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<HexagramTools>();

await builder.Build().RunAsync();
