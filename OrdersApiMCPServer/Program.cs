
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using OrdersApiMCPServer.Services;
using OrdersApiMCPServer.MCP;

var builder = Host.CreateApplicationBuilder(args);

// Add configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: true);
builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true);

// Add services
builder.Services.AddHttpClient<OrderApiService>();
builder.Services.AddSingleton<McpServer>();

// Add logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Information);
});

var host = builder.Build();

// Get the MCP server and run it
var mcpServer = host.Services.GetRequiredService<McpServer>();
await mcpServer.RunAsync();
