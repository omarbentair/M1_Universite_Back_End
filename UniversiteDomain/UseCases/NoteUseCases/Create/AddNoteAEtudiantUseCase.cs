using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

public class AddNoteAEtudiantUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role) => role == UniversiteDomain.Securite.Roles.Scolarite;

    public async Task<Note> ExecuteAsync(long etudiantId, long ueId, double valeur)
    {
        if (!double.IsFinite(valeur) || valeur < 0 || valeur > 20)
            throw new InvalidNoteException("La note doit ├¬tre comprise entre 0 et 20.");
        var etudiant = await repositoryFactory.EtudiantRepository().FindAsync(etudiantId)
            ?? throw new EtudiantIntrouvableException($"├ëtudiant {etudiantId} introuvable.");
        var ue = await repositoryFactory.UeRepository().FindAsync(ueId)
            ?? throw new UeIntrouvableException($"UE {ueId} introuvable.");
        if (etudiant.ParcoursSuivi?.UesEnseignees?.Any(u => u.Id == ueId) != true)
            throw new UeHorsParcoursException("L'UE ne fait pas partie du parcours de l'├®tudiant.");
        var notes = repositoryFactory.NoteRepository();
        if (await notes.FindAsync(etudiantId, ueId) is not null)
            throw new DuplicateNoteException("Une note existe d├®j├á pour cet ├®tudiant et cette UE.");
        var cree = await notes.CreateAsync(new Note { EtudiantId = etudiantId, Etudiant = etudiant, UeId = ueId, Ue = ue, Valeur = valeur });
        await repositoryFactory.SaveChangesAsync();
        return cree;
    }
}
