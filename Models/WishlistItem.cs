using System;

namespace PC_Part_Picker.Models
{
    public sealed class WishlistItem
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int PartId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public Part? Part { get; set; }
    }
}
