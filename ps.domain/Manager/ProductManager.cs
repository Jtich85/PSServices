using ps.data.IRepository;
using ps.data.Models;
using ps.data.Repository;
using ps.data.ViewModels;
using ps.domain.Helpers;
using ps.domain.IManager;

namespace ps.domain.Manager
{
    /// <summary>
    //  Manager to acces Product entity
    //  </summary>
    public class ProductManager : BaseManager<ProductViewModel, Product>, IProductManager
    {
        private readonly IProductRepository _productRepository;
        private readonly ExcelService _excelService;

        public ProductManager(IProductRepository repository) : base(repository)
        {
            _productRepository = repository;
            _excelService = new ExcelService();
        }

        /// <summary>
        // Converts view model on entity       
        // <param name="viewModel"></param>
        // <returns>
        // Product
        // </returns>
        /// </summary>
        public override Product AddConverter(ProductViewModel viewModel)
        {
            return new Product()
            {
                Code = viewModel.Code,
                CategoryId = viewModel.CategoryId,
                IsCompound = viewModel.IsCompound,  
                UrlImage = viewModel.UrlImage,
                CreatedAt = viewModel.CreatedAt,
                UpdatedAt = viewModel.UpdatedAt,
                IsActive = true
            };
        }

        /// <summary>
        // Convert a collection of entity on view models collection      
        // <param name="entities"></param>
        // <returns>
        // List<Product>
        // </returns>
        /// </summary>
        public override List<ProductViewModel> CollectionConverter(List<Product> entities)
        {
            return entities.Select(e => new ProductViewModel
            {
                ProductId = e.ProductId,
                Code = e.Code,
                CategoryId = e.CategoryId,
                IsCompound = e.IsCompound,
                UrlImage = e.UrlImage,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                IsActive = e.IsActive
            }).ToList();
        }

        /// <summary>
        // Convert entity on view model       
        // <param name="entity"></param>
        // <returns>
        // ProductDto
        // </returns>
        /// </summary>
        public override ProductViewModel SingleConverter(Product entity)
        {
            return new ProductViewModel()
            {
                ProductId = entity.ProductId,
                Code = entity.Code,
                CategoryId = entity.CategoryId,
                IsCompound = entity.IsCompound,  
                UrlImage = entity.UrlImage,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                IsActive = entity.IsActive
            };
        }

        /// <summary>
        // Update properties values to entity
        // <param name="viewModel"></param>
        // <param name="entity"></param>
        // <returns>
        // Product
        // </returns>
        /// </summary>  
        public override Product UpdatedConverter(ProductViewModel viewModel, Product entity)
        {
            entity.Code = viewModel.Code;
            entity.CategoryId = viewModel.CategoryId;
            entity.IsCompound = viewModel.IsCompound;         
            entity.CreatedAt = viewModel.CreatedAt;
            entity.UpdatedAt = viewModel.UpdatedAt;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        /// <summary>
        /// Adds a list of entities to the database.
        /// </summary>
        /// <param name="items">The list of products to add.</param>
        /// <returns>
        /// List of products that were added.
        /// </returns>            
        public async Task<List<Product>> Store(string filePath)
        {
            List<string> productsData = await _excelService.Read(filePath);

            if (productsData == null || productsData.Count == 0)
                throw new InvalidOperationException("No products were found on file");

            List<string>? duplicateCodes = productsData
                .Select(p => p.Split(',')[0].Trim())
                .GroupBy(code => code)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateCodes.Any())
                throw new InvalidOperationException($"Duplicate product codes found: {string.Join(", ", duplicateCodes)}");

            bool isDeleteSuccesfully = await _productRepository.DeleteAll();

            if (!isDeleteSuccesfully)
                throw new InvalidOperationException("Error deleting existing products");

            List<Product> products = productsData.Select(product =>
            {
                string[] data = product.Split(',');

                string code = data[0];
                if (!int.TryParse(data[1], out int categoryId)) categoryId = 0;
                bool isCompound = (data.Length > 2 ? data[2] : "").Trim().ToUpper() == "VERDADERO";
                string urlImage = data.Length > 3 ? data[3] : "";

                return new Product
                {
                    ProductId = 0,
                    CategoryId = categoryId,
                    Code = code,
                    IsCompound = isCompound,
                    UrlImage = urlImage,                 
                };
            }).ToList();

            List<Product> response = await _productRepository.AddList(products);

            return response;
        }

        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        /// <returns>
        /// A list containing all products where IsActive is true.
        /// </returns>             
        public async Task<List<Product>> GetActives()
        {          
            List<Product> products = await _productRepository.GetActives();

            if (products == null || products.Count == 0)
                throw new InvalidOperationException("No products were found");

            return products;
        }
    }
}

