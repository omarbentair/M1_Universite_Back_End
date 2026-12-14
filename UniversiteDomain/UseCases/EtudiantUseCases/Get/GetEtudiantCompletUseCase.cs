using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Securite;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public sealed class GetEtudiantCompletUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role, IUniversiteUser user, long id)
        => (role is Roles.Responsable or Roles.Scolarite) || (role == Roles.Etudiant && user.EtudiantId == id);

    public Task<Etudiant?> ExecuteAsync(long id)
        => repositoryFactory.EtudiantRepository().FindEtudiantCompletAsync(id);
}
