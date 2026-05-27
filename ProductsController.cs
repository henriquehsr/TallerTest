using Microsoft.AspNetCore.Mvc;

namespace TechTallerTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [ServiceFilter(typeof(ApiKeyAuthFilter))]
    public class ProductsController : ControllerBase
    {
        private readonly DataBaseProduct _dataBaseProduct;

        public ProductsController(DataBaseProduct dataBaseProduct)
        {
            _dataBaseProduct = dataBaseProduct;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_dataBaseProduct.GetProducts());
        }
    }
}
