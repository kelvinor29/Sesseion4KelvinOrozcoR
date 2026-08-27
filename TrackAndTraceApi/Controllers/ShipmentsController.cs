using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAndTraceApi.Models;
using TrackAndTraceApi.Data;
using Microsoft.Win32.SafeHandles;
using Microsoft.AspNetCore.Http.HttpResults;

[Route("shipments")]
[ApiController]
public class ShipmentsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ShipmentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Shipment
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shipment>>> GetShipmentFilters([FromQuery] string? status, [FromQuery] string? branchCode)
    {
        var shipms = await _context.Shipments.Include(s => s.Branch).ToListAsync();

        if (shipms == null)
            return Ok(new List<Shipment>());

        if (status != null)
        {
            if (status.ToLower() == "in_transit" || status.ToLower() == "arrived" || status.ToLower() == "cleared" || status.ToLower() == "closed")
            {
                shipms.Where(c => c.Status.ToLower() == status.ToLower()).ToList();
            }
            else return BadRequest(status);
        }

        if (branchCode != null)
            shipms.Where(c => c.Branch.Code.ToLower() == branchCode.ToLower()).ToList();

        if (shipms == null || shipms.Count == 0)
            return Ok(new List<Consignee>());

        return Ok(shipms);
    }

    // GET: api/Shipment/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Shipment>> GetShipment(int id)
    {
        var shipment = await _context.Shipments.FindAsync(id);

        if (shipment == null)
        {
            return NotFound();
        }

        return Ok(shipment);
    }





    // GET: api/Shipment/5/containers
    [HttpGet("{id}/containers")]
    public async Task<ActionResult<Container>> GetContainersByShipmentId(int id)
    {
        var shipment = await _context.Shipments.Include(s => s.Containers).FirstAsync(s => s.Id == id);

        if (shipment == null)
            return NotFound();

        if (shipment.Containers == null || shipment.Containers.Count == 0) return Ok(new List<Container>());

        var containers = shipment.Containers.OrderBy(c => c.ContainerNo).ToList();

        return Ok(shipment);
    }


    // Post: api/Shipment/5/containers
    [HttpPost("{id}/containers")]
    public async Task<ActionResult<Container>> PostContainerByShipmentId(int id, Container container)
    {

        Shipment? sp = await _context.Shipments.FindAsync(id);
        if (sp == null)
            return NotFound();

        if (sp.Status.ToLower() == "closed") return UnprocessableEntity();

        if(container.ContainerNo == null || container.ContainerNo == string.Empty || container.SizeType == null || container.SizeType == string.Empty) return BadRequest(container);

        if (await _context.Containers.AllAsync(c => c.ContainerNo == container.ContainerNo)) return Conflict();

        return CreatedAtAction("GetContainer", new { id = container.Id }, container);
    }


    // PUT: api/Shipment/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShipment(int? id, Shipment shipment)
    {
        if (id != shipment.Id)
        {
            return BadRequest();
        }

        _context.Entry(shipment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShipmentExists(id))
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

    // POST: api/Shipment
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Shipment>> PostShipment(Shipment shipment)
    {
        if (await _context.Shipments.AnyAsync(s => s.Id != shipment.Id))
            shipment.Status = "booked";

        if (shipment.Reference == null || shipment.BillOfLading == null || shipment.ConsigneeId <= 0 || shipment.BranchId <= 0 || shipment.Mode == null || shipment.Reference == string.Empty || shipment.BillOfLading == string.Empty || (shipment.Mode.ToLower() != "ocean" || shipment.Mode.ToLower() != "air" || shipment.Mode.ToLower() != "land"))
            return BadRequest();

        var consignee = await _context.Consignees.FindAsync(shipment.ConsigneeId);
        var branch = await _context.Branches.FindAsync(shipment.BranchId);

        if (await _context.Shipments.AnyAsync(s => s.Reference == shipment.Reference))
            return Conflict();

        if (consignee == null || branch == null) return NotFound();


        if (shipment.Eta > shipment.Etd) return UnprocessableEntity();

        _context.Shipments.Add(shipment);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetShipment", new { id = shipment.Id }, shipment);
    }

    // DELETE: api/Shipment/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShipment(int? id)
    {
        var shipment = await _context.Shipments.FindAsync(id);
        if (shipment == null)
        {
            return NotFound();
        }

        _context.Shipments.Remove(shipment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShipmentExists(int? id)
    {
        return _context.Shipments.Any(e => e.Id == id);
    }
}
