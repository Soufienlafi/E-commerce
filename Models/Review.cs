using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TP2.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Note (1-5)")]
        public int Rating { get; set; }

        [StringLength(1000)]
        [Display(Name = "Commentaire")]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
