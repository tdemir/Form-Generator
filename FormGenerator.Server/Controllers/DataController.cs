using FormGenerator.Server.Data;
using FormGenerator.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FormGenerator.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DataController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DataController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{formId}")]
        [Authorize(Roles = "SuperAdmin,Admin,Personel")]
        public async Task<ActionResult<List<FormData>>> GetData(int formId)
        {
            return await _context.FormDatas
                .Where(d => d.FormId == formId)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        [HttpGet("item/{id}")]
        [Authorize(Roles = "SuperAdmin,Admin,Personel")]
        public async Task<ActionResult<FormData>> GetDataItem(int id)
        {
            var data = await _context.FormDatas.FirstOrDefaultAsync(d => d.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            return data;
        }

        [HttpPost("{formId}")]
        [Authorize(Roles = "SuperAdmin,Admin,Personel")]
        public async Task<ActionResult<FormData>> CreateData(int formId, [FromBody] string jsonData)
        {
            // Verify form exists
            var form = await _context.Forms.FindAsync(formId);
            if (form == null) return NotFound("Form not found");

            var data = new FormData
            {
                FormId = formId,
                JsonData = jsonData
            };

            _context.FormDatas.Add(data);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDataItem), new { id = data.Id }, data);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin,Admin,Personel")]
        public async Task<IActionResult> UpdateData(int id, [FromBody] string jsonData)
        {
            var data = await _context.FormDatas.FindAsync(id);
            if (data == null)
            {
                return NotFound();
            }

            data.JsonData = jsonData;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DataExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> DeleteData(int id)
        {
            var data = await _context.FormDatas.FindAsync(id);
            if (data == null)
            {
                return NotFound();
            }

            data.IsDeleted = true;
            data.DeletedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DataExists(int id)
        {
            return _context.FormDatas.Any(e => e.Id == id);
        }
    }
}
