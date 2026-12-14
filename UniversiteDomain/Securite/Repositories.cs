namespace UniversiteDomain.Securite;

public interface IUniversiteUserRepository
{
    Task<IUniversiteUser?> FindByEmailAsync(string email);
    Task<IUniversiteUser> CreateAsync(string email, string password, string role, long? etudiantId);
    Task<bool> IsInRoleAsync(IUniversiteUser user, string role);
    Task<IReadOnlyList<string>> RolesAsync(IUniversiteUser user);
}

public interface IUniversiteRoleRepository
{
    Task<IUniversiteRole> CreateAsync(string role);
}
