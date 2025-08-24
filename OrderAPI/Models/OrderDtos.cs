using System;

namespace OrderAPI.Models;

public record OrderCreateDto(string CustomerName, string PhoneNumber, decimal TotalAmount);

public record OrderUpdateDto(Guid Id, string CustomerName, string PhoneNumber, DateTime OrderDate, decimal TotalAmount);
