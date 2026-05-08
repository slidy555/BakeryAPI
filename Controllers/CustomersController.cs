using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeryAPI;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly BakeryContext _context;

    public CustomersController(BakeryContext context)
    {
        _context = context;
    }

    // Lista kunder
    [HttpGet]
    public async Task<ActionResult> GetCustomers()
    {
        return Ok(await _context.Customers.ToListAsync());
    }

    // Hämta kund + orderhistorik
    [HttpGet("{id}")]
    public async Task<ActionResult> GetCustomer(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Orders)
            .ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == id);

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    // Lägg till kund
    [HttpPost]
    public async Task<ActionResult> CreateCustomer(Customer customer)
    {
        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();

        return Ok(customer);
    }
}