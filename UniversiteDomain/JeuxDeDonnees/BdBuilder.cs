using UniversiteDomain.DataAdapters.DataAdaptersFactory;

namespace UniversiteDomain.JeuxDeDonnees;

public abstract class BdBuilder(IRepositoryFactory repositoryFactory)
{
    protected IRepositoryFactory RepositoryFactory { get; } = repositoryFactory;

    public async Task BuildUniversiteBdAsync()
    {
        await RegenererBdAsync();
        await BuildParcoursAsync();
        await BuildEtudiantsAsync();
        await BuildUesAsync();
        await BuildMaquetteAsync();
        await InscrireEtudiantsAsync();
        await NoterAsync();
    }

    public async Task BuildIdentitesAsync()
    {
        await BuildRolesAsync();
        await BuildUsersAsync();
    }

    protected abstract Task RegenererBdAsync();
    protected abstract Task BuildParcoursAsync();
    protected abstract Task BuildEtudiantsAsync();
    protected abstract Task BuildUesAsync();
    protected abstract Task BuildMaquetteAsync();
    protected abstract Task InscrireEtudiantsAsync();
    protected abstract Task NoterAsync();
    protected abstract Task BuildRolesAsync();
    protected abstract Task BuildUsersAsync();
}
