using CQRS.Commands;
using CQRS.Models;
using Microsoft.AspNetCore.Mvc;
namespace CQRS.Controllers
{


    [ApiController]
    [Route("api/products")]
    public class ProductCommandsController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;

        public ProductCommandsController(CreateProductHandler createProductHandler)
        {
            _createProductHandler = createProductHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] List<CreateProductCommand> commands)
        {
            var list = new List<Guid>();
            foreach(var command in commands)
            {
                var id = await _createProductHandler.Handle(command);
                list.Add(id);
            }
            return Ok(list);
        }
    }

}