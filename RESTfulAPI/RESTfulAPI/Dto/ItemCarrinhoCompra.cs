namespace RESTfulAPI.Dto
{
    public class ItemCarrinhoCompra
    {
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public int EstoqueDisponivel { get; set; }
        public byte[]? ImagemProduto { get; set; }
    }
}
