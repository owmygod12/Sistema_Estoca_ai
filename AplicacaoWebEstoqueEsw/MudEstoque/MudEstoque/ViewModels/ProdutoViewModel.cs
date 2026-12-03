using MudEstoque.Models;
using System.ComponentModel.DataAnnotations;

namespace MudEstoque.ViewModels
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [MaxLength(100, ErrorMessage = "Use no máximo 100 caracteres.")]
        public string Nome { get; set; } = "";

        [MaxLength(500, ErrorMessage = "Use no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        [MaxLength(50, ErrorMessage = "Use no máximo 50 caracteres.")]
        public string? CodigoBarras { get; set; }

        [Range(0.01, 99999999.99, ErrorMessage = "Informe um preço válido maior que zero.")]
        public decimal PrecoUnitario { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
        public int CategoriaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um fornecedor.")]
        public int FornecedorId { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Id 0 = inclusão; outro valor = edição
        public bool EmEdicao => Id != 0;

        // Banco -> tela (edição)
        public static ProdutoViewModel DaEntidade(Produto produto)
        {
            return new ProdutoViewModel
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                CodigoBarras = produto.CodigoBarras,
                PrecoUnitario = produto.PrecoUnitario,
                CategoriaId = produto.CategoriaId,
                FornecedorId = produto.FornecedorId,
                Ativo = produto.Ativo,
                DataCadastro = produto.DataCadastro
            };
        }

        // Tela -> Banco
        public Produto ParaEntidade()
        {
            return new Produto
            {
                Id = Id,
                Nome = Nome.Trim(),
                Descricao = TextoOuNulo(Descricao),
                CodigoBarras = TextoOuNulo(CodigoBarras),
                PrecoUnitario = PrecoUnitario,
                CategoriaId = CategoriaId,
                FornecedorId = FornecedorId,
                Ativo = Ativo,
                DataCadastro = DataCadastro
            };
        }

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
