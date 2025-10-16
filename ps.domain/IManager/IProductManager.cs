using ps.data.Models;
using ps.data.ViewModels;

namespace ps.domain.IManager
{
    public interface IProductManager : IBaseManager<ProductViewModel, Product>
    {
        /// <summary>
        /// Adds a list of entities to the database.
        /// </summary>
        /// <param name="items">The list of products to add.</param>
        /// <returns>
        /// List of products that were added.
        /// </returns>             
        Task<List<Product>> Store(string filePath);

        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        /// <returns>
        /// A list containing all products where IsActive is true.
        /// </returns>             
        Task<List<Product>> GetActives();   
    }
}

