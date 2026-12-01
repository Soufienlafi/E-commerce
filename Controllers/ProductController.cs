using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using TP2.Models.Repositories;
using TP2.Models.ViewModels;

namespace TP_Product.Controllers

{
  
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        readonly IProductRepository ProductRepository;
        readonly ICategorieRepository CategRepository;
        private readonly IWebHostEnvironment hostingEnvironment;
        private readonly IReviewRepository ReviewRepository;

        public ProductController(IProductRepository ProdRepository, ICategorieRepository categRepository,
        IWebHostEnvironment hostingEnvironment, IReviewRepository reviewRepository)
        {
            ProductRepository = ProdRepository;
            CategRepository = categRepository;
            this.hostingEnvironment = hostingEnvironment;
            ReviewRepository = reviewRepository;
        }
        // GET: ProductController
        [AllowAnonymous]
        public IActionResult Index(int? categoryId, int page = 1)
        {
            int pageSize = 4; // Nombre de produits par page
            var categories = CategRepository.GetAll();
            // Passer les catégories à la vue
            ViewData["Categories"] = categories;
            // Récupérer les produits en fonction de categoryId, s'il est spécifié
            IQueryable<Product> productsQuery = ProductRepository.GetAllProducts();
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }
            // Pagination
            var totalProducts = productsQuery.Count();
            var products = productsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CategoryId = categoryId; // Passer categoryId à la vue
            return View(products);
        }

        // GET: ProductController/Details/5
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            var product = ProductRepository.GetById(id);

            if (product == null)
                return NotFound();

            var reviews = ReviewRepository.GetByProductId(id);
            double avg   = ReviewRepository.GetAverageRating(id);

            var viewModel = new ProductDetailsViewModel
            {
                Product       = product,
                Reviews       = reviews.ToList(),
                AverageRating = avg,
                NewReview     = new ReviewFormViewModel { ProductId = id }
            };

            return View(viewModel);
        }

        public ActionResult Create()
        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            ViewBag.CategoryId = new SelectList(
                categories,
                "CategoryId",
                "CategoryName"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateViewModel model)
        {
            ModelState.Remove("Category");
            ModelState.Remove("Image");

            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(
                    CategRepository.GetAll(),
                    "CategoryId",
                    "CategoryName",
                    model.CategoryId
                );

                return View(model);
            }

            Product product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                QteStock = model.QteStock,
                CategoryId = model.CategoryId,
                Image = ProcessUploadedFile(model.ImagePath)
            };

            ProductRepository.Add(product);

            return RedirectToAction(nameof(Index));
        }


        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)

        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            ViewBag.CategoryId = new SelectList(categories,
            "CategoryId"
            ,
            "CategoryName");

            Product product = ProductRepository.GetById(id);
            EditViewModel productEditViewModel = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image
            };
            return View(productEditViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditViewModel model)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImagePath");

            if (ModelState.IsValid)
            {
                Product product = ProductRepository.GetById(model.ProductId);

                if (product == null)
                    return NotFound();

                product.Name = model.Name;
                product.Price = model.Price;
                product.QteStock = model.QteStock;
                product.CategoryId = model.CategoryId;

                // Only replace the image if the user selected a new one
                if (model.ImagePath != null)
                {
                    if (model.ExistingImagePath != null)
                    {
                        string filePath = Path.Combine(
                            hostingEnvironment.WebRootPath,
                            "images",
                            model.ExistingImagePath
                        );

                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }

                    product.Image = ProcessUploadedFile(model.ImagePath);
                }

                Product updatedProduct = ProductRepository.Update(product);

                if (updatedProduct != null)
                    return RedirectToAction(nameof(Index));

                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(
                CategRepository.GetAll(),
                "CategoryId",
                "CategoryName",
                model.CategoryId
            );

            return View(model);
        }


        [NonAction]
        private string ProcessUploadedFile(IFormFile image)
        {
            if (image == null)
                return null;

            string uploadsFolder = Path.Combine(
                hostingEnvironment.WebRootPath,
                "images"
            );

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName =
                Guid.NewGuid().ToString() + "_" +
                Path.GetFileName(image.FileName);

            string filePath = Path.Combine(
                uploadsFolder,
                uniqueFileName
            );

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(fileStream);
            }

            return uniqueFileName;
        }



        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            var Product = ProductRepository.GetById(id);

            if (Product == null)
                return NotFound();

            return View(Product);
        }

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var Product = ProductRepository.GetById(id);

            if (Product == null)
                return NotFound();

            ProductRepository.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        // Search products by name
        public ActionResult Search(string name)
        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            var Products = ProductRepository.FindByName(name);

            return View("Index", Products);
        }

        // Get products by category
        public ActionResult ByCategory(int? categId)
        {
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;
            var Products = ProductRepository.GetProductsByCategID(categId);

            return View("Index", Products);
        }
    }
}
