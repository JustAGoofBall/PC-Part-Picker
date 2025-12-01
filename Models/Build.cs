using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace PC_Part_Picker.Models
{
    public class Build
    {
        public int Id { get; set; }

        // Friendly name for the build
        public string Name { get; set; } = string.Empty;

        // Optional description
        public string? Description { get; set; }

        // Navigation to parts included in the build
        public ICollection<Part> Parts { get; set; } = new List<Part>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Not mapped: computed from navigation property
        [NotMapped]
        public decimal TotalPrice => Parts?.Sum(p => p.Price ?? 0m) ?? 0m;

        // Not mapped: convenience list of part IDs for the view
        [NotMapped]
        public IEnumerable<int> PartIds => Parts?.Select(p => p.Id) ?? Enumerable.Empty<int>();
    }
}
