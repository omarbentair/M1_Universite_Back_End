using Microsoft.AspNetCore.Identity;
using UniversiteDomain.Entities;
using UniversiteDomain.Securite;

namespace UniversiteEFDataProvider.Identity;

public class UniversiteRole : IdentityRole, IUniversiteRole { }

public class UniversiteUser : IdentityUser, IUniversiteUser
{
    public long? EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; }
}
