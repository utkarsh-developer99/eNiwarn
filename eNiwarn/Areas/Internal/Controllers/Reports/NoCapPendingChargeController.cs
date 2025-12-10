using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Domain.Entities.Common;
using Microsoft.Exchange.WebServices.Data;
using NuGet.Packaging.Signing;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Internal.Report;
using eNiwarn.Infrastructure.Interface.PP;
namespace eNiwarn.Areas.Internal.Controllers.Reports
{
    public class NoCapPendingChargeController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public NoCapPendingChargeController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _internal = iunternal;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> NoCapPendingChargeVerificaction(int ApplicationPurposeCode, string FromDatePendingCharge, string ToDatePendingCharge, eNiwarn.Domain.Entities.Internal.Report.NOCAPPendingCharge office)
        {
            try
            {
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;

                int year = DateTime.Now.Year;
                DateTime firstDay = new DateTime(year, 1, 1);
                FromDate = (FromDatePendingCharge == null) ? firstDay : Convert.ToDateTime(FromDatePendingCharge);
                ToDate = (ToDatePendingCharge == null) ? DateTime.Now : Convert.ToDateTime(ToDatePendingCharge);

                string FDate = FromDate.ToString("yyyy-MM-dd 00:00:00");
                string TDtae = ToDate.ToString("yyyy-MM-dd 23:59:59");

                await GetAllTypeOfOffice();
                await GetAllAppTypeName();
                ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                var resultD = await _internal.nOCAPPendingCharge.SP_RPT_IN_PENDINGCHARGE_Count(ApplicationPurposeCode, FDate, TDtae, office.OfficeID, office.ApplicationTypeCode);
                ViewBag.NOCAPPendingCharge_Count = resultD.Item1;
                return View();
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> NoCapPendingChargeDetail(int ApplicationTypeCode, int actionId, string FromDatePendingCharge, string ToDatePendingCharge, eNiwarn.Domain.Entities.Internal.Report.NOCAPPendingCharge office)
        {
            try
            {
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;

                int year = DateTime.Now.Year;
                DateTime firstDay = new DateTime(year, 1, 1);
                FromDate = (FromDatePendingCharge == null) ? firstDay : Convert.ToDateTime(FromDatePendingCharge);
                ToDate = (ToDatePendingCharge == null) ? DateTime.Now : Convert.ToDateTime(ToDatePendingCharge);

                string FDate = FromDate.ToString("yyyy-MM-dd 00:00:00");
                string TDtae = ToDate.ToString("yyyy-MM-dd 23:59:59");

                await GetAllTypeOfOffice();
                await GetAllAppTypeName();
                ValidateUser();

                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var dataAll = await _internal.nOCAPPendingCharge.SP_IN_PendingCharge_AllData(ApplicationTypeCode, actionId, FDate, TDtae, office.OfficeID);
                ViewBag.ReportAllApplication = dataAll.Item1;

                return Json(dataAll.Item1);
            }
            catch (Exception ex)
            {

            }
            return View();
        }

        public ActionResult ValidateUser()
        {
            var data = HttpContext.Session.GetString("SessionInternalUser");
            if (!string.IsNullOrEmpty(data))
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                if (UserId == null)
                {
                    return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
                }
                return View();
            }
            else
            {
                return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
            }
        }

        public async Task<ActionResult> GetAllTypeOfOffice()
        {
            var data = await _internal.orgDashboard.GetAllTypeOfOffice();
            ViewBag.AllTypeOfOffice = data.Item1;
            return Json(data);
        }

        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            return Json(data);
        }

        public async Task<IActionResult> GetAllApplicationInvoiceAdjustAmount()
        {
            try
            {
                var data = await _internal.applicationInvoiceAdjustAmount.GetApplicationInvoiceAdjustAmount("ONLOAD");
                return View(data.Item1);
			}
            catch(Exception ex)
            {
				return View();
			}
        }

 public async Task<IActionResult> GetChargeRevisionRequest()
        {
            try
            {
                ValidateUser();
                var resultD = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionRequests();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> ChargeRevisionReport(long ApplicationTypeCode, int OfficeID,string Query)
        {
            List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfChargeR = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            { 
                var result = await _ppUnitOfWork.chargeRevisionRequest.ChargeRevisionReportByAppTypeCode(ApplicationTypeCode, OfficeID, Query);
                if (result.Item2 == 1)
                {
                    ListOfChargeR = result.Item1;
                    ListOfChargeR.ForEach(x => { 
                        x.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                    });
                    return View(ListOfChargeR);
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return View(ListOfChargeR);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfChargeR);
            }
        }
       
    }
}
