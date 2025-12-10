using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace eNiwarn.Controllers
{
    public class InternalBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Check session and redirect if necessary

            var sessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");

            if (string.IsNullOrEmpty(sessionInternalUser))
            {
                TempData["Return_Warning"] = "Your session has expired. Please log in again.";
                context.Result = RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
            }
            else
            {
                var internalUser = JsonConvert.DeserializeObject<Users_Internal>(sessionInternalUser);
                HttpContext.Session.SetString("InternalUserId", internalUser.UserID.ToString());                
            } 
            base.OnActionExecuting(context);
        }

    }
}
