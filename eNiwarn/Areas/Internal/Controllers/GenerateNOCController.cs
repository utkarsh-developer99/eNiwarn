using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class GenerateNOCController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public GenerateNOCController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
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
        //        return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //    }
        //}
        public IActionResult GenerateNOCIndex(string ActionId)
        {
            try
            {
                if (ActionId == null)
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Application Come in Approval Stage";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Application Forward at Approval Stage";
                }
                else if (ActionId == "2")
                {
                    ActionName = "Application Return at Approval Stage";
                }
                else if (ActionId == "3")
                {
                    ActionName = "Application Approval Stage";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Application Reject at Approval Stage";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Application Raise Query at Approval Stage";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "APPROVALSTAGE";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);
                //ViewData["BindGridForEO"] = Data.Result; 
                return View(Data.Result);
            }
            catch (Exception Ex)
            {

                throw;
            }
        }
    }
}
