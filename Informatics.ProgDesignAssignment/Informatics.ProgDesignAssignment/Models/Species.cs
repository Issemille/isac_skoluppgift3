using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.ProgDesignAssignment.Models;

[Table("Species")]
public class Species
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("SpeciesID")]
    public int Id { get; set; }

    [Required]
    [Column("SpeciesName")]
    [MaxLength(100)]
    public String Name { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}

