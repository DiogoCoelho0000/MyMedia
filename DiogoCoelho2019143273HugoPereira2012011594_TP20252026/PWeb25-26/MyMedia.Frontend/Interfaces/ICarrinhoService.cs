using MyMedia.Frontend.Entities;
using MyMedia.Shared.Data.DTO.ProdutoDTO;

namespace MyMedia.Frontend.Interfaces
{
    public interface ICarrinhoService
    {
        List<ItemCarrinho> Itens { get; }
        event Action? OnChange;
        //void Adicionar(int produtoId, string nome, decimal preco);
        void Adicionar(ProdutoDTO produto);
        decimal Total();
        void limpar();
        void AtualizarQuantidade(int produtoId, int quantidade);
        void Remover(int produtoId);


    }
}
