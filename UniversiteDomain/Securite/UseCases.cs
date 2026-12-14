using UniversiteDomain.DataAdapters.DataAdaptersFactory;

namespace UniversiteDomain.Securite;

public class CreateUniversiteRoleUseCase(IRepositoryFactory repositories)
{
    public Task<IUniversiteRole> ExecuteAsync(string role) => repositories.UniversiteRoleRepository().CreateAsync(role);
}

public class CreateUniversiteUserUseCase(IRepositoryFactory repositories)
{
    public Task<IUniversiteUser> ExecuteAsync(string email, string password, string role, long? etudiantId = null)
        => repositories.UniversiteUserRepository().CreateAsync(email, password, role, etudiantId);
}

public class FindUniversiteUserByEmailUseCase(IRepositoryFactory repositories)
{
    public Task<IUniversiteUser?> ExecuteAsync(string email) => repositories.UniversiteUserRepository().FindByEmailAsync(email);
}

public class IsInRoleUseCase(IRepositoryFactory repositories)
{
    public Task<bool> ExecuteAsync(IUniversiteUser user, string role)
        => repositories.UniversiteUserRepository().IsInRoleAsync(user, role);
}

public class EtudiantAuthorizationUseCase(IRepositoryFactory repositories)
{
    public async Task<bool> IsAuthorizedAsync(string? email, long? studentId = null)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        var user = await new FindUniversiteUserByEmailUseCase(repositories).ExecuteAsync(email);
        if (user is null) return false;
        var role = new IsInRoleUseCase(repositories);
        return await role.ExecuteAsync(user, Roles.Responsable)
            || await role.ExecuteAsync(user, Roles.Scolarite)
            || (studentId.HasValue && user.EtudiantId == studentId && await role.ExecuteAsync(user, Roles.Etudiant));
    }
}
