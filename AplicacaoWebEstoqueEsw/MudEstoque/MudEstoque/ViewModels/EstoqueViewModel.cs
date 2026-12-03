using MudEstoque.Models;
using System.ComponentModel.DataAnnotations;

namespace MudEstoque.ViewModels
{
    // Dados do formulário de estoque: o que a tela edita, visualiza e valida
    public class EstoqueViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Selecione um produto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um produto válido.")]
        public int ProdutoId { get; set; }

        // Nome do produto para exibição na UI
        public string? ProdutoNome { get; set; }

        // Saldo atual de estoque (somente leitura para edição de parâmetros)
        public int QuantidadeAtual { get; set; }

        [Required(ErrorMessage = "Informe o estoque mínimo.")]
        [Range(0, int.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
        public int EstoqueMinimo { get; set; }

        [Required(ErrorMessage = "Informe o estoque máximo.")]
        [Range(0, int.MaxValue, ErrorMessage = "O estoque máximo não pode ser negativo.")]
        public int EstoqueMaximo { get; set; } = 9999;

        [MaxLength(100, ErrorMessage = "Use no máximo 100 caracteres.")]
        public string? Localizacao { get; set; }

        public DateTime UltimaAtualizacao { get; set; } = DateTime.Now;

        // Propriedade calculada para indicador visual de alerta na interface
        public bool EstaBaixo => QuantidadeAtual < EstoqueMinimo;

        // Identifica se o registro já existe
        public bool EmEdicao => Id != 0;

        // Copia os dados da entidade para o formulário (Banco -> Tela)
        public static EstoqueViewModel DaEntidade(Estoque estoque)
        {
            return new EstoqueViewModel
            {
                Id = estoque.Id,
                ProdutoId = estoque.ProdutoId,
                ProdutoNome = estoque.Produto?.Nome,
                QuantidadeAtual = estoque.QuantidadeAtual,
                EstoqueMinimo = estoque.EstoqueMinimo,
                EstoqueMaximo = estoque.EstoqueMaximo,
                Localizacao = estoque.Localizacao,
                UltimaAtualizacao = estoque.UltimaAtualizacao
            };
        }

        // Monta a entidade que vai para o serviço/banco (Tela -> Banco)
        public Estoque ParaEntidade()
        {
            return new Estoque
            {
                Id = Id,
                ProdutoId = ProdutoId,
                QuantidadeAtual = QuantidadeAtual,
                EstoqueMinimo = EstoqueMinimo,
                EstoqueMaximo = EstoqueMaximo,
                Localizacao = TextoOuNulo(Localizacao),
                UltimaAtualizacao = DateTime.Now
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
