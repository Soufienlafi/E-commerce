using TP2.Models;
using System.ComponentModel.DataAnnotations;

namespace TP2.Models.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double AverageRating { get; set; }
        public ReviewFormViewModel NewReview { get; set; } = new ReviewFormViewModel();
    }

    public class ReviewFormViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner une note.")]
        [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
        [Display(Name = "Note")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Le commentaire ne peut pas dépasser 1000 caractères.")]
        [Display(Name = "Commentaire")]
        public string Comment { get; set; }
    }
}
