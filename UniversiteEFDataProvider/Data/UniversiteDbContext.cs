using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using UniversiteEFDataProvider.Identity;
using Microsoft.Extensions.Logging;
using UniversiteDomain.Entities;

namespace UniversiteEFDataProvider.Data;

public class UniversiteDbContext : IdentityDbContext<UniversiteUser, UniversiteRole, string>
{
    private static readonly ILoggerFactory ConsoleLogger = LoggerFactory.Create(builder => builder.AddConsole());

    public UniversiteDbContext(DbContextOptions<UniversiteDbContext> options) : base(options) { }
    public UniversiteDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseLoggerFactory(ConsoleLogger).EnableDetailedErrors();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<UniversiteUser>().HasOne(u => u.Etudiant).WithOne()
            .HasForeignKey<UniversiteUser>(u => u.EtudiantId).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<Etudiant>().HasKey(e => e.Id);
        modelBuilder.Entity<Parcours>().HasKey(p => p.Id);
        modelBuilder.Entity<Ue>().HasKey(u => u.Id);
        modelBuilder.Entity<Note>().HasKey(n => new { n.EtudiantId, n.UeId });
        modelBuilder.Entity<Etudiant>().HasOne(e => e.ParcoursSuivi).WithMany(p => p.Inscrits);
        modelBuilder.Entity<Parcours>().HasMany(p => p.UesEnseignees).WithMany(u => u.EnseigneeDans);
        modelBuilder.Entity<Note>().HasOne(n => n.Etudiant).WithMany(e => e.NotesObtenues);
        modelBuilder.Entity<Note>().HasOne(n => n.Ue).WithMany(u => u.Notes);
    }

    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Parcours> Parcours => Set<Parcours>();
    public DbSet<Ue> Ues => Set<Ue>();
    public DbSet<Note> Notes => Set<Note>();
}
