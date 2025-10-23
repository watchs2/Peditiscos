
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RCLAPI.DTO;
public class EnderecoModel
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Apelido é obrigatório")]
    public string Apelido { get; set; }

    [Required(ErrorMessage = "Rua é obrigatória")]
    public string Rua { get; set; }

    [Required(ErrorMessage = "Número é obrigatório")]
    public string Numero { get; set; }

    public string Complemento { get; set; }

    [Required(ErrorMessage = "Cidade é obrigatória")]
    public string Cidade { get; set; }

    [Required(ErrorMessage = "Código Postal é obrigatório")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "Código Postal inválido")]
    public string CodigoPostal { get; set; }
}
