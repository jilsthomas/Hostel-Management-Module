using System.ComponentModel.DataAnnotations;

namespace HModule.Models
{
    public class Designation
    {
        [Key]
        [StringLength(50, ErrorMessage = "Designation name cannot exceed 50 characters.")]
        public string Name { get; set; } = null!;

        public decimal SlabAmount { get; set; }

        public bool IsAboveManager { get; set; }
    }
}