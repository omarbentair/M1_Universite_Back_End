using Microsoft.AspNetCore.Identity;
using UniversiteDomain.Securite;
using UniversiteEFDataProvider.Identity;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Repositories;

namespace UniversiteEFDataProvider.RepositoryFactories;

public class RepositoryFactory(UniversiteDbContext context, UserManager<UniversiteUser> users, RoleManager<UniversiteRole> roles) : IRepositoryFactory
{
    private IEtudiantRepository? _etudiants;
    private IParcoursRepository? _parcours;
    private IUeRepository? _ues;
    private INoteRepository? _notes;

    public IEtudiantRepository EtudiantRepository() => _etudiants ??= new EtudiantRepository(context);
    public IParcoursRepository ParcoursRepository() => _parcours ??= new ParcoursRepository(context);
    public IUeRepository UeRepository() => _ues ??= new UeRepository(context);
    public INoteRepository NoteRepository() => _notes ??= new NoteRepository(context);

    public IUniversiteUserRepository UniversiteUserRepository() => new UniversiteUserRepository(users);
    public IUniversiteRoleRepository UniversiteRoleRepository() => new UniversiteRoleRepository(roles);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
    public async Task EnsureCreatedAsync() => await context.Database.EnsureCreatedAsync();
    public async Task EnsureDeletedAsync() => await context.Database.EnsureDeletedAsync();
}
