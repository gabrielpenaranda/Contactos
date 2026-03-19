using System;
using Microsoft.EntityFrameworkCore;
using Contactos.Models;

namespace Contactos.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }

    // DbSet
    public DbSet<Contacto> Contactos { get; set; }
}
