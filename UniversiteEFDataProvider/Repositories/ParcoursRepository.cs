using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class ParcoursRepository(UniversiteDbContext context) : Repository<Parcours>(context), IParcoursRepository
{
    protected override IQueryable<Parcours> Query => Set.Include(p => p.Inscrits).Include(p => p.UesEnseignees);
    public override Task<Parcours?> FindAsync(long id) => Query.SingleOrDefaultAsync(p => p.Id == id);

    public Task<Parcours> AddEtudiantAsync(Parcours parcours, Etudiant etudiant) => AddEtudiantAsync(parcours, [etudiant]);
    public Task<Parcours> AddEtudiantAsync(Parcours? parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        parcours.Inscrits ??= new List<Etudiant>();
        foreach (var etudiant in etudiants)
        {
            parcours.Inscrits.Add(etudiant);
            etudiant.ParcoursSuivi = parcours;
        }
        return Task.FromResult(parcours);
    }
    public Task<Parcours> AddEtudiantAsync(long idParcours, long idEtudiant) => AddEtudiantAsync(idParcours, [idEtudiant]);
    public async Task<Parcours> AddEtudiantAsync(long idParcours, long[] idEtudiants)
    {
        var parcours = await FindAsync(idParcours) ?? throw new InvalidOperationException("Parcours introuvable.");
        var etudiants = await context.Etudiants.Where(e => idEtudiants.Contains(e.Id)).ToListAsync();
        if (etudiants.Count != idEtudiants.Distinct().Count()) throw new InvalidOperationException("├ëtudiant introuvable.");
        return await AddEtudiantAsync(parcours, etudiants);
    }

    public Task<Parcours> AddUeAsync(Parcours parcours, Ue ue) => AddUeAsync(parcours, [ue]);
    public Task<Parcours> AddUeAsync(Parcours parcours, List<Ue> ues)
    {
        parcours.UesEnseignees ??= new List<Ue>();
        parcours.UesEnseignees.AddRange(ues);
        return Task.FromResult(parcours);
    }
}
