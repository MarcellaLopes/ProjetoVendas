namespace ApVendas.Models
{
    public class ItemVenda
    {
        public int Id { get; set; }
        public Guid VendaId { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }

        public Venda? Venda { get; set; }
        public Produto? Produto { get; set; }
        public decimal TotalItem { get; internal set; }
    }
}