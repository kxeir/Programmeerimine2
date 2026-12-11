using System;
using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;

namespace KooliProjekt.Application.Features.Public;

public class CartDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string OrderState { get; set; } = string.Empty;
    public IList<CartItemDto> Items { get; set; } = new List<CartItemDto>();
}

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}

public class OrderDetailDto : CartDto
{
}

public static class PublicMapping
{
    public static CartDto ToCartDto(Order order)
    {
        var result = new CartDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            OrderState = order.OrderState
        };

        foreach (var line in order.OrderLines)
        {
            result.Items.Add(new CartItemDto
            {
                Id = line.Id,
                ProductId = line.ProductId,
                ProductName = line.Product?.Name ?? string.Empty,
                Price = line.Price,
                Quantity = line.Quantity,
                TotalPrice = line.TotalPrice
            });
        }

        return result;
    }

    public static UserDto ToUserDto(User user) => new UserDto
    {
        Id = user.id,
        FirstName = user.firsName,
        LastName = user.lastName,
        Email = user.email,
        PhoneNumber = user.phoneNumber,
        Address = user.address,
        UserName = user.UserName,
        IsAdmin = user.IsAdmin
    };
}
