using System.ComponentModel.DataAnnotations;

namespace Avenmur.Models
{
    public class Species
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        
        public List<Character>? Characters { get; set; } = new List<Character>();
    }
}
