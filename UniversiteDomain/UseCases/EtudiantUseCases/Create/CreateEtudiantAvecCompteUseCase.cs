using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Securite;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Create;

public sealed class StudentAccountCreationException(string message, Exception? inner = null)
    : Exception(message, inner);

public sealed class CreateEtudiantAvecCompteUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(string? role)
        => new CreateEtudiantUseCase(repositoryFactory).IsAuthorized(role)
           && new CreateUniversiteUserUseCase(repositoryFactory).IsAuthorized(role);

    public async Task<Etudiant> ExecuteAsync(Etudiant etudiant, string initialPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(initialPassword);
        if (await new FindUniversiteUserByEmailUseCase(repositoryFactory).ExecuteAsync(etudiant.Email) is not null)
            throw new StudentAccountCreationException("Un compte utilise deja cette adresse.");

        var saved = await new CreateEtudiantUseCase(repositoryFactory).ExecuteAsync(etudiant);
        try
        {
            var user = await new CreateUniversiteUserUseCase(repositoryFactory)
                .ExecuteAsync(saved.Email, initialPassword, Roles.Etudiant, saved.Id);
            if (user.EtudiantId != saved.Id)
                throw new InvalidOperationException("Le compte n'est pas lie a cet etudiant.");
            return saved;
        }
        catch (InvalidOperationException ex)
        {
            await RollBackStudentAsync(saved);
            throw new StudentAccountCreationException(
                "Compte non cree. Verifiez que le mot de passe respecte la politique de securite.", ex);
        }
        catch
        {
            await RollBackStudentAsync(saved);
            throw;
        }
    }

    private async Task RollBackStudentAsync(Etudiant etudiant)
    {
        await repositoryFactory.EtudiantRepository().DeleteAsync(etudiant);
        await repositoryFactory.SaveChangesAsync();
    }
}
