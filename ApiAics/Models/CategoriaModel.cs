namespace ApiAics.Models
{
    public class CategoriaModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public ICollection<ProdutoModel> Produtos { get; set; } = new List<ProdutoModel>();
    }
}
