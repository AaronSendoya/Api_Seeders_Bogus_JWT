using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myapi.Models;
using myapi.Models.Data;
using myapi.Models.DTO;

namespace myapi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("Api/[controller]")]
    public class TicketController(MyDBContext db) : Controller
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetAll()
        {
            return await db.Tickets.AsNoTracking().ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TicketCreateUpdateDto dto)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedDate = dto.CreatedDate,
                LastModifiedDate = dto.LastModifiedDate
            };

            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();
            return Ok(ticket);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete (int id)
        {
            var ticket = await db.Tickets.FindAsync(id);
            if (ticket is null) return NotFound();
            db.Tickets.Remove(ticket);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
