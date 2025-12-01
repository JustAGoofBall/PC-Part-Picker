using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PC_Part_Picker.Models
{
    public class Part
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }

        // Matches your migration: nullable FK
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property for Builds that include this Part.
        // Added to satisfy references in ApplicationDbContext and enable relationship mapping.
        public ICollection<Build>? Builds { get; set; } = new List<Build>();
    }
}
