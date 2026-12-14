using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

public class AddEtudiantDansParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role) => role == UniversiteDomain.Securite.Roles.Responsable;

    private readonly IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
    private readonly IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
    public Task<Parcours> ExecuteAsync(Parcours parcours, Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiant);
        return ExecuteAsync(parcours.Id, [etudiant.Id]);
    }

    public Task<Parcours> ExecuteAsync(Parcours parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiants);
        return ExecuteAsync(parcours.Id, etudiants.Select(e => e.Id).ToArray());
    }

    public Task<Parcours> ExecuteAsync(long idParcours, long idEtudiant)
        => ExecuteAsync(idParcours, [idEtudiant]);

    public async Task<Parcours> ExecuteAsync(long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(idEtudiants);
        var parcours = await parcoursRepository.FindAsync(idParcours)
            ?? throw new ParcoursIntrouvableException($"Parcours {idParcours} introuvable.");
        var inscrits = (parcours.Inscrits ?? []).Select(e => e.Id).ToHashSet();
        var etudiants = new List<Etudiant>();
        foreach (var id in idEtudiants)
        {
            var etudiant = await etudiantRepository.FindAsync(id)
                ?? throw new EtudiantIntrouvableException($"Étudiant {id} introuvable.");
            if (!inscrits.Add(id) || etudiant.ParcoursSuivi?.Id == idParcours)
                throw new EtudiantDejaInscritException($"Étudiant {id} déjà inscrit dans ce parcours.");
            etudiants.Add(etudiant);
        }

        var resultat = await parcoursRepository.AddEtudiantAsync(parcours, etudiants);
        await repositoryFactory.SaveChangesAsync();
        return resultat;
    }
}

public class ParcoursIntrouvableException(string message) : Exception(message) { }
public class EtudiantIntrouvableException(string message) : Exception(message) { }
public class EtudiantDejaInscritException(string message) : Exception(message) { }
