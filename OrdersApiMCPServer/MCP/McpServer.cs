using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using OrdersApiMCPServer.Services;
using OrdersApiMCPServer.Models;

namespace OrdersApiMCPServer.MCP;

public class McpServer
{
    private readonly ILogger<McpServer> _logger;
    private readonly OrderApiService _orderApiService;

    public McpServer(ILogger<McpServer> logger, OrderApiService orderApiService)
    {
        _logger = logger;
        _orderApiService = orderApiService;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("Starting MCP Server...");

        while (true)
        {
            try
            {
                var input = await Console.In.ReadLineAsync();
                if (string.IsNullOrEmpty(input))
                    break;

                var response = await ProcessRequestAsync(input);
                if (response != null)
                {
                    await Console.Out.WriteLineAsync(JsonSerializer.Serialize(response));
                    await Console.Out.FlushAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing request");
                var errorResponse = new McpResponse
                {
                    Error = new McpError
                    {
                        Code = -32603,
                        Message = "Internal error",
                        Data = ex.Message
                    }
                };
                await Console.Out.WriteLineAsync(JsonSerializer.Serialize(errorResponse));
                await Console.Out.FlushAsync();
            }
        }
    }

    private async Task<McpResponse?> ProcessRequestAsync(string input)
    {
        var request = JsonSerializer.Deserialize<McpRequest>(input);
        if (request == null)
            return CreateErrorResponse("Invalid request", -32600);

        return request.Method switch
        {
            "initialize" => HandleInitialize(request),
            "tools/list" => HandleToolsList(request),
            "tools/call" => await HandleToolsCallAsync(request),
            _ => CreateErrorResponse($"Unknown method: {request.Method}", -32601)
        };
    }

    private McpResponse HandleInitialize(McpRequest request)
    {
        return new McpResponse
        {
            Id = request.Id,
            Result = new
            {
                protocolVersion = "2024-11-05",
                capabilities = new
                {
                    tools = new { }
                },
                serverInfo = new
                {
                    name = "orders-api-mcp-server",
                    version = "1.0.0"
                }
            }
        };
    }

    private McpResponse HandleToolsList(McpRequest request)
    {
        var tools = new object[]
        {
            new
            {
                name = "get_orders",
                description = "Get all orders from the Orders API",
                inputSchema = new
                {
                    type = "object",
                    properties = new { },
                    required = new string[] { }
                }
            },
            new
            {
                name = "get_order_by_id",
                description = "Get a specific order by ID",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "The order ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            },
            new
            {
                name = "create_order",
                description = "Create a new order",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        customerName = new { type = "string", description = "Name of the customer" },
                        phoneNumber = new { type = "string", description = "Customer phone number" },
                        totalAmount = new { type = "number", description = "Total amount for the order" }
                    },
                    required = new[] { "customerName", "phoneNumber", "totalAmount" }
                }
            },
            new
            {
                name = "update_order",
                description = "Update an existing order",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "The order ID (GUID)" },
                        customerName = new { type = "string", description = "Name of the customer" },
                        phoneNumber = new { type = "string", description = "Customer phone number" },
                        totalAmount = new { type = "number", description = "Total amount for the order" }
                    },
                    required = new[] { "id", "customerName", "phoneNumber", "totalAmount" }
                }
            },
            new
            {
                name = "delete_order",
                description = "Delete an order by ID",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "The order ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            }
        };

        return new McpResponse
        {
            Id = request.Id,
            Result = new { tools }
        };
    }

    private async Task<McpResponse> HandleToolsCallAsync(McpRequest request)
    {
        try
        {
            var callRequest = JsonSerializer.Deserialize<ToolCallRequest>(
                JsonSerializer.Serialize(request.Params));

            if (callRequest?.Name == null)
                return CreateErrorResponse("Tool name is required", -32602);

            var result = callRequest.Name switch
            {
                "get_orders" => await HandleGetOrdersAsync(),
                "get_order_by_id" => await HandleGetOrderByIdAsync(callRequest.Arguments),
                "create_order" => await HandleCreateOrderAsync(callRequest.Arguments),
                "update_order" => await HandleUpdateOrderAsync(callRequest.Arguments),
                "delete_order" => await HandleDeleteOrderAsync(callRequest.Arguments),
                _ => throw new InvalidOperationException($"Unknown tool: {callRequest.Name}")
            };

            return new McpResponse
            {
                Id = request.Id,
                Result = new
                {
                    content = new[]
                    {
                        new
                        {
                            type = "text",
                            text = result
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling tool");
            return CreateErrorResponse($"Tool execution failed: {ex.Message}", -32603);
        }
    }

    private async Task<string> HandleGetOrdersAsync()
    {
        var orders = await _orderApiService.GetOrdersAsync();
        return JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetOrderByIdAsync(JsonElement? arguments)
    {
        if (arguments == null || !arguments.Value.TryGetProperty("id", out var idElement))
            throw new ArgumentException("Order ID is required");

        if (!Guid.TryParse(idElement.GetString(), out var id))
            throw new ArgumentException("Invalid order ID format");

        var order = await _orderApiService.GetOrderByIdAsync(id);
        if (order == null)
            return "Order not found";

        return JsonSerializer.Serialize(order, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateOrderAsync(JsonElement? arguments)
    {
        if (arguments == null)
            throw new ArgumentException("Order data is required");

        var args = arguments.Value;
        var dto = new OrderCreateDto
        {
            CustomerName = args.GetProperty("customerName").GetString(),
            PhoneNumber = args.GetProperty("phoneNumber").GetString(),
            TotalAmount = args.GetProperty("totalAmount").GetDouble()
        };

        var order = await _orderApiService.CreateOrderAsync(dto);
        return JsonSerializer.Serialize(order, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleUpdateOrderAsync(JsonElement? arguments)
    {
        if (arguments == null)
            throw new ArgumentException("Order data is required");

        var args = arguments.Value;
        if (!Guid.TryParse(args.GetProperty("id").GetString(), out var id))
            throw new ArgumentException("Invalid order ID format");

        var dto = new OrderUpdateDto
        {
            Id = id,
            CustomerName = args.GetProperty("customerName").GetString(),
            PhoneNumber = args.GetProperty("phoneNumber").GetString(),
            TotalAmount = args.GetProperty("totalAmount").GetDouble(),
            OrderDate = DateTime.UtcNow // Set current date for updates
        };

        var success = await _orderApiService.UpdateOrderAsync(id, dto);
        return success ? "Order updated successfully" : "Failed to update order";
    }

    private async Task<string> HandleDeleteOrderAsync(JsonElement? arguments)
    {
        if (arguments == null || !arguments.Value.TryGetProperty("id", out var idElement))
            throw new ArgumentException("Order ID is required");

        if (!Guid.TryParse(idElement.GetString(), out var id))
            throw new ArgumentException("Invalid order ID format");

        var success = await _orderApiService.DeleteOrderAsync(id);
        return success ? "Order deleted successfully" : "Failed to delete order";
    }

    private McpResponse CreateErrorResponse(string message, int code)
    {
        return new McpResponse
        {
            Error = new McpError
            {
                Code = code,
                Message = message
            }
        };
    }
}