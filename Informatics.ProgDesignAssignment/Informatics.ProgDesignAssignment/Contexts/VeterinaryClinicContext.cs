using Microsoft.EntityFrameworkCore;
using Informatics.ProgDesignAssignment.Models;

namespace Informatics.ProgDesignAssignment.Contexts;

public class VeterinaryClinicContext : DbContext
{
    public DbSet<Pet> Pets { get; set; }

    public DbSet<Species> Species { get; set; }


    public VeterinaryClinicContext(DbContextOptions<VeterinaryClinicContext> options)
     : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Species)
            .WithMany(s => s.Pets)
            .HasForeignKey(p => p.SpeciesId)
            .OnDelete(DeleteBehavior.SetNull);

        base.OnModelCreating(modelBuilder);
    }
}
