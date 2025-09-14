using System.ComponentModel.DataAnnotations;

namespace Avenmur.Models
{
    public class Faction
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

        [Required]
        public Alignment Alignment { get; set; }

        public List<Character> Characters { get; set; } = new List<Character>();
    }
}
