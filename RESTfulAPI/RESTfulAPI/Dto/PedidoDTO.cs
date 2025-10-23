namespace RESTfulAPI.Dto
{
    public class PedidoDTO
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
        public List<PedidoItemDTO> Itens { get; set; } = new List<PedidoItemDTO>();
    }
}
