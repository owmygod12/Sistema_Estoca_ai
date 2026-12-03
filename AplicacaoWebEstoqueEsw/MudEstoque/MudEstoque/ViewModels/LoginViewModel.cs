using System.ComponentModel.DataAnnotations;

namespace MudEstoque.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "O e-mail ou usuário é obrigatório.")]
        [Display(Name = "E-mail ou Usuário")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Lembrar-me")]
        public bool RememberMe { get; set; }
    }
}
