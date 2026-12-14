using UniversiteDomain.DataAdapters.DataAdaptersFactory;

namespace UniversiteDomain.Securite;

public class CreateUniversiteRoleUseCase(IRepositoryFactory repositories)
{
    public bool IsAuthorized(string? role) => role is Roles.Responsable or Roles.Scolarite;

    public Task<IUniversiteRole> ExecuteAsync(string role) => repositories.UniversiteRoleRepository().CreateAsync(role);
}

public class CreateUniversiteUserUseCase(IRepositoryFactory repositories)
{
    public bool IsAuthorized(string? role) => role is Roles.Responsable or Roles.Scolarite;

    public Task<IUniversiteUser> ExecuteAsync(string email, string password, string role, long? etudiantId = null)
        => repositories.UniversiteUserRepository().CreateAsync(email, password, role, etudiantId);
}

public class FindUniversiteUserByEmailUseCase(IRepositoryFactory repositories)
{
    public bool IsAuthorized(string? role) => role is Roles.Responsable or Roles.Scolarite or Roles.Etudiant;

    public Task<IUniversiteUser?> ExecuteAsync(string email) => repositories.UniversiteUserRepository().FindByEmailAsync(email);
}

public class IsInRoleUseCase(IRepositoryFactory repositories)
{
    public bool IsAuthorized(string? role) => role is Roles.Responsable or Roles.Scolarite or Roles.Etudiant;

    public Task<bool> ExecuteAsync(IUniversiteUser user, string role)
        => repositories.UniversiteUserRepository().IsInRoleAsync(user, role);
}

public class EtudiantAuthorizationUseCase(IRepositoryFactory repositories)
{
    public bool IsAuthorized(string? role, IUniversiteUser user, long? id = null)
        => (role is Roles.Responsable or Roles.Scolarite) || (role == Roles.Etudiant && id.HasValue && user.EtudiantId == id);

    public async Task<bool> IsAuthorizedAsync(string? email, Func<string, IUniversiteUser, bool> rule)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        var user = await new FindUniversiteUserByEmailUseCase(repositories).ExecuteAsync(email);
        if (user is null) return false;

        var roles = await repositories.UniversiteUserRepository().RolesAsync(user);
        return roles.Any(role => rule(role, user));
    }
}
