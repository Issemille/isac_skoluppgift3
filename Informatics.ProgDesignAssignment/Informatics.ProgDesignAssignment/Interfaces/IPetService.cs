using Informatics.ProgDesignAssignment.Models;

namespace Informatics.ProgDesignAssignment.Interfaces
{
    public interface IPetService
    {
        Task<IEnumerable<Pet>> GetPetsAsync();
        Task<Pet?> GetPetByIdAsync(int id);
        Task<Pet?> GetPetByNoAsync(string petNo);
        Task<Pet> SavePetAsync(Pet pet);
        Task<bool> DeletePetByIdAsync(int id);
        Task<bool> DeletePetByNoAsync(string petNo);
        Task<bool> AddPetAsync(Pet pet);    
    }
}
