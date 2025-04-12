using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using ps.data.Models;
using ps.data.ViewModels;
using ps.domain.Filters;
using ps.domain.Helpers;
using ps.domain.IManager;

namespace ps.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseController<ProductViewModel, Product, ProductFilter>
    {
        public ProductsController(IProductManager manager) : base(manager) { }

        [HttpPost]
        public override IActionResult Add([FromBody] ProductViewModel state) => base.Add(state);

        [HttpDelete("{id}")]
        public override IActionResult Delete(int id) => base.Delete(id);

        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ProductFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        [HttpPatch("{id}")]
        public override IActionResult Update(int id, [FromBody] ProductViewModel state) => base.Update(id, state);
    }
}
