using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientService.Data;
using PatientService.Models;

namespace PatientService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(PatientDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAll()
    {
        return Ok(await dbContext.Patients.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetById(int id)
    {
        var patient = await dbContext.Patients.FindAsync(id);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> Create([FromBody] Patient patient)
    {
        dbContext.Patients.Add(patient);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Patient request)
    {
        var patient = await dbContext.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        patient.MedicalRecordNumber = request.MedicalRecordNumber;
        patient.FirstName = request.FirstName;
        patient.LastName = request.LastName;
        patient.DateOfBirth = request.DateOfBirth;
        patient.Phone = request.Phone;
        patient.Email = request.Email;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await dbContext.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        dbContext.Patients.Remove(patient);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}
