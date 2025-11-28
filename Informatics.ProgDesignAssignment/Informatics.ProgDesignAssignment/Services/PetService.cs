using Informatics.ProgDesignAssignment.Contexts;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Informatics.ProgDesignAssignment.Services;

public class PetService : IPetService
{
    private readonly VeterinaryClinicContext _context;

    public PetService(VeterinaryClinicContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Pet>> GetPetsAsync()
    {
        return await _context.Pets
            .AsNoTracking()
            .Include(p => p.Species)
            .ToListAsync();
    }

    public async Task<Pet?> GetPetByIdAsync(int id)
    {
        return await _context.Pets
            .AsNoTracking()
            .Include(p => p.Species)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Pet?> GetPetByNoAsync(string petNo)
    {
        return await _context.Pets
            .AsNoTracking()
            .Include(p => p.Species)
            .FirstOrDefaultAsync(p => p.Number == petNo);
    }

    public async Task<Pet> SavePetAsync(Pet pet)
    {
        if (pet == null)
            throw new ArgumentNullException(nameof(pet));

        try
        {
            if (pet.Species != null)
                pet.SpeciesId = pet.Species.Id;

            pet.Species = null;
            var trackedEntity = _context.Pets.Local.FirstOrDefault(p => p.Id == pet.Id);

            if (trackedEntity != null)
            {
                _context.Entry(trackedEntity).CurrentValues.SetValues(pet);
            }
            else
            {
                if (pet.Id > 0)
                {
                    _context.Attach(pet).State = EntityState.Modified;
                }
                else
                {
                    await _context.Pets.AddAsync(pet);
                }
            }

            await _context.SaveChangesAsync();
            return pet;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error saving pet", ex);
        }
    }


    public async Task<bool> DeletePetByIdAsync(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
            return false;

        try
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error deleting pet", ex);
        }
    }

    public async Task<bool> DeletePetByNoAsync(string petNo)
    {
        var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Number == petNo);
        if (pet == null)
            return false;


        try
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error deleting pet", ex);
        }

    }

    public async Task<bool> AddPetAsync(Pet pet)
    {
        try
        {
            var existingSpecies = await _context.Species.FirstOrDefaultAsync(s => s.Id == pet.Species.Id);

            if (existingSpecies != null)
            {
                pet.Species = existingSpecies;
            }

            pet.SpeciesId = pet.Species.Id;

            if (pet.Id > 0)
            {
                _context.Pets.Update(pet);
            }
            else
            {
                await _context.Pets.AddAsync(pet);
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Something went wrong.", ex);
        }
    }

}

