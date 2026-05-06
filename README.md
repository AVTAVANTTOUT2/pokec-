# PokemonSolution

Implémentation complète du tutoriel **API + Entity Framework + SQLite**.

## Ce qui a été fait

- Création de la solution `PokemonSolution` avec 2 projets :
  - `PokemonData` (Class Library, `net10.0`)
  - `PokemonApi` (ASP.NET Core Web API, `net10.0`, controllers)
- Référence de projet ajoutée : `PokemonApi` -> `PokemonData`.
- Installation des packages :
  - `PokemonData` : `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`
  - `PokemonApi` : `Microsoft.EntityFrameworkCore.Design`, `Swashbuckle.AspNetCore`
- Installation de l’outil : `dotnet-ef`.
- Modèles créés :
  - `PokemonData/Models/Dresseur.cs`
  - `PokemonData/Models/Pokemon.cs`
- Contexte EF créé :
  - `PokemonData/PokemonDbContext.cs`
  - Relation 1-N configurée (`Dresseur` -> `Pokemons`) avec suppression en cascade.
  - Seed de 3 dresseurs et 5 pokémons.
- API configurée dans `PokemonApi/Program.cs` :
  - SQLite : `Data Source=pokemon.db`
  - `AddControllers()` + `ReferenceHandler.IgnoreCycles`
  - Swagger (`AddSwaggerGen`, `UseSwagger`, `UseSwaggerUI`)
  - Application auto des migrations au démarrage avec `db.Database.Migrate()`
- Contrôleurs CRUD créés :
  - `PokemonApi/Controllers/DresseursController.cs`
  - `PokemonApi/Controllers/PokemonsController.cs`
- Nettoyage des templates :
  - Suppression de `PokemonData/Class1.cs`
  - Suppression de `PokemonApi/WeatherForecast.cs`
  - Suppression de `PokemonApi/Controllers/WeatherForecastController.cs`
- Migrations EF réalisées :
  - `InitialCreate` créée
  - base mise à jour avec `dotnet ef database update`
- Vérifications :
  - `dotnet build` OK
  - API démarrée et testée avec `curl` sur :
    - `GET /api/dresseurs`
    - `GET /api/pokemons`
  - Les données de seed sont bien présentes.

## Commandes utiles

Depuis `PokemonSolution/` :

```bash
dotnet build
dotnet run --project PokemonApi
```

Migrations :

```bash
dotnet ef migrations add NomMigration --project PokemonData --startup-project PokemonApi
dotnet ef database update --project PokemonData --startup-project PokemonApi
```

## Publication GitHub

- Dépôt Git initialisé localement.
- Commit initial créé, puis nettoyage des artefacts (`bin/`, `obj/`, fichiers SQLite temporaires) avec `.gitignore`.
- Push réalisé vers un dépôt GitHub public.
- Nom demandé : `pokec#`
- Nom créé par GitHub : `pokec-` (le caractère `#` est interdit dans les noms de repository).
- URL du dépôt : https://github.com/AVTAVANTTOUT2/pokec-

