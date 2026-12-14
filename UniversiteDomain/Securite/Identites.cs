namespace UniversiteDomain.Securite;

public interface IUniversiteUser
{
    string Id { get; }
    string? Email { get; }
    long? EtudiantId { get; }
}

public interface IUniversiteRole
{
    string? Name { get; }
}

public static class Roles
{
    public const string Responsable = "Responsable";
    public const string Scolarite = "Scolarite";
    public const string Etudiant = "Etudiant";
    public const string Personnel = Responsable + "," + Scolarite;
}
