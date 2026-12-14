namespace UniversiteDomain.Entities;

public class Note
{
    public long EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;
    public long UeId { get; set; }
    public Ue Ue { get; set; } = null!;
    public double Valeur { get; set; }
}
