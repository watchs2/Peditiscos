namespace RESTfulAPI.Dto
{
    public class CheckoutDTO
    {
        public EnderecoDTO Endereco { get; set; }
        public decimal ValorTotal { get; set; }
        public List<ItemCarrinhoCompra> Itens { get; set; }
    }

    public class EnderecoDTO
    {
        public string Nome { get; set; }
        public string Apelido { get; set; }
        public string Rua { get; set; }
        public string Numero { get; set; }
        public string? Complemento { get; set; }
        public string Cidade { get; set; }
        public string CodigoPostal { get; set; }
    }
}