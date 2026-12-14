using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class EtudiantRepository(UniversiteDbContext context) : Repository<Etudiant>(context), IEtudiantRepository
{
    protected override IQueryable<Etudiant> Query => Set.Include(e => e.ParcoursSuivi).ThenInclude(p => p!.UesEnseignees);
    public override Task<Etudiant?> FindAsync(long id) => Query.SingleOrDefaultAsync(e => e.Id == id);

    public Task<Etudiant?> FindEtudiantCompletAsync(long id) => Set.AsNoTracking()
        .Include(e => e.ParcoursSuivi)
        .Include(e => e.NotesObtenues).ThenInclude(n => n.Ue)
        .SingleOrDefaultAsync(e => e.Id == id);
}
