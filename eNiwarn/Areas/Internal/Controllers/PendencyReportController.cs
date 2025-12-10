using Dapper;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Internal.ApplicationLife;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace eNiwarn.Areas.Internal.Controllers
{
	public class PendencyReportController : InternalBaseController
    {
		private readonly IUnitOfinternal _internal;
		private readonly IUnitOfWork _unitOfWork;
        private readonly IFormApplicationBasicDetails _formApplicationBasicDetails;

        public PendencyReportController(IUnitOfinternal unitOfinternal, IUnitOfWork unitOfWork, IFormApplicationBasicDetails formApplicationBasicDetails)
		{
			_internal = unitOfinternal;
			_unitOfWork = unitOfWork;
            _formApplicationBasicDetails = formApplicationBasicDetails;
		}

		public IActionResult PendencyReportDetails()
		{
			return View();
		}

        public async Task<IActionResult> PendencyReport()
        {
            try
            {
                //ValidateUser();
                var resultD = await _internal.orgDashboard.GetPendencyReport();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }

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

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> GetDetailsofficeStateDistrictWise(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int UserID, int StateCode, string Query, string Pending)
        {
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();
            ViewBag.Query = Query;
            ViewBag.UserId = UserID;
            ViewBag.AppType = ApplicationTypeCode;

            try
            {

                if (Pending == "pending")
                {
                    var result2 = await _formApplicationBasicDetails.PendingReportDetails(
                        FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                        DistrictCode, UserID, StateCode, Query);


                    if (result2.Item2 == 1)
                    {
                        TempData["ReturnValue"] = result2.Item2;
                        TempData["ReturnMessage"] = result2.Item3;
                        return View(result2.Item1);
                    }
                    else
                    {
                        TempData["ReturnValue"] = result2.Item2;
                        TempData["ReturnMessage"] = result2.Item3;
                        return View(dataList);
                    }
                }
                var result = await _formApplicationBasicDetails.Sp_Get_office_State_DistrictWiseDetails(
                    FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                    DistrictCode, StateCode, Query);

                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }
        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> GetOfficerDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query, string Pending,int RoleID)
        {
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();
            ViewBag.Query = Query;
            ViewBag.Role_Id = RoleID;
            ViewBag.OfficeId_ForB = OfficeId;

            try
            {
                var result = await _formApplicationBasicDetails.GetOfficerDetailsByOffice(
                FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                DistrictCode, StateCode, Query,RoleID);

                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }
		#region APPLICATION LIFE BY ANKUR(17-10-2024)
        [HttpPost]
        [HttpGet]
		public async Task<IActionResult> ApplicationLife(DateTime? FromDate,DateTime? ToDate,string ApplicationCode,int? WorkingDaysCount)
		{
			List<ApplicationLife> ListMH = new List<ApplicationLife>();
            DateTime currentDate = DateTime.Now;
			DateTime defaultFromDate = currentDate.AddDays(-100);
			DateTime effectiveFromDate = FromDate.HasValue ? FromDate.Value : defaultFromDate;
			DateTime effectiveToDate = ToDate.HasValue ? ToDate.Value : currentDate;
			try
			{
				Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
				string queryApplicationCode = string.IsNullOrWhiteSpace(ApplicationCode) ? null : ApplicationCode;             
				var result = await _internal.ApplicationLife.Sp_ApplicationLife(UserId, queryApplicationCode, effectiveFromDate, effectiveToDate, "GET_APPLICATION_LIFE", WorkingDaysCount);
				if (result.Item2 == 1)
				{
					return View(result.Item1);
				}
				else
				{
					TempData["Return_Warning"] = result.Item3;
					return View(ListMH);
				}
			}
			catch (Exception ex)
			{
				TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
				return View(ListMH);
			}
		}
		//[HttpPost]
		//public async Task<IActionResult> ApplicationLife(string ApplicationCode, DateTime FromDate, DateTime ToDate)
		//{
		//	List<ApplicationLife> ListMH = new List<ApplicationLife>();
		//	try
  //          { 
		//		Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
		//	    string Type = "APPLICATION_CODE";
		//		DateTime From = DateTime.Now;
		//		DateTime To = DateTime.Now;
		//		if (ApplicationCode == "" || ApplicationCode == null)
		//		{
		//			Type = "BETWEEN_DATE";
		//			From = Convert.ToDateTime(FromDate);
		//			To = Convert.ToDateTime(ToDate);
		//		}
  //              var result = await _internal.ApplicationLife.Sp_ApplicationLife(UserId,ApplicationCode, From, To, Type);
		//		if (result.Item2 == 1)
		//		{
		//			TempData["ReturnValue"] = result.Item2;
		//			TempData["ReturnMessage"] = result.Item3;
		//			return View(result.Item1);
		//		}
		//		else
		//		{
		//			TempData["Return_Error"] = result.Item3;
		//			return View(ListMH);
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
		//		return View(ListMH);
		//	}

		//}
		#endregion

	}
}
