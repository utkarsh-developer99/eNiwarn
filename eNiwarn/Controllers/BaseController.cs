using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace eNiwarn.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Check session and redirect if necessary
            var sessionUser = HttpContext.Session.GetString("SessionUser");
            if (string.IsNullOrEmpty(sessionUser))
            {
                // Redirect to login or another action when session is expired or not set
                // TempData["Return_Warning"] = "Your session has expired. Please log in again.";
                TempData["Return_Warning"] = "Your session has expired. Please log in again.";
                context.Result = RedirectToAction("Website", "Home", new { area = "" });
            }
            else
            {
                var SessionUser = JsonConvert.DeserializeObject<Users>(sessionUser);
                ViewData["UserData"] = SessionUser;
                HttpContext.Session.SetString("ExtUserID", Convert.ToString(SessionUser.UserID));
            }

            base.OnActionExecuting(context);
        }
    }
}