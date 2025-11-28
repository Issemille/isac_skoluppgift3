using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.ProgDesignAssignment.Models;

[Table("Pet")]
public class Pet
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("PetID")]
    public int Id { get; set; }  

    [Column("PetNo")]
    [MaxLength(10)]
    public string Number { get; set; }  

    [Column("PetName")]
    [MaxLength(50)]
    public string Name { get; set; } 

    [Column("PetBirthDate")]
    public DateTime BirthDate { get; set; } 

    [Column("SpeciesID")]
    [MaxLength(50)]
    [ForeignKey("Species")]
    public int? SpeciesId { get; set; } 

    public virtual Species Species { get; set; }
   
}



