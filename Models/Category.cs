using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PC_Part_Picker.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Back-reference for EF
        public ICollection<Part> Parts { get; set; } = new List<Part>();
    }
}
