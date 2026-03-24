RecipeApi 🍲
Detta är ett RESTful API byggt med ASP.NET Core för att hantera recept. Projektet använder en N-lager arkitektur med Controllers, Services och Repositories.

🛠 Teknikstack
Framework: .NET 8 / 6

Databas: SQL Server / Entity Framework Core

Testning: xUnit & Moq

Dokumentation: Swagger (OpenAPI)

🏗 Projektstruktur
Models: Innehåller Recipe-klassen.

Repositories: Hanterar databasanrop via IRecipeRepository.

Services: Innehåller affärslogik via IRecipeService.

Controllers: Exponerar endpoints för CRUD-operationer.

Tests: Enhetstester för både Service och Controller.