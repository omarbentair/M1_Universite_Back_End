using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

public class UeUnitTest
{
    [Test]
    public async Task CreerUneUe()
    {
        var ue = new Ue { NumeroUe = "UE42", Intitule = "Qualit├® du code" };
        var cree = new Ue { Id = 42, NumeroUe = ue.NumeroUe, Intitule = ue.Intitule };
        var repository = new Mock<IUeRepository>();
        repository.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>())).ReturnsAsync(new List<Ue>());
        repository.Setup(r => r.CreateAsync(ue)).ReturnsAsync(cree);
        var factory = new Mock<IRepositoryFactory>();
        factory.Setup(f => f.UeRepository()).Returns(repository.Object);
        factory.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var resultat = await new CreateUeUseCase(factory.Object).ExecuteAsync(ue);

        Assert.That(resultat.Id, Is.EqualTo(42));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }
}
