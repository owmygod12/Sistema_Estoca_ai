using MudEstoque.Models;

namespace MudEstoque.Services.Interfaces
{
    // Contrato do registro auditado de movimentações de estoque (Livro-Razão / Imutável)
    public interface IMovimentacaoEstoqueService
    {
        // Lista todo o histórico de movimentações da empresa em ordem cronológica decrescente
        Task<IEnumerable<MovimentacaoEstoque>> ListarTodosAsync();

        // Lista o extrato/histórico de movimentações de um produto específico
        Task<IEnumerable<MovimentacaoEstoque>> ListarPorProdutoAsync(int produtoId);

        // Busca uma movimentação específica pelo Id para consulta e auditoria
        Task<MovimentacaoEstoque?> ObterPorIdAsync(int id);

        // Registra uma movimentação genérica de forma atômica (valida saldo e atualiza o Estoque do produto)
        Task<int> RegistrarMovimentacaoAsync(MovimentacaoEstoque movimentacao);

        // Operação semântica de Entrada: soma ao saldo do produto e gera o registro histórico
        Task<int> RegistrarEntradaAsync(int produtoId, int quantidade, string? observacao = null);

        // Operação semântica de Saída: valida disponibilidade de saldo, subtrai e gera o registro histórico
        Task<int> RegistrarSaidaAsync(int produtoId, int quantidade, string? observacao = null);
    }
}
