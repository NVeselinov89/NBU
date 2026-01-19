using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace petstagram.Models
{
    public enum PetType
    {
        Dog,
        Cat,
        Parrot,
        Unknown
    }

    public class Pet
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Slug { get; set; }

        public PetType Type { get; set; } = PetType.Unknown;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public int Age { get; set; } = 0;

        public string Description { get; set; }

        [MaxLength(500)]
        public string ImageUrl { get; set; }

        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}