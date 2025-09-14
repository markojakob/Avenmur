using System.Runtime.InteropServices;
using Avenmur.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Avenmur.Controllers
{
    [Route("api/factions")]
    [ApiController]
    public class FactionController : ControllerBase
    {
        public readonly AvenmurContext _context;

        public FactionController(AvenmurContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> List()
        {
            var result = await _context.Factions.ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var result = await _context.Factions.FindAsync(id);
            if(result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Faction faction)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Faction must be valid");
            }
            if (faction == null)
            {
                return BadRequest("Faction cant be empty");
            }
            await _context.Factions.AddAsync(faction);
            await _context.SaveChangesAsync();

            return Ok(faction);
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] Faction faction)
        {
            if (faction == null)
            {
                return BadRequest("Faction cant be empty");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest("Faction must be valid");
            }
            if(id != faction.Id)
            {
                return BadRequest();
            }
            var existingFaction = await _context.Factions.FindAsync(id);
            if (existingFaction == null)
            {
                return NotFound();
            }
                
            _context.Factions.Update(faction);
            await _context.SaveChangesAsync();

            return Ok(faction);
        }
    }
}
