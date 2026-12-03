using Microsoft.EntityFrameworkCore;
using MudEstoque.Data;
using MudEstoque.Models;
using MudEstoque.Models.Enums;
using MudEstoque.Services.Interfaces;

namespace MudEstoque.Services.Implementations
{
    public class MovimentacaoEstoqueService : IMovimentacaoEstoqueService
    {
        private readonly IDbContextFactory<EstoqueDbContext> _fabrica;
        // Injeção de dependência (o "D" do SOLID): o serviço declara do que precisa no
        // construtor e o contêiner entrega a fábrica registrada no Program.cs
        public MovimentacaoEstoqueService(IDbContextFactory<EstoqueDbContext> fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> ListarTodosAsync()
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Movimentacoes
                                 .AsNoTracking()
                                 .Include(m => m.Produto)
                                 .OrderByDescending(m => m.DataMovimentacao)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> ListarPorProdutoAsync(int produtoId)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Movimentacoes
                                 .AsNoTracking()
                                 .Include(m => m.Produto)
                                 .Where(m => m.ProdutoId == produtoId)
                                 .OrderByDescending(m => m.DataMovimentacao)
                                 .ToListAsync();
        }

        public async Task<MovimentacaoEstoque?> ObterPorIdAsync(int id)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Movimentacoes
                                 .AsNoTracking()
                                 .Include(m => m.Produto)
                                 .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<int> RegistrarEntradaAsync(int produtoId, int quantidade, string? observacao = null)
        {
            MovimentacaoEstoque movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = produtoId,
                TipoMovimentacao = TipoMovimentacao.Entrada,
                Quantidade = quantidade,
                Observacao = observacao
            };

            return await RegistrarMovimentacaoAsync(movimentacao);
        }

        public async Task<int> RegistrarSaidaAsync(int produtoId, int quantidade, string? observacao = null)
        {
            MovimentacaoEstoque movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = produtoId,
                TipoMovimentacao = TipoMovimentacao.Saida,
                Quantidade = quantidade,
                Observacao = observacao
            };

            return await RegistrarMovimentacaoAsync(movimentacao);
        }

        public async Task<int> RegistrarMovimentacaoAsync(MovimentacaoEstoque movimentacao)
        {
            if (movimentacao.Quantidade <= 0)
            {
                throw new InvalidOperationException("A quantidade movimentada deve ser maior que zero.");
            }

            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();

            // Localiza o estoque vinculado ao produto
            Estoque? estoque = await contexto.Estoques.FirstOrDefaultAsync(e => e.ProdutoId == movimentacao.ProdutoId);
            if (estoque == null)
            {
                throw new InvalidOperationException($"Não foi encontrado registro de estoque para o produto com ID {movimentacao.ProdutoId}.");
            }

            int quantidadeAnterior = estoque.QuantidadeAtual;
            int novoSaldo;

            if (movimentacao.TipoMovimentacao == TipoMovimentacao.Entrada)
            {
                novoSaldo = quantidadeAnterior + movimentacao.Quantidade;
            }
            else if (movimentacao.TipoMovimentacao == TipoMovimentacao.Saida)
            {
                if (movimentacao.Quantidade > quantidadeAnterior)
                {
                    throw new InvalidOperationException($"Saldo insuficiente para saída. Saldo atual: {quantidadeAnterior}, Quantidade solicitada: {movimentacao.Quantidade}.");
                }

                novoSaldo = quantidadeAnterior - movimentacao.Quantidade;
            }
            else
            {
                throw new InvalidOperationException("Tipo de movimentação inválido.");
            }

            // Atualiza a posição atual de estoque
            estoque.QuantidadeAtual = novoSaldo;
            estoque.UltimaAtualizacao = DateTime.Now;

            // Preenche os dados históricos da movimentação para auditoria
            movimentacao.QuantidadeAnterior = quantidadeAnterior;
            movimentacao.QuantidadeAtual = novoSaldo;
            movimentacao.DataMovimentacao = DateTime.Now;
            movimentacao.Observacao = string.IsNullOrWhiteSpace(movimentacao.Observacao) ? null : movimentacao.Observacao.Trim();

            contexto.Movimentacoes.Add(movimentacao);
            await contexto.SaveChangesAsync();

            return movimentacao.Id;
        }
    }
}
