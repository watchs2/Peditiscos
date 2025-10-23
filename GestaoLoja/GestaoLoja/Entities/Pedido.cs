using System;
using System.Collections.Generic;

namespace GestaoLoja.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
        public string Nome { get; set; }
        public string Apelido { get; set; }
        public string Rua { get; set; }
        public string Numero { get; set; }
        public string? Complemento { get; set; }
        public string Cidade { get; set; }
        public string CodigoPostal { get; set; }

        // Propriedade de navegação para os itens do pedido
        public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
    }
}