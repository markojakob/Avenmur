using System.ComponentModel.DataAnnotations;

namespace Avenmur.Models
{
    public class Character
    {
        [Key]   
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public Species Species { get; set; }
        [Required]
        public Alignment Alignment { get; set; }

        public Faction? Faction { get; set; }
    }
}
