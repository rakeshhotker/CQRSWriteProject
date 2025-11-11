using CQRS.Query;
using Microsoft.AspNetCore.Mvc;
namespace CQRS.Controllers
{


    [ApiController]
    [Route("api/products")]
    public class ProductQueriesController : ControllerBase
    {
        private readonly GetProductByIdHandler _getProductByIdHandler;

        public ProductQueriesController(GetProductByIdHandler getProductByIdHandler)
        {
            _getProductByIdHandler = getProductByIdHandler;
        }

        [HttpGet("{id:guid}", Name = "GetProductById")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var result = await _getProductByIdHandler.Handle(id);

            if (result is null)
                return NotFound();

            return Ok(result);
        }
    }

}