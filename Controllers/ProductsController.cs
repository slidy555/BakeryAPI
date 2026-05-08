using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeryAPI;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly BakeryContext _context;

    public ProductsController(BakeryContext context)
    {
        _context = context;
    }

    // Hämta alla produkter
    [HttpGet]
    public async Task<ActionResult> GetProducts()
    {
        return Ok(await _context.Products.ToListAsync());
    }

    // Hämta en produkt
    [HttpGet("{id}")]
    public async Task<ActionResult> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // Skapa produkt
    [HttpPost]
    public async Task<ActionResult> CreateProduct(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return Ok(product);
    }

    // Uppdatera pris
    [HttpPut("{id}/price")]
    public async Task<ActionResult> UpdatePrice(int id, decimal price)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        product.Price = price;

        await _context.SaveChangesAsync();

        return Ok(product);
    }
}