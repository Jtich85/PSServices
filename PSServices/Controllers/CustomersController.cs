using Microsoft.AspNetCore.Mvc;
using ps.data.Models;
using ps.data.ViewModels;
using ps.domain.Filters;
using ps.domain.Helpers;
using ps.domain.IManager;
using ps.domain.Manager;

namespace ps.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerManager _manager;

        public CustomersController(PowerStarContext context)
        {
            _manager = new CustomerManager(context);
        }

        [HttpPost]
        public IActionResult Add(CustomerViewModel customer)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Add(customer);

                result.Success = 1;
                result.Detail = new { Message = "El registro se creó exitosamente!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }

            return Ok(result);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Delete(id);

                result.Success = 1;
                result.Detail = new { Message = "El registro fue eliminado!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }

            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string name)
        {
            var result = new JsonMessageResult();

            try
            {
                result.Success = 1;
                result.Detail = new { Models = _manager.GetAll(name) };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message.ToString() };
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = new JsonMessageResult();

            try
            {
                result.Success = 1;
                result.Detail = new { Model = _manager.GetById(id) };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }

            return Ok(result);
        }

        [HttpPatch]
        public IActionResult Update(int id, CustomerViewModel customer)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Update(id, customer);

                result.Success = 1;
                result.Detail = new { Message = "El registro fue actualizado!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }

            return Ok(result);
        }
    }
}
