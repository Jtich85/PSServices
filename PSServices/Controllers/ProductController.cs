using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using ps.data.Models;
using ps.data.ViewModels;
using ps.domain.Filters;
using ps.domain.Helpers;
using ps.domain.IManager;
using ps.domain.Requests;
using ps.domain.Responses;

namespace ps.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController<ProductViewModel, Product, ProductFilter>
    {
        public IProductManager _manager;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductManager manager, ILogger<ProductController> logger) : base(manager)
        {
            _manager = manager;
            _logger = logger;
        }

        /// <summary>Adds the specified state.</summary>
        /// <param name="state">The state.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpPost]
        public override IActionResult Add([FromBody] ProductViewModel state) => base.Add(state);

        /// <summary>Deletes the specified identifier.</summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpDelete("{id}")]
        public override IActionResult Delete(int id) => base.Delete(id);

        /// <summary>Gets all.</summary>
        /// <param name="entityFilters">The entity filters.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ProductFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>Gets the by identifier.</summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        /// <summary>Updates the specified identifier.</summary>
        /// <param name="id">The identifier.</param>
        /// <param name="state">The state.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpPatch("{id}")]
        public override IActionResult Update(int id, [FromBody] ProductViewModel state) => base.Update(id, state);

        /// <summary>
        /// Adds a list of entities to the database.
        /// </summary>
        /// <param name="items">The list of products to add.</param>
        /// <returns>
        /// List of products that were added.
        /// </returns>
        [HttpPost("store")]
        public async Task<IActionResult> Store([FromBody] ProductsStoreRequests request)
        {
            try
            {
                var products = await _manager.Store(request.FilePath);

                var response = new GenericResponse<List<Product>>
                {
                    Data = products
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error to storage products from {Path}", request.FilePath);             

                return BadRequest(new GenericErrorResponse());
            }
        }

        ///// <summary>
        ///// Retrieves all active products.
        ///// </summary>
        ///// <returns>
        ///// A list containing all products where IsActive is true.
        ///// </returns>
        [HttpGet("actives")]
        public async Task<IActionResult> GetActives()
        {
            try
            {
                List<Product> products = await _manager.GetActives();

                GenericResponse<List<Product>> response = new GenericResponse<List<Product>>
                {
                    Data = products
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);           

                return BadRequest(new GenericErrorResponse());
            }
        }
    }
}
