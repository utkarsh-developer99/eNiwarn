using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;


namespace eNiwarn.Controllers
{
    public class BaseCommonController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Check for internal user session
            var sessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");

            if (string.IsNullOrEmpty(sessionInternalUser))
            {
                // Check for external user session
                var sessionUser = HttpContext.Session.GetString("SessionUser");
                if (string.IsNullOrEmpty(sessionUser))
                {
                    // Redirect to login or another action when session is expired or not set
                    TempData["Return_Warning"] = "Your session has expired. Please log in again.";
                    context.Result = RedirectToAction("Login_InternalUser", "Login", new { area = "" });
                }
                else
                {
                    var sessionUserObj = JsonConvert.DeserializeObject<Users>(sessionUser);
                    ViewData["UserData"] = sessionUserObj;
                    HttpContext.Session.SetString("ExtUserID", Convert.ToString(sessionUserObj.UserID));
                }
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
