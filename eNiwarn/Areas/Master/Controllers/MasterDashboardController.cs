using Microsoft.AspNetCore.Mvc;

namespace eNiwarn.Areas.Master.Controllers
{
    public class MasterDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
