using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace RESTfulAPI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string? Nome { get; set; }
        public string? Apelido { get; set; }
        public long? NIF { get; set; }
        public string? Rua { get; set; }
        public string? Localidade1 { get; set; }
        public string? Localidade2 { get; set; }
        public string? Pais { get; set; }
        public string Status { get; set; } = "Pendente";
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public byte[]? Fotografia { get; set; }
        public List<string> Roles { get; set; } = new();

    }
}
