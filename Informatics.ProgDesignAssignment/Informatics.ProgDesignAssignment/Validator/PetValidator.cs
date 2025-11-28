using System.Text.RegularExpressions;
using Informatics.ProgDesignAssignment.Models;

namespace Informatics.ProgDesignAssignment.Validators;

public static class PetValidator
{
    public static bool ValidatePetData(Pet pet, out string errorMessage)
    {
        var errors = new List<string>();

        if (pet == null)
            errors.Add("Pet data is missing.");

        if (string.IsNullOrWhiteSpace(pet?.Name) || !Regex.IsMatch(pet.Name, @"^[a-zA-Z]+$"))
            errors.Add("Pet name may only contain letters and may not be empty.");

        if (string.IsNullOrWhiteSpace(pet?.Number) || !Regex.IsMatch(pet.Number, @"^P\d{3}$"))
            errors.Add("PetNo must follow pattern 'P000' (eg. P123).");

        if (errors.Any())
        {
            errorMessage = string.Join("\n", errors);
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}


