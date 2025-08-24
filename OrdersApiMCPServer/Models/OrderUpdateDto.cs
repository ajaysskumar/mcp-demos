using System;

namespace OrdersApiMCPServer.Models;

public class OrderUpdateDto
{
    public Guid Id { get; set; }
    public string? CustomerName { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public double TotalAmount { get; set; }
}
