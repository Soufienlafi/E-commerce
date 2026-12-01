using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP2.Models;
using TP2.Models.Repositories;
using TP2.Models.ViewModels;

namespace TP2.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public ReviewController(IReviewRepository reviewRepository,
                                IProductRepository productRepository,
                                UserManager<IdentityUser> userManager)
        {
            _reviewRepository = reviewRepository;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Add(int? productId)
        {
            if (productId.HasValue)
                return RedirectToAction("Details", "Product", new { id = productId.Value });

            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([Bind(Prefix = "NewReview")] ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return ReturnDetailsViewWithErrors(model);
            }

            var product = _productRepository.GetById(model.ProductId);
            if (product == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            var review = new Review
            {
                ProductId = model.ProductId,
                UserId    = user.Id,
                Rating    = model.Rating,
                Comment   = model.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _reviewRepository.Add(review);

            TempData["ReviewSuccess"] = "Votre avis a été ajouté avec succès !";
            return RedirectToAction("Details", "Product", new { id = model.ProductId });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = User.IsInRole("Admin");

            if (review.UserId != user.Id && !isAdmin)
                return Forbid();

            int productId = review.ProductId;
            _reviewRepository.Delete(id);

            TempData["ReviewSuccess"] = "Avis supprimé avec succès.";
            return RedirectToAction("Details", "Product", new { id = productId });
        }

        private IActionResult ReturnDetailsViewWithErrors(ReviewFormViewModel model)
        {
            var product = _productRepository.GetById(model.ProductId);
            if (product == null)
                return NotFound();

            var reviews = _reviewRepository.GetByProductId(model.ProductId);
            double avg   = _reviewRepository.GetAverageRating(model.ProductId);

            var viewModel = new ProductDetailsViewModel
            {
                Product       = product,
                Reviews       = reviews.ToList(),
                AverageRating = avg,
                NewReview     = model
            };

            return View("~/Views/Product/Details.cshtml", viewModel);
        }
    }
}
