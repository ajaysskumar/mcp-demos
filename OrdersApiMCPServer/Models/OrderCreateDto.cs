namespace OrdersApiMCPServer.Models;

public class OrderCreateDto
{
    public string? CustomerName { get; set; }
    public string? PhoneNumber { get; set; }
    public double TotalAmount { get; set; }
}
