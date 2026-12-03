namespace MudEstoque.Services.Interfaces
{
    public interface ILoginTokenService
    {
        string GenerateToken(string userId, bool rememberMe = false);
        bool ValidateAndConsumeToken(string userId, string token, out bool rememberMe);
    }
}
