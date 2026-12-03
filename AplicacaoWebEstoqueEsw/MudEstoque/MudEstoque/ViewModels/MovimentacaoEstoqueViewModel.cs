using MudEstoque.Models;
using MudEstoque.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MudEstoque.ViewModels
{
    // Dados do formulário de movimentação de estoque: o que a tela edita, visualiza e valida
    public class MovimentacaoEstoqueViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Selecione um produto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um produto válido.")]
        public int ProdutoId { get; set; }

        // Nome do produto para exibição na UI
        public string? ProdutoNome { get; set; }

        [Required(ErrorMessage = "Selecione o tipo de movimentação.")]
        public TipoMovimentacao TipoMovimentacao { get; set; } = TipoMovimentacao.Entrada;

        [Required(ErrorMessage = "Informe a quantidade.")]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade movimentada deve ser maior que zero.")]
        public int Quantidade { get; set; } = 1;

        // Saldos para exibição no extrato/auditoria
        public int QuantidadeAnterior { get; set; }
        public int QuantidadeAtual { get; set; }

        [MaxLength(500, ErrorMessage = "Use no máximo 500 caracteres.")]
        public string? Observacao { get; set; }

        public DateTime DataMovimentacao { get; set; } = DateTime.Now;

        // Auxiliares de apresentação para a interface
        public bool EhEntrada => TipoMovimentacao == TipoMovimentacao.Entrada;
        public bool EhSaida => TipoMovimentacao == TipoMovimentacao.Saida;

        // Copia os dados da entidade para o formulário (Banco -> Tela)
        public static MovimentacaoEstoqueViewModel DaEntidade(MovimentacaoEstoque movimentacao)
        {
            return new MovimentacaoEstoqueViewModel
            {
                Id = movimentacao.Id,
                ProdutoId = movimentacao.ProdutoId,
                ProdutoNome = movimentacao.Produto?.Nome,
                TipoMovimentacao = movimentacao.TipoMovimentacao,
                Quantidade = movimentacao.Quantidade,
                QuantidadeAnterior = movimentacao.QuantidadeAnterior,
                QuantidadeAtual = movimentacao.QuantidadeAtual,
                Observacao = movimentacao.Observacao,
                DataMovimentacao = movimentacao.DataMovimentacao
            };
        }

        // Monta a entidade que vai para o serviço/banco (Tela -> Banco)
        public MovimentacaoEstoque ParaEntidade()
        {
            return new MovimentacaoEstoque
            {
                Id = Id,
                ProdutoId = ProdutoId,
                TipoMovimentacao = TipoMovimentacao,
                Quantidade = Quantidade,
                QuantidadeAnterior = QuantidadeAnterior,
                QuantidadeAtual = QuantidadeAtual,
                Observacao = TextoOuNulo(Observacao),
                DataMovimentacao = DataMovimentacao
            };
        }

        // Texto em branco vira null: o banco guarda NULL, não ""
        private static string? TextoOuNulo(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }

            return texto.Trim();
        }
    }
}
