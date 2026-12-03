using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;
using MudEstoque.Components;
using MudEstoque.Data;
using MudEstoque.Models;
using MudEstoque.Services.Implementations;
using MudEstoque.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configuração de conexão com o banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<EstoqueDbContext>(options =>
    options.UseSqlServer(connectionString));

// Fábrica de DbContext: compatibilidade com serviços existentes
builder.Services.AddDbContextFactory<EstoqueDbContext>(options =>
    options.UseSqlServer(connectionString), ServiceLifetime.Scoped);

// Configuração do ASP.NET Core Identity
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<EstoqueDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

// Serviços de Autenticação do Blazor Server
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// Token service para login seguro via SignalR -> HTTP Cookie
builder.Services.AddSingleton<ILoginTokenService, LoginTokenService>();

// Registro dos serviços de negócio (Injeção de Dependência)
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IFornecedorService, FornecedorService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IEstoqueService, EstoqueService>();
builder.Services.AddScoped<IMovimentacaoEstoqueService, MovimentacaoEstoqueService>();

// MudBlazor: configuração global de Snackbar e Dialogs
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.VisibleStateDuration = 3500;
    config.SnackbarConfiguration.ShowTransitionDuration = 200;
    config.SnackbarConfiguration.HideTransitionDuration = 200;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// Endpoints de autenticação para emissão e remoção segura de cookies de autenticação
app.MapGet("/account/complete-login", async (
    string userId,
    string token,
    string? returnUrl,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILoginTokenService tokenService) =>
{
    if (tokenService.ValidateAndConsumeToken(userId, token, out bool rememberMe))
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user != null && user.Ativo)
        {
            await signInManager.SignInAsync(user, isPersistent: rememberMe);
            string target = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
            return Results.LocalRedirect(target);
        }
    }

    return Results.Redirect("/login?error=invalid_token");
});

app.MapGet("/account/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Garante que o banco e todas as tabelas (Negócio + Identity) existam na primeira execução
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EstoqueDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Corrige produtos antigos cadastrados sem o registro 1:1 de Estoque (saldo zero).
    // Idempotente: só insere para produtos que ainda não possuem estoque.
    var produtosSemEstoque = await db.Produtos
        .Where(p => !db.Estoques.Any(e => e.ProdutoId == p.Id))
        .Select(p => p.Id)
        .ToListAsync();

    if (produtosSemEstoque.Count > 0)
    {
        foreach (int produtoId in produtosSemEstoque)
        {
            db.Estoques.Add(new Estoque
            {
                ProdutoId = produtoId,
                QuantidadeAtual = 0,
                UltimaAtualizacao = DateTime.Now
            });
        }
        await db.SaveChangesAsync();
    }
}

// Inicialização e Seed do Identity (Perfil Admin e Usuário padrão)
await IdentityDataSeeder.SeedAsync(app.Services);

app.Run();
