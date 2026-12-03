# MudEstoque — Sistema de Controle de Estoque

https://github.com/user-attachments/assets/fb5016d0-42eb-4dd9-a57c-9c01cd682f4a

Aplicação web desenvolvida em **Blazor Server** com **.NET 10**, **MudBlazor**, **Entity Framework Core**, **ASP.NET Core Identity** e **SQL Server** para a disciplina de Desenvolvimento Web (Persistência de Dados com C#).



## Tecnologias Utilizadas

- **.NET 10** (`net10.0`) / **Blazor Server** (Interactive Server Components)
- **MudBlazor 9** (componentes visuais, `MudDataGrid`, `MudDialog`, `MudSnackbar`)
- **Entity Framework Core 10** + **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **ASP.NET Core Identity** (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)

## Estrutura do Projeto

Localização do projeto principal: `AplicacaoWebEstoqueEsw/MudEstoque/MudEstoque`

- `Models/` — Entidades de domínio (`Categoria`, `Fornecedor`, `Produto`, `Estoque`, `MovimentacaoEstoque`, `ApplicationUser`) e enum `TipoMovimentacao` (`Entrada`, `Saida`).
- `Data/` — `EstoqueDbContext` (herda de `IdentityDbContext<ApplicationUser>`, mapeamento relacional 1:1 e 1:N) e `IdentityDataSeeder`.
- `ViewModels/` — Modelos de formulário e validação (`DataAnnotations`).
- `Services/` — Interfaces e implementações da camada de negócio (`CategoriaService`, `FornecedorService`, `ProdutoService`, `EstoqueService`, `MovimentacaoEstoqueService`, `LoginTokenService`, `IdentityRevalidatingAuthenticationStateProvider`).
- `Components/` — Páginas Blazor (`.razor`) para Dashboard (`/`), Categorias, Fornecedores, Produtos, Estoque, Movimentações e Autenticação (`/login`, `/register`, `/access-denied`).

## Funcionalidades Implementadas

- **Autenticação e Autorização**: Login, cadastro de novos usuários e controle de acesso por perfis (`Admin` e `Operador`).
<img width="1542" height="755" alt="image" src="https://github.com/user-attachments/assets/64c3871d-a5f4-44f1-beac-876bb2a8498f" />

<br>


<br>

- **CRUD Completo**: Cadastro, consulta, edição e exclusão de **Categorias**, **Fornecedores** e **Produtos** com validação via `DataAnnotations`.
<img width="1550" height="777" alt="image" src="https://github.com/user-attachments/assets/d5edff17-39a8-4d66-bcec-ea651309038a" />

<br>


<br>

- **Controle de Estoque**: Acompanhamento de saldo atual, estoque mínimo/máximo e localização.
<img width="1549" height="766" alt="image" src="https://github.com/user-attachments/assets/a2bab638-a59b-4ea7-9df2-a6e420493fb8" />

<br>


<br>

- **Movimentações de Estoque**: Registro de **Entradas** e **Saídas** com atualização automática do saldo em estoque e validação para impedir saldo negativo.
<img width="1549" height="766" alt="image" src="https://github.com/user-attachments/assets/29628931-ad7f-406d-8b37-1a073ef00b6f" />


## Como Executar o Projeto

### Pré-requisitos

- [.NET SDK 10+](https://dotnet.microsoft.com/download) (ou .NET 11 SDK com runtime 10.0)
- **SQL Server** (instância local padrão `localhost`, `SQLEXPRESS` ou `LocalDB`)

### Passo a Passo

1. **Configurar a String de Conexão**  
   No arquivo `AplicacaoWebEstoqueEsw/MudEstoque/MudEstoque/appsettings.json`, ajuste `ConnectionStrings:DefaultConnection` se necessário (por padrão aponta para `Server=localhost;Database=bdEstoque5n;Trusted_Connection=True;TrustServerCertificate=True;`):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=bdEstoque5n;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

2. **Restaurar dependências e compilar**

   ```powershell
   cd AplicacaoWebEstoqueEsw/MudEstoque/MudEstoque
   dotnet restore
   dotnet build
   ```

3. **Executar a aplicação**

   ```powershell
   dotnet run
   ```

   Na primeira execução, a aplicação garante automaticamente a criação das tabelas no banco `bdEstoque5n` (`EnsureCreatedAsync`) e cria os perfis padrão (`Admin`, `Operador`) e o usuário administrador inicial via `IdentityDataSeeder`.

4. **Acessar no navegador**  
   Abra `http://localhost:5294` (ou `https://localhost:7091`).

   - **Usuário administrador padrão**:
     - **E-mail:** `admin@mudestoque.com`
     - **Senha:** `Admin@123Estoque`
   - Também é possível criar novas contas pela tela de registro (`/register`).
