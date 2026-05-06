using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokemonData;
using PokemonData.Models;

namespace PokemonApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DresseursController : ControllerBase
{
    private readonly PokemonDbContext _context;

    public DresseursController(PokemonDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Dresseur>>> GetAll()
    {
        return await _context.Dresseurs
            .Include(d => d.Pokemons)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Dresseur>> GetById(int id)
    {
        var dresseur = await _context.Dresseurs
            .Include(d => d.Pokemons)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dresseur is null)
            return NotFound();

        return dresseur;
    }

    [HttpPost]
    public async Task<ActionResult<Dresseur>> Create(Dresseur dresseur)
    {
        _context.Dresseurs.Add(dresseur);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = dresseur.Id }, dresseur);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Dresseur dresseur)
    {
        if (id != dresseur.Id)
            return BadRequest("L'id de l'URL ne correspond pas à l'id du body.");

        _context.Entry(dresseur).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Dresseurs.AnyAsync(d => d.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dresseur = await _context.Dresseurs.FindAsync(id);

        if (dresseur is null)
            return NotFound();

        _context.Dresseurs.Remove(dresseur);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
