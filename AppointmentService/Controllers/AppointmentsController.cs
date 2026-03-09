using AppointmentService.Data;
using AppointmentService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(AppointmentDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAll()
    {
        return Ok(await dbContext.Appointments.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Appointment>> GetById(int id)
    {
        var appointment = await dbContext.Appointments.FindAsync(id);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> Create([FromBody] Appointment appointment)
    {
        dbContext.Appointments.Add(appointment);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Appointment request)
    {
        var appointment = await dbContext.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.PatientId = request.PatientId;
        appointment.DoctorId = request.DoctorId;
        appointment.AppointmentDate = request.AppointmentDate;
        appointment.Status = request.Status;
        appointment.Notes = request.Notes;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await dbContext.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        dbContext.Appointments.Remove(appointment);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}
