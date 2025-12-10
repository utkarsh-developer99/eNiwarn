    using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class ApplicationAllDetailsController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IMovementHistroyReport _movementHistroyReport;
        public ApplicationAllDetailsController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
        }
        public async Task<IActionResult> ApplicationAllViewDetailsAsync(Int64 appCode)
        {

            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = appCode;
                var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(appCode, "Query","");
                ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;
                var EacSummary = await _internal.EACNew.sp_IN_EACSummary(appCode);
                ViewBag.EacSummary = EacSummary;
                //var EacSummaryGet = await _internal.EACNew.sp_IN_EACSummaryGet(appCode, UserId, Convert.ToInt32(RoleId[0]));
                //ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;

                List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
                string Type = "HISTORY_DETAIL";
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, DateTime.Now, DateTime.Now, Convert.ToString(appCode));
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    ViewBag.movhistorydata = result.Item1;
                  //  return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                  //  return View(result.Item1);
                }
                if (result_ApplicationChargeCalculate.Item2 == 1)
                {
                    var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(appCode, UserId, Convert.ToInt32(RoleId[0]));
                    datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                    string encryptedFilePath = Models.CheckFile.Encrypt(datas.Item4);
                    ViewBag.EvaluationFilePath = encryptedFilePath;

                    foreach (var data in datas.Item1.EOAttachment)
                    {
                        if (data.EO_IsValid == true)
                        {
                            data.EO_IsValidAndRaiseQuery = 1;
                        }
                        else
                        {
                            data.EO_IsValidAndRaiseQuery = 0;
                        }
                    }
                    ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                    if (datas.Item2 == 0)
                    {
                        ViewData["ReturnValue"] = datas.Item2;
                        ViewData["ReturnMessage"] = datas.Item3;
                    }
                    return View(datas.Item1);
                }
                else
                {
                    ViewData["FinalSubmissionViewModelList"] = null;
                    ViewData["ReturnValue"] = result_ApplicationChargeCalculate.Item2;
                    ViewData["ReturnMessage"] = result_ApplicationChargeCalculate.Item3;
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
    }
}
