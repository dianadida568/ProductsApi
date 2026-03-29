using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsApi.Models;

namespace ProductsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductContext _context; //mam zmienną _context typu ProductContext, która będzie przechowywać bazę danych (poki co pusta)

        public ProductsController(ProductContext context)
        {

            // context = gotowy obiekt bazy danych, który dostajesz od ASP.NET (parametr konstruktora)
            _context = context;
            //weź ten context, który dostałam, i zapisz go w _context, żebym mogła używać go później
            // context istnieje tylko w konstruktorze, a z _context return await _context.Products.ToListAsync();  działa w całej klasie
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
                return NotFound();
            return product;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.id }, product);
        }
    }
}
