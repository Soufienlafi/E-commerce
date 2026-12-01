using Microsoft.EntityFrameworkCore;

namespace TP2.Models.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        readonly AppDbContext context;

        public ReviewRepository(AppDbContext context)
        {
            this.context = context;
        }

        public IList<Review> GetByProductId(int productId)
        {
            return context.Reviews
                .Include(r => r.User)
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public Review GetById(int id)
        {
            return context.Reviews.Find(id);
        }

        public void Add(Review review)
        {
            context.Reviews.Add(review);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            Review review = context.Reviews.Find(id);
            if (review != null)
            {
                context.Reviews.Remove(review);
                context.SaveChanges();
            }
        }

        public double GetAverageRating(int productId)
        {
            var ratings = context.Reviews
                .Where(r => r.ProductId == productId)
                .Select(r => r.Rating)
                .ToList();

            return ratings.Count > 0 ? ratings.Average() : 0;
        }
    }
}
