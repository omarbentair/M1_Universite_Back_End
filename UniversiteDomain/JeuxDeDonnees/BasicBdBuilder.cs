using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Securite;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.NoteUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomain.JeuxDeDonnees;

public class BasicBdBuilder(IRepositoryFactory repositoryFactory, string? localDemoPassword = null) : BdBuilder(repositoryFactory)
{
    private readonly Etudiant[] _etudiants =
    [
        new() { Id=1, NumEtud="03BDKZ65", Nom="Dupont", Prenom="Antoine", Email="antoine.dupont@etud.u-picardie.fr" },
        new() { Id=2, NumEtud="JEIZ03JZ", Nom="Ntamak", Prenom="Romain", Email="roman.ntamak@etud.u-picardie.fr" },
        new() { Id=3, NumEtud="62830483", Nom="Barassi", Prenom="Pierre-Louis", Email="pierre-louis.barassi@etud.u-picardie.fr" },
        new() { Id=4, NumEtud="J6HZK922", Nom="Jelong", Prenom="Antony", Email="antony.jelong@etud.u-picardie.fr" },
        new() { Id=5, NumEtud="PAD89345", Nom="Akki", Prenom="Pita", Email="pita.akki@etud.u-picardie.fr" },
        new() { Id=6, NumEtud="RG8647FF", Nom="Mauvaka", Prenom="Peato", Email="peato.mauvaka@etud.u-picardie.fr" }
    ];

    private readonly Parcours[] _parcours =
    [
        new() { Id=1, NomParcours="M1", AnneeFormation=1 },
        new() { Id=2, NomParcours="OSIE", AnneeFormation=2 },
        new() { Id=3, NomParcours="ITD", AnneeFormation=2 },
        new() { Id=4, NomParcours="IDD", AnneeFormation=2 }
    ];

    private readonly Ue[] _ues =
    [
        new() { Id=1, NumeroUe="ISI_01", Intitule="Architecture des SI 1" },
        new() { Id=2, NumeroUe="ISI_02", Intitule="Conduite de projet" },
        new() { Id=3, NumeroUe="GEO_05", Intitule="Marketing" },
        new() { Id=4, NumeroUe="INFO_18", Intitule="Architecture des SI 2" }
    ];

    private static readonly (long EtudiantId, long ParcoursId)[] Inscriptions =
        [(1, 2), (2, 1), (3, 1), (4, 1), (5, 3), (6, 4)];
    private static readonly (long UeId, long ParcoursId)[] Maquette =
        [(1, 1), (2, 1), (3, 1), (4, 2), (4, 3), (4, 4)];
    private static readonly (long UeId, long EtudiantId, double Valeur)[] Notes =
        [(1, 2, 12), (1, 3, 8.5), (1, 4, 16), (2, 2, 14), (2, 3, 6), (3, 4, 11.5), (4, 1, 10), (4, 5, 18.3), (4, 6, 12)];

    protected override Task RegenererBdAsync() => RepositoryFactory.EnsureCreatedAsync();

    protected override async Task BuildParcoursAsync()
    {
        foreach (var parcours in _parcours)
            await new CreateParcoursUseCase(RepositoryFactory).ExecuteAsync(parcours);
    }

    protected override async Task BuildEtudiantsAsync()
    {
        foreach (var etudiant in _etudiants)
            await new CreateEtudiantUseCase(RepositoryFactory).ExecuteAsync(etudiant);
    }

    protected override async Task BuildUesAsync()
    {
        foreach (var ue in _ues)
            await new CreateUeUseCase(RepositoryFactory).ExecuteAsync(ue);
    }

    protected override async Task BuildMaquetteAsync()
    {
        foreach (var (ue, parcours) in Maquette)
            await new AddUeDansParcoursUseCase(RepositoryFactory).ExecuteAsync(parcours, ue);
    }

    protected override async Task InscrireEtudiantsAsync()
    {
        foreach (var (etudiant, parcours) in Inscriptions)
            await new AddEtudiantDansParcoursUseCase(RepositoryFactory).ExecuteAsync(parcours, etudiant);
    }

    protected override async Task NoterAsync()
    {
        foreach (var (ue, etudiant, valeur) in Notes)
            await new AddNoteAEtudiantUseCase(RepositoryFactory).ExecuteAsync(etudiant, ue, valeur);
    }

    protected override async Task BuildRolesAsync()
    {
        var create = new CreateUniversiteRoleUseCase(RepositoryFactory);
        foreach (var role in new[] { Roles.Responsable, Roles.Scolarite, Roles.Etudiant })
            await create.ExecuteAsync(role);
    }

    protected override async Task BuildUsersAsync()
    {
        if (localDemoPassword is null) return;
        var create = new CreateUniversiteUserUseCase(RepositoryFactory);
        await create.ExecuteAsync("responsable@universite.test", localDemoPassword, Roles.Responsable);
        await create.ExecuteAsync("scolarite@universite.test", localDemoPassword, Roles.Scolarite);
        foreach (var sample in _etudiants)
        {
            var student = (await RepositoryFactory.EtudiantRepository()
                .FindByConditionAsync(e => e.NumEtud == sample.NumEtud)).SingleOrDefault();
            if (student is not null)
                await create.ExecuteAsync(student.Email, localDemoPassword, Roles.Etudiant, student.Id);
        }
    }
}
