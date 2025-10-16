using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using ps.data.Models;
using ps.data.ViewModels;
using ps.domain.Filters;
using ps.domain.Helpers;
using ps.domain.IManager;
using ps.domain.Responses;

namespace ps.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultController : BaseController<ResultViewModel, Result, ResultFilter>
    {
        public IResultManager _manager;
        private readonly ILogger<ProductController> _logger;

        public ResultController(IResultManager manager, ILogger<ProductController> logger) : base(manager)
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
        public override IActionResult Add([FromBody] ResultViewModel state) => base.Add(state);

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
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ResultFilter entityFilter)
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
        public override IActionResult Update(int id, [FromBody] ResultViewModel state) => base.Update(id, state);

        /// <summary>
        /// Retrieves top results.
        /// </summary>
        /// <param name="numberOfPlayers">Number of top results.</param>
        /// <returns>
        /// A list of results.
        /// </returns>      
        [HttpGet("top")]
        public async Task<IActionResult> GetTopPlayers(int numberOfPlayers = 10)
        {
            try
            {
                List<Result> results = await _manager.GetTopPlayers();

                GenericResponse<List<Result>> response = new GenericResponse<List<Result>>
                {
                    Data = results
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                //GenericErrorResponse errorResponse = new GenericErrorResponse
                //{
                //    ErrorMessage = ""
                //};

                return BadRequest(new GenericErrorResponse());
            }
        }
    }
}
