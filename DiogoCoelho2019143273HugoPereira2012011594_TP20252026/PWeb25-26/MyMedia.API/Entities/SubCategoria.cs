namespace MyMedia.API.Entities
{
    public class SubCategoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public int? Ordem { get; set; }
        public byte[]? Imagem { get; set; }
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
