using BillingService.Data;
using BillingService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(BillingDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAll()
    {
        return Ok(await dbContext.Invoices.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Invoice>> GetById(int id)
    {
        var invoice = await dbContext.Invoices.FindAsync(id);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] Invoice invoice)
    {
        dbContext.Invoices.Add(invoice);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Invoice request)
    {
        var invoice = await dbContext.Invoices.FindAsync(id);
        if (invoice is null) return NotFound();

        invoice.AppointmentId = request.AppointmentId;
        invoice.PatientId = request.PatientId;
        invoice.Amount = request.Amount;
        invoice.Currency = request.Currency;
        invoice.DueDate = request.DueDate;
        invoice.Status = request.Status;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var invoice = await dbContext.Invoices.FindAsync(id);
        if (invoice is null) return NotFound();

        dbContext.Invoices.Remove(invoice);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}
