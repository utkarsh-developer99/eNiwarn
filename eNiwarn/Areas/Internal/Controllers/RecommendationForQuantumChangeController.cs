using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class RecommendationForQuantumChangeController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        public RecommendationForQuantumChangeController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork)
        {
            _internal = iunternal;
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> ReccommendedQuantumKLDIndex(string Query, int AppTypeCode)
        {
            var listAppBasicDetail = new List<RecommendedQuantumKLD>();
            try
            {
                var userId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var objCount = new CountApplicationMovementHistory();
                //----Inbox Data
                var inboxData = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLDList(userId);
                var inboxList = inboxData.Item1;
                objCount.AllCount = inboxList.Count();
                objCount.BulkWaterSupplyCount = inboxList.Count(a => a.ApplicationTypeCode == 1);
                objCount.IndustryCount = inboxList.Count(a => a.ApplicationTypeCode == 2);
                objCount.InfrastructureCount = inboxList.Count(a => a.ApplicationTypeCode == 3);
                objCount.MiningCount = inboxList.Count(a => a.ApplicationTypeCode == 4);
                ViewData["InternalApplicationMovementCounter"] = objCount;

                //----Outbox Data 
                var outboxData = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLDOutbox(userId, "Internal_OUTBOX", AppTypeCode);
                var outboxList = outboxData.Item1;
                objCount.AllCountOutbox = outboxList.Count();
                objCount.BulkWaterSupplyCount = outboxList.Count(a => a.ApplicationTypeCode == 1);
                objCount.IndustryCount = outboxList.Count(a => a.ApplicationTypeCode == 2);
                objCount.InfrastructureCount = outboxList.Count(a => a.ApplicationTypeCode == 3);
                objCount.MiningCount = outboxList.Count(a => a.ApplicationTypeCode == 4);
                ViewData["InternalApplicationMovement"] = objCount;

                if (Query == "Inter_Outbox")
                {
                    ViewData["RQOutBox"] = Query;

                    if (AppTypeCode == 0)
                    {
                        ViewData["InternalApplicationMovement"] = objCount;
                        listAppBasicDetail = outboxList.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = outboxData.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                }
                else
                {
                    if (AppTypeCode == 0)
                    {
                        ViewData["InternalApplicationMovementCounter"] = objCount;
                        listAppBasicDetail = inboxList.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = inboxData.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(listAppBasicDetail);
            }
        }
        public async Task<IActionResult> ReccommendedQuantumKLD(long ApplicationCode)
        {
            var listAppBasicDetail = new RecommendedQuantumKLD();
            try
            {
                SP_Comman_Action();
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, Convert.ToInt32(UserId), Convert.ToInt32(RoleId[0]));
                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewBag.DataRateCalculation = datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                if (datas.Item2 != 0)
                {

                    var ChangeQuantumListReport = await _internal.recommendationForQuantumChange.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                    ViewBag.RecommendedChangeQuantumListReportCount = ChangeQuantumListReport.Item1.Count;
                    ViewBag.RecommendedChangeQuantum = ChangeQuantumListReport.Item1;
                    if (ChangeQuantumListReport.Item2 == 1)
                    {
                        var MovementHistory = await _internal.recommendationForQuantumChange.I_SP_IN_ApplicationMovementHistory(ApplicationCode, UserId, SystemIP);
                        ViewBag.MovementHistory = MovementHistory.Item1;
                        if (MovementHistory.Item2 == 1)
                        {

                            return View(datas.Item1);
                        }
                        return View(datas.Item1);

                    }
                    else
                    {
                        TempData["Return_Error"] = ChangeQuantumListReport.Item3;
                        return View(datas.Item1);
                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ReccommendedQuantumKLD(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                applicationBasicDetails.RecommendedQuantumKLDs.ToHOD_ID = Convert.ToInt32(UserId);
                var Data = await _internal.recommendationForQuantumChange.I_sp_RecommendedQuantumKLDPost(applicationBasicDetails.ApplicationCode, applicationBasicDetails.RecommendedQuantumKLDs.Remarks, applicationBasicDetails.RecommendedQuantumKLDs.Comman_ActionId, UserId);
                if (Data.Item1 == 1)
                {
                    TempData["Return_Success"] = Data.Item2;
                    return RedirectToAction("ReccommendedQuantumKLDIndex");
                }
                else
                {
                    TempData["Return_Error"] = Data.Item2;
                    return View();
                }



            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async System.Threading.Tasks.Task SP_Comman_Action()
        {
            try
            {
                var data = await _unitOfWork.CommonRepository.SP_Comman_Action("", "", "QuantumChangeHod");
                if (data.Item2 == 1)
                {
                    ViewBag.Comman_Action = data.Item1;
                }
                else
                {
                    TempData["Return_Error"] = data.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        }
    }
}
