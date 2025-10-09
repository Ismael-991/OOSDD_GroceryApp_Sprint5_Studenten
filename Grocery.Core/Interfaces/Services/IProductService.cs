using Grocery.Core.Models;

namespace Grocery.Core.Interfaces
{
    public interface IProductService
    {
        public List<Product> GetAll();

        public Product Add(Product item);

        public Product? Delete(Product item);

        public Product? Get(int id);

        public Product? Update(Product item);
        /// <summary>
        /// Haalt een product op op basis van ID.
        /// </summary>
        /// <param name="id">Het ID van het product.</param>
        /// <returns>Het gevonden Product of null.</returns>
        Task<Product?> GetProductByIdAsync(int id);
    }
}
