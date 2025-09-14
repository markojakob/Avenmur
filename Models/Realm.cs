using System.ComponentModel.DataAnnotations;

namespace Avenmur.Models
{
    public class Realm
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

        public List<Faction> Factions { get; set; } = new List<Faction>();
    }
}
