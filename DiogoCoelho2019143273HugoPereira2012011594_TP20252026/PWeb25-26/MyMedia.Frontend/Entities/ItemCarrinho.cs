namespace MyMedia.Frontend.Entities
{
    public class ItemCarrinho
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; }
        public decimal? Preco { get; set; }
        public int Quantidade { get; set; }
        public byte[]? Imagem { get; set; }
    }
}
