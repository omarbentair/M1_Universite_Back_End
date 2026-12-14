using UniversiteDomain.Entities;

namespace UniversiteDomain.Dtos;

public sealed record ParcoursDto(long Id, string NomParcours, int AnneeFormation);
public sealed record UeDto(long Id, string NumeroUe, string Intitule);
public sealed record NoteAvecUeDto(long EtudiantId, long UeId, UeDto UeDto, double Valeur);

public sealed record EtudiantCompletDto(
    long Id, string NumEtud, string Nom, string Prenom, string Email,
    ParcoursDto? ParcoursSuivi, IReadOnlyList<NoteAvecUeDto> NotesObtenues)
{
    public static EtudiantCompletDto FromEntity(Etudiant etudiant) => new(
        etudiant.Id, etudiant.NumEtud, etudiant.Nom, etudiant.Prenom, etudiant.Email,
        etudiant.ParcoursSuivi is { } parcours
            ? new ParcoursDto(parcours.Id, parcours.NomParcours, parcours.AnneeFormation)
            : null,
        etudiant.NotesObtenues.OrderBy(n => n.UeId).Select(n => new NoteAvecUeDto(
            n.EtudiantId, n.UeId, new UeDto(n.Ue.Id, n.Ue.NumeroUe, n.Ue.Intitule), n.Valeur)).ToArray());
}
