using MyMedia.Frontend.Entities;
using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.ProdutoDTO;

namespace MyMedia.Frontend.Services
{
    public class CarrinhoService : ICarrinhoService
    {
        public List<ItemCarrinho> Itens { get; set; } = new();
        public event Action? OnChange;
        public void Adicionar(ProdutoDTO produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            var item = Itens.FirstOrDefault(i => i.ProdutoId == produto.Id);

            if (item == null)
            {
                Itens.Add(new ItemCarrinho
                {
                    ProdutoId = produto.Id,
                    Nome = produto.Nome,
                    Preco = produto.PrecoFinal,
                    Imagem = produto.Imagem,
                    Quantidade = 1
                });
                
            }
            else
            {
                item.Quantidade++;
            }
            OnChange?.Invoke();
        }


        public void AtualizarQuantidade(int produtoId, int quantidade)
        {
            var item = Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item == null) return;

            if (quantidade <= 0)
                Itens.Remove(item);
            else
                item.Quantidade = quantidade;

            NotifyStateChanged();
        }

        public void Remover(int produtoId)
        {
            var item = Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item == null) return;

            Itens.Remove(item);
            NotifyStateChanged();
        }

        public void limpar()
        {
            Itens.Clear();
            OnChange?.Invoke();
        }

        public decimal Total()
        {
            return (decimal)Itens.Sum(i => i.Preco * i.Quantidade);
        }
        

        private void NotifyStateChanged()
        => OnChange?.Invoke();
    }
}
