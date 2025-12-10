using Microsoft.AspNetCore.Mvc;

namespace eNiwarn.Api
{
   // [ApiController]
    public class ApiController : Controller
    {
        public IActionResult Index()
        {
            return Ok();
        }
    }
}
