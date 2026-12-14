using System.ComponentModel.DataAnnotations;
using UniversiteDomain.Dtos;

namespace UniversiteRestApi.Controllers;

public sealed class CreateEtudiantDto : EtudiantDto
{
    [Required]
    [DataType(DataType.Password)]
    public string InitialPassword { get; set; } = string.Empty;
}
