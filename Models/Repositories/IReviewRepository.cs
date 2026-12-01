namespace TP2.Models.Repositories
{
    public interface IReviewRepository
    {
        IList<Review> GetByProductId(int productId);
        void Add(Review review);
        Review GetById(int id);
        void Delete(int id);
        double GetAverageRating(int productId);
    }
}
