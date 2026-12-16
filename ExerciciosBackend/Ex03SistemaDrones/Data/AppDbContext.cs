using Ex03SistemaDrones.Model;
using Microsoft.EntityFrameworkCore;

namespace Ex03SistemaDrones.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Drone> Drone {get;set;}
}
