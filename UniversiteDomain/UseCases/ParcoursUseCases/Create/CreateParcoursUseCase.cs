using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.Create;

public class CreateParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role) => role == UniversiteDomain.Securite.Roles.Responsable;

    private readonly IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
    public Task<Parcours> ExecuteAsync(string nomParcours, int anneeFormation)
        => ExecuteAsync(new Parcours { NomParcours = nomParcours, AnneeFormation = anneeFormation });

    public async Task<Parcours> ExecuteAsync(Parcours parcours)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(parcoursRepository);
        if (string.IsNullOrWhiteSpace(parcours.NomParcours))
            throw new InvalidNomParcoursException("Le nom du parcours est obligatoire.");

        var existants = await parcoursRepository.FindByConditionAsync(p =>
            p.NomParcours == parcours.NomParcours && p.AnneeFormation == parcours.AnneeFormation);
        if (existants.Count > 0)
            throw new DuplicateParcoursException("Ce parcours existe déjà pour cette année.");

        var cree = await parcoursRepository.CreateAsync(parcours);
        await repositoryFactory.SaveChangesAsync();
        return cree;
    }
}