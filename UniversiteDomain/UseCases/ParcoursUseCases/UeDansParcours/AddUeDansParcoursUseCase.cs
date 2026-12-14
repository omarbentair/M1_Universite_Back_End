using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

namespace UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

public class AddUeDansParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role) => role == UniversiteDomain.Securite.Roles.Responsable;

    public Task<Parcours> ExecuteAsync(Parcours parcours, Ue ue) => ExecuteAsync(parcours, [ue]);

    public async Task<Parcours> ExecuteAsync(Parcours parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ues);
        return await ExecuteAsync(parcours.Id, ues.Select(u => u.Id).ToArray());
    }

    public Task<Parcours> ExecuteAsync(long idParcours, long idUe)
        => ExecuteAsync(idParcours, [idUe]);

    public async Task<Parcours> ExecuteAsync(long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(idUes);
        var parcoursRepo = repositoryFactory.ParcoursRepository();
        var parcours = await parcoursRepo.FindAsync(idParcours)
            ?? throw new ParcoursIntrouvableException($"Parcours {idParcours} introuvable.");
        var ids = (parcours.UesEnseignees ?? []).Select(u => u.Id).ToHashSet();
        var ues = new List<Ue>();
        foreach (var id in idUes)
        {
            var ue = await repositoryFactory.UeRepository().FindAsync(id)
                ?? throw new UeIntrouvableException($"UE {id} introuvable.");
            if (!ids.Add(id))
                throw new UeDejaEnseigneeException($"UE {id} d├®j├á enseign├®e dans ce parcours.");
            ues.Add(ue);
        }
        var resultat = await parcoursRepo.AddUeAsync(parcours, ues);
        await repositoryFactory.SaveChangesAsync();
        return resultat;
    }
}
