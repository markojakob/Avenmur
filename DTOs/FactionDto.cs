using System.ComponentModel.DataAnnotations;
using Avenmur.Models;

namespace Avenmur.DTOs
{
    public class FactionDto
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string AlignmentName { get; set; }

        public List<Character> Characters { get; set; } = new List<Character>();
    }
}
