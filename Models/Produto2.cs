namespace API.Models
{
    public class Produto2
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }
    }
}