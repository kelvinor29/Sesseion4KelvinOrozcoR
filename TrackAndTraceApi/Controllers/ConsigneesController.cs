using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAndTraceApi.Models;
using TrackAndTraceApi.Data;
using Microsoft.AspNetCore.Http.HttpResults;

[Route("consignees")]
[ApiController]
public class ConsigneesController : ControllerBase
{
    private readonly AppDbContext _context;
    public ConsigneesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Consignee
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Consignee>>> GetConsignee([FromQuery] bool? isActive, [FromQuery] string? countryCode)
    {
        var consignees = await _context.Consignees.ToListAsync();

        if (isActive != null)
            consignees.Where(c => c.Active == isActive).ToList();

        if (countryCode != null)
            consignees.Where(c => c.CountryCode == countryCode).ToList();

        if (consignees == null || consignees.Count == 0)
            return Ok(new List<Consignee>());

        return Ok(consignees);
    }

    // GET: api/Consignee/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Consignee>> GetConsigneeByid(int id)
    {
        var consignee = await _context.Consignees.FindAsync(id);

        if (consignee == null)
        {
            return NotFound();
        }

        return consignee;
    }

    // PUT: api/Consignee/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutConsignee(int? id, Consignee consignee)
    {
        if (id != consignee.Id)
        {
            return BadRequest();
        }

        _context.Entry(consignee).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ConsigneeExists(id))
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

    // POST: api/Consignee
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Consignee>> PostConsignee(Consignee consignee)
    {

        if (await _context.Consignees.AnyAsync(c => c.TaxId.ToLower() == consignee.TaxId.ToLower() || consignee.Email.ToLower() == c.Email.ToLower()))
            return Conflict(consignee);

        if (consignee.LegalName == null || consignee.TaxId == null || consignee.CountryCode == null || consignee.Email == null ||
            consignee.LegalName == string.Empty || consignee.TaxId == string.Empty || consignee.CountryCode == string.Empty || consignee.Email == string.Empty || consignee.CountryCode.Length != 1)
            return NotFound();

        consignee.CreatedAt = DateTime.UtcNow;

        _context.Consignees.Add(consignee);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetConsignee", new { id = consignee.Id }, consignee);
    }

    // DELETE: api/Consignee/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConsignee(int? id)
    {
        var consignee = await _context.Consignees.FindAsync(id);
        if (consignee == null)
        {
            return NotFound();
        }

        _context.Consignees.Remove(consignee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ConsigneeExists(int? id)
    {
        return _context.Consignees.Any(e => e.Id == id);
    }
}
