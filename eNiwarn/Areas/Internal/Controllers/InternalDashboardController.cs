using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Infrastructure.Interface.Internal;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class InternalDashboardController : InternalBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IUnitOfinternal _internal;
        public InternalDashboardController(IUnitOfinternal iunternal)
        {
            _internal = iunternal;

        }
        //public ActionResult ValidateUser()
        //{
        //    var data = HttpContext.Session.GetString("SessionInternalUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
        //        if (UserId == null)
        //        {
        //            return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //        }
        //        return View();
        //    }
        //    else
        //    {
        //        return RedirectToAction("InternalDashboard", "Login", new { Areas = "" });
        //    }
        //}

        public IActionResult Index()
        {
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            //var Data = HttpContext.Session.GetInt32("UserId");    
            //  ViewDataSample(Convert.ToInt32(UserId));
            return View();
        }
        //public void ViewDataSample(int UserId)
        //{
        //    Users vMUsers = new Users();
        //    vMUsers = _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(UserId));


        //    ViewData["UserData"] = new Users
        //    {
        //        UserID = vMUsers.UserID,
        //        Email = vMUsers.Email,
        //        Mobile = vMUsers.Mobile,
        //        PANCardNo = vMUsers.PANCardNo,
        //        FirstName = vMUsers.FirstName,
        //        LastName = vMUsers.LastName,
        //        LastLogin = vMUsers.LastLogin,
        //        isActive = vMUsers.isActive

        //    };
        //}
    }
}
