using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myapi.Models.Data;
using myapi.Models.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // protege todo el CRUD con JWT
    public class ProductsController : ControllerBase
    {
        private readonly MyDBContext _context;

        public ProductsController(MyDBContext context)
        {
            _context = context;
        }

        // GET: /api/products?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 10;

            var query = _context.Products.AsNoTracking()
                .OrderBy(p => p.CreatedAt);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(items); // 200
        }

        // GET: /api/products/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Product>> GetProduct(Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(); // 404
            }

            return Ok(product); // 200
        }

        // POST: /api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                ModelState.AddModelError(nameof(product.Name), "El nombre es obligatorio.");
            }
            if (product.Price < 0)
            {
                ModelState.AddModelError(nameof(product.Price), "El precio no puede ser negativo.");
            }
            if (product.Stock < 0)
            {
                ModelState.AddModelError(nameof(product.Stock), "El stock no puede ser negativo.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // 201 + Location
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: /api/products/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] Product input)
        {
            if (input == null)
            {
                return BadRequest();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(); // 404
            }

            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(input.Name))
            {
                ModelState.AddModelError(nameof(input.Name), "El nombre es obligatorio.");
            }
            if (input.Price < 0)
            {
                ModelState.AddModelError(nameof(input.Price), "El precio no puede ser negativo.");
            }
            if (input.Stock < 0)
            {
                ModelState.AddModelError(nameof(input.Stock), "El stock no puede ser negativo.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            // Actualizar campos permitidos
            product.Name = input.Name;
            product.Price = input.Price;
            product.Stock = input.Stock;
            // No tocamos CreatedAt

            await _context.SaveChangesAsync();

            return Ok(product); // 200 (válido según la rúbrica)
        }

        // DELETE: /api/products/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(); // 404
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }
    }
}
