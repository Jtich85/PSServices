using ps.data.Models;

namespace ps.data.IRepository
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        /// <summary>
        /// Adds a list of entities to the database.
        /// </summary>
        /// <param name="items">The list of products to add.</param>
        /// <returns>
        /// List of products that were added.
        /// </returns>
        Task<List<Product>> AddList(List<Product> items);

        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        /// <returns>
        /// A list containing all products where IsActive is true.
        /// </returns>
        Task<List<Product>> GetActives();

        /// <summary>
        /// Deletes all products from the database.
        /// </summary>
        /// <returns>
        /// True if the operation succeeds, otherwise false.
        /// </returns>
       Task<bool> DeleteAll();
    }
}
