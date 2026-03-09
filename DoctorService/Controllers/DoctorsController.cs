using DoctorService.Data;
using DoctorService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(DoctorDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetAll()
    {
        return Ok(await dbContext.Doctors.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Doctor>> GetById(int id)
    {
        var doctor = await dbContext.Doctors.FindAsync(id);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    public async Task<ActionResult<Doctor>> Create([FromBody] Doctor doctor)
    {
        dbContext.Doctors.Add(doctor);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Doctor request)
    {
        var doctor = await dbContext.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        doctor.LicenseNumber = request.LicenseNumber;
        doctor.FirstName = request.FirstName;
        doctor.LastName = request.LastName;
        doctor.Specialty = request.Specialty;
        doctor.Email = request.Email;
        doctor.Phone = request.Phone;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await dbContext.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        dbContext.Doctors.Remove(doctor);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}
