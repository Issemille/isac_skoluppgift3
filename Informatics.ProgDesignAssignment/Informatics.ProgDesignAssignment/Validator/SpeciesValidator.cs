using System.Text.RegularExpressions;
using Informatics.ProgDesignAssignment.Models;

namespace Informatics.ProgDesignAssignment.Validators;

public static class SpeciesValidator
{
    public static bool ValidateSpeciesData(Species species, out string errorMessage)
    {
        var errors = new List<string>();

        if (species == null)
        {
            errorMessage = "Species-data saknas.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(species.Name) || !Regex.IsMatch(species.Name, @"^[A-Za-z]+$"))
        {
            errors.Add("Artens namn får endast innehålla bokstäver och får inte vara tomt.");
        }


        if (errors.Any())
        {
            errorMessage = string.Join("\n", errors);
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}


