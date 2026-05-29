# 🔴 PokéDex App

Aplicação web desenvolvida em **ASP.NET Core MVC (.NET 8)** como projeto de portfólio.
Permite explorar Pokémon, criar equipas e simular batalhas com base em stats reais.

## 🚀 Funcionalidades

- **Pokédex completa** — listagem com paginação, pesquisa por nome ou número
- **Detalhe de Pokémon** — imagem oficial, stats com barras visuais, tipos com cores
- **Gestor de Equipas** — criar, gerir e apagar equipas de até 6 Pokémon (requer login)
- **Simulador de Batalha** — combate por turnos com log detalhado baseado em stats reais
- **Autenticação** — registo e login com ASP.NET Identity

## 🛠️ Tecnologias

| Camada | Tecnologia |
|--------|-----------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Base de dados | SQL Server LocalDB |
| ORM | Entity Framework Core 8 |
| API externa | [PokéAPI](https://pokeapi.co) |
| Frontend | Razor Views + Bootstrap 5 |
| Autenticação | ASP.NET Identity |

## 📁 Estrutura do projeto
```
PokeDexApp/
├── Controllers/       # PokemonController, TeamController, BattleController
├── Models/            # Pokemon, Team, TeamPokemon, BattleResult
├── Views/             # Razor Views por controller
├── Services/          # PokemonService, TeamService, BattleService
├── Data/              # ApplicationDbContext (Entity Framework)
├── ViewModels/        # (extensível)
└── wwwroot/           # CSS, JS, imagens estáticas
```

## ⚙️ Como correr localmente

1. Clona o repositório
2. Abre o projeto no **Visual Studio 2022**
3. Corre as migrações no Package Manager Console:
```
   Update-Database
```
4. Pressiona **F5** para iniciar

> Requer .NET 8 SDK e SQL Server LocalDB instalados.

## 📸 Screenshots

*(adiciona screenshots da app aqui)*

## 👤 Autor

O teu nome — [LinkedIn](#) · [GitHub](#)