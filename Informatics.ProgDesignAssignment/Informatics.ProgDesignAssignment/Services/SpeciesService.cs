using Informatics.ProgDesignAssignment.Contexts;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace Informatics.ProgDesignAssignment.Services;

public class SpeciesService : ISpeciesService
{

    private readonly VeterinaryClinicContext _context;

    public SpeciesService(VeterinaryClinicContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Species>> GetSpeciesAsync()
    {
        return await _context.Species
            .AsNoTracking()
            .Include(s => s.Pets)
            .ToListAsync();
    }

    public async Task<Species?> GetSpeciesByIdAsync(int id)
    {
        return await _context.Species
            .AsNoTracking()
            .Include(s => s.Pets)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Species?> GetSpeciesByNameAsync(string name)
    {
        return await _context.Species
            .AsNoTracking()
            .Include(s => s.Pets)
            .FirstOrDefaultAsync(s => s.Name == name);
    }

    public async Task<Species> SaveSpeciesAsync(Species species)
    {
        if (species == null)
            throw new ArgumentNullException(nameof(species));

        try
        {
            var existingSpecies = await _context.Species.FindAsync(species.Id);

            if (existingSpecies != null)
            {
                _context.Entry(existingSpecies).CurrentValues.SetValues(species);
            }
            else
            {
                await _context.Species.AddAsync(species);
            }

            await _context.SaveChangesAsync();
            return species;
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Error saving species.", ex);
        }
    }


    public async Task<bool> DeleteSpeciesByIdAsync(int id)
    {
        var species = await _context.Species.FindAsync(id);
        if (species == null)
            return false;

        try
        {
            _context.Species.Remove(species);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Error deleting species.", ex);
        }
    }

    public async Task<bool> DeleteSpeciesByNameAsync(string name)
    {
        var species = await _context.Species.FirstOrDefaultAsync(s => s.Name == name);
        if (species == null)
            return false;

        try
        {
            _context.Species.Remove(species);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Error deleting species.", ex);
        }
    }

    public async Task<bool> AddSpeciesAsync(Species species)
    {
        if (species == null)
            throw new ArgumentNullException(nameof(species), "The specie can't be null.");

        try
        {
            if (species.Id > 0)
            {
                _context.Species.Update(species);
            }
            else
            {
                await _context.Species.AddAsync(species);
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("A database error occured.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An unknown error occured.", ex);
        }
    }

}