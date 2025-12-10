using eNiwarn.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace eNiwarn.Areas.Admin.Controllers
{
    public class DashboardController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DualList()
        {
            // Data to pass to the view
            var dataArray1 = new List<object>
            {
                new { city = "Beijing", value = 132 },
                new { city = "Shanghai", value = 422 },
                new { city = "Chengdu", value = 232 },
                new { city = "Wuhan", value = 765 },
                new { city = "Tianjin", value = 876 },
                new { city = "Guangzhou", value = 453 },
                new { city = "Hongkong", value = 125 }
            };

            // Pass the data to the view using ViewData
            ViewData["CityData"] = dataArray1;

            return View();
        }
    }
}
