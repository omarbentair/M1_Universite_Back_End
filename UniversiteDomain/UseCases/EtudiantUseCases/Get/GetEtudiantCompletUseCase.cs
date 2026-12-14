using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Securite;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public sealed class GetEtudiantCompletUseCase(IRepositoryFactory repositoryFactory)
{
    public Task<bool> IsAuthorizedAsync(string? email, long id)
        => new EtudiantAuthorizationUseCase(repositoryFactory).IsAuthorizedAsync(email, id);

    public Task<Etudiant?> ExecuteAsync(long id)
        => repositoryFactory.EtudiantRepository().FindEtudiantCompletAsync(id);
}
