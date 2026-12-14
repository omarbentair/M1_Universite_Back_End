using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

namespace UniversiteDomainUnitTests;

public class ParcoursUnitTest
{
    [Test]
    public async Task AjouterEtudiantDansParcours()
    {
        var parcours = new Parcours { Id = 1, NomParcours = "MIAGE" };
        var etudiant = new Etudiant { Id = 2, NumEtud = "et2" };
        var parcoursRepo = new Mock<IParcoursRepository>();
        var etudiantRepo = new Mock<IEtudiantRepository>();
        var factory = new Mock<IRepositoryFactory>();
        factory.Setup(f => f.ParcoursRepository()).Returns(parcoursRepo.Object);
        factory.Setup(f => f.EtudiantRepository()).Returns(etudiantRepo.Object);
        factory.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
        parcoursRepo.Setup(r => r.FindAsync(1L)).ReturnsAsync(parcours);
        etudiantRepo.Setup(r => r.FindAsync(2L)).ReturnsAsync(etudiant);
        parcoursRepo.Setup(r => r.AddEtudiantAsync(parcours, It.IsAny<List<Etudiant>>()))
            .Callback<Parcours?, List<Etudiant>>((p, inscrits) => p!.Inscrits!.AddRange(inscrits))
            .ReturnsAsync(parcours);

        var resultat = await new AddEtudiantDansParcoursUseCase(factory.Object)
            .ExecuteAsync(parcours, etudiant);

        Assert.That(resultat.Inscrits, Does.Contain(etudiant));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void LotAvecEtudiantIntrouvableNeDoitPasEtreEnregistre()
    {
        var parcours = new Parcours { Id = 1 };
        var parcoursRepo = new Mock<IParcoursRepository>();
        var etudiantRepo = new Mock<IEtudiantRepository>();
        var factory = new Mock<IRepositoryFactory>();
        factory.Setup(f => f.ParcoursRepository()).Returns(parcoursRepo.Object);
        factory.Setup(f => f.EtudiantRepository()).Returns(etudiantRepo.Object);
        factory.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
        parcoursRepo.Setup(r => r.FindAsync(1L)).ReturnsAsync(parcours);
        etudiantRepo.Setup(r => r.FindAsync(2L)).ReturnsAsync(new Etudiant { Id = 2 });
        etudiantRepo.Setup(r => r.FindAsync(3L)).ReturnsAsync((Etudiant?)null);

        var useCase = new AddEtudiantDansParcoursUseCase(factory.Object);
        Assert.ThrowsAsync<EtudiantIntrouvableException>(() => useCase.ExecuteAsync(1L, [2L, 3L]));
        factory.Verify(f => f.SaveChangesAsync(), Times.Never);
        Assert.That(parcours.Inscrits, Is.Empty);
    }
}
