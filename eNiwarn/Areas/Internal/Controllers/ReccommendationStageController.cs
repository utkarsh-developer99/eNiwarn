using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Domain.Entities.Internal;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using Newtonsoft.Json;
using eNiwarn.Controllers;
using System.Data;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class ReccommendationStageController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IAdminUnitOfWork _AdunitOfWork;

        public ReccommendationStageController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IConfiguration configuration, IAdminUnitOfWork adminUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _configuration = configuration;
            _AdunitOfWork = adminUnitOfWork;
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

        public async Task<IActionResult> ReccommendationStageIndex(string ActionId, int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            try
            {
                if (ActionId == null || ActionId == "null")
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
                //ValidateUser();;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "Recommendation";
                var Data = await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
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
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));

                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), Query);
                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;

                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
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

                    filename = "REC_" + attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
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
                        // Extract the file name using Path.GetFileName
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
                    var a = _internal.reccommendationStage.sp_ReccommendationStageAttachment(attachment);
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

        public async Task<IActionResult> ReccommendationStage(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();;
                CommanDropDownBind();
                SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                GetActionStatus(Convert.ToInt64(ApplicationCode));
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                FormEvaluationDetails(ApplicationCode);
                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
                // var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));

                //---- Additional Attach---->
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

                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = ApplicationCode;
                var chargeCalculationData = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = chargeCalculationData.Item1;

                var chargeCalculationData1 = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculateCharges(ApplicationCode);
                ViewData["ChargeCalculation"] = chargeCalculationData1.Item1;
                ViewBag.PFMS_HeadWiseFinalPayment = chargeCalculationData1.Item2;

                await MovementHistoryDetails(Convert.ToString(ApplicationCode));
                await RaiseQueryDetail(Convert.ToInt64(ApplicationCode));
                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;

                var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
                ViewBag.RecommendedChangeQuantumListReportCount = data_RecommendedChangeQuantumListReport.Item1.Count;
                await PaymentHead(ApplicationCode);

                if (Datass.Item1.applicationPurpose.AppPurposeCode == 2)
                {
                    ////////////////////// For Partial View Nocap Details---------------------------------
                    var datas2 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                    ViewBag.ApplicationBasicDetail = datas2.Item1;
                    await GetAllAppTypeName();
                    await GetAllApplicationSubType(datas2.Item1.ApplicationTypeCode);
                    ///////////////-------------------------------------------------------------------------
                    await GetSelfInspectionForView(Datass.Item1.ApplicationCode);
                    if (Datass.Item1.RefNOCNumber != null)
                    {
                        await GetNOCAPChargesPendingForView(Datass.Item1.ApplicationCode);
                        var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(Datass.Item1.ApplicationCode);
                        ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                        ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();

                        if (Datass.Item1.IsAvailRebate == true)
                        {
                            await GetSiteInspectionForView(Datass.Item1.ApplicationCode);
                        }
                    }
                }

                var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                ViewBag.EACDatasummaryListCount = EacSummaryGet.Item1.eAC_Schedules.Count;
                ViewData["FinalSubmissionViewModelList"] = datas.Item1; ;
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

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ReccommendationStage(ApplicationBasicDetails objentity)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            var objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                int ActionStageId = 0;
                //ValidateUser();;
                CommanDropDownBind();
                ActionStageId = GetActionStatus(objentity.ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var userActionDetails = new IN_EvaluationOfficerActionDetails
                {
                    FromUser = InternalUserName,
                    ForwardUserName = objentity.iN_EvaluationOfficerActionDetails.ForwardUserName
                };

                objentity.evaluationStageDetail.isActive = true;
                objentity.evaluationStageDetail.ApplicationCode = objentity.ApplicationCode;
                objentity.evaluationStageDetail.CreatedBy = UserId;

                objentity.iN_EvaluationOfficerActionDetails.ApplicationCode = objentity.ApplicationCode;
                objentity.iN_EvaluationOfficerActionDetails.CreatedBy = UserId;
                objentity.iN_EvaluationOfficerActionDetails.isActive = true;
                objentity.iN_EvaluationOfficerActionDetails.StageID = ActionStageId;
                int Action_Status = objentity.iN_EvaluationOfficerActionDetails.ActionStatus;
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_PartialViewCalculateCharges(objentity.ApplicationCode);
                ViewData["ChargeCalculation"] = chargeCalculationData.Item1;
                Attachments attachment = new Attachments();
                if (objentity.FileName != null)
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    attachment = await Models.FileAttachment.FileUpload(objentity.FileName, objentity.states.StateCode.ToString(), objentity.ApplicationCode, appSettings, UserId, "REC");
                    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                    attachment.AttachmentID = rData.Item1.AttachmentID;
                }
                objentity.UploadFileId = attachment.AttachmentID;

                if (Action_Status == (int)enumWFActionStatus.Forward || Action_Status == (int)enumWFActionStatus.Return || Action_Status == (int)enumWFActionStatus.Reject || Action_Status == (int)enumWFActionStatus.RetrunFreshEAC || Action_Status == (int)enumWFActionStatus.ModifyEAC) //Farword-1,Return=2,Reject=4
                {
                    var dataRaiseQuery = await _internal.hodRdApproval.SP_IN_ApplicationMovementHistory(objentity, objentity.iN_EvaluationOfficerActionDetails.InternalUser_Id, SystemIP);
                }


                var Datass = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(objentity.ApplicationCode, Convert.ToInt64(UserId));
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(objentity.ApplicationCode);
                Datass.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = Datass.Item1;
                ViewData["ReturnValue"] = objentity.OutputID;
                ViewData["ReturnMessage"] = objentity.ErrorMessage;

                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(objentity.ApplicationCode);
                //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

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

                SP_IN_GetUserAssignDetailFromEO(objentity.ApplicationCode);
                if (objentity.OutputID != 0)
                {
                    await _internal.evaluationStageDetailNew.SP_IN_EvaluationOfficerActionDetails(objentity.iN_EvaluationOfficerActionDetails);
                    ViewData["ReturnValue"] = objentity.OutputID;
                    ViewData["ReturnMessage"] = objentity.ErrorMessage;
                    SetSessionValue(objentity.OutputID, objentity.ErrorMessage);

                    //if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Return && Convert.ToInt32(RoleId[0]) == (int)enumUserRole.MEM)
                    //{
                    //    if (IsSMSFired)
                    //    {
                    //    objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationReturnedFromMember;
                    //    await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                    //    await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                    //}
                    //}
                    //else if (objentity.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.Forward)
                    //{
                    //    if (IsSMSFired)
                    //    {
                    //        objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationtoForwardByRecommendationAndApprovalStage;
                    //        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                    //        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                    //    }
                    //} else
                    //{
                    //if (IsSMSFired)
                    //{
                    //objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationReturnedFromRecommendationAndApprovalStage;
                    //await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                    //        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                    //    }
                    //}


                    if (objentity.OutputID != 0)
                    {
                        return RedirectToAction("ReccommendationStageIndex", "ReccommendationStage");
                    }
                    ////Rate Calculated Bind Data Start
                    ChargeCalculation chargeCalculation = new ChargeCalculation();
                    chargeCalculation.ApplicationCode = objentity.ApplicationCode;
                     
                    ////Rate Calculated Bind Data End
                    var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                    await MovementHistoryDetails(Convert.ToString(objentity.ApplicationCode));
                    await RaiseQueryDetail(Convert.ToInt64(objentity.ApplicationCode));
                    var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                    return View(datas.Item1);
                }
                else
                {
                    ViewData["ReturnValue"] = 0;
                    ViewData["ReturnMessage"] = "Application code issue";
                    TempData["Return_Error"] = "Application code issue";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message;//vinita
                return View();
            }
        }

        public async Task<IActionResult> ReccommendedQuantumKLDIndex()
        {
         
           var listAppBasicDetail = new List<RecommendedQuantumKLD>();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));                
                var Data = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLDList(UserId);
              
                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;

                listAppBasicDetail = Data.Item1.ToList();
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
                GetSelectYesAndNoActionByHOD();
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));             
				string InternalUserName = HttpContext.Session.GetString("InternalUserName");
				string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
				List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

				var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, Convert.ToInt32(UserId), Convert.ToInt32(RoleId[0]));
				datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
				datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
				ViewBag.DataRateCalculation = datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
				if (datas.Item2 != 0)
				{
					ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                    var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                    ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
                    ViewBag.RecommendedChangeQuantumListReportCount = data_RecommendedChangeQuantumListReport.Item1.Count;
                }

				GetSelectYesAndNoActionByHOD();
				MovementHistoryDetails(Convert.ToString(ApplicationCode));

                var Data = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLD(ApplicationCode,UserId);
                if (Data.Item2 == 1)
                {
                    listAppBasicDetail = Data.Item1;
					datas.Item1.RecommendedQuantumKLDs = listAppBasicDetail;
					return View(datas.Item1);
                }
                else
                {
                    TempData["Return_Error"] = Data.Item3;
					return View(datas.Item1);
                }              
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
				var Data = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLDPost(applicationBasicDetails.RecommendedQuantumKLDs);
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

        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "SELECT_LIST_DATA");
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

        public int SP_IN_GetUserAssignDetailFromEO(Int64 ApplicationCode)
        {
            int StageId = 0;
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            var Data = _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Reccommendation", 1, 0);
            foreach (Users_Internal action in Data.Result.Item1)
            {
                Obj = new Users_Internal();
                Obj.UserID = action.UserID;
                Obj.UserName = action.UserName;

                ListUsers_Internaln.Add(Obj);
            }
            ViewBag.GetListUsers = ListUsers_Internaln;
            return StageId;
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
            //ValidateUser();;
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
            if (data1.Item1.SCDetails.TelemetryVendorDetail != null &&  data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath != null)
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
                dataRS_siteInspec.Item1.ToList().ForEach(x => {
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
                var filePath = result.Item5;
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

        public void GetSelectYesAndNoActionByHOD()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.ActionByHOD = CommonChar;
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

        public async Task<IActionResult> PaymentHead(long AppCode)
        {
            try
            {
                //ValidateUser();;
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
    }
}
