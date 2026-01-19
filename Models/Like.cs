using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace petstagram.Models
{
    public class Like
    {
        [Key]
        public int Id { get; set; }

        public int? PetId { get; set; }

        [ForeignKey("PetId")]
        public virtual Pet Pet { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}