using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Domain.Entities.Common;
using System;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Data.DataAccess.Report;
using System.Data;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using System.Net.Mail;
using QRCoder;
using System.Drawing;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using System.Xml.Linq;
using eNiwarn.Controllers;
using static Dapper.SqlMapper;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System.Reflection.Emit;
using eNiwarn.Infrastructure.Interface.Admin;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Newtonsoft.Json.Converters;
using static System.Runtime.InteropServices.JavaScript.JSType;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class EvaluationProcessStageController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IAdminUnitOfWork _AdunitOfWork;

        public EvaluationProcessStageController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IConfiguration configuration, IAdminUnitOfWork adunitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _configuration = configuration;
            _AdunitOfWork = adunitOfWork;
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

        public async Task<IActionResult> EvaluationProcessIndex(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            //ValidateUser();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }

                string ActionName = "";
                if (ActionId == ((int)enumWFActionStatus.Received).ToString())
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == ((int)enumWFActionStatus.Return).ToString())
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Forward).ToString())
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Reject).ToString())
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.RaiseQuery).ToString())
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "EvaluationStage";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);
                if (Data.Item2 == 1)
                {
                    CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                    ObjCount.AllCount = Data.Item1.Count();
                    ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                    ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                    ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                    ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                    ObjCount.FilterName = "Inbox";
                    ViewData["InternalApplicationMovementCounter"] = ObjCount;
                    if (AppTypeCode == 0)
                    {
                        listAppBasicDetail = Data.Item1.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                    var Datas = await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                    if (Datas.Item2 == 1)
                    {
                        ViewData["ApplicationMovementCounter"] = Datas.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = Datas.Item3;
                    }
                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public async Task<IActionResult> EvaluationProcess(Int64 ApplicationCode)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
                // var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));
                //-----Additional Attach---> 
                var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewData["AdditionalDatas"] = result.Item1;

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

                //ValidateUser();
                CommanDropDownBind();
                await GetAllGeology();
                AcceptOrRaiseQuery();
                await Get_M_DoubleTaxation(ApplicationCode);
                await PaymentHead(ApplicationCode);
                GetRevivalOptions();
                await GetRevivalWaiveOff(ApplicationCode);
                FormEvaluationDetails(ApplicationCode);
                // GetSelfInspectionForView();
                MovementHistoryDetails(Convert.ToString(ApplicationCode));
                RaiseQueryDetail(Convert.ToInt64(ApplicationCode));
                GetActionStatus(Convert.ToInt64(ApplicationCode));
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculateCharges(ApplicationCode);

                ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(ApplicationCode.ToString());

                await GetAllAppTypeName();
                var datas2 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                ViewBag.ApplicationBasicDetail = datas2.Item1;
                await GetAllApplicationSubType(datas2.Item1.ApplicationTypeCode);

                //double TotalValue = 0;
                //var chargeCalculation2 = chargeCalculationData.Item1
                //	.Where(x => x.C2 != null && x.C2.Contains("Total Charges"))
                //	.FirstOrDefault();

                //if (chargeCalculation2 != null && !string.IsNullOrEmpty(chargeCalculation2.C11))
                //{
                //	TotalValue = Convert.ToDouble(chargeCalculation2.C11);
                //}
                //	double TotalValue = Convert.ToDouble(chargeCalculationData.Item1.Where(x => x.C2.Contains("Total Charges") && x.C2 != null && x.C2 != "").FirstOrDefault().C11);

                ViewData["ChargeCalculation"] = chargeCalculationData.Item1;
                ViewBag.PFMS_HeadWiseFinalPayment = chargeCalculationData.Item2;
                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = ApplicationCode;
                var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;
                //var EacSummary = await _internal.EACNew.sp_IN_EACSummary(ApplicationCode);
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
                if (Datass.Item1.applicationPurpose.AppPurposeCode == 2)
                {
                    await GetSelfInspectionForView(Datass.Item1.ApplicationCode);
                    //if (Datass.Item1.RefAppCode !=null)
                    //{
                    //    await GetSelfComplianceForView(Datass.Item1.RefAppCode);
                    //}

                    if (Datass.Item1.RefNOCNumber != null)
                    {
                        await GetNOCAPChargesPendingForView(Datass.Item1.ApplicationCode);
                        var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(Datass.Item1.ApplicationCode);
                        ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                        ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();
                        var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(Datass.Item1.ApplicationCode, Datass.Item1.RefNOCNumber);
                        ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;



                        if (Datass.Item1.IsAvailRebate == true)
                        {
                            await GetSiteInspectionForView(Datass.Item1.ApplicationCode);
                        }
                    }
                }

                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;
                //ViewBag.EacSummary = EacSummary;
                var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
                ViewBag.RecommendedChangeQuantumListReportCount = data_RecommendedChangeQuantumListReport.Item1.Count;
                var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                ViewBag.EACDatasummaryListCount = EacSummaryGet.Item1.eAC_Schedules.Count;
                if (result_ApplicationChargeCalculate.Item2 == 1)
                {
                    var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    //datas.Item1.Attachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                    if (datas.Item2 != 0)
                    {
                        var ValidateReturnValue = await _internal.evaluationStageDetailNew.SP_IN_ValidateApplication_EvaluationStage(ApplicationCode, "", UserId, Convert.ToInt32(RoleId[0]));
                        if (ValidateReturnValue.Item2 != 0)
                        {
                            int Geology = datas.Item1.evaluationStageDetail.Geology;
                            await SP_IN_GetUserAssignDetailFromEO(ApplicationCode, 0, Geology);
                        }
                        else
                        {
                            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
                            Users_Internal Obj = new Users_Internal();
                            Obj.UserID = 0;
                            Obj.UserName = "";
                            ListUsers_Internaln.Add(Obj);
                            ViewBag.GetListUsers = ListUsers_Internaln;

                        }

                        string encryptedFilePath = Models.CheckFile.Encrypt(datas.Item4);
                        ViewBag.EvaluationFilePath = encryptedFilePath;
                        //CreateQRCode(datas.Item4);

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
                        TempData["Return_Error"] = datas.Item3;
                        return View();
                    }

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
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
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
        public async Task<ActionResult> GetRevivalWaiveOff(long ApplicationCode)
        {
            var data = await _ppUnitOfWork.appBasicDetails.GetRevivalWaiveOff(ApplicationCode);
            if (data.Item2 == 1)
            {
                if (data.Item1.RevivalWaiveOffFilePath != null && data.Item1.RevivalWaiveOffFilePath != "")
                {
                    data.Item1.RevivalWaiveOffFilePath = Models.CheckFile.Encrypt(data.Item1.RevivalWaiveOffFilePath);
                }
                if (data.Item1.EORevivalWaiveOffFilePath != null && data.Item1.EORevivalWaiveOffFilePath != "")
                {
                    data.Item1.EORevivalWaiveOffFilePath = Models.CheckFile.Encrypt(data.Item1.EORevivalWaiveOffFilePath);
                }
                ViewData["RevivalWaiveOffData"] = data.Item1;
            }
            return Json(data);

        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EvaluationProcess(ApplicationBasicDetails objentity, bool IsQuantum_Change)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                var ResRestriction = await _internal.evaluationStageDetails.CheckRestrictionEO_ForceEACProcess(objentity.ApplicationCode);
                if (ResRestriction.Item1 == 0)
                {
                    TempData["Return_Warning"] = ResRestriction.Item2;
                    return RedirectToAction("EvaluationProcess", "EvaluationProcessStage", new { ApplicationCode = objentity.ApplicationCode });
                }
                else
                {
                    //if (objentity.evaluationStageDetail.IsQuantumChange == true && objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward)
                    //{
                    //    var Datas = await _internal.evaluationStageDetailNew.sp_RecommendedQuantumKLD(objentity.ApplicationCode, objentity.EAC_Details.QuantumKLD, objentity.EAC_Details.QuantumKLY, objentity.EAC_Details.DeWateringQuantumKLD, objentity.EAC_Details.DeWateringQuantumKLY, objentity.EAC_Details.QuantumChangeRemarks, objentity.iN_EvaluationOfficerActionDetails.InternalUser_Id);
                    //    if (Datas.Item3 == 1) // No Work Flow Changes
                    //    {
                    //        ViewData["ReturnValue"] = Datas.Item1;
                    //        //ViewData["ReturnMessage"] = Datas.Item2;
                    //        TempData["Return_Success"] = Datas.Item2;
                    //        //return RedirectToAction("EvaluationProcess", "EvaluationProcessStage", objentity.ApplicationCode);
                    //        return RedirectToAction("EvaluationProcess", "EvaluationProcessStage", new { ApplicationCode = objentity.ApplicationCode });
                    //    }
                    //    else if (Datas.Item3 == 2) //  Work Flow Changes
                    //    {
                    //        ViewData["ReturnValue"] = Datas.Item1;
                    //        //ViewData["ReturnMessage"] = Datas.Item2;
                    //        TempData["Return_Success"] = Datas.Item2;
                    //        //return RedirectToAction("EvaluationProcess", "EvaluationProcessStage", objentity.ApplicationCode);
                    //        return RedirectToAction("EvaluationProcess", "EvaluationProcessStage", new { ApplicationCode = objentity.ApplicationCode });
                    //    }
                    //    else if (Datas.Item3 == 3) // Office &  Work Flow Changes
                    //    {
                    //        ViewData["ReturnValue"] = Datas.Item1;
                    //        //ViewData["ReturnMessage"] = Datas.Item2;
                    //        TempData["Return_Success"] = Datas.Item2;
                    //        return RedirectToAction("EvaluationProcessIndex", "EvaluationProcessStage");
                    //    }
                    //}

                    int ActionStageId = 0;
                    //ValidateUser();

                    foreach (var item in objentity.EOAttachment)
                    {
                        if (item.EO_IsValidAndRaiseQuery == 1)
                        {
                            item.EO_IsRaisedQuery = false;
                            item.EO_IsValid = true;
                        }
                        else
                        {
                            item.EO_IsRaisedQuery = true;
                            item.EO_IsValid = false;
                        }
                    }
                    if (objentity.RaiseQuerySelfInspection != null && objentity.ApplicationPurposeCode == 2)
                    {
                        foreach (var item in objentity.RaiseQuerySelfInspection)
                        {
                            if (item.SelfInspectionAction == 1)
                            {
                                item.EO_IsRaisedQuery = false;
                                item.EO_IsRaisedQueryVerified = true;
                            }
                            else
                            {
                                item.EO_IsRaisedQuery = true;
                                item.EO_IsRaisedQueryVerified = false;
                            }
                        }
                        if (objentity.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionAction == 0 && x.SelfInspectionHeadId == 1))
                        {
                            objentity.RaiseQuerySelfInspection.Where(x => x.SelfInspectionHeadId == 2 || x.SelfInspectionHeadId == 3).ToList().ForEach(y => { y.SelfInspectionAction = 0; y.EO_IsRaisedQuery = true; y.QueryRemarks = "Refer Self Inspection Details Section Query"; y.EO_IsRaisedQueryVerified = false; });
                        }
                        else if (objentity.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionAction == 0 && x.SelfInspectionHeadId == 2))
                        {
                            objentity.RaiseQuerySelfInspection.Where(x => x.SelfInspectionHeadId == 3).ToList().ForEach(y => { y.SelfInspectionAction = 0; y.EO_IsRaisedQuery = true; y.QueryRemarks = "Refer Water Flow Meter Section Query"; y.EO_IsRaisedQueryVerified = false; });
                        }

                        eNiwarn.Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new eNiwarn.Domain.Entities.PP.SelfCompliance.SelfInspection();
                        var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(objentity.ApplicationCode);
                        if (rInspData.Item2 == 1)
                        {
                            objInsp = rInspData.Item1;
                        }
                        if (objInsp.WFMInstalledNos == 0 && objInsp.WFMInstalled == false)// If Work Flowmeter not installed then They Can't Raise query on Work Flowmeter page
                        {
                            var itemToRemove = objentity.RaiseQuerySelfInspection.SingleOrDefault(r => r.SelfInspectionHeadId == 2);
                            objentity.RaiseQuerySelfInspection.Remove(itemToRemove);
                        }
                    }

                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    objentity.CreatedBy = UserId;
                    // Insert EO Remarks Either Raised Query Or Not
                    //
                    var SI_RData = await _internal.evaluationStageDetailNew.UpsertSelfInspectionEoRemarks(objentity);
                    ///////
                    var InternalUserName = HttpContext.Session.GetString("InternalUserName");
                    string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                    string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                    string Query1 = "";
                    string Query2 = "";
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                    if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward && objentity.ApplicationPurposeCode == 2 && objentity.JsonDataForPenalty != null && objentity.JsonDataForPenalty != "")
                    {
                        bool IsImposeNCPenalty = objentity.IsImposePenality.ToUpper() == "YES" ? true : false;
                        var ImposeNonCompliancePenalty1 = await _internal.evaluationStageDetailNew.SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty(objentity.ApplicationCode, objentity.JsonDataForPenalty, UserId, SystemIP, Query1, IsImposeNCPenalty);
                    }

                    List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                    objentity.evaluationStageDetail.isActive = true;
                    objentity.evaluationStageDetail.ApplicationCode = objentity.ApplicationCode;
                    objentity.evaluationStageDetail.CreatedBy = UserId;

                    objentity.iN_EvaluationOfficerActionDetails.ApplicationCode = objentity.ApplicationCode;
                    objentity.iN_EvaluationOfficerActionDetails.CreatedBy = UserId;
                    objentity.iN_EvaluationOfficerActionDetails.isActive = true;
                    objentity.iN_EvaluationOfficerActionDetails.StageID = ActionStageId;

                    var userActionDetails = new IN_EvaluationOfficerActionDetails
                    {
                        FromUser = InternalUserName,
                        ForwardUserName = objentity.iN_EvaluationOfficerActionDetails.ForwardUserName
                    };

                    var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(objentity.ApplicationCode);
                    // var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                    if (IsSMSFired)
                    {
                        objEmailBodyContant.ApplicationCode = objentity.ApplicationCode;
                        objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                        objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                        if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.RaiseQuery)
                        {
                            objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                        }
                        objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                        objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                        objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                        objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                    }

                    if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.RaiseQuery)
                    {
                        var data = await _internal.evaluationStageDetailNew.SP_IN_RaiseQuery(objentity);
                        if (data.Item2 == 1)
                        {
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationQueryRaise;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                            }
                        }
                        ViewData["ReturnValue"] = objentity.OutputID;
                        ViewData["ReturnMessage"] = objentity.ErrorMessage;
                        SetSessionValue(objentity.OutputID, objentity.ErrorMessage);
                    }
                    else
                    {
                        Attachments attachment = new Attachments();
                        if (objentity.FileName != null)
                        {
                            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                            attachment = await Models.FileAttachment.FileUpload(objentity.FileName, objentity.StateCode.ToString(), objentity.ApplicationCode, appSettings, UserId, "EVO");
                            var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            attachment.AttachmentID = rData.Item1.AttachmentID;
                        }
                        objentity.UploadFileId = attachment.AttachmentID;

                        Int32 InternalUser_Id = objentity.iN_EvaluationOfficerActionDetails.InternalUser_Id;
                        var dataRaiseQuery = await _internal.evaluationStageDetailNew.SP_IN_ApplicationMovementHistory(objentity, InternalUser_Id, SystemIP);
                        ViewData["ReturnValue"] = objentity.OutputID;
                        ViewData["ReturnMessage"] = objentity.ErrorMessage;
                        SetSessionValue(objentity.OutputID, objentity.ErrorMessage);
                        if (objentity.OutputID != 0)
                        {
                            await _internal.evaluationStageDetailNew.SP_IN_EvaluationOfficerActionDetails(objentity.iN_EvaluationOfficerActionDetails);
                            ViewData["ReturnValue"] = objentity.OutputID;
                            ViewData["ReturnMessage"] = objentity.ErrorMessage;
                            SetSessionValue(objentity.OutputID, objentity.ErrorMessage);
                            if (objentity.OutputID != 0)
                            {
                                if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward || objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Reject)
                                {
                                    var data = await _internal.evaluationStageDetailNew.SP_IN_EvaluationStageDetail(objentity);
                                    if (objentity.evaluationStageDetail.OutputID != 0)
                                    {
                                        if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward || objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Reject)
                                        {
                                            if (objentity.IsEAC == true && objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward)
                                            {
                                                //if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward)
                                                //{
                                                //    objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationtoEACbyEO;
                                                //    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                                //    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                                                //}

                                                int EAC_Count = Convert.ToInt32(_configuration.GetSection("AppSettings:EAC_Count").Value);
                                                var data1 = await _internal.evaluationStageDetailNew.SP_IN_EAC_Initialize(objentity.ApplicationCode, InternalUser_Id, 1, UserId, EAC_Count);
                                            }
                                            //else if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward)
                                            //{
                                            //    objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationtoForwardByEO;
                                            //    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                            //    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);

                                            //}
                                            //else
                                            //{
                                            //    objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationtoRejectedbyEO;
                                            //    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                            //    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                                            //}

                                        }
                                        if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward && objentity.ApplicationPurposeCode == 2 && objentity.JsonDataForPenalty != null && objentity.JsonDataForPenalty != "")
                                        {
                                            bool IsImposeNCPenalty = objentity.IsImposePenality.ToUpper() == "YES" ? true : false;
                                            var ImposeNonCompliancePenalty1 = await _internal.evaluationStageDetailNew.SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty(objentity.ApplicationCode, objentity.JsonDataForPenalty, UserId, SystemIP, Query1, IsImposeNCPenalty);
                                        }
                                        if (objentity.ApplicationPurposeCode == 2)
                                        {
                                            bool IsImposeEQW = objentity.IsImposeEW.ToUpper() == "YES" ? true : false;
                                            var ImposeECONillegalQuantum = await _internal.evaluationStageDetailNew.sp_SelfInsp_ExcessQuantum_WD(objentity.ApplicationCode, objentity.ExcessQuantumWDByAppCodes, UserId, "INSERT_BY_EO", IsImposeEQW);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (objentity.IsImposePenality != null && objentity.ApplicationPurposeCode == 2)
                    {
                        if (objentity.IsImposePenality.ToUpper() != "YES" && objentity.iN_EvaluationOfficerActionDetails.ActionStatus != (int)enumWFActionStatus.RaiseQuery)
                        {
                            var rData = await _internal.evaluationStageDetailNew.DeletePenalityIfNotImpose(objentity.ApplicationCode, "PENALITY");
                        }
                    }
                    if (objentity.IsImposeEW != null && objentity.ApplicationPurposeCode == 2)
                    {
                        if (objentity.IsImposeEW.ToUpper() != "YES" && objentity.iN_EvaluationOfficerActionDetails.ActionStatus != (int)enumWFActionStatus.RaiseQuery)
                        {
                            var rData = await _internal.evaluationStageDetailNew.DeletePenalityIfNotImpose(objentity.ApplicationCode, "EXECESS_WD");
                        }
                    }
                    var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(objentity.ApplicationCode, Convert.ToInt64(UserId));

                    // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                    var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(objentity.ApplicationCode);
                    Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                    ///---------------------------------------------------------------

                    ViewData["AppBasicDetails"] = Datass.Item1;

                    var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    if (objentity.OutputID != 0)
                    {
                        TempData["Return_Success"] = objentity.ErrorMessage;
                    }
                    else
                    {
                        TempData["Return_Error"] = objentity.ErrorMessage;
                    }
                    if (datas.Item2 == 0)
                    {
                        ViewData["ReturnValue"] = datas.Item2;
                        ViewData["ReturnMessage"] = datas.Item3;
                    }
                    if (objentity.evaluationStageDetail.OutputID != 0 || objentity.OutputID != 0)
                    {
                        return RedirectToAction("EvaluationProcessIndex", "EvaluationProcessStage");
                    }
                    await PaymentHead(objentity.ApplicationCode);
                    AcceptOrRaiseQuery();
                    await GetAllGeology();
                    await Get_M_DoubleTaxation(objentity.ApplicationCode);

                    await SP_IN_GetUserAssignDetailFromEO(objentity.ApplicationCode, 0, 0);
                    CommanDropDownBind();
                    ActionStageId = GetActionStatus(objentity.ApplicationCode);
                    await MovementHistoryDetails(Convert.ToString(objentity.ApplicationCode));
                    await RaiseQueryDetail(Convert.ToInt64(objentity.ApplicationCode));
                    ChargeCalculation chargeCalculation = new ChargeCalculation();
                    chargeCalculation.ApplicationCode = objentity.ApplicationCode;
                    var chargeCalculationData = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(objentity.ApplicationCode, "All", "");
                    ViewBag.DataRateCalculation = chargeCalculationData.Item1;
                    var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                    ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                    return View(datas.Item1);
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EoRevivalWaiveOff(RevivalWaiveOff objData, int StateCode)
        {
            try
            {
                objData.InternalUserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                if (objData.EOIsRevivalFeeApplicable == true || (objData.EOIsRevivalFeeApplicable == false && objData.EoRevivalWaiveOffFilePdf != null))
                {
                    string PathRWO = Models.CheckFile.Decrypt(objData.EORevivalWaiveOffFilePath);
                    if (System.IO.File.Exists(PathRWO))
                    {
                        System.IO.File.Delete(PathRWO);
                    }
                }

                if (objData.EoRevivalWaiveOffFilePdf != null)
                {
                    // PDF 
                    var DataEWO = await Models.CheckFile.UploadFileForRevivalWOff(objData.ApplicationCode.ToString(), "EO_REVIVAL_WAIVE_OFF_PDF", StateCode.ToString(), objData.EoRevivalWaiveOffFilePdf, appSettings);
                    if (DataEWO.Item1 == 1)
                    {
                        objData.EORevivalWaiveOffFilePath = DataEWO.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataEWO.Item2;
                        return Json(new { result = "false", messageData = DataEWO.Item2, applicationCode = objData.ApplicationCode });
                    }
                }
                var res = await _ppUnitOfWork.appBasicDetails.RevivalFeeOff(objData, "EO");
                if (res.Item1 == 1)
                {
                    return Json(new { result = "true", messageData = res.Item2, applicationCode = objData.ApplicationCode });
                }
                else
                {
                    TempData["Return_Error"] = res.Item2;
                    return Json(new { result = "false", messageData = res.Item2, applicationCode = objData.ApplicationCode });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return Json(new { result = "false", messageData = ex.Message + " " + ex.InnerException?.ToString(), applicationCode = objData.ApplicationCode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantumChangeSection(string JsonData)
        {
            eNiwarn.Domain.Entities.Internal.EAC.EAC_Details objData = new Domain.Entities.Internal.EAC.EAC_Details();
            objData = Newtonsoft.Json.JsonConvert.DeserializeObject<eNiwarn.Domain.Entities.Internal.EAC.EAC_Details>(JsonData);
            long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            //ValidateUser();
            var Mesg = "";
            try
            {
                if (objData.QuantumKLD * 365 < objData.QuantumKLY && objData.QuantumKLD != 0)
                {
                    Mesg = "Abstraction Quantum KLY must be less or equal to [Abstraction KLD*365]";
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode });
                }
                if (objData.DeWateringQuantumKLD * 365 < objData.DeWateringQuantumKLY && objData.DeWateringQuantumKLD != 0)
                {
                    Mesg = "Dewatering Quantum KLY must be less or equal to [Dewatering KLD*365]";
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode });
                }
                var Datas = await _internal.evaluationStageDetailNew.sp_RecommendedQuantumKLD(objData.ApplicationCode, objData.QuantumKLD, objData.QuantumKLY, objData.DeWateringQuantumKLD, objData.DeWateringQuantumKLY, objData.SwimmingPoolQuantumKLD, objData.SwimmingPoolQuantumKLY, objData.QuantumChangeRemarks, UserId, objData.SpecialConditionforNOC, "EO");
                if (Datas.Item3 == 1) // No Work Flow Changes
                {
                    Mesg = Datas.Item2;
                }
                else if (Datas.Item3 == 2) //  Work Flow Changes
                {
                    Mesg = Datas.Item2;
                }
                else if (Datas.Item3 == 3) // Office &  Work Flow Changes
                {
                    Mesg = Datas.Item2;
                    return Json(new { result = "redirect", url = Url.Action("EvaluationProcessIndex", "EvaluationProcessStage") });
                }
                else
                {
                    Mesg = Datas.Item2;
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode, retVal = Datas.Item3 });
                }
                return Json(new { result = "true", messageData = Mesg, applicationCode = objData.ApplicationCode, retVal = Datas.Item3 });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = objData.ApplicationCode, retVal = 0 });
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateImposePenalitySection(string JsonDataForPenalty, long ApplicationCode, bool IsImposeNCPenalty)
        {
            try
            {
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                if (JsonDataForPenalty != null && JsonDataForPenalty != "")
                {
                    var result = await _internal.evaluationStageDetailNew.SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty(ApplicationCode, JsonDataForPenalty, UserId, SystemIP, "", IsImposeNCPenalty);
                    if (result.Item1 == 1)
                    {
                        return Json(new { result = "true", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                    else
                    {
                        return Json(new { result = "false", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                }
                else
                {
                    return Json(new { result = "false", messageData = "Data not Found", applicationCode = ApplicationCode });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = ApplicationCode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateImposeExcessQuantumWithdrawn(string JsonData, long ApplicationCode, bool IsImposeEQW)
        {
            List<eNiwarn.Domain.Entities.PP.SelfCompliance.ExcessQuantumWDByAppCode> ListOfData = new List<eNiwarn.Domain.Entities.PP.SelfCompliance.ExcessQuantumWDByAppCode>();
            ListOfData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<eNiwarn.Domain.Entities.PP.SelfCompliance.ExcessQuantumWDByAppCode>>(JsonData, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
            try
            {
                if (JsonData != null && JsonData != "")
                {
                    long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                    var result = await _internal.evaluationStageDetailNew.sp_SelfInsp_ExcessQuantum_WD(ApplicationCode, ListOfData, UserId, "INSERT_BY_EO", IsImposeEQW);
                    if (result.Item1 == 1)
                    {
                        return Json(new { result = "true", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                    else
                    {
                        return Json(new { result = "false", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                }
                else
                {
                    return Json(new { result = "false", messageData = "Data not Found", applicationCode = ApplicationCode });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = ApplicationCode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEoVerifiedStructures(string JsonData, long ApplicationCode)
        {
            eNiwarn.Domain.Entities.Internal.EOVerifiedStructures objData = new EOVerifiedStructures();
            objData = Newtonsoft.Json.JsonConvert.DeserializeObject<eNiwarn.Domain.Entities.Internal.EOVerifiedStructures>(JsonData, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
            try
            {
                if (JsonData != null && JsonData != "")
                {
                    long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                    var result = await _internal.evaluationStageDetailNew.UpdateEoVerifiedStructures(ApplicationCode, objData);
                    if (result.Item1 == 1)
                    {
                        return Json(new { result = "true", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                    else
                    {
                        return Json(new { result = "false", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                }
                else
                {
                    return Json(new { result = "false", messageData = "Data not Found", applicationCode = ApplicationCode });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = ApplicationCode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEoGeology(int GeologyId, long ApplicationCode)
        {
            try
            {
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var result = await _internal.evaluationStageDetailNew.UpdateEoGeology(ApplicationCode, GeologyId, UserId);
                if (result.Item1 == 1)
                {
                    return Json(new { result = "true", messageData = result.Item2, geoid = result.Item3, applicationCode = ApplicationCode });
                }
                else
                {
                    return Json(new { result = "false", messageData = result.Item2, geoid = result.Item3, applicationCode = ApplicationCode });
                }

            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, geoid = 0, applicationCode = ApplicationCode });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEoRemarksForAttachment(long AttachmentID, long ApplicationCode, string EoRemarks, bool EoAcceptOrRaise)
        {
            try
            {
                if (EoRemarks != null && EoRemarks != "")
                {
                    long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                    var result = await _internal.evaluationStageDetailNew.UpdateEoRemarksForAttachment(AttachmentID, ApplicationCode, EoRemarks, EoAcceptOrRaise);
                    if (result.Item1 == 1)
                    {
                        return Json(new { result = "true", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                    else
                    {
                        return Json(new { result = "false", messageData = result.Item2, applicationCode = ApplicationCode });
                    }
                }
                else
                {
                    return Json(new { result = "false", messageData = "Please enter remarks", applicationCode = ApplicationCode });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = ApplicationCode });
            }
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

        //[HttpPost]      
        //public async Task<IActionResult> EligibilityCheckGeology(long appCode , int geologyCode)
        //{
        //    try
        //    {
        //      var Datas=  await _internal.evaluationStageDetailNew.sp_EligibilityCheckGeology(appCode, geologyCode);

        //        if (Datas.Item1 == 1)
        //        {
        //            return Json(new { result = "true", mesg = Datas.Item2 });

        //        }
        //        else
        //        {
        //            return Json(new { result = "false", mesg = Datas.Item2 });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { result = "false", mesg = ex.Message });
        //    }
        //}

        //[HttpPost]      
        //public async Task<IActionResult> RecommendedQuantumKLD(long appCode, decimal quantum_KLD,decimal quantum_KLY,decimal deWateringQuantum_KLD,decimal deWateringQuantum_KLY,string quantumChangeRemarks)
        //{
        //    try
        //    {
        //        var Datas = await _internal.evaluationStageDetailNew.sp_RecommendedQuantumKLD(appCode, quantum_KLD, quantum_KLY, deWateringQuantum_KLD, deWateringQuantum_KLY, quantumChangeRemarks);

        //        if (Datas.Item1 == 1)
        //        {
        //            return Json(new { result = "true", mesg = Datas.Item2 });

        //        }
        //        else
        //        {
        //            return Json(new { result = "false", mesg = Datas.Item2 });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { result = "false", mesg = ex.Message });
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> GetUserAssignRecommendedChargeQuantumFromEO(long appCode, decimal quantum_KLD, int InternalActionStatus, int Geology)
        //{
        //    try
        //    {
        //        var Datas = await _internal.evaluationStageDetailNew.SP_IN_GetUserAssignRecommendedChargeQuantumFromEO(appCode, quantum_KLD, InternalActionStatus, Geology);

        //        if (Datas.Item2 == 1)
        //        {
        //            if (Datas.Item5 == 2)// office change 2 code then forward to HOD name with same EO 
        //            {
        //                var data_new = await _internal.evaluationStageDetailNew.SP_IN_GetUserAssignHOD_NameForEO_RecommendedChangeQuantum(appCode);                                     
        //                return Json(new { result = "true", mesg = Datas.Item3, data = Datas.Item1.ToList(), officeIDstatus = Datas.Item5, OfficeChangeMessage = Datas.Item6 , additionalData = data_new.Item1 });

        //                //var data_new = await SP_IN_GetUserAssignDetailFromEO(appCode, InternalActionStatus, Geology);                                     
        //                //return Json(new { result = "true", mesg = Datas.Item3, data = Datas.Item1.ToList(), officeIDstatus = Datas.Item5, OfficeChangeMessage = Datas.Item6 , additionalData = (object)data_new });
        //            }
        //            else
        //            {
        //                return Json(new { result = "true", mesg = Datas.Item3, data = Datas.Item1.ToList(), officeIDstatus = Datas.Item5, OfficeChangeMessage = Datas.Item6 });
        //            }                  

        //        }
        //        else
        //        {
        //            return Json(new { result = "false", mesg = Datas.Item3 });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { result = "false", mesg = ex.Message });
        //    }
        //}

        public async Task<IActionResult> SP_IN_GetUserAssignDetailFromEO(Int64 ApplicationCode, int InternalActionStatus, int Geology)
        {
            EvaluationStageDetail ObjEvaluationStageDetail = new EvaluationStageDetail();
            var Datas = await _internal.evaluationStageDetailNew.SP_IN_ValidateApplication_EvaluationStage(ApplicationCode, "", 0, 0);
            var DataEligibilityCheck = await _internal.evaluationStageDetailNew.sp_EligibilityCheckGeology(ApplicationCode, Geology);
            // ObjEvaluationStageDetail = Datas.Item1;
            int StageId = 0;
            string EACStatus = "";
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            if (InternalActionStatus == 1 || InternalActionStatus == 0)
            {
                if (Datas.Item2 == 1)
                {
                    var Data = await _internal.evaluationStageDetailNew.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Evaluation", InternalActionStatus, Geology);
                    foreach (Users_Internal action in Data.Item1)
                    {
                        Obj = new Users_Internal();
                        Obj.UserID = action.UserID;
                        Obj.UserName = action.UserName;
                        Obj.EACStatus = Data.Item4;
                        ListUsers_Internaln.Add(Obj);
                    }
                    EACStatus = Data.Item4;
                }
                else
                {
                    var Data = await _internal.evaluationStageDetailNew.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Evaluation", InternalActionStatus, Geology);
                    if (Data.Item1.Count() > 0)
                    {
                        foreach (Users_Internal action in Data.Item1)
                        {
                            Obj = new Users_Internal();
                            Obj.UserID = action.UserID;
                            Obj.UserName = action.UserName;
                            Obj.EACStatus = Data.Item4;
                            ListUsers_Internaln.Add(Obj);
                        }
                    }
                    else
                    {
                        Obj = new Users_Internal();
                        Obj.EACStatus = Data.Item4;
                        ListUsers_Internaln.Add(Obj);
                    }
                }
            }
            else if (InternalActionStatus == 4)
            {
                var Data = await _internal.evaluationStageDetailNew.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Evaluation", InternalActionStatus, Geology);
                foreach (Users_Internal action in Data.Item1)
                {
                    Obj = new Users_Internal();
                    Obj.UserID = action.UserID;
                    Obj.UserName = action.UserName;
                    Obj.EACStatus = Data.Item4;

                    ListUsers_Internaln.Add(Obj);
                }

                EACStatus = Data.Item4;
            }
            ViewBag.EACStatus = "Not Applicable";
            ViewBag.GetListUsers = ListUsers_Internaln;

            if (DataEligibilityCheck.Item1 == 1)
            {
                return Json(new { result = "true", mesg = DataEligibilityCheck.Item2, data = ListUsers_Internaln.ToList() });

            }
            else
            {
                return Json(new { result = "false", mesg = DataEligibilityCheck.Item2, data = ListUsers_Internaln.ToList() });
            }

        }

        public async System.Threading.Tasks.Task GetAllGeology()
        {
            try
            {
                var data = await _unitOfWork.CommonRepository.SP_M_GetGeology();
                if (data.Item2 == 1)
                {
                    ViewBag.AllGeology = data.Item1;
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
        public void GetRevivalOptions()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "Y",B_Value=true},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "N",B_Value=false}
                };
            ViewBag.RevivalOptions = CommonChar;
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

        public void AcceptOrRaiseQuery()
        {
            EnumComman Obj = new EnumComman();
            List<EnumComman> ListOffice = new List<EnumComman>();
            Obj = new EnumComman();
            Obj.Value = 1;
            Obj.Text = "Accept";
            ListOffice.Add(Obj);
            Obj = new EnumComman();
            Obj.Value = 0;
            Obj.Text = "Raise Query";
            ListOffice.Add(Obj);
            ViewBag.AcceptOrRaiseQuery = ListOffice;
        }

        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            try
            {
                StagewiseActions Obj = new StagewiseActions();
                List<StagewiseActions> ListAction = new List<StagewiseActions>();
                var Data = _internal.evaluationStageDetailNew.GetActionStatus(ApplicationCode, "EO");
                if (Data.Result.Item2 == 1)
                {
                    foreach (StagewiseActions action in Data.Result.Item1)
                    {
                        Obj = new StagewiseActions();
                        Obj.ActionID = action.ActionID;
                        Obj.StageID = action.StageID;
                        Obj.ActionStatus = action.ActionStatus;
                        ListAction.Add(Obj);
                    }
                    StageId = ListAction[0].StageID;
                    ViewBag.GetActionStatus = ListAction;
                }
                else
                {
                    StageId = ListAction[0].StageID;
                    ViewBag.GetActionStatus = ListAction;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return StageId;
        }

        public void SetSessionValue(long ReturnValue, string ReturnMessage)
        {
            HttpContext.Session.SetInt32("ReturnValue", 0);
            HttpContext.Session.SetString("ReturnMessage", "");
            HttpContext.Session.SetInt32("ReturnValue", Convert.ToInt32(ReturnValue));
            HttpContext.Session.SetString("ReturnMessage", ReturnMessage);
        }

        #region Evaluation Out Box Query 

        public async Task<IActionResult> EvaluationProcessOutBox(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            //ValidateUser();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == ((int)enumWFActionStatus.Received).ToString())
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == ((int)enumWFActionStatus.Return).ToString())
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Forward).ToString())
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Reject).ToString())
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.RaiseQuery).ToString())
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "EvaluationOutBox";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);
                if (Data.Item2 == 1)
                {
                    CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                    ObjCount.AllCount = Data.Item1.Count();
                    ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                    ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                    ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                    ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                    ObjCount.FilterName = "OutBox";
                    ViewData["InternalApplicationMovementCounter"] = ObjCount;

                    if (AppTypeCode == 0)
                    {
                        listAppBasicDetail = Data.Item1.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                    var Datas = await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                    if (Datas.Item2 == 1)
                    {
                        ViewData["ApplicationMovementCounter"] = Datas.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = Data.Item3;
                    }

                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        #endregion

        #region Action and Application Flow Viewer Details

        public async Task<IActionResult> ActionAndApplicationFlowViewer(long ApplicationCode)
        {
            try
            {
                int UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
                // var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));
                //---Additional Attach ---->
                var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewData["AdditionalDatas"] = result.Item1;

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
                //ValidateUser();
                MovementHistoryDetails(Convert.ToString(ApplicationCode));
                RaiseQueryDetail(Convert.ToInt64(ApplicationCode));
                FormEvaluationDetails(ApplicationCode);
                await PaymentHead(ApplicationCode);

                //---OldNOC-->
                await GetNOCAPChargesForOldNOC(ApplicationCode, UserId);
                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = ApplicationCode;
                var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;

                var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
                var EacSummary = await _internal.EACNew.sp_IN_EACSummary(ApplicationCode);
                ViewBag.EacSummary = EacSummary;
                var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;


                if (result_ApplicationChargeCalculate.Item2 == 1)
                {
                    var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();

                    var ValidateReturnValue = await _internal.evaluationStageDetailNew.SP_IN_ValidateApplication_EvaluationStage(ApplicationCode, "", UserId, Convert.ToInt32(RoleId[0]));
                    if (ValidateReturnValue.Item2 != 0)
                    {
                        SP_IN_GetUserAssignDetailFromEO(ApplicationCode, 0, 0);
                    }
                    else
                    {
                        List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
                        Users_Internal Obj = new Users_Internal();
                        Obj.UserID = 0;
                        Obj.UserName = "";
                        ListUsers_Internaln.Add(Obj);
                        ViewBag.GetListUsers = ListUsers_Internaln;

                    }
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
                        //ViewData["ReturnValue"] = datas.Item2;
                        TempData["Return_Error"] = datas.Item3;
                    }
                    return View(datas.Item1);
                }
                else
                {
                    ViewData["FinalSubmissionViewModelList"] = null;
                    //ViewData["ReturnValue"] = result_ApplicationChargeCalculate.Item2;
                    if (result_ApplicationChargeCalculate.Item2 == 0)
                    {
                        TempData["Return_Error"] = result_ApplicationChargeCalculate.Item3;
                    }
                    //ViewData["ReturnMessage"] = result_ApplicationChargeCalculate.Item3;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        #endregion
        public async Task<IActionResult> QueryRaisedIndex(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            //ValidateUser();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == ((int)enumWFActionStatus.Received).ToString())
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == ((int)enumWFActionStatus.Return).ToString())
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Forward).ToString())
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Reject).ToString())
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.RaiseQuery).ToString())
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "AppRaiseQuery";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);
                if (Data.Item2 == 1)
                {
                    CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                    ObjCount.AllCount = Data.Item1.Count();
                    ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                    ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                    ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                    ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                    ObjCount.FilterName = "Query Raised";
                    ViewData["InternalApplicationMovementCounter"] = ObjCount;
                    if (AppTypeCode == 0)
                    {
                        listAppBasicDetail = Data.Item1.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                    var Datas = await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                    if (Datas.Item2 == 1)
                    {
                        ViewData["ApplicationMovementCounter"] = Datas.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = Data.Item3;
                    }

                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        #region OPEN FILE

        public IActionResult ViewFile(string fileName)
        {
            try
            {
                //fileName = Models.CheckFile.Decrypt(fileName);
                //string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                //string decryptedFileName = BaseUrl + fileName;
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

        #endregion
        public IActionResult ViewFilePage(string fileName)
        {
            try
            {
                string decryptedFileName = Models.CheckFile.Decrypt(fileName);
                // Assuming decryptedFileName is the correct file path after decryption
                if (System.IO.File.Exists(decryptedFileName))
                {
                    return PhysicalFile(decryptedFileName, "application/pdf");
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> MovementHistoryReport()
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                var result = await _movementHistroyReport.Sp_MovementHistoryReport("ONLOAD", DateTime.Now, DateTime.Now, "");
                if (result.Item2 == 1)
                {
                    return View(result.Item1);
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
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
                    TempData["Return_Error"] = result.Item3;
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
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
                    TempData["Return_Error"] = result.Item3;
                    return View(result.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListMH);
            }

        }

        [HttpPost]
        public async Task<IActionResult> SP_IN_UpdateNocValidaty(string ApplicationCode, string NOC_ValidUpto)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.evaluationStageDetailNew.SP_IN_UpdateNocValidaty(Convert.ToDateTime(NOC_ValidUpto), UserId, Convert.ToInt64(ApplicationCode));
                if (Data.Item1 == 1)
                {
                    string aa = NOC_ValidUpto;
                    return Json(Data.Item2);
                }
                else
                {
                    TempData["Return_Error"] = Data.Item2;
                    return Json(Data.Item2);
                }
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return Json("");
            }



        }

        public async Task<IActionResult> RaiseQueryDetail(Int64 ApplicationCode)
        {
            ApplicationBasicDetails datas = new ApplicationBasicDetails();
            try
            {
                //ValidateUser();
                GetActionStatus(Convert.ToInt64(ApplicationCode));
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();



                var aa = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                datas = aa.Item1;
                datas.EOAttachment.Where(x => x.FilePath != null).ToList().
                    ForEach(x =>
                    {
                        if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                        x.EO_Remarks = "";

                    });

                datas.iN_EvaluationOfficerActionDetailsS.ToList()
                    .ForEach(m =>
                    {
                        if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                        if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                    });
                ViewBag.raisequerydetail = datas.iN_EvaluationOfficerActionDetailsS;



                return View(datas);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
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
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> EvaluationProcessApproved(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            //ValidateUser();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == ((int)enumWFActionStatus.Received).ToString())
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == ((int)enumWFActionStatus.Return).ToString())
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Forward).ToString())
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Reject).ToString())
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.RaiseQuery).ToString())
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "EO_APPROVED_LIST";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_FILTER_RECORD(UserId, Query);
                if (Data.Item2 == 1)
                {
                    CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                    ObjCount.AllCount = Data.Item1.Count();
                    ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                    ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                    ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                    ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                    ObjCount.FilterName = "Evaluation Process";
                    ViewData["InternalApplicationMovementCounter"] = ObjCount;

                    if (AppTypeCode == 0)
                    {
                        listAppBasicDetail = Data.Item1.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                    var Datas = await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                    if (Datas.Item2 == 1)
                    {
                        ViewData["ApplicationMovementCounter"] = Datas.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = Data.Item3;
                    }

                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> EvaluationProcessReject(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            //ValidateUser();
            try
            {
                if (ActionId == null || ActionId == "null")
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == ((int)enumWFActionStatus.Received).ToString())
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == ((int)enumWFActionStatus.Return).ToString())
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Forward).ToString())
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.Reject).ToString())
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == ((int)enumWFActionStatus.RaiseQuery).ToString())
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "EO_REJECT_LIST";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_FILTER_RECORD(UserId, Query);
                if (Data.Item2 == 1)
                {
                    CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                    ObjCount.AllCount = Data.Item1.Count();
                    ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                    ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                    ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                    ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                    ObjCount.FilterName = "Evaluation Process";
                    ViewData["InternalApplicationMovementCounter"] = ObjCount;

                    if (AppTypeCode == 0)
                    {
                        listAppBasicDetail = Data.Item1.ToList();
                    }
                    else
                    {
                        listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                    }
                    var Datas = await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                    if (Datas.Item2 == 1)
                    {
                        ViewData["ApplicationMovementCounter"] = Datas.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = Data.Item3;
                    }
                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }


        public async System.Threading.Tasks.Task Get_M_DoubleTaxation(Int64 ApplicationCode)
        {
            int StageId = 0;
            try
            {
                DoubleTaxation Obj = new DoubleTaxation();
                List<DoubleTaxation> ListAction = new List<DoubleTaxation>();
                var Data = _internal.evaluationStageDetailNew.Get_M_DoubleTaxation(ApplicationCode, "All");
                if (Data.Result.Item2 == 1)
                {
                    foreach (DoubleTaxation action in Data.Result.Item1)
                    {
                        Obj = new DoubleTaxation();
                        Obj.DoubleTaxationId = action.DoubleTaxationId;
                        Obj.DoubleTaxationDescription = action.DoubleTaxationDescription;

                        ListAction.Add(Obj);
                    }

                    ViewBag.DoubleTaxationStatus = ListAction;
                }
                else
                {

                    ViewBag.DoubleTaxationStatus = ListAction;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }

        }

        public List<RaiseQuerySelfInspection> SP_M_SelfInspectionHead(Int64 ApplicationCode)
        {
            List<RaiseQuerySelfInspection> ListAction = new List<RaiseQuerySelfInspection>();
            int StageId = 0;
            try
            {
                RaiseQuerySelfInspection Obj = new RaiseQuerySelfInspection();

                var Data = _internal.evaluationStageDetailNew.SP_M_SelfInspectionHead(ApplicationCode, 0, "", "", "", "", true, "All");
                if (Data.Result.Item2 == 1)
                {
                    foreach (RaiseQuerySelfInspection action in Data.Result.Item1)
                    {
                        Obj = new RaiseQuerySelfInspection();
                        Obj.SelfInspectionHeadId = action.SelfInspectionHeadId;
                        Obj.SelfInspectionAction = action.SelfInspectionAction;
                        Obj.ApplicationCode = action.ApplicationCode;
                        Obj.Name = action.Name;
                        Obj.ActionName = action.ActionName;
                        Obj.ControllerName = action.ControllerName;
                        Obj.Description = action.Description;
                        ListAction.Add(Obj);
                    }

                    //ViewBag.M_SelfInspectionHead = ListAction;
                }
                else
                {

                    //ViewBag.M_SelfInspectionHead = ListAction;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return ListAction;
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
        //public async System.Threading.Tasks.Task GetSelfInspectionForView(Int64? AppCode)
        //{
        //    long ApplicationCode = Convert.ToInt64(AppCode);
        //    List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
        //    var data1 = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(new Guid(), ApplicationCode);
        //    ViewData["SelfInspectionList"] = data1.Item1;
        //    if (data1.Item1.ARRWH_PhotoFilePath != null)
        //    {
        //        data1.Item1.ARRWH_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_PhotoFilePath);
        //    }

        //    if (data1.Item1.ARRWH_ReportFilePath != null)
        //    {
        //        data1.Item1.ARRWH_ReportFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_ReportFilePath);
        //    }

        //    if (data1.Item1.STP_PhotoFilePath != null)
        //    {
        //        data1.Item1.STP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.STP_PhotoFilePath);
        //    }

        //    if (data1.Item1.ETP_PhotoFilePath != null)
        //    {
        //        data1.Item1.ETP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ETP_PhotoFilePath);
        //    }

        //    if (data1.Item1.OtherAttachmentFileData != null)
        //    {
        //        data1.Item1.OtherAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.OtherAttachmentFileData);
        //    }

        //    if (data1.Item1.WQAttacmentFilePath != null)
        //    {
        //        data1.Item1.WQAttacmentFilePath = Models.CheckFile.Encrypt(data1.Item1.WQAttacmentFilePath);
        //    }

        //    if (data1.Item1.FLMeter_CalibrationCertFilePath != null)
        //    {
        //        data1.Item1.FLMeter_CalibrationCertFilePath = Models.CheckFile.Encrypt(data1.Item1.FLMeter_CalibrationCertFilePath);
        //    }

        //    if (data1.Item1.WAuditAttachmentFileData != null)
        //    {
        //        data1.Item1.WAuditAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.WAuditAttachmentFileData);
        //    }

        //    var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ApplicationCode);
        //    ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
        //    var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ApplicationCode, "INSPECTION");
        //    WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
        //    WorkflowMeterData.Item1.Where(x => x.DataFilePdfPath != null).ToList().ForEach(x => x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath));
        //    WorkflowMeterData.Item1.Where(x => x.DataFileExcelPath != null).ToList().ForEach(x => x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath));
        //    ViewBag.workflowMeterData = WorkflowMeterData.Item1;
        //    var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ApplicationCode, "INSPECTION");

        //    GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //    ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
        //    var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ApplicationCode, "INSPECTION");

        //    if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
        //    {
        //        data1.Item1.PZ_isConstructed_String = PiezometerDetails.Item1.PZ_isConstructed;
        //        data1.Item1.PZ_Remarks = PiezometerDetails.Item1.PZ_Remarks_Part2;
        //        PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //        PiezometerDetails.Item1.ListPZDetails.Where(x => x.DataAttachmentPath != null).ToList().ForEach(x => x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath));
        //        PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //        ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
        //        ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
        //    }
        //    var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(ApplicationCode);
        //    ViewBag.ExcessQuantumWD = rData.Item1;
        //}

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
            // var applicationbasic = await _unitOfWork.ApplicationBasicDetails.FindAsync(appCode);
            var newData = await _internal.siteInspection.GetListConditionAsPerNOC(ln_AppCode);

            ViewData["ConditionAsPerNOC"] = newData.Item1;
            ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
            ViewData["siteinspecAvailableRebateDetails"] = dataRebate_siteInspec.Item1;
            ViewData["DataSiteInspection"] = DataSiteInspection.Item1;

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

        public async Task<IActionResult> GetNOCAPChargesForOldNOC(long ApplicationCode, Int64 UserId)
        {
            try
            {
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
                //if (Datass.Item1.applicationPurpose.AppPurposeCode == 2)
                //{
                if (Datass.Item1.RefNOCNumber != null)
                {
                    await GetNOCAPChargesPendingForView(Datass.Item1.ApplicationCode);
                    var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(Datass.Item1.ApplicationCode);
                    ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                    ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();
                    var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(Datass.Item1.ApplicationCode, Datass.Item1.RefNOCNumber);
                    ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;

                    if (Datass.Item1.IsAvailRebate == true)
                    {
                        await GetSiteInspectionForView(Datass.Item1.ApplicationCode);
                    }

                    //}
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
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

        public async Task<IActionResult> P_ViewSiteCompliance(Int64? AppCode)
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
            return View(); // This should return the view that contains the partial view
        }

        public async Task<IActionResult> PartialViewCalculateCharges(Int64 ApplicationCode, string Doubletaxation)
        {

            var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculate(ApplicationCode, Doubletaxation);
            ViewData["ChargeCalculation"] = chargeCalculationData.Item1;

            return PartialView("~/Areas/Internal/Views/Shared/_PartialViewChargePayment.cshtml");
        }

        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            ViewBag.AllApplicationSubType = null;
            return Json(data);

        }
        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
            ViewBag.AllApplicationSubType = data;
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> EOBYDoubleTaxation(long ApplicationCode, DateTime? DoubleTaxationEOFromDate, DateTime? DoubleTaxationEOToDate, decimal? OtherCGWATotalAmount_EO, int DoubleTaxationStatus)
        {
            List<ApplicationBasicDetails> Listtaxable = new List<ApplicationBasicDetails>();
            try
            {
                string Query = "EOTaxation";
                var result = await _internal.evaluationStageDetailNew.EODoubleTaxation(ApplicationCode, DoubleTaxationEOFromDate, DoubleTaxationEOToDate, OtherCGWATotalAmount_EO, DoubleTaxationStatus, Query);
                if (result.Item1 == 1)
                {
                    return Json(new { success = true, message = result.Item2 });
                }
                else
                {
                    return Json(new { success = false, message = result.Item2 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

    }
}
