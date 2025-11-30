using System.Collections.Generic;

namespace NoSqlLab
{
    public class Review
    {
        public int ProductId { get; set; }
        public string UserEmail { get; set; }
        public int Rating { get; set; }
        public string Text { get; set; }
    }

    public interface IReviewStorageStrategy
    {
        void AddReview(Review review);
        List<Review> GetReviewsForProduct(int productId);
    }

    public class SqlReviewStorageStrategy : IReviewStorageStrategy
    {
        public void AddReview(Review review) { }

        public List<Review> GetReviewsForProduct(int productId)
        {
            return new List<Review>();
        }
    }

    public class NoSqlReviewStorageStrategy : IReviewStorageStrategy
    {
        public void AddReview(Review review) { }

        public List<Review> GetReviewsForProduct(int productId)
        {
            return new List<Review>();
        }
    }

    public class ReviewService
    {
        private readonly IReviewStorageStrategy _strategy;

        public ReviewService(IReviewStorageStrategy strategy)
        {
            _strategy = strategy;
        }

        public void AddReview(Review review)
        {
            _strategy.AddReview(review);
        }

        public List<Review> GetReviews(int productId)
        {
            return _strategy.GetReviewsForProduct(productId);
        }
    }
}
