namespace PokemonData.Models;

/// <summary>
/// Un Pokémon appartenant à un dresseur.
/// </summary>
public class Pokemon
{
    /// <summary>Identifiant unique.</summary>
    public int Id { get; set; }

    /// <summary>Nom du pokémon (ex: Pikachu).</summary>
    public required string Nom { get; set; }

    /// <summary>Type élémentaire (ex: Électrik, Feu, Eau…).</summary>
    public required string Type { get; set; }

    /// <summary>Niveau du pokémon (1-100).</summary>
    public int Niveau { get; set; } = 1;

    /// <summary>Clé étrangère vers le dresseur.</summary>
    public int DresseurId { get; set; }

    /// <summary>Référence de navigation vers le dresseur.</summary>
    public Dresseur Dresseur { get; set; } = null!;
}
