using DoctorService.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Data;

public class DoctorDbContext(DbContextOptions<DoctorDbContext> options) : DbContext(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
}
