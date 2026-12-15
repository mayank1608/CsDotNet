using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Clients;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly ProductClient _productClient;

    public OrdersController(
        OrderDbContext context,
        ProductClient productClient)
    {
        _context = context;
        _productClient = productClient;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        CreateOrderRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        var product = await _productClient
            .GetProductAsync(request.ProductId);

        if (product == null)
            return NotFound("Product not found.");

        var order = new Order
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            TotalAmount = product.Price * request.Quantity
        };

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        return Ok(await _context.Orders.ToListAsync());
    }
}

public record CreateOrderRequest(int ProductId, int Quantity);