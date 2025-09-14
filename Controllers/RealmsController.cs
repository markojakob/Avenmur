using Avenmur.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Avenmur.Controllers
{

    [Route("api/realm")]
    [ApiController]
    public class RealmsController : ControllerBase
    {

        private readonly AvenmurContext _context;
        public RealmsController(AvenmurContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> List()
        {
            var realms = await _context.Realms.ToListAsync();

            return Ok(realms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var realm = await _context.Realms.FindAsync(id);
            if (realm == null)
            {
                return NotFound();
            }
            return Ok(realm);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Realm realm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Realm must be valid");
            }
            if(realm == null)
            {
                return BadRequest("Realm cant be empty");
            }
            
            await _context.Realms.AddAsync(realm);
            await _context.SaveChangesAsync();

            return Ok(realm);
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] Realm realm)
        {
            var existingRealm = await _context.Realms.FindAsync(id);
            if (existingRealm == null)
                return NotFound();
            if (ModelState.IsValid)
            {
                if (realm.Id == id)
                {
                    _context.Realms.Update(realm);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    return BadRequest("Id in URL doesn't match ID in your realm");
                }
            }
            else
            {
                BadRequest("Realm should be valid");
            }
            return Ok(realm);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var deletedItem = await _context.Realms.FindAsync(id);
            if(deletedItem != null)
            {
                _context.Realms.Remove(deletedItem);
                await _context.SaveChangesAsync();
            }
            else
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
