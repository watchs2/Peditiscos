using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RESTfulAPI.Data;

namespace RESTfulAPI.Entities
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public DateTime DataPedido { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorTotal { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required]
        [StringLength(100)]
        public string Apelido { get; set; }

        [Required]
        [StringLength(200)]
        public string Rua { get; set; }

        [Required]
        [StringLength(20)]
        public string Numero { get; set; }

        [StringLength(100)]
        public string? Complemento { get; set; }

        [Required]
        [StringLength(100)]
        public string Cidade { get; set; }

        [Required]
        [StringLength(10)]
        public string CodigoPostal { get; set; }

        public virtual ApplicationUser Usuario { get; set; }
        public virtual List<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
    }
}