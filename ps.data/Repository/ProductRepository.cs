using Microsoft.EntityFrameworkCore;
using ps.data.IRepository;
using ps.data.Models;

namespace ps.data.Repository
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        private readonly PowerStarContext context;

        public ProductRepository(PowerStarContext context) : base(context) 
        {
            this.context = context;
        }

        /// <summary>
        /// Adds a list of entities to the database.
        /// </summary>
        /// <param name="items">The list of products to add.</param>
        /// <returns>
        /// List of products that were added.
        /// </returns>
        public async Task<List<Product>> AddList(List<Product> items)
        {
            if (items == null || items.Count == 0)
                return new List<Product>();
         
            await context.Products.AddRangeAsync(items);       
            await context.SaveChangesAsync();

            return items;
        }

        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        /// <returns>
        /// A list containing all products where IsActive is true.
        /// </returns>
        public async Task<List<Product>> GetActives()
        {
            return await _context.Products
                                 .Where(p => p.IsActive)
                                 .OrderBy(p => Guid.NewGuid())
                                 .Take(10)
                                 .ToListAsync();
        }

        /// <summary>
        /// Deletes all products from the database.
        /// </summary>
        /// <returns>
        /// True if the operation succeeds, otherwise false.
        /// </returns>
        public async Task<bool> DeleteAll()
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                _context.Products.RemoveRange(products);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
