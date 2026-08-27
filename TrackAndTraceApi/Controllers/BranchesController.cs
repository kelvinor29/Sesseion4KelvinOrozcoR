using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAndTraceApi.Models;
using TrackAndTraceApi.Data;
using Microsoft.AspNetCore.Http.HttpResults;

[Route("/branches")]
[ApiController]
public class BranchesController : ControllerBase
{
    private readonly AppDbContext _context;
    public BranchesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Branch
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Branch>>> GetBranch()
    {

        var branches = await _context.Branches.ToListAsync();

        if (branches == null || branches.Count == 0)
            return Ok(new List<Branch>());

        return Ok(branches);
    }

    // GET: api/Branch/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Branch>> GetBranchById(int id)
    {
        var branch = await _context.Branches.FindAsync(id);

        if (branch == null)
        {
            return NotFound();
        }

        return Ok(branch);
    }

    // PUT: api/Branch/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBranch(int? id, Branch branch)
    {
        if (id != branch.Id)
        {
            return BadRequest();
        }

        _context.Entry(branch).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BranchExists(id))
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

    // POST: api/Branch
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Branch>> PostBranch(Branch branch)
    {
        _context.Branches.Add(branch);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetBranch", new { id = branch.Id }, branch);
    }

    // DELETE: api/Branch/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBranch(int? id)
    {
        var branch = await _context.Branches.FindAsync(id);
        if (branch == null)
        {
            return NotFound();
        }

        _context.Branches.Remove(branch);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BranchExists(int? id)
    {
        return _context.Branches.Any(e => e.Id == id);
    }
}
