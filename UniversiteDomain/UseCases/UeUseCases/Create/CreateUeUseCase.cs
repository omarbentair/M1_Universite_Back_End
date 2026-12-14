using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role) => role == UniversiteDomain.Securite.Roles.Responsable;

    public Task<Ue> ExecuteAsync(string numeroUe, string intitule)
        => ExecuteAsync(new Ue { NumeroUe = numeroUe, Intitule = intitule });

    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentException.ThrowIfNullOrWhiteSpace(ue.NumeroUe);
        if (string.IsNullOrWhiteSpace(ue.Intitule) || ue.Intitule.Trim().Length <= 3)
            throw new InvalidIntituleUeException("L'intitul├® de l'UE doit d├®passer trois caract├¿res.");
        var repository = repositoryFactory.UeRepository();
        var existantes = await repository.FindByConditionAsync(u => u.NumeroUe == ue.NumeroUe);
        if (existantes.Count > 0) throw new DuplicateNumeroUeException("Ce num├®ro d'UE est d├®j├á utilis├®.");
        var cree = await repository.CreateAsync(ue);
        await repositoryFactory.SaveChangesAsync();
        return cree;
    }
}
