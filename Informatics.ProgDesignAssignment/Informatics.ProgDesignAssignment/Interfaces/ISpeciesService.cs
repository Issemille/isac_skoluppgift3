using Informatics.ProgDesignAssignment.Models;

namespace Informatics.ProgDesignAssignment.Interfaces
{
    public interface ISpeciesService
    {
        Task<IEnumerable<Species>> GetSpeciesAsync();
        Task<Species?> GetSpeciesByIdAsync(int id);
        Task<Species?> GetSpeciesByNameAsync(string speciesName);
        Task<Species> SaveSpeciesAsync(Species species);
        Task<bool> DeleteSpeciesByIdAsync(int id);
        Task<bool> DeleteSpeciesByNameAsync(string speciesName);
        Task<bool> AddSpeciesAsync(Species species);
    }
}
