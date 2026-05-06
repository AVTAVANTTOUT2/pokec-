namespace PokemonData.Models;

/// <summary>
/// Un dresseur de Pokémon.
/// </summary>
public class Dresseur
{
    /// <summary>Identifiant unique.</summary>
    public int Id { get; set; }

    /// <summary>Nom du dresseur.</summary>
    public required string Nom { get; set; }

    /// <summary>Ville d'origine.</summary>
    public string? Ville { get; set; }

    /// <summary>Liste des pokémon du dresseur.</summary>
    public List<Pokemon> Pokemons { get; set; } = [];
}
