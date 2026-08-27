using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAndTraceApi.Models;
using TrackAndTraceApi.Data;

[Route("containers")]
[ApiController]
public class ContainersController : ControllerBase
{
    private readonly AppDbContext _context;
    public ContainersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Container
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Container>>> GetContainer()
    {
        return await _context.Containers.ToListAsync();
    }

    // GET: api/Container/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Container>> GetContainerByid(int id)
    {
        var container = await _context.Containers.FindAsync(id);

        if (container == null)
        {
            return NotFound();
        }

        return container;
    }

    // PUT: api/Container/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutContainer(int? id, Container container)
    {
        if (id != container.Id)
        {
            return BadRequest();
        }

        _context.Entry(container).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ContainerExists(id))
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

    // POST: api/Container
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Container>> PostContainer(Container container)
    {
        _context.Containers.Add(container);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetContainer", new { id = container.Id }, container);
    }

    // POST: api/Container/6/events   -> 201
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("{id}/events")]
    public async Task<ActionResult<Event>> PostEventsByContainer(int id, Event eve)
    {
        Container? container = await _context.Containers.FindAsync(id);

        if (container == null) return NotFound();

        if (eve.EventType.ToLower() != "discharged" || eve.EventType.ToLower() != "gate_in" || eve.EventType.ToLower() != "stripped" || eve.EventType.ToLower() != "stuffed" || eve.EventType.ToLower() != "gate_out" || eve.EventType.ToLower() != "gate_out" || eve.EventType.ToLower() != "damaged") return BadRequest();


        if (eve.Location == null) return BadRequest();


        if (container.GatedOutAt != null) return UnprocessableEntity();

        if (eve.EventType == "discharged") eve.OccurredAt = container.DischargedAt ?? DateTimeOffset.Now;
        if (eve.EventType == "gate_out") eve.OccurredAt = container.GatedOutAt ?? DateTimeOffset.Now;

        _context.Containers.Add(container);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEvent", new { id = container.Id }, container);
    }

    // DELETE: api/Container/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContainer(int? id)
    {
        var container = await _context.Containers.FindAsync(id);
        if (container == null)
        {
            return NotFound();
        }

        _context.Containers.Remove(container);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ContainerExists(int? id)
    {
        return _context.Containers.Any(e => e.Id == id);
    }
}
