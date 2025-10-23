
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RCLAPI.DTO;
public class PagamentoModel
{
    [Required(ErrorMessage = "Número do cartão é obrigatório")]
    [CreditCard(ErrorMessage = "Número do cartão inválido")]
    public string NumeroCartao { get; set; }

    [Required(ErrorMessage = "Mês é obrigatório")]
    public string MesValidade { get; set; }

    [Required(ErrorMessage = "Ano é obrigatório")]
    public string AnoValidade { get; set; }

    [Required(ErrorMessage = "CVV é obrigatório")]
    [StringLength(4, MinimumLength = 3, ErrorMessage = "CVV inválido")]
    public string Cvv { get; set; }
}
