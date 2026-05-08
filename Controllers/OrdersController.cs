using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeryAPI;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly BakeryContext _context;

    public OrdersController(BakeryContext context)
    {
        _context = context;
    }

    // Skapa order
    [HttpPost]
    public async Task<ActionResult> CreateOrder(Order order)
    {
        order.TotalPrice = order.Price * order.Quantity;

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(order);
    }

    // Lista orders
    [HttpGet]
    public async Task<ActionResult> GetOrders()
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Product)
            .ToListAsync();

        return Ok(orders);
    }

    // Sök på ordernummer
    [HttpGet("search")]
    public async Task<ActionResult> Search(string orderNumber)
    {
        var orders = await _context.Orders
            .Where(o => o.OrderNumber == orderNumber)
            .ToListAsync();

        return Ok(orders);
    }

    // Sök på datum
    [HttpGet("date")]
    public async Task<ActionResult> SearchByDate(DateTime date)
    {
        var orders = await _context.Orders
            .Where(o => o.OrderDate.Date == date.Date)
            .ToListAsync();

        return Ok(orders);
    }
}