namespace RESTfulAPI.Entities
{
    public class CarrinhoItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public int EstoqueDisponivel { get; set; }
        public byte[]? ImagemProduto { get; set; }
        public DateTime DataAdicionado { get; set; }

        // Navegação
        public virtual Produto Produto { get; set; }
    }
}
