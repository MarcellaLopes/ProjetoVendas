namespace ApVendas.Models
{
    public class Venda
    {
        public Guid Id { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVenda { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public Venda()
        {
            Id = Guid.NewGuid();
        }
    }
}