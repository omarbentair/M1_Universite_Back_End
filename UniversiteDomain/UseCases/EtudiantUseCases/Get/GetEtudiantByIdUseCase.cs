using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public class GetEtudiantByIdUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role, UniversiteDomain.Securite.IUniversiteUser user, long id) => (role is UniversiteDomain.Securite.Roles.Responsable or UniversiteDomain.Securite.Roles.Scolarite) || (role == UniversiteDomain.Securite.Roles.Etudiant && user.EtudiantId == id);

    public Task<Etudiant?> ExecuteAsync(long id) => repositoryFactory.EtudiantRepository().FindAsync(id);
}
