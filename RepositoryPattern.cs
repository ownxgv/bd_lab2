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

    public interface IReviewRepository
    {
        void Save(Review review);
        List<Review> GetByProductId(int productId);
    }

    public class SqlReviewRepository : IReviewRepository
    {
        public void Save(Review review) { }

        public List<Review> GetByProductId(int productId)
        {
            return new List<Review>();
        }
    }

    public class NoSqlReviewRepository : IReviewRepository
    {
        public void Save(Review review) { }

        public List<Review> GetByProductId(int productId)
        {
            return new List<Review>();
        }
    }

    public class ReviewManager
    {
        private readonly IReviewRepository _repository;

        public ReviewManager(IReviewRepository repository)
        {
            _repository = repository;
        }

        public void Add(Review review)
        {
            _repository.Save(review);
        }

        public List<Review> Load(int productId)
        {
            return _repository.GetByProductId(productId);
        }
    }
}
