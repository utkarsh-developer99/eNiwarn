using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Web.Razor.Generator;
using QRCoder;
using System.Drawing;
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using System.Data;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Domain.Entities.Internal;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using AspNetCore.Reporting;
using Microsoft.AspNetCore.Hosting;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using System.Reflection.Emit;
using Microsoft.Exchange.WebServices.Data;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class HOD_RD_ApprovalController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        private readonly IOptions<AppSettings> _appSettings;

        public HOD_RD_ApprovalController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IConfiguration configuration, IAdminUnitOfWork AdminUnitOfWork, IWebHostEnvironment webHostEnvironment, IOptions<AppSettings> appSettings)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _configuration = configuration;
            _AdunitOfWork = AdminUnitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _appSettings = appSettings;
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

        public async Task<IActionResult> Index()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");
                return View(Data.Result);
            }
            catch (Exception Ex)
            {

                throw;
            }
        }

        public async Task<IActionResult> HOD_RD_Index(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            string Query = "HOD";
            CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == "0")
                {
                    ObjCount.FilterName = "Inbox";
                    ActionName = "Application Come in Approval Stage";
                }
                else if (ActionId == "1")
                {
                    ObjCount.FilterName = "Inbox";
                    Query = "HOD";
                    ActionName = "Application Forward at Approval Stage";
                }
                else if (ActionId == "2")
                {
                    ObjCount.FilterName = "Sent";
                    ActionName = "Application Return at Approval Stage";
                }
                else if (ActionId == "3")
                {
                    ObjCount.FilterName = "Approved";
                    Query = "HOD_Approved";
                    ActionName = "Application Approved Stage";
                }
                else if (ActionId == "4")
                {
                    ObjCount.FilterName = "Reject";
                    Query = "HOD_Reject";
                    ActionName = "Application Rejected at Approval Stage";
                }
                else if (ActionId == "5")
                {
                    ObjCount.FilterName = "Raise Query";
                    ActionName = "Application Raise Query at Approval Stage";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var Data = await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;
                if (AppTypeCode == 0)
                {
                    listAppBasicDetail = Data.Item1.ToList();
                }
                else
                {
                    listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                }
                Data.Item1.Where(x => x.FullPath != null).ToList().ForEach(x => x.FullPath = Models.CheckFile.Encrypt(x.FullPath));
                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "HOD");
                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(listAppBasicDetail);
            }
            catch (Exception Ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> HOD_RD_Action(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                CommanDropDownBind();
                GetActionStatus(Convert.ToInt64(ApplicationCode));
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                FormEvaluationDetails(ApplicationCode);
                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
                //var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));

                //-----Additional Attach---->
                var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewData["AdditionalDatas"] = result.Item1;
                //---Meeting details------->
                var scheduleData = await _internal.EACNew.sp_IN_EAC_ScheduleDetail(ApplicationCode, UserId, 0, 0, "ScheduledViewATPP");
                if (scheduleData.Item2 == 1)
                {
                    var meetingList = scheduleData.Item1.Select(item =>
                    {
                        item.EAC_Schedule.EAC_MeetingModeTypeName = Enum.GetName(typeof(enumMeetingTypeCode), item.EAC_Schedule.EAC_MeetingModeTypeCode);
                        return item;
                    }).ToList();
                    ViewData["MeetingDetails"] = meetingList;
                }

                if (resultD.Item2 == 1)
                {
                    ViewBag.PaymentDetailsRecord = resultD.Item1;
                    // return View();
                }
                else
                {
                    TempData["Return_Error"] = resultD.Item3;
                    // return View();
                }

                RightSidePage(ApplicationCode);
                MovementHistoryDetails(Convert.ToString(ApplicationCode));
                RaiseQueryDetail(Convert.ToInt64(ApplicationCode));
                var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                datas.Item4 = Models.CheckFile.Encrypt(datas.Item4);
                datas.Item1.FullPath = datas.Item4;
                ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculateCharges(ApplicationCode);
                ViewData["ChargeCalculation"] = chargeCalculationData.Item1;
                ViewBag.PFMS_HeadWiseFinalPayment = chargeCalculationData.Item2;
                var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
                ViewBag.RecommendedChangeQuantumListReportCount = data_RecommendedChangeQuantumListReport.Item1.Count;

                await PaymentHead(ApplicationCode);
                if (datas.Item1.ApplicationPurposeCode == 2)
                {
                    await GetSelfInspectionForView(datas.Item1.ApplicationCode);
                    //if (datas.Item1.RefAppCode != null)
                    //{
                    //    await GetSelfComplianceForView(datas.Item1.RefAppCode);
                    //}

                    if (datas.Item1.RefNOCNumber != null)
                    {
                        ////////////////////// For Partial View Nocap Details---------------------------------
                        var datas2 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                        ViewBag.ApplicationBasicDetail = datas2.Item1;
                        await GetAllAppTypeName();
                        await GetAllApplicationSubType(datas2.Item1.ApplicationTypeCode);
                        ///////////////-------------------------------------------------------------------------
                        await GetNOCAPChargesPendingForView(datas.Item1.ApplicationCode);
                        var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(datas.Item1.ApplicationCode);
                        ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                        ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();


                        if (datas.Item1.IsAvailRebate == true)
                        {
                            await GetSiteInspectionForView(datas.Item1.ApplicationCode);
                        }
                    }
                }
                if (datas.Item1.RefNOCNumber != null)
                {
                    var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(ApplicationCode, datas.Item1.RefNOCNumber);
                    ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;
                }
                var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                ViewBag.EACDatasummaryListCount = EacSummaryGet.Item1.eAC_Schedules.Count;
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;
                ViewData["ReturnValue"] = datas.Item2;
                ViewData["ReturnMessage"] = datas.Item3;
                return View(datas.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> FormEvaluationDetails(long ApplicationCode)
        {
            var fromEvaultion = await _internal.reccommendationStage.FormEvaluvationDetails(ApplicationCode);

            if (fromEvaultion.Item2 == 1)
            {
                EvaluvationFormDetails obj = new EvaluvationFormDetails();
                obj = Newtonsoft.Json.JsonConvert.DeserializeObject<EvaluvationFormDetails>(fromEvaultion.Item1);
                ViewData["FromEvaluvationData"] = obj;

            }
            else
            {
                ViewData["FormEvaluationData"] = new EvaluvationFormDetails
                {
                    QuantumChanges = "[]",
                    ApplicationNonCompliancePenalty = "[]",
                    ExcessQuantumWDDetail = "[]",
                    EOGWStructure = "[]"
                };
            }
            return View();
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDF(Attachments filePath)
        {
            try
            {
                bool IsPdfFile = Models.CheckFile.IsPdfFile(filePath.FileName.FileName, filePath.FileName);
                if (IsPdfFile)
                {
                    if (filePath.FileName.Length <= 20 * 1024 * 1024)
                    {
                        return Json(new { result = "true", mesg = "Pdf file upload successfully" });
                    }
                    else
                    {
                        return Json(new { result = "false", mesg = "file size should be less than or equal to 20MB" });
                    }
                }
                else
                {
                    return Json(new { result = "false", mesg = "Please attach pdf only" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", mesg = ex.Message });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> HOD_RD_Action(ApplicationBasicDetails objentity)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                int ActionStageId = 0;
                string StateCode = "";
               // ValidateUser();
                CommanDropDownBind();
                ActionStageId = GetActionStatus(objentity.ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var userActionDetails = new IN_EvaluationOfficerActionDetails
                {
                    FromUser = InternalUserName,
                    ForwardUserName = objentity.iN_EvaluationOfficerActionDetails.ForwardUserName
                };
                RightSidePage(objentity.ApplicationCode);
                MovementHistoryDetails(Convert.ToString(objentity.ApplicationCode));
                RaiseQueryDetail(Convert.ToInt64(objentity.ApplicationCode));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                ///SP_IN_GetUserAssignDetailFromEO(objentity.applicationBasicDetails.ApplicationCode);
                objentity.evaluationStageDetail.isActive = true;
                objentity.evaluationStageDetail.ApplicationCode = objentity.ApplicationCode;
                objentity.evaluationStageDetail.CreatedBy = UserId;

                objentity.iN_EvaluationOfficerActionDetails.ApplicationCode = objentity.ApplicationCode;
                objentity.iN_EvaluationOfficerActionDetails.CreatedBy = UserId;
                objentity.iN_EvaluationOfficerActionDetails.isActive = true;
                objentity.iN_EvaluationOfficerActionDetails.StageID = ActionStageId;
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculateCharges(objentity.ApplicationCode);
                ViewData["ChargeCalculation"] = chargeCalculationData.Item1;
                ViewBag.PFMS_HeadWiseFinalPayment = chargeCalculationData.Item2;
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(objentity.ApplicationCode);
                // var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                if (IsSMSFired)
                {
                    objEmailBodyContant.ApplicationCode = objentity.ApplicationCode;
                    objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                    objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                    objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                    objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                    objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                    objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                    objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                }

                Attachments attachment = new Attachments();
                if (objentity.FileName != null)
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    attachment = await Models.FileAttachment.FileUpload(objentity.FileName, objentity.StateCode.ToString(), objentity.ApplicationCode, appSettings, UserId, "HOD");
                    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                    attachment.AttachmentID = rData.Item1.AttachmentID;
                }
                objentity.UploadFileId = attachment.AttachmentID;
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(objentity.ApplicationCode, Convert.ToInt64(UserId));
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(objentity.ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;

                var dataRaiseQuery = await _internal.hodRdApproval.SP_IN_ApplicationMovementHistory(objentity, objentity.iN_EvaluationOfficerActionDetails.InternalUser_Id,SystemIP);
                ViewData["ReturnValue"] = dataRaiseQuery.Item2;
                ViewData["ReturnMessage"] = dataRaiseQuery.Item3;
                if (dataRaiseQuery.Item2 != 0)
                {
                    await _internal.evaluationStageDetailNew.SP_IN_EvaluationOfficerActionDetails(objentity.iN_EvaluationOfficerActionDetails);
                    TempData["Return_Success"] = objentity.ErrorMessage;
                    ViewData["ReturnValue"] = objentity.OutputID;
                    ViewData["ReturnMessage"] = objentity.ErrorMessage;
                    SetSessionValue(objentity.OutputID, objentity.ErrorMessage);
                    var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                    var datas3 = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    ViewData["FinalSubmissionViewModelList"] = datas3.Item1;
                    StateCode = datas3.Item1.StateCode.ToString();
                    if (datas3.Item1.IsAvailRebate == true)
                    {
                        await GetSiteInspectionForView(objentity.ApplicationCode);
                    }
                    if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Approve)
                    {
                         
                        bool IsFinalPaymentSubmit = true;
                        var RetCalculateCharge = await _ppUnitOfWork.ApplicationChargeCalculator.sp_UPSERTCalculatePendingCharges(objentity.ApplicationCode, SystemIP, UserId, IsFinalPaymentSubmit);
                        if (RetCalculateCharge.Item1 == 1)
                        {

                            //                            bool IsInvoiceGenerate = true;
                            if (RetCalculateCharge.Item3 > 0)
                            {
                                var invoiceResult = await GenerateInvoice(objentity.ApplicationCode, RetCalculateCharge.Item3);
                            }
                            //                            if (IsInvoiceGenerate)
                            //                            {
                            //                                return RedirectToAction("Generate_NOC", "HOD_RD_Approval", new { ApplicationCode = objentity.ApplicationCode, StateCode = datas3.Item1.StateCode });
                            //
                            //                            }

                            ////This Code Add By Narendra Start 


                            ////////////////////// For Partial View Nocap Details---------------------------------
                            var datas22 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.ApplicationCode, UserId, 0);
                            ViewBag.ApplicationBasicDetail = datas22.Item1;
                            await GetAllAppTypeName();
                            await GetAllApplicationSubType(datas22.Item1.ApplicationTypeCode);
                            ///////////////-------------------------------------------------------------------------
                            await GetNOCAPChargesPendingForView(objentity.ApplicationCode);
                            ///////////////------------------------------------------------------------------------- 
                            ///
                            var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(objentity.ApplicationCode);
                            result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                            ViewData["AdditionalDatas"] = result.Item1;


                            var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(objentity.ApplicationCode, "", 0);
                            if (Detail.Item1 == 1)
                            {
                                if (IsSMSFired)
                                {
                                    objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationApprovedByAO;
                                    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                                }
                                ////This Code Add By Narendra Start 
                                ViewData["JavaScriptFunction"] = "GenerateNOCAfterSuccess";
                                ViewData["ReturnInvoiceId"] = RetCalculateCharge.Item3;
                                ViewData["ForwardUserName"] = objentity.iN_EvaluationOfficerActionDetails.ForwardUserName == null ? "" : objentity.iN_EvaluationOfficerActionDetails.ForwardUserName;
                                return View(datas3.Item1);
                            }
                            else
                            {
                                ViewData["ReturnValue"] = 0;
                                ViewData["ReturnMessage"] = objentity.ErrorMessage;
                                TempData["Return_Error"] = objentity.ErrorMessage;//vinita
                                RedirectToAction("HOD_RD_Action", objentity.ApplicationCode);
                            }
                        }
                        else
                        {
                            ViewData["ReturnValue"] = RetCalculateCharge.Item1;
                            ViewData["ReturnMessage"] = RetCalculateCharge.Item2;
                            TempData["Return_Error"] = RetCalculateCharge.Item2;
                            return View(datas3.Item1);
                        }

                    }

                    if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Return || objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Reject || objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.RetrunFreshEAC || objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.ModifyEAC)
                    {
                        if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Reject)
                        {
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationRejected;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                            }
                        }
                        if (objentity.OutputID != 0)
                        {

                            return RedirectToAction("HOD_RD_Index", "HOD_RD_Approval");
                        }
                        return View(datas3.Item1);
                    }
                    else
                    {
                        return View(datas3.Item1);
                    }
                }
                else
                {
                    ViewData["ReturnValue"] = 0;
                    ViewData["ReturnMessage"] = objentity.ErrorMessage;
                    TempData["Return_Error"] = objentity.ErrorMessage;//vinita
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

        private async Task<(int, string)> GenerateInvoice(long ApplicationCode, long InvoiceId)
        {
            int RetValue = 0;
            string RetMessage = "";
            try
            {
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ObjAppBasicDetails = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                string StateCode;
                var ApplicationBasicDetails = await _AdunitOfWork.formInvoiceGenerate_Automatic.GenerateInvoice_PendingCharge(ApplicationCode, InvoiceId, "GeneratePendingInvoice");
                ObjAppBasicDetails.Add(ApplicationBasicDetails.Item1);
                decimal TotalFinalPaidAmount = 0;
                foreach (var item in ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment)
                {
                    TotalFinalPaidAmount = TotalFinalPaidAmount + item.FinalPaidAmount;
                }
                ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment.ForEach(x => x.FinalPaidAmountInWord = eNiwarn.Infrastructure.Data.DataAccess.Common.GenericListToDataTableConverter.ConvertNumberToWords(Convert.ToDouble(TotalFinalPaidAmount)));
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                string mimeType = "application/pdf";
                string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoiceWithDetails.rdlc";
                var localReport = new LocalReport(reportPath);
                localReport.AddDataSource("DS_GenerateInvoiceWithDetails", ObjAppBasicDetails);
                localReport.AddDataSource("DS_GenerateInvoiceWithDetails1", ApplicationBasicDetails.Item1.chargeCalculations);
                localReport.AddDataSource("DS_GenerateInvoiceWithDetails2", ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment);
                var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                StateCode = ApplicationBasicDetails.Item1.StateCode.ToString();
                byte[] pdfBytes = res.MainStream.ToArray();

                var (returnValue, returnMessage) = await SaveInvoicePdfToFile(ApplicationCode, InvoiceId, StateCode, pdfBytes);

                return (returnValue, returnMessage);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return (RetValue, RetMessage);
            }
        }
        private async Task<(int ReturnValue, string ReturnMessage)> SaveInvoicePdfToFile(long ApplicationCode, long InvoiceId, string StateCode, byte[] pdfBytes)
        {
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = $"{ApplicationCode}_{InvoiceId}_{DateTime.Now.ToString("dd-MM-yyyy")}_Invoice.pdf";
                string folderPath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, filename);
                string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice", filename);
                System.IO.File.WriteAllBytes(filePath, pdfBytes);

                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = ApplicationCode,
                    FolderPath = filePath1,
                    FileDrive = appSettings.Value.DriveLocation,
                    FileType = "Invoice",
                    isActive = true,
                    IsDeleted = false,
                    ReceiptId = "",
                    InvoiceId = Convert.ToInt64(InvoiceId)
                };

                var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                return (result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                return (0, $"Error saving the file: {ex.Message}");
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> GenerateNOCByRdlc(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            ApplicationBasicDetails objR = new ApplicationBasicDetails();
            try
            {
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ListOfABD = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                var UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var result = await _AdunitOfWork.formInvoiceGenerate_Automatic.I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(ApplicationCode, Convert.ToInt64(UserId));
                if (result.Item2 == 1)
                {
                    objR = result.Item1;
                    ReturnValue = result.Item2;
                    ReturnMessage = result.Item3;
                    ListOfABD.Add(result.Item1);
                    string mimeType = "application/pdf";
                    string reportPath = "";
                    List<string> ExemptionData = new List<string>();
                    reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\Generate_NOC.rdlc";
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                    Encoding.GetEncoding("windows-1252");


                    var localReport = new LocalReport(reportPath);
                    List<Comman_HeaderDetail> comman_HeaderDetails = new List<Comman_HeaderDetail>();
                    comman_HeaderDetails.Add(result.Item1.comman_HeaderDetail);
                    List<ApplicationProposedGWStructure> applicationProposedGWStructure = new List<ApplicationProposedGWStructure>();
                    applicationProposedGWStructure.Add(result.Item1.applicationProposedGWStructure);
                    List<ApplicationExistingGWStructure> applicationExistingGWStructure = new List<ApplicationExistingGWStructure>();
                    applicationExistingGWStructure.Add(result.Item1.applicationExistingGWStructure);

                    ApplicationExistingGWStructure objTotalStructure = new ApplicationExistingGWStructure();
                    objTotalStructure.Existing_DWCount = result.Item1.applicationExistingGWStructure.Existing_DWCount + result.Item1.applicationProposedGWStructure.Proposed_DWCount;
                    objTotalStructure.Existing_DCBCount = result.Item1.applicationExistingGWStructure.Existing_DCBCount + result.Item1.applicationProposedGWStructure.Proposed_DCBCount;
                    objTotalStructure.Existing_BWCount = result.Item1.applicationExistingGWStructure.Existing_BWCount + result.Item1.applicationProposedGWStructure.Proposed_BWCount;
                    objTotalStructure.Existing_TWCount = result.Item1.applicationExistingGWStructure.Existing_TWCount + result.Item1.applicationProposedGWStructure.Proposed_TWCount;
                    objTotalStructure.Existing_MPuCount = result.Item1.applicationExistingGWStructure.Existing_MPuCount + result.Item1.applicationProposedGWStructure.Proposed_MPuCount;

                    List<ApplicationExistingGWStructure> applicationTotalGWStructure = new List<ApplicationExistingGWStructure>();
                    applicationTotalGWStructure.Add(objTotalStructure);
                    Dictionary<string, string> Rparam = new Dictionary<string, string>();
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    string filename = ApplicationCode + "_NOC.pdf";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, result.Item1.StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");
                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }
                    string filePath = Path.Combine(folderpath, filename);
                    string combinedPath = Path.Combine(filePath);
                    string QRCodeBase64 = CreateQRCodeForFilePath(filePath);
                    string QrCode = QRCodeBase64.Split(',')[1];
                    ListOfABD.ForEach(x =>
                    {
                        x.FullPath = QrCode;
                    });

                    string Parm1 = comman_HeaderDetails.FirstOrDefault().Org_AddressInHindi.Split(",")[0];
                    comman_HeaderDetails.ForEach(x => x.Marquee_Message = Parm1);

                    localReport.AddDataSource("NOCDetails1", applicationExistingGWStructure);
                    localReport.AddDataSource("NOCDetails2", comman_HeaderDetails);
                    localReport.AddDataSource("NOCDetails3", applicationProposedGWStructure);
                    localReport.AddDataSource("DS_TotalStructure", applicationTotalGWStructure);
                    localReport.AddDataSource("NOCDetails4", result.Item1.list_EAC_Condition_Remarks);
                    localReport.AddDataSource("NOCDetails", ListOfABD);
                    var reportResult = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);

                    byte[] pdfBytes = reportResult.MainStream.ToArray();
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
                    var resultD = await NOCSavePdfToFile(ApplicationCode, filePath, folderpath, appSettings.Value.DriveLocation, pdfBytes);
                    ReturnValue = resultD.Item1;
                    ReturnMessage = resultD.Item1 == 1 ? ReturnMessage + "ERROR_ON_UPDATING_NOC_PATH: " + resultD.Item2 : resultD.Item2;
                }
                return (objR, ReturnValue, ReturnMessage);//File(pdfBytes, mimeType); 
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message + " " + ex.InnerException?.ToString();
                ReturnValue = 0;
                ReturnMessage = ex.Message + " " + ex.InnerException?.ToString();
                return (objR, ReturnValue, ReturnMessage);
            }
        }
        private async Task<(int ReturnValue, string ReturnMessage)> NOCSavePdfToFile(long ApplicationCode, string filePath, string folderpath, string FileDrive, byte[] pdfBytes)
        {
            try
            {

                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = ApplicationCode,
                    FolderPath = folderpath,
                    FileDrive = FileDrive,
                    FileType = "NOC",
                    isActive = true,
                    IsDeleted = false
                };
                var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadGenerateInvoice(objModel);
                return (result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                return (0, $"Error saving the file: {ex.Message}");
            }
        }

        private string CreateQRCodeForFilePath(string filepath)
        {
            try
            {
                filepath = Models.CheckFile.Encrypt(filepath);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string UrlWithPath = BaseUrl + "/DownloadFile/GenerateFile?FilePath=" + filepath;

                QRCodeGenerator QrGenerator = new QRCodeGenerator();
                QRCodeData QrCodeInfo = QrGenerator.CreateQrCode(UrlWithPath, QRCodeGenerator.ECCLevel.Q);
                QRCode QrCode = new QRCode(QrCodeInfo);
                Bitmap QrBitmap = QrCode.GetGraphic(60);
                byte[] bitmapArray;
                using (MemoryStream stream = new MemoryStream())
                {
                    QrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    bitmapArray = stream.ToArray();
                }
                string QrUri = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitmapArray));
                return QrUri;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public void CommanDropDownBind()
        {
            EnumComman Obj = new EnumComman();
            List<EnumComman> ListOffice = new List<EnumComman>();
            Obj = new EnumComman();
            Obj.Value = 1;
            Obj.Text = "Yes";
            ListOffice.Add(Obj);
            Obj = new EnumComman();
            Obj.Value = 0;
            Obj.Text = "No";
            ListOffice.Add(Obj);
            ViewBag.Comman = ListOffice;
        }

        public async System.Threading.Tasks.Task RightSidePage(Int64 ApplicationCode)
        {
            ChargeCalculation chargeCalculation = new ChargeCalculation();
            chargeCalculation.ApplicationCode = ApplicationCode;
            var chargeCalculationData = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
            ViewBag.DataRateCalculation = chargeCalculationData.Item1;
            var EacSummary = await _internal.EACNew.sp_IN_EACSummary(ApplicationCode);
            ViewBag.EacSummary = EacSummary;
        }

        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "HOD");
            foreach (StagewiseActions action in Data.Result)
            {
                Obj = new StagewiseActions();
                Obj.ActionID = action.ActionID;
                Obj.StageID = action.StageID;
                Obj.ActionStatus = action.ActionStatus;
                ListAction.Add(Obj);
            }
            StageId = ListAction[0].StageID;
            ViewBag.GetActionStatus = ListAction;
            return StageId;
        }

        public int GetToUser(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "HOD");
            foreach (StagewiseActions action in Data.Result)
            {
                Obj = new StagewiseActions();
                Obj.ActionID = action.ActionID;
                Obj.StageID = action.StageID;
                Obj.ActionStatus = action.ActionStatus;
                ListAction.Add(Obj);
            }
            StageId = ListAction[0].StageID;
            ViewBag.GetActionStatus = ListAction;
            return StageId;
        }

        //        public async Task<IActionResult> Generate_NOC_RDLC(long ApplicationCode, int StateCode)
        //        {
        //            ApplicationBasicDetails objR = new ApplicationBasicDetails();
        //            try
        //            {
        //                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
        //                string filename = ApplicationCode + "_NOC.pdf";
        //                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");
        //                if (!Directory.Exists(folderpath))
        //                {
        //                    Directory.CreateDirectory(folderpath);
        //                }
        //                string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC", filename);
        //                string filePath = Path.Combine(folderpath, filename);
        //                string combinedPath = Path.Combine(filePath);
        //                string QRCodeBase64 = CreateQRCodeForFilePath(filePath);
        //                ViewBag.QrCodeUri = QRCodeBase64;
        //                string QrCode = QRCodeBase64.Split(',')[1];
        //
        //                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ListOfABD = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
        //                var UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
        //                var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(ApplicationCode, ViewBag.QrCodeUri, 0);
        //                var result = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(ApplicationCode, Convert.ToInt64(UserId));
        //                if (result.Item2 == 1)
        //                {
        //                    objR = result.Item1;
        //                    ListOfABD.Add(objR);
        //                    string mimeType = "application/pdf";
        //                    string reportPath = "";
        //                    int Ext = 3;
        //                    List<string> ExemptionData = new List<string>();
        //                    reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\Generate_NOC.rdlc";
        //
        //                    var localReport = new LocalReport(reportPath);
        //                    List<Comman_HeaderDetail> comman_HeaderDetails = new List<Comman_HeaderDetail>();
        //                    comman_HeaderDetails.Add(objR.comman_HeaderDetail);
        //                    List<ApplicationProposedGWStructure> applicationProposedGWStructure = new List<ApplicationProposedGWStructure>();
        //                    applicationProposedGWStructure.Add(objR.applicationProposedGWStructure);
        //                    List<ApplicationExistingGWStructure> applicationExistingGWStructure = new List<ApplicationExistingGWStructure>();
        //                    applicationExistingGWStructure.Add(objR.applicationExistingGWStructure);
        //
        //                    ApplicationExistingGWStructure objTotalStructure = new ApplicationExistingGWStructure();
        //                    objTotalStructure.Existing_DWCount = objR.applicationExistingGWStructure.Existing_DWCount + objR.applicationProposedGWStructure.Proposed_DWCount;
        //                    objTotalStructure.Existing_DCBCount = objR.applicationExistingGWStructure.Existing_DCBCount + objR.applicationProposedGWStructure.Proposed_DCBCount;
        //                    objTotalStructure.Existing_BWCount = objR.applicationExistingGWStructure.Existing_BWCount + objR.applicationProposedGWStructure.Proposed_BWCount;
        //                    objTotalStructure.Existing_TWCount = objR.applicationExistingGWStructure.Existing_TWCount + objR.applicationProposedGWStructure.Proposed_TWCount;
        //                    objTotalStructure.Existing_MPuCount = objR.applicationExistingGWStructure.Existing_MPuCount + objR.applicationProposedGWStructure.Proposed_MPuCount;
        //
        //                    List<ApplicationExistingGWStructure> applicationTotalGWStructure = new List<ApplicationExistingGWStructure>();
        //                    applicationTotalGWStructure.Add(objTotalStructure);
        //                    ListOfABD.ForEach(x =>
        //                    {
        //                        x.FullPath = QrCode;
        //                    });
        //                    Dictionary<string, string> Rparam = new Dictionary<string, string>();
        //                    string Parm1 = comman_HeaderDetails.FirstOrDefault().Org_AddressInHindi.Split(",")[0];
        //                    comman_HeaderDetails.ForEach(x => x.Marquee_Message = Parm1);
        //
        //                    localReport.AddDataSource("NOCDetails1", applicationExistingGWStructure);
        //                    localReport.AddDataSource("NOCDetails2", comman_HeaderDetails);
        //                    localReport.AddDataSource("NOCDetails3", applicationProposedGWStructure);
        //                    localReport.AddDataSource("DS_TotalStructure", applicationTotalGWStructure);
        //                    localReport.AddDataSource("NOCDetails4", objR.list_EAC_Condition_Remarks);
        //                    localReport.AddDataSource("NOCDetails", ListOfABD);
        //                    var reportResult = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
        //
        //                    byte[] pdfBytes = reportResult.MainStream.ToArray();
        //                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
        //                    var resultD = await NOCSavePdfToFile(ApplicationCode, filePath, folderpath, appSettings.Value.DriveLocation, pdfBytes);
        //                    ViewData["AppBasicDetails"] = objR;
        //                    if (resultD.Item1 == 1)
        //                    {
        //                        bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
        //                        EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
        //                        string InternalUserName = HttpContext.Session.GetString("InternalUserName");
        //                        var userActionDetails = new IN_EvaluationOfficerActionDetails
        //                        {
        //                            FromUser = InternalUserName,
        //                            ForwardUserName = "",
        //                        };
        //                        if (IsSMSFired)
        //                        {
        //                            objEmailBodyContant.QueryEvent = enumQueryEvent.NOCGenerated;
        //                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
        //                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
        //                        }
        //                        TempData["Return_Success"] = result.Item3;
        //                    }
        //                    else
        //                    {
        //                        string ReturnMessage = resultD.Item1 == 1 ? result.Item3 + "ERROR_ON_UPDATING_NOC_PATH: " + resultD.Item2 : resultD.Item2;
        //                        TempData["Return_Error"] = ReturnMessage;
        //                    }
        //                    return View("Generate_NOC");
        //                }
        //                else
        //                {
        //                    ViewData["AppBasicDetails"] = objR;
        //                    TempData["Return_Error"] = result.Item3;
        //                    return View("Generate_NOC");
        //                }
        //
        //            }
        //            catch (Exception ex)
        //            {
        //                ViewData["AppBasicDetails"] = objR;
        //                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
        //                return View("Generate_NOC");
        //            }
        //
        //        }
        public async Task<IActionResult> Generate_NOC(Int64 ApplicationCode, string StateCode)
        {
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            string filename = ApplicationCode + "_NOC.pdf"; // Change the filename if needed
            string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");

            if (!Directory.Exists(folderpath))
            {
                Directory.CreateDirectory(folderpath);
            }

            string filePath = Path.Combine(folderpath, filename);
            string combinedPath = Path.Combine(filePath);

            CreateQRCode(filePath);

            // var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(ApplicationCode, ViewBag.QrCodeUri, 0);


            var Datas = await _internal.hodRdApproval.sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(ApplicationCode, ViewBag.QrCodeUri, Convert.ToInt64(UserId));
            // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
            var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
            Datas.Item1.eoVerifiedStructures = Eoresult.Item1;
            ///---------------------------------------------------------------
            ViewData["AppBasicDetails"] = Datas.Item1;
            return View("Generate_NOC");
        }

        #region OPEN PDF FILE  
        [HttpPost]
        public async Task<IActionResult> OpenPDF(long ApplicationCode)
        {
            try
            {
                UploadFile uploadFile = new UploadFile();
                var Data = await _ppUnitOfWork.uploadFileMaster.sp_GetUploadFileDetail(ApplicationCode);
                uploadFile = Data.Item1;
                if (Data.Item2 == 1)
                {
                    string PDFpath = Path.Combine(uploadFile.FileDrive, uploadFile.FolderPath);
                    if (System.IO.File.Exists(PDFpath))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(PDFpath);
                        MemoryStream ms = new MemoryStream(fileBytes);

                        // Set Content-Disposition header for inline display
                        var cd = new System.Net.Mime.ContentDisposition
                        {
                            //FileName = filename,
                            Inline = true
                        };
                        Response.Headers.Add("Content-Disposition", cd.ToString());

                        return new FileStreamResult(ms, "application/pdf");
                    }
                    else
                    {
                        // Handle the case where the file doesn't exist (return an appropriate response)
                        return NotFound("PDF file not found");
                    }
                }
                else
                {
                    return NotFound(Data.Item3);
                }
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        #endregion

        [HttpPost]
        public async Task<ActionResult> Export(IFormFile pdf, Int64 ApplicationCode, string StateCode)
        {
            try
            {
                if (pdf == null || pdf.Length == 0)
                {
                    return BadRequest("Invalid PDF file.");
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    await pdf.CopyToAsync(ms);
                    byte[] pdfBytes = ms.ToArray();

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("InternalUserId"));

                    string filename = ApplicationCode + "_" + "NOC.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");

                    CreateQRCode(filePath);

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = ApplicationCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "NOC",
                        isActive = true,
                        IsDeleted = false,
                        CreatedBy = UserId // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadFileMaster(objModel);
                    if (result.Item2 == 1)
                    {
                        // Return the file as a FileResult
                        return Json(new { success = true, message = "PDF saved successfully" });
                    }
                    else
                    {
                        return Json(new { success = false, message = $"Error saving PDF: {result.Item3}" });
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return Json(new { success = false, message = $"Error saving PDF: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult CreateQRCode(string filepath)
        {
            try
            {
                filepath = Models.CheckFile.Encrypt(filepath);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string UrlWithPath = BaseUrl + "/DownloadFile/GenerateFile?FilePath=" + filepath;

                QRCodeGenerator QrGenerator = new QRCodeGenerator();
                QRCodeData QrCodeInfo = QrGenerator.CreateQrCode(UrlWithPath, QRCodeGenerator.ECCLevel.Q);
                QRCode QrCode = new QRCode(QrCodeInfo);
                Bitmap QrBitmap = QrCode.GetGraphic(60);
                byte[] bitmapArray;
                using (MemoryStream stream = new MemoryStream())
                {
                    QrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    bitmapArray = stream.ToArray();
                }
                string QrUri = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitmapArray));
                ViewBag.QrCodeUri = QrUri;
                return View();
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        [HttpPost]
        public IActionResult AppAttachment(Attachments attachment)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            string filename;
            string AppBasicFile;
            string newPath1;
            string newPath;
            string filePath1;
            string encryptedPath;
            Boolean isFileType = false;
            isFileType = IsPdfFile(attachment);

            if (isFileType == true)
            {
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                {
                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    var workingDirectory = Environment.CurrentDirectory;
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, attachment.StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString());

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string FileExtensionName1 = Path.GetExtension(attachment.FileName.FileName);
                    AppBasicFile = attachment.AttachmentTypeCode + FileExtensionName1;
                    filename = "HOD_" + attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
                    filePath1 = Path.Combine(folderpath, filename);

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }

                    encryptedPath = Models.CheckFile.Encrypt(filePath1);
                    newPath = folderpath + "/" + filename;
                    newPath1 = appSettings.Value.FolderLocation + "/" + attachment.StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + filename;

                    if (attachment.OldPath != null)
                    {
                        string decodedPath = Uri.UnescapeDataString(attachment.OldPath);
                        string filename1 = Path.GetFileName(decodedPath);
                        var filescheck1 = Path.Combine(folderpath, filename1);
                        if (System.IO.File.Exists(filescheck1))
                        {
                            System.IO.File.Delete(filescheck1);
                        }
                    }

                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = "Attachment";
                    attachment.isActive = true;
                    attachment.CreatedBy = UserId;
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    var a = _internal.hodRdApproval.sp_HODAttachment(attachment);
                    var result = new Attachments
                    {
                        FullPath = encryptedPath,
                        AttachmentID = a.Result.Item2
                    };
                    return Json(result);
                }
            }

            return BadRequest("No file was uploaded");
        }

        public IActionResult ViewFile(string fileName)
        {
            try
            {
                string decryptedFileName = Models.CheckFile.Decrypt(fileName);
                if (System.IO.File.Exists(decryptedFileName))
                {
                    string contentType;
                    string extension = Path.GetExtension(decryptedFileName).ToLower();
                    switch (extension)
                    {
                        case ".pdf":
                            contentType = "application/pdf";
                            break;
                        case ".jpg":
                        case ".jpeg":
                            contentType = "image/jpeg";
                            break;
                        case ".png":
                            contentType = "image/png";
                            break;
                        case ".gif":
                            contentType = "image/gif";
                            break;
                        case ".xls":
                            contentType = "application/vnd.ms-excel";
                            break;
                        case ".xlsx":
                            contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            break;
                        case ".csv":
                            contentType = "text/csv";
                            break;
                        default:
                            // If the extension is not recognized, return UnsupportedMediaType
                            return new UnsupportedMediaTypeResult();
                    }

                    return PhysicalFile(decryptedFileName, contentType);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return NotFound();
        }

        static bool IsPdfFile(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
                    string fileclass = "";
                    byte[] buffer;
                    buffer = br.ReadBytes(5);
                    var enc = new ASCIIEncoding();
                    var header = enc.GetString(buffer);
                    if (header.Trim() == "%PDF" || header.Trim() == "%PDF-")
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void SetSessionValue(long ReturnValue, string ReturnMessage)
        {
            HttpContext.Session.SetInt32("ReturnValue", 0);
            HttpContext.Session.SetString("ReturnMessage", "");
            HttpContext.Session.SetInt32("ReturnValue", Convert.ToInt32(ReturnValue));
            HttpContext.Session.SetString("ReturnMessage", ReturnMessage);
        }

        public async Task<IActionResult> MovementHistoryReport()
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                var result = await _movementHistroyReport.Sp_MovementHistoryReport("ONLOAD", DateTime.Now, DateTime.Now, "");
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
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        [HttpPost]
        public async Task<IActionResult> MovementHistoryReport(string ApplicationCode, string FromDate, string ToDate)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "ON_APPLICATION_CODE";
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                if (ApplicationCode == "" || ApplicationCode == null)
                {
                    Type = "BETWEEN_DATE";
                    From = Convert.ToDateTime(FromDate);
                    To = Convert.ToDateTime(ToDate);
                }
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, From, To, ApplicationCode);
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
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        public async Task<IActionResult> MovementHistoryDetails(string ApplicationCode)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "HISTORY_DETAIL";
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, DateTime.Now, DateTime.Now, ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    ViewBag.movhistorydata = result.Item1;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(result.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        public async Task<IActionResult> RaiseQueryDetail(Int64 ApplicationCode)
        {
            //ValidateUser();
            GetActionStatus(Convert.ToInt64(ApplicationCode));
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

            var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
            datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().
                ForEach(x =>
                {
                    if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                    x.EO_Remarks = "";

                });

            datas.Item1.iN_EvaluationOfficerActionDetailsS.ToList()
                .ForEach(m =>
                {
                    if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                    if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                });
            ViewBag.raisequerydetail = datas.Item1.iN_EvaluationOfficerActionDetailsS;
            return View(datas);
        }

        public async System.Threading.Tasks.Task GetSelfInspectionForView(Int64? AppCode)
        {
            long ApplicationCode = Convert.ToInt64(AppCode);
            List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
            var data1 = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(new Guid(), ApplicationCode);

            if (data1.Item1.ARRWH_PhotoFilePath != null)
            {
                data1.Item1.ARRWH_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_PhotoFilePath);
            }

            if (data1.Item1.ARRWH_ReportFilePath != null)
            {
                data1.Item1.ARRWH_ReportFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_ReportFilePath);
            }

            if (data1.Item1.STP_PhotoFilePath != null)
            {
                data1.Item1.STP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.STP_PhotoFilePath);
            }

            if (data1.Item1.ETP_PhotoFilePath != null)
            {
                data1.Item1.ETP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ETP_PhotoFilePath);
            }

            if (data1.Item1.OtherAttachmentFileData != null)
            {
                data1.Item1.OtherAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.OtherAttachmentFileData);
            }

            if (data1.Item1.WQAttacmentFilePath != null)
            {
                data1.Item1.WQAttacmentFilePath = Models.CheckFile.Encrypt(data1.Item1.WQAttacmentFilePath);
            }

            if (data1.Item1.FLMeter_CalibrationCertFilePath != null)
            {
                data1.Item1.FLMeter_CalibrationCertFilePath = Models.CheckFile.Encrypt(data1.Item1.FLMeter_CalibrationCertFilePath);
            }

            if (data1.Item1.WAuditAttachmentFileData != null)
            {
                data1.Item1.WAuditAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.WAuditAttachmentFileData);
            }
            if (data1.Item1.SCDetails.TelemetryVendorDetail != null && data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath != null)
            {
                data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath = Models.CheckFile.Encrypt(data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath);
            }
            ViewData["SelfInspectionList"] = data1.Item1;
            var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ApplicationCode);
            ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
            var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ApplicationCode, "INSPECTION");
            WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
            WorkflowMeterData.Item1.Where(x => x.DataFilePdfPath != null).ToList().ForEach(x => x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath));
            WorkflowMeterData.Item1.Where(x => x.DataFileExcelPath != null).ToList().ForEach(x => x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath));
            ViewBag.workflowMeterData = WorkflowMeterData.Item1;
            var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ApplicationCode, "INSPECTION");

            GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
            ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
            var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ApplicationCode, "INSPECTION");

            if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
            {
                data1.Item1.PZ_isConstructed_String = PiezometerDetails.Item1.PZ_isConstructed;
                data1.Item1.PZ_Remarks = PiezometerDetails.Item1.PZ_Remarks_Part2;
                PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                PiezometerDetails.Item1.ListPZDetails.Where(x => x.DataAttachmentPath != null).ToList().ForEach(x => x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath));
                PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
                ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
            }

            var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(ApplicationCode);
            ViewBag.ExcessQuantumWD = rData.Item1;
        }

        public async System.Threading.Tasks.Task GetSelfComplianceForView(Int64? AppCode)
        {
            long ln_AppCode = Convert.ToInt64(AppCode);

            var data = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceSummary(new Guid(), ln_AppCode);
            data.Item1.SelfComplianceDetailPart2.ARRWH_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ARRWH_PhotoFilePath_Part2);
            data.Item1.SelfComplianceDetailPart2.ARRWH_ReportFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ARRWH_ReportFilePath_Part2);
            data.Item1.SelfComplianceDetailPart2.STP_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.STP_PhotoFilePath_Part2);
            data.Item1.SelfComplianceDetailPart2.ETP_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ETP_PhotoFilePath_Part2);
            data.Item1.SelfComplianceDetailPart2.AnyOtherAttachmentFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.AnyOtherAttachmentFilePath_Part2);
            data.Item1.SelfComplianceDetailPart2.WQAttacmentFilePath = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.WQAttacmentFilePath);
            data.Item1.SelfComplianceDetailPart2.FLMeter_CalibrationCertFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.FLMeter_CalibrationCertFilePath_Part2);
            if (data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3 != null)
            {
                data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3);
            }

            ViewData["SelfComplianceList"] = data.Item1;
            var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ln_AppCode);
            ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
            var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ln_AppCode, "COMPLIANCE");
            WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
            ViewBag.workflowMeterData = WorkflowMeterData.Item1;
            var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "COMPLIANCE");
            GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
            ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
            var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "COMPLIANCE");
            if (PiezometerDetails.Item1.PZ_isConstructed != null)
            {
                data.Item1.SelfComplianceDetailPart2.PZ_isConstructed = PiezometerDetails.Item1.PZ_isConstructed;
                data.Item1.SelfComplianceDetailPart2.PZ_Remarks_Part2 = PiezometerDetails.Item1.PZ_Remarks_Part2;
            }
            PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
            PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
            ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
            ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
        }

        public async System.Threading.Tasks.Task GetSiteInspectionForView(Int64? AppCode)
        {
            long ln_AppCode = Convert.ToInt64(AppCode);
            var DataSiteInspection = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(ln_AppCode);
            if (DataSiteInspection.Item1 != null)
            {
                DataSiteInspection.Item1.PhotoPath_STP = Models.CheckFile.Encrypt(DataSiteInspection.Item1.PhotoPath_STP);
                var dataRS_siteInspec = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(ln_AppCode, DataSiteInspection.Item1.SiteInspectionID);
                dataRS_siteInspec.Item1.ToList().ForEach(x =>
                {
                    x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                    x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString());
                });
                var ListRS_INSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "INSIDE").ToList(); // Filter based on LocationOfStructure;
                var ListRS_OUTSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "OUTSIDE").ToList(); // Filter based on LocationOfStructure;
                ViewData["ListRS_INSIDE"] = ListRS_INSIDE;
                ViewData["ListRS_OUTSIDE"] = ListRS_OUTSIDE;
                var dataPZ_siteInspec = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(ln_AppCode);
                dataPZ_siteInspec.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                ViewData["SiteInspection_PZDetails"] = dataPZ_siteInspec.Item1;
            }

            var dataRebate_siteInspec = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(ln_AppCode);
            var newData = await _internal.siteInspection.GetListConditionAsPerNOC(ln_AppCode);

            ViewData["ConditionAsPerNOC"] = newData.Item1;
            ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
            ViewData["siteinspecAvailableRebateDetails"] = dataRebate_siteInspec.Item1;
            
        }

        public async System.Threading.Tasks.Task GetNOCAPChargesPendingForView(Int64? AppCode)
        {
            long ln_AppCode = Convert.ToInt64(AppCode);
            var result = await _internal.renewableCapPayment.NOCAPPendingChargeForApprovalReport(ln_AppCode);
            if (result.Item3 == 1)
            {
                ViewData["NOCAP_Charge_Verification"] = result.Item1;
                ViewData["NOCAP_Charge_Details"] = result.Item2;
                var filePath = result.Item5; // Inspect this value
                if (filePath != null)
                {
                    string encryptedFilePath = Models.CheckFile.Encrypt(filePath);
                    ViewBag.NOCAP_NocapNOCFilePathID = encryptedFilePath;
                }
                else
                {
                    // Log or handle the case where filePath is null
                }
            }

        }
        public async Task<IActionResult> PaymentHead(long AppCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Penalties = await _internal.evaluationStageDetailNew.PenaltiesOnInspectionForRenew(AppCode);
                if (Penalties.Item2 == 1)
                {
                    ViewBag.PenaltiesDatas = Penalties.Item1;
                    ViewBag.PenaltiesDatasIsImposed = Penalties.Item1.Exists(x => x.UserId > 0);
                }

                ViewBag.ApplicationCode = AppCode;
                //var result = await _internal.renewableCapPayment.GetRenewPendingChargeDetails(AppCode);
                //ViewBag.ListOfPaymentHead = result.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }


        #region EXPORT INVOICE (BY ANKUR 26-12-2024)
        [HttpPost]
        public async Task<ActionResult> ExportInvoice(IFormFile pdf, string ApplicationCode, string StateCode, long InvoiceId, string ForwardUser)
        {
            //var data = HttpContext.Session.GetString("SessionUser");
            //var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            long lng_AppCode = Convert.ToInt64(ApplicationCode);
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                var userActionDetails = new IN_EvaluationOfficerActionDetails
                {
                    FromUser = InternalUserName,
                    ForwardUserName = ForwardUser,
                };
                if (IsSMSFired)
                {
                    objEmailBodyContant.QueryEvent = enumQueryEvent.NOCGenerated;
                    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                }
                if (InvoiceId > 0)
                {
                    if (pdf == null || pdf.Length == 0)
                    {
                        return BadRequest("Invalid PDF file.");
                    }

                    using (MemoryStream ms = new MemoryStream())
                    {
                        await pdf.CopyToAsync(ms);
                        byte[] pdfBytes = ms.ToArray();

                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        //long userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("InternalUserId")));
                        Int32 userID = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                        string filename = lng_AppCode + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "Invoice.pdf"; // Change the filename if needed
                        string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice");

                        if (!Directory.Exists(folderpath))
                        {
                            Directory.CreateDirectory(folderpath);
                        }

                        string filePath = Path.Combine(folderpath, filename);
                        string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice", filename);
                        string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice");

                        CreateQRCode(filePath);

                        // Save the PDF to the specified folder
                        System.IO.File.WriteAllBytes(filePath, pdfBytes);

                        UploadFile objModel = new UploadFile
                        {
                            ApplicationCode = lng_AppCode,
                            FolderPath = filePath1,
                            FileDrive = appSettings.Value.DriveLocation,
                            FileType = "Invoice",
                            isActive = true,
                            IsDeleted = false,
                            CreatedBy = userID, // Assuming userId is a nullable int
                            InvoiceId = InvoiceId,
                        };
                        var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                        if (result.Item2 == 1)
                        {
                            // TempData["Return_Error"] = "PDF saved successfully";
                            // return RedirectToAction("Generate_NOC", new { ApplicationCode, StateCode });
                            // Return the file as a FileResult
                            return Json(new { success = true, message = "PDF saved successfully", ApplicationCode = lng_AppCode, StateCode = StateCode });
                        }
                        else
                        {
                            return Json(new { success = false, message = $"Error saving PDF: {result.Item3}" });
                        }
                    }
                }
                else
                {
                    return Json(new { success = true, message = "Generate Noc", ApplicationCode = lng_AppCode, StateCode = StateCode });
                }

            }
            catch (Exception ex)
            {
                // Handle exceptions
                return Json(new { success = false, message = $"Error saving PDF: {ex.Message}" });
            }
        }
        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            return Json(data);
        }
        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
            ViewBag.AllApplicationSubType = data;
            return Json(data);
        }
        #endregion

        public async Task<IActionResult> ECPenaltyApproval(long InternalUserId)
        {
            List<ApplicationBasicDetails> ListofData = new List<ApplicationBasicDetails>();
            long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            try
            {
                var result = await _ppUnitOfWork.finalSubmission.GetECPenaltyByInternalUser(UserId);
                return View(result.Item1);
            }
            catch (Exception ex)
            {
                return View(ListofData);
            }
        }
        public async Task<IActionResult> ECPenaltyApprovalDetails(long ApplicationCode)
        {
            ECAndPenaltyRemoval objData = new ECAndPenaltyRemoval(); 
            try
            {
                var result = await _ppUnitOfWork.finalSubmission.GetECPenaltyRemoval(ApplicationCode);
                if (result.Item2 == 1 && result.Item1 != null)
                {
                    objData = result.Item1;
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View(objData);
        }

        [HttpPost]
        public async Task<IActionResult> ECPenaltyRemoval(ECAndPenaltyRemoval objData, string SaveDraft1)
        {
            long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            try
            { 
                objData.CreatedBy = UserId;
                if (SaveDraft1 == "Reject" || objData.Mode== "Reject")
                {
                    objData.IsApprove = false;
                    var result = await _ppUnitOfWork.finalSubmission.UpsertECPenaltyRemoval(objData, "APPROVAL");
                    if (result.Item1 == 1)
                    {
                        TempData["Return_Success"] = result.Item2;
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item2;

                    }
                    return RedirectToAction("ECPenaltyApproval", "HOD_RD_Approval", new { Area = "Internal", InternalUserId = UserId });
                }
                if (SaveDraft1 == "Submit" || objData.Mode == "Submit")
                {
                    objData.IsApprove = true;
                    if (objData.ApprovalFilePathPdf != null)
                    {
                        var A_result = await UploadFileForECPenalty(objData.ApplicationCode.ToString(), objData.PP_AppliedBy_StateCode.ToString(), objData.ApprovalFilePathPdf, _appSettings);
                        if (A_result.Item1 == 1)
                        {
                            objData.ApprovalFilePath = A_result.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = A_result.Item2;
                            return RedirectToAction("ECPenaltyApproval", "HOD_RD_Approval", new { Area = "Internal", InternalUserId = UserId });
                        }
                    }
                    var result = await _ppUnitOfWork.finalSubmission.UpsertECPenaltyRemoval(objData, "APPROVAL");
                    if (result.Item1 == 1)
                    {
                        TempData["Return_Success"] = result.Item2;
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item2;

                    }
                    return RedirectToAction("ECPenaltyApproval", "HOD_RD_Approval", new { Area = "Internal", InternalUserId = UserId });
                }
                else
                {

                    return RedirectToAction("ECPenaltyApproval", "HOD_RD_Approval", new { Area = "Internal", InternalUserId = UserId });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("ECPenaltyApproval", "HOD_RD_Approval", new { Area = "Internal", InternalUserId = UserId });
            }
        }

        public async Task<(int, string, string)> UploadFileForECPenalty(string AppCode, string StateCode, IFormFile objFile, IOptions<AppSettings> appSettings)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                {
                    string FolderNameForSelfCompliance = "EC_PENALTY_REMOVE_REQUEST";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = "EC_PENALTY_WAIVEOFF_APPROVE" + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }
    }
}
