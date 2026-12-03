using MudEstoque.Models;

namespace MudEstoque.Services.Interfaces
{
    // Contrato do controle de saldo e parâmetros de estoque por produto (Relação 1:1)
    public interface IEstoqueService
    {
        // Lista a posição atual de estoque de todos os produtos (incluindo navegação Produto)
        Task<IEnumerable<Estoque>> ListarTodosAsync();

        // Busca o registro de estoque pelo seu Id primário
        Task<Estoque?> ObterPorIdAsync(int id);

        // Busca o estoque vinculado a um produto específico (chave natural de busca)
        Task<Estoque?> ObterPorProdutoIdAsync(int produtoId);

        // Lista somente os produtos que estão com saldo abaixo do estoque mínimo (alerta de reposição)
        Task<IEnumerable<Estoque>> ListarEstoqueBaixoAsync();

        // Atualiza os parâmetros operacionais do produto (mínimo, máximo e localização física)
        Task<bool> AtualizarParametrosAsync(int produtoId, int estoqueMinimo, int estoqueMaximo, string? localizacao);

        // Ajusta o saldo físico em inventário (gera ajuste auditado e atualiza a data)
        Task<bool> AjustarSaldoAsync(int produtoId, int novaQuantidade, string motivo);
    }
}
