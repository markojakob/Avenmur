using System.ComponentModel.DataAnnotations;

namespace Avenmur.Models
{
    public class Alignment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

    }
}
