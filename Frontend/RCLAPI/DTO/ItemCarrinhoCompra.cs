using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RCLAPI.DTO
{
    public class ItemCarrinhoCompra
    {
        // Identificador único do item no carrinho
   

        // Informações básicas da compra
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public int ProdutoId { get; set; }
       

        // Informações do produto para exibição
        public string NomeProduto { get; set; }

        public byte[]? ImagemProduto { get; set; }


        // Controle de estoque
        public int EstoqueDisponivel { get; set; }

  
    }
}
