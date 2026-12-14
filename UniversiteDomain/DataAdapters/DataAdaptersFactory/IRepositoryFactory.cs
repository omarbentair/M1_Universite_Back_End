using UniversiteDomain.Securite;

namespace UniversiteDomain.DataAdapters.DataAdaptersFactory;

public interface IRepositoryFactory
{
    IParcoursRepository ParcoursRepository();
    IEtudiantRepository EtudiantRepository();
    IUeRepository UeRepository();
    INoteRepository NoteRepository();
    IUniversiteUserRepository UniversiteUserRepository();
    IUniversiteRoleRepository UniversiteRoleRepository();
    Task EnsureDeletedAsync();
    Task EnsureCreatedAsync();
    Task SaveChangesAsync();
}