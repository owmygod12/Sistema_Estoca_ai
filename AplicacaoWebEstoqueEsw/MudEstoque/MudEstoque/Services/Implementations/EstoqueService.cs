using Microsoft.EntityFrameworkCore;
using MudEstoque.Data;
using MudEstoque.Models;
using MudEstoque.Models.Enums;
using MudEstoque.Services.Interfaces;

namespace MudEstoque.Services.Implementations
{
    public class EstoqueService : IEstoqueService
    {
        private readonly IDbContextFactory<EstoqueDbContext> _fabrica;
        // Injeção de dependência (o "D" do SOLID): o serviço declara do que precisa no
        // construtor e o contêiner entrega a fábrica registrada no Program.cs
        public EstoqueService(IDbContextFactory<EstoqueDbContext> fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<IEnumerable<Estoque>> ListarTodosAsync()
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Estoques
                                 .AsNoTracking()
                                 .Include(e => e.Produto)
                                 .OrderBy(e => e.Produto != null ? e.Produto.Nome : string.Empty)
                                 .ToListAsync();
        }

        public async Task<Estoque?> ObterPorIdAsync(int id)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Estoques
                                 .AsNoTracking()
                                 .Include(e => e.Produto)
                                 .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Estoque?> ObterPorProdutoIdAsync(int produtoId)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Estoques
                                 .AsNoTracking()
                                 .Include(e => e.Produto)
                                 .FirstOrDefaultAsync(e => e.ProdutoId == produtoId);
        }

        public async Task<IEnumerable<Estoque>> ListarEstoqueBaixoAsync()
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Estoques
                                 .AsNoTracking()
                                 .Include(e => e.Produto)
                                 .Where(e => e.QuantidadeAtual < e.EstoqueMinimo)
                                 .OrderBy(e => e.QuantidadeAtual)
                                 .ToListAsync();
        }

        public async Task<bool> AtualizarParametrosAsync(int produtoId, int estoqueMinimo, int estoqueMaximo, string? localizacao)
        {
            if (estoqueMinimo < 0)
            {
                throw new InvalidOperationException("O estoque mínimo não pode ser negativo.");
            }

            if (estoqueMaximo < estoqueMinimo)
            {
                throw new InvalidOperationException("O estoque máximo deve ser maior ou igual ao estoque mínimo.");
            }

            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            Estoque? estoque = await contexto.Estoques.FirstOrDefaultAsync(e => e.ProdutoId == produtoId);
            if (estoque == null)
            {
                return false;
            }

            estoque.EstoqueMinimo = estoqueMinimo;
            estoque.EstoqueMaximo = estoqueMaximo;
            estoque.Localizacao = string.IsNullOrWhiteSpace(localizacao) ? null : localizacao.Trim();
            estoque.UltimaAtualizacao = DateTime.Now;

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AjustarSaldoAsync(int produtoId, int novaQuantidade, string motivo)
        {
            if (novaQuantidade < 0)
            {
                throw new InvalidOperationException("A quantidade de estoque não pode ser negativa.");
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new InvalidOperationException("Informe o motivo do ajuste de estoque.");
            }

            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            Estoque? estoque = await contexto.Estoques.FirstOrDefaultAsync(e => e.ProdutoId == produtoId);
            if (estoque == null)
            {
                return false;
            }

            int quantidadeAnterior = estoque.QuantidadeAtual;
            int diferenca = novaQuantidade - quantidadeAnterior;

            if (diferenca == 0)
            {
                return true; // Saldo já está correto, nada a ajustar
            }

            // Atualiza o saldo e a data no Estoque
            estoque.QuantidadeAtual = novaQuantidade;
            estoque.UltimaAtualizacao = DateTime.Now;

            // Registra a movimentação contábil para auditoria
            TipoMovimentacao tipo = diferenca > 0 ? TipoMovimentacao.Entrada : TipoMovimentacao.Saida;
            int quantidadeMovimentada = Math.Abs(diferenca);

            MovimentacaoEstoque movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = produtoId,
                TipoMovimentacao = tipo,
                Quantidade = quantidadeMovimentada,
                QuantidadeAnterior = quantidadeAnterior,
                QuantidadeAtual = novaQuantidade,
                Observacao = $"[Ajuste de Inventário] {motivo.Trim()}",
                DataMovimentacao = DateTime.Now
            };

            contexto.Movimentacoes.Add(movimentacao);
            await contexto.SaveChangesAsync();

            return true;
        }
    }
}
