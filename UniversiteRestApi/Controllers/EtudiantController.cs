using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversiteDomain.Securite;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Dtos;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.EtudiantUseCases.Get;

namespace UniversiteRestApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EtudiantController(IRepositoryFactory repositoryFactory) : ControllerBase
{
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EtudiantDto>> GetUnEtudiant(long id)
    {
        var useCase = new GetEtudiantByIdUseCase(repositoryFactory);
        if (!await new EtudiantAuthorizationUseCase(repositoryFactory)
                .IsAuthorizedAsync(User.FindFirstValue(ClaimTypes.Email), (role, user) => useCase.IsAuthorized(role, user, id)))
            return Forbid();
        var etudiant = await useCase.ExecuteAsync(id);
        if (etudiant is null) return NotFound();
        return new EtudiantDto().ToDto(etudiant);
    }

    [HttpGet("complet/{id:long}")]
    public async Task<ActionResult<EtudiantCompletDto>> GetUnEtudiantCompletAsync(long id)
    {
        var useCase = new GetEtudiantCompletUseCase(repositoryFactory);
        if (!await new EtudiantAuthorizationUseCase(repositoryFactory)
                .IsAuthorizedAsync(User.FindFirstValue(ClaimTypes.Email), (role, user) => useCase.IsAuthorized(role, user, id)))
            return Forbid();
        var etudiant = await useCase.ExecuteAsync(id);
        if (etudiant is null) return NotFound();
        return EtudiantCompletDto.FromEntity(etudiant);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Personnel)]
    public async Task<ActionResult<EtudiantDto>> PostAsync([FromBody] CreateEtudiantDto etudiantDto)
    {
        var useCase = new CreateEtudiantAvecCompteUseCase(repositoryFactory);
        if (!await new EtudiantAuthorizationUseCase(repositoryFactory)
                .IsAuthorizedAsync(User.FindFirstValue(ClaimTypes.Email), (role, _) => useCase.IsAuthorized(role)))
            return Forbid();
        try
        {
            var entity = etudiantDto.ToEntity();
            entity.Id = 0;
            var etudiant = await useCase.ExecuteAsync(entity, etudiantDto.InitialPassword);
            var dto = new EtudiantDto().ToDto(etudiant);
            return CreatedAtAction(nameof(GetUnEtudiant), new { id = dto.Id }, dto);
        }
        catch (StudentAccountCreationException ex)
        {
            ModelState.AddModelError(nameof(CreateEtudiantDto.InitialPassword), ex.Message);
            return ValidationProblem();
        }
        catch (Exception ex) when (ex is DuplicateNumEtudException or DuplicateEmailException
                                   or InvalidEmailException or InvalidNomEtudiantException or ArgumentException)
        {
            ModelState.AddModelError(nameof(EtudiantDto), ex.Message);
            return ValidationProblem();
        }
    }
}
