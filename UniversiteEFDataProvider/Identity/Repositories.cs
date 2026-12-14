using Microsoft.AspNetCore.Identity;
using UniversiteDomain.Securite;

namespace UniversiteEFDataProvider.Identity;

public class UniversiteUserRepository(UserManager<UniversiteUser> manager) : IUniversiteUserRepository
{
    public async Task<IUniversiteUser?> FindByEmailAsync(string email) => await manager.FindByEmailAsync(email);
    public Task<bool> IsInRoleAsync(IUniversiteUser user, string role) => manager.IsInRoleAsync((UniversiteUser)user, role);
    public async Task<IReadOnlyList<string>> RolesAsync(IUniversiteUser user)
        => (await manager.GetRolesAsync((UniversiteUser)user)).ToArray();

    public async Task<IUniversiteUser> CreateAsync(string email, string password, string role, long? etudiantId)
    {
        var existing = await manager.FindByEmailAsync(email);
        if (existing is not null) return existing;
        var user = new UniversiteUser { UserName = email, Email = email, EtudiantId = etudiantId };
        Check(await manager.CreateAsync(user, password));
        var result = await manager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
        {
            await manager.DeleteAsync(user);
            Check(result);
        }
        return user;
    }

    internal static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}

public class UniversiteRoleRepository(RoleManager<UniversiteRole> manager) : IUniversiteRoleRepository
{
    public async Task<IUniversiteRole> CreateAsync(string name)
    {
        var existing = await manager.FindByNameAsync(name);
        if (existing is not null) return existing;
        var role = new UniversiteRole { Name = name };
        UniversiteUserRepository.Check(await manager.CreateAsync(role));
        return role;
    }
}
