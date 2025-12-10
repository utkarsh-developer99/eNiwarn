using eNiwarn.Infrastructure.Interface.Internal;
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
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using Microsoft.IdentityModel.Tokens;
using QRCoder;
using System.Drawing;
using System.Data;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using OfficeOpenXml;
using eNiwarn.Infrastructure.Interface.Admin;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.Mail;
using eNiwarn.Domain.Entities.Internal.EAC;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface.Admin.Form;

namespace eNiwarn.Areas.Admin.Controllers
{
    public class OrgDashboardController : BaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private readonly IFormApplicationSubType _formApplicationSubType;

        const string SessionUserID = "_UserID";
        public OrgDashboardController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IAdminUnitOfWork adminUnitOfWork, IFormApplicationSubType formApplicationSubType)
        {
            _internal = iunternal;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _AdunitOfWork = adminUnitOfWork;
            _formApplicationSubType = formApplicationSubType;
        }

        public async Task<IActionResult> OrgDashboard(int ApplicationPurposeCode, string FromDateOrgDashboard, string ToDateOrgDashboard, OrgDashBoardCount office)
        {
            try
            {
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;

                int year = DateTime.Now.Year;
                DateTime firstDay = new DateTime(2024, 10, 30); //new DateTime(year, 1, 1);
                FromDate = (FromDateOrgDashboard == null) ? firstDay : Convert.ToDateTime(FromDateOrgDashboard);
                ToDate = (ToDateOrgDashboard == null) ? DateTime.Now : Convert.ToDateTime(ToDateOrgDashboard);

                string FDate = FromDate.ToString("yyyy-MM-dd 00:00:00");
                string TDtae = ToDate.ToString("yyyy-MM-dd 23:59:59");

                ViewBag.FromDateData = FromDate.ToString("dd/MM/yyyy");
                ViewBag.ToDateData = ToDate.ToString("dd/MM/yyyy");
                await GetAllTypeOfOffice();
                await GetAllAppTypeName();
                await GetAllState();
                await GetAllDistrict(office.StateCode == null ? 0 : office.StateCode, "GWRE");
                await GetAllSubDistrictBlocks(office.StateCode == null ? 0 : office.StateCode, office.DistrictCode == null ? 0 : office.DistrictCode);


                ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                var resultD = await _internal.orgDashboard.SP_IN_Org_Dashboard_Count(ApplicationPurposeCode, FDate, TDtae, office.OfficeID, office.ApplicationTypeCode,office.StateCode,office.DistrictCode,office.BlockCode);
                if (resultD.Item2 == 0)
                {
                    TempData["Return_Error"] = resultD.Item3;
                }
                ViewBag.OrgDashboard_Count = resultD.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();

            }

        }

        [HttpPost]
        //public async Task<IActionResult> Index(string FromDateOrgDashboard, string ToDateOrgDashboard, int OfficeId, string TotalApplication, string TotalUnderProcess, string TotalNOCIssued, string TotalExempted, string TotalRejected, string INDApplication, string INDUnderProcess, string INDNOCIssued, string INDExempted, string INDRejected, string INFApplication, string INFUnderProcess, string INFNOCIssued, string INFExempted, string INFRejected, string MINApplication, string MINUnderProcess, string MINNOCIssued, string MINExempted, string MINRejected, string BWSApplication, string BWSUnderProcess, string BWSNOCIssued, string BWSExempted, string BWSRejected

        public async Task<IActionResult> OrgDashboardDetail(string FromDateOrgDashboard, string ToDateOrgDashboard, OrgDashBoardCount office, int ApplicationTypeCode, int appStatus)
        {
            try
            {
                var dataAll = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData(FromDateOrgDashboard, ToDateOrgDashboard, office.OfficeID, ApplicationTypeCode, appStatus);
                if (dataAll.Item2 == 0)
                {
                    TempData["Return_Error"] = dataAll.Item3;
                }

                ViewBag.ReportAllApplication = dataAll.Item1;

                dataAll.Item1.ToList().Where(x => x.NocFilePath != null).ToList().ForEach(x => x.NocFilePath = Models.CheckFile.Encrypt(x.NocFilePath));
                if (appStatus == 100)
                {
                    dataAll.Item1
                        .ToList()
                        .ForEach(x =>
                        {
                            if (x.SelfComplianceNOCAPFolderPath != null)
                            {
                                x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath);
                            }
                            if (x.NOCAP_NOC_Path != null)
                            {
                                x.NOCAP_NOC_Path = Models.CheckFile.Encrypt(x.NOCAP_NOC_Path);
                            }
                        });
                }


                return Json(dataAll.Item1);

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View();
        }

        public async Task<IActionResult> ExemptedApplicationView(long ApplicationCode)
        {
            try
            {
                ChargeCalculation chargeCalculation = new ChargeCalculation();
                var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, 0, 0);
                if (datas.Item2 == 0)
                {
                    TempData["Return_Error"] = datas.Item3;
                }
                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                ViewData["ChargeCalculationData"] = chargeCalculationData.Item1;
                ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                return View(datas.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        private async Task<string> ReportData(string FromDate, string ToDate, int officeId, int ApplicationTypeCode, int ApplicationStatus)
        {
            var resultD = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData(FromDate, ToDate, officeId, ApplicationTypeCode, ApplicationStatus);

            return "";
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
        private async Task<ActionResult> GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("Full");

            ViewBag.State = data;
            ViewBag.Disticts = null;
            ViewBag.SubDisticts = null;
            return Json(data);
        }
        public async Task<ActionResult> GetAllDistrict(int? stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts((int)stateCode, "GWRE"); ;

            ViewBag.Disticts = data;
            ViewBag.SubDisticts = null;
            return Json(data);
        }
        public async Task<ActionResult> GetAllSubDistrictBlocks(int? stateCode, int? districtCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks((int)stateCode, (int)districtCode);

            ViewBag.SubDisticts = data;
            return Json(data);
        }
        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
            ViewBag.AllApplicationSubType = data;
            return Json(data);
        }

        public IActionResult OpenViewFile(string fileName)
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

        public async Task<IActionResult> Admin_Application_Details(Int64 ApplicationCode)
        {
            // Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            var data111 = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data111);
            Int32 UserId = 0;
            if (SessionUser != null)
            {
                UserId = (int)SessionUser.UserID;
            }
            //var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
            var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
            resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
            resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));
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
            //---change Quantum---->
            var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
            ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;
            FormEvaluationDetails(ApplicationCode);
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
            var DatasList = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));
            if (DatasList.Item1.applicationPurpose.AppPurposeCode == 2)
            {
                await GetSelfInspectionForView(DatasList.Item1.ApplicationCode);
                //if (Datass.Item1.RefAppCode !=null)
                //{
                //    await GetSelfComplianceForView(Datass.Item1.RefAppCode);
                //}

                if (DatasList.Item1.RefNOCNumber != null)
                {
                    ////////////////////// For Partial View Nocap Details---------------------------------
                    var datas2 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                    ViewBag.ApplicationBasicDetail = datas2.Item1;
                    await GetAllAppTypeName();
                    await GetAllApplicationSubType(datas2.Item1.ApplicationTypeCode);
                    ///////////////-------------------------------------------------------------------------

                    await GetNOCAPChargesPendingForView(DatasList.Item1.ApplicationCode);
                    var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(DatasList.Item1.ApplicationCode);
                    ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                    ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();
                    var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(DatasList.Item1.ApplicationCode, DatasList.Item1.RefNOCNumber);
                    ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;



                    if (DatasList.Item1.IsAvailRebate == true)
                    {
                        await GetSiteInspectionForView(DatasList.Item1.ApplicationCode);
                    }
                }
            }
            var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(0));
            datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
            datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
            //datas.Item1.Attachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
            datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
            if (datas.Item2 != 0)
            {
                var ValidateReturnValue = await _internal.evaluationStageDetailNew.SP_IN_ValidateApplication_EvaluationStage(ApplicationCode, "", UserId, 0);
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
                //return View(datas.Item1);
            }
            else
            {
                TempData["Return_Error"] = datas.Item3;
                return View();
            }
            ///////Raise Query Start
            var data1 = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, 0, Convert.ToInt32(0)); 
            data1.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().
                ForEach(x =>
                {
                    if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                    x.EO_Remarks = "";

                }); 
            data1.Item1.iN_EvaluationOfficerActionDetailsS.ToList()
                .ForEach(m =>
                {
                    if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                    if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                }); 
            ViewBag.raisequerydetail = data1.Item1.iN_EvaluationOfficerActionDetailsS;
            ViewBag.raisequerydetailCount = data1.Item1.iN_EvaluationOfficerActionDetailsS.Count;

            var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
            ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;
            var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(0));
            ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
            ViewBag.EACDatasummaryListCount = EacSummaryGet.Item1.eAC_Schedules.Count;
            ///////Raise Query End
            if (DatasList.Item1.applicationPurpose.AppPurposeCode == 2)
            {
                await GetSelfInspectionForView(DatasList.Item1.ApplicationCode);
                await MovementHistoryDetails(Convert.ToString(ApplicationCode)); 
                if (DatasList.Item1.RefNOCNumber != null)
                {
                    await GetNOCAPChargesPendingForView(DatasList.Item1.ApplicationCode);
                    if (DatasList.Item1.IsAvailRebate == true)
                    {
                        await GetSiteInspectionForView(DatasList.Item1.ApplicationCode);
                    }
                }
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                DatasList.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = DatasList.Item1;
                return View(datas.Item1);
            }
            else
            {

                await MovementHistoryDetails(Convert.ToString(ApplicationCode));

                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();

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
                CreateQRCode(datas.Item1.FilePath);
                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                DatasList.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------
                ViewData["AppBasicDetails"] = DatasList.Item1;
                return View(datas.Item1);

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
        public async Task<IActionResult> PendencyReport()
        {
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            try
            {
                ValidateUser();
                var resultD = await _internal.orgDashboard.GetPendencyReport();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                return View(ListOfData);
            }

        }
        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> ApplicationForAdmin(int ApplicationTypeId, string ProjectName, string ApplicationNumber, string FromDate, string ToDate, long ApplicationCode)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                DateTime FDtae = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                var result = await _internal.orgDashboard.GetApplicationForAdmin(ApplicationTypeId, ApplicationNumber, FDtae, TDate, ProjectName, ApplicationCode);
                if (result.Item2 == 1)
                {
                    result.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    return View(result.Item1);
                }
                else
                {
                    return View(result.Item1);
                }
            }
            catch (Exception)
            {
                return View(ListOfData);
            }
        }

        public async Task<IActionResult> ApplictiondetailsViewInPage(string AppCode, long UserID)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                if (lng_AppCode != 0)
                {
                    var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(lng_AppCode, Convert.ToInt32(UserID));

                    //------------ GetPayment List------
                    var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(lng_AppCode, Convert.ToInt32(UserID));
                    //  var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(lng_AppCode, Convert.ToInt32(UserID));
                    resultPLD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                    ViewBag.PaymentListRecord = resultPLD.Item1;

                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, UserID);
                    getDataAppBasic.Item1.DecodeId = AppCode;
                    data.Item1.applicationBasicDetails.DecodeId = AppCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                        var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(lng_AppCode);
                        getDataAppBasic.Item1.eoVerifiedStructures = Eoresult.Item1;
                        ///---------------------------------------------------------------
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);

                        // var datass = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(appCode, Convert.ToInt32(userID));
                        ViewData["FinalSubmissionViewModelList"] = data.Item1;
                        foreach (var attachment in data.Item1.attachments)
                        {
                            if (attachment.FilePath != null)
                            {
                                attachment.FilePath = Models.CheckFile.Encrypt(attachment.FilePath);
                            }
                        }

                        ChargeCalculation chargeCalculation = new ChargeCalculation();
                        chargeCalculation.ApplicationCode = lng_AppCode;
                        chargeCalculation.DecodeId = AppCode;

                        var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                        ViewData["ChargeCalculationData"] = chargeCalculationData.Item1;
                        return View();
                    }


                    if (data.Item2 == 1)
                    {
                        data.Item1.applicationBasicDetails.ExistingNOCFilePath = Models.CheckFile.Encrypt(data.Item1.applicationBasicDetails.ExistingNOCFilePath);
                        data.Item1.applicationBasicDetails.constructionCompletionM.CompletionCertificateFilePath = Models.CheckFile.Encrypt(data.Item1.applicationBasicDetails.constructionCompletionM.CompletionCertificateFilePath);
                        foreach (var attachment in data.Item1.attachments)
                        {
                            attachment.FilePath = Models.CheckFile.Encrypt(attachment.FilePath);
                        }
                        //  ViewBag.AllList = data;
                        if (data.Item1.applicationBasicDetails.Submitted == 1)
                        {
                            ViewData["FinalSubmissionViewModelList"] = data.Item1;
                            ChargeCalculation chargeCalculation = new ChargeCalculation();
                            chargeCalculation.ApplicationCode = lng_AppCode;
                            var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                            //  ViewData["ChargeCalculationData"] = chargeCalculationData.Item1;
                        }
                        else
                        {
                            ViewData["FinalSubmissionViewModelList"] = null;
                        }
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = data.Item2;
                        TempData["ReturnMessage"] = data.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "Application code issue";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> SiteInspectionReport(string FromDateOrgDashboard, string ToDateOrgDashboard)
        {
            try
            {
                ValidateUser();
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;

                int year = DateTime.Now.Year;
                DateTime firstDay = new DateTime(2024, 10, 30); //new DateTime(year, 1, 1);
                FromDate = (FromDateOrgDashboard == null) ? firstDay : Convert.ToDateTime(FromDateOrgDashboard);
                ToDate = (ToDateOrgDashboard == null) ? DateTime.Now : Convert.ToDateTime(ToDateOrgDashboard);

                string FDate = FromDate.ToString("yyyy-MM-dd 00:00:00");
                string TDtae = ToDate.ToString("yyyy-MM-dd 23:59:59");

                ViewBag.FromDateData = FromDate.ToString("dd/MM/yyyy");
                ViewBag.ToDateData = ToDate.ToString("dd/MM/yyyy");
                DateTime FDtae = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                var resultD = await _internal.orgDashboard.GetSiteInspectionReport(FDtae, TDate);
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }

        }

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
            ViewBag.EACStatus = "NO EAC";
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

        [HttpGet]
        public async Task<IActionResult> Check_PaymentDetails()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            string Query = "Check_PAYMENT_DETAILS";
            try
            {
                var result = await _internal.evaluationStageDetailNew.GetCheckPendingPaymentDetails(Query);
                result.Item1.Where(w => w.FullFilePath != null).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                result.Item1.Where(w => w.InvoiceFilePath != null).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));
                if (result.Item2 == 1)
                {
                    ViewBag.CheckPaymentDetails = result.Item1;
                    return View(result.Item2);
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }

        public void GetStatusFilterData()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "UNDER PROCESS", Value = "UNDER_PROCESS"},
                    new Domain.Entities.Common.CommonChar { Name = "NOC ISSUED", Value = "NOC_ISSUED"},
                    new Domain.Entities.Common.CommonChar { Name = "REJECTED", Value = "REJECTED"},
                    new Domain.Entities.Common.CommonChar { Name = "QUERY RAISED", Value = "QUERY_RAISED"},
                    new Domain.Entities.Common.CommonChar { Name = "CHARGE VERIFICATION UNDER PROCESS", Value = "CHARGE_VERIFICATION_UNDER_PROCESS"},
                    new Domain.Entities.Common.CommonChar { Name = "CHARGE VERIFICATION COMPLETED", Value = "CHARGE_VERIFICATION_COMPLETED"},
                };
            ViewBag.StatusFilterData = CommonChar;
        }

        public void GetQuntumFilterData()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "[0-10] KLD", Value = "[0-10]"},
                    new Domain.Entities.Common.CommonChar { Name = "[11-100] KLD", Value = "[11-100]"},
                    new Domain.Entities.Common.CommonChar { Name = "[101-500] KLD", Value = "[101-500]"},
                    new Domain.Entities.Common.CommonChar { Name = "[501-1000] KLD", Value = "[501-1000]"},
                    new Domain.Entities.Common.CommonChar { Name = "[>1000] KLD", Value = "[>1000]"},
                };
            ViewBag.QuantumFilterData = CommonChar;
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> PeriodWiseSummaryForAdmin(string Status_Search, int ApplicationType, string Quntum_KLD)
        {
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            GetStatusFilterData();
            await GetAllAppTypeName();
            GetQuntumFilterData();
            try
            {
                if (Status_Search == null || Status_Search == "")
                {
                    Status_Search = "UNDER_PROCESS";
                }
                List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "Status_Search", Value = Status_Search},
                    new Domain.Entities.Common.CommonChar { Name = "ApplicationType", Value = ApplicationType.ToString()},
                    new Domain.Entities.Common.CommonChar { Name = "Quntum_KLD", Value = Quntum_KLD},
                };
                ViewData["Search_Filed"] = CommonChar;


                ValidateUser();
                var resultD = await _internal.orgDashboard.PeriodWiseSummary(Status_Search, ApplicationType, Quntum_KLD);
                if (resultD.Item2 == 0)
                {
                    TempData["Return_Error"] = resultD.Item3;
                }
                resultD.Item1 = resultD.Item1.OrderBy(x => x.RowNo).ToList();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfData);

            }
        }

        [HttpGet]
        public async Task<IActionResult> PeriodwiseDetailsForAdmin(int OfficeId, string Status_Search, string ApplicationType, string Quntum_KLD, string WorkingDays)
        {
            List<OrgDashBoardAllData> ListOfData = new List<OrgDashBoardAllData>();
            try
            {
                var MOffice = await _internal.orgDashboard.GetAllTypeOfOffice();
                string OfficeName = "";
                if (OfficeId > 0)
                {
                    OfficeName = MOffice.Item1.Where(x => x.OfficeID == OfficeId).FirstOrDefault().OfficeName;
                }
                string ApplicationName = "";
                if (Convert.ToInt32(ApplicationType) > 0)
                {
                    var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
                    ApplicationName = data.Where(x => x.AppTypeCode == Convert.ToInt32(ApplicationType)).FirstOrDefault().AppTypeDesc;
                }

                List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "Status_Search", Value = Status_Search},
                    new Domain.Entities.Common.CommonChar { Name = "ApplicationType", Value = ApplicationName},
                    new Domain.Entities.Common.CommonChar { Name = "Quntum_KLD", Value = Quntum_KLD},
                    new Domain.Entities.Common.CommonChar { Name = "OFFICE_NAME", Value = OfficeName},
                    new Domain.Entities.Common.CommonChar { Name = "WORKING_DAYS", Value = WorkingDays},
                };
                ViewData["Details_Filed"] = CommonChar;

                ValidateUser();
                var resultD = await _internal.orgDashboard.PeriodWiseDetails(OfficeId, Status_Search, Convert.ToInt32(ApplicationType), Quntum_KLD, WorkingDays);
                if (resultD.Item2 == 0)
                {
                    TempData["Return_Error"] = resultD.Item3;
                }
                resultD.Item1 = resultD.Item1.OrderBy(x => x.RowNo).ToList();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfData);

            }
        }

        public async Task<IActionResult> ExportToExcel1(string FromDateOrgDashboard, string ToDateOrgDashboard, OrgDashBoardCount office, int ApplicationTypeCode, int appStatus)
        {
            var dataAll = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData(FromDateOrgDashboard, ToDateOrgDashboard, office.OfficeID, ApplicationTypeCode, appStatus);
            ViewBag.ReportAllApplication = dataAll.Item1;

            dataAll.Item1.ToList().Where(x => x.NocFilePath != null).ToList().ForEach(x => x.NocFilePath = Models.CheckFile.Encrypt(x.NocFilePath));
            if (appStatus == 100)
            {
                dataAll.Item1
                    .ToList()
                    .ForEach(x =>
                    {
                        if (x.SelfComplianceNOCAPFolderPath != null)
                        {
                            x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath);
                        }
                        if (x.NOCAP_NOC_Path != null)
                        {
                            x.NOCAP_NOC_Path = Models.CheckFile.Encrypt(x.NOCAP_NOC_Path);
                        }
                    });
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ExcelPackage pck = new ExcelPackage();

            ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

            ws.Cells["A1:R1"].Merge = true;
            ws.Cells["A1"].Value = "ORGANIZATION DASHBOARD";
            ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws.Cells["A1:R1"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Font.Bold = true;

            ws.Cells["A2:R2"].Merge = true;
            ws.Cells["A2"].Value = "";
            ws.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws.Cells["A2:R2"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A2:R2"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A2:R2"].Style.Font.Bold = true;

            ws.Cells["A3"].Value = "SR. No.";
            ws.Cells["B3"].Value = "App Code";
            ws.Cells["C3"].Value = "Office Name";
            ws.Cells["D3"].Value = "App Number";
            ws.Cells["E3"].Value = "App Date";
            ws.Cells["F3"].Value = "App Type";
            ws.Cells["G3"].Value = "App Purpose";
            ws.Cells["H3"].Value = "Project Name";
            ws.Cells["I3"].Value = "Quantum";
            ws.Cells["J3"].Value = "Area Type Category";
            ws.Cells["K3"].Value = "Current Stage";
            ws.Cells["L3"].Value = "Current User";
            ws.Cells["M3"].Value = "Current Date";
            ws.Cells["N3"].Value = "District";
            ws.Cells["O3"].Value = "Block";
            ws.Cells["P3"].Value = "Email";
            ws.Cells["Q3"].Value = "Mobile";
            ws.Cells["R3"].Value = "KLY";
            ws.Cells["A3:R3"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Font.Bold = true;

            int rowStart = 4;
            int srNo = 1;
            foreach (var item in dataAll.Item1)
            {
                ws.Cells[$"A{rowStart}"].Value = srNo;
                ws.Cells[$"B{rowStart}"].Value = item.ApplicationCode;
                ws.Cells[$"C{rowStart}"].Value = item.SortOfficeName;
                ws.Cells[$"D{rowStart}"].Value = item.ApplicationNumber;
                ws.Cells[$"E{rowStart}"].Value = item.SubmittedDate;
                ws.Cells[$"E{rowStart}"].Style.Numberformat.Format = "dd-MM-yyyy";
                ws.Cells[$"F{rowStart}"].Value = item.AppTypeDesc;
                ws.Cells[$"G{rowStart}"].Value = item.AppPurposeDesc;
                ws.Cells[$"H{rowStart}"].Value = item.ProjectName;
                ws.Cells[$"I{rowStart}"].Value = item.QuantumKLD;
                ws.Cells[$"J{rowStart}"].Value = item.AreaTypeCatDesc;
                ws.Cells[$"K{rowStart}"].Value = item.StageName;
                ws.Cells[$"L{rowStart}"].Value = item.InternalToUserName;
                ws.Cells[$"M{rowStart}"].Value = item.ActionDate;
                ws.Cells[$"M{rowStart}"].Style.Numberformat.Format = "dd-MM-yyyy";
                ws.Cells[$"N{rowStart}"].Value = item.DistrictName;
                ws.Cells[$"O{rowStart}"].Value = item.BlockName;
                ws.Cells[$"P{rowStart}"].Value = item.Email;
                ws.Cells[$"Q{rowStart}"].Value = item.Mobile;
                ws.Cells[$"R{rowStart}"].Value = item.QuantumKLY;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                rowStart++;
                srNo++;
            }

            ws.Cells["A:AZ"].AutoFitColumns();

            var fileName = "ExcelReport.xlsx";
            var fileBytes = pck.GetAsByteArray();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        #region EAC MODIFICATION (ANKUR 21-06-2025)

        [HttpGet]
        public async Task<IActionResult> EAC_Modification()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_ModificationListForm(0, 0, "EAC_Modification", System.DateTime.Now, 0);
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> EAC_Modification_Details(int ApplicationCode)
        {
            try
            {
                ValidateUser();
                var Data1 = await _internal.EACNew.sp_IN_EAC_ModificationListForm(0, 0, "EAC_Modification", System.DateTime.Now, 0);
                var Data = await _internal.EACNew.sp_IN_EAC_ModificationDetailsForm(ApplicationCode, "EAC_Details");

                if (Data.Item1.EAC_MoM_FilePath != null)
                {
                    Data.Item1.EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.EAC_MoM_FilePath);
                }

                if (Data.Item1.RR_EAC_MoM_FilePath != null)
                {
                    Data.Item1.RR_EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.RR_EAC_MoM_FilePath);
                }

                if (Data.Item1.RR_PP_RevisedReportFilePath != null)
                {
                    Data.Item1.RR_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(Data.Item1.RR_PP_RevisedReportFilePath);
                }

                if (Data.Item1.RAD_PP_RevisedReportFilePath != null)
                {
                    Data.Item1.RAD_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(Data.Item1.RAD_PP_RevisedReportFilePath);
                }

                if (Data.Item1.RAD_EAC_MoM_FilePath != null)
                {
                    Data.Item1.RAD_EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.RAD_EAC_MoM_FilePath);
                }


                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }

                ViewBag.EACDetails = Data.Item1;
                ViewBag.ShowModal = true;
                return View("EAC_Modification", Data1); // Replace "MainView" with your actual view name
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult CheckedPDF(Attachments filePath)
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
        public async Task<IActionResult> EAC_Modification(EAC_Details eAC_Details)
        {
            eAC_Details.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            Attachments attachment = new Attachments();
            foreach (var file in Request.Form.Files)
            {
                if (file.Length > 0)
                {
                    var workingDirectory = Environment.CurrentDirectory;
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, eAC_Details.StateCode.ToString(), DateTime.Now.Year.ToString(), eAC_Details.ApplicationCode.ToString(), "attachment");
                    string filename;
                    string newPath1;
                    string newPath;
                    string filePath1;
                    string encryptedPath;
                    string FileExtensionName1;

                    // Optionally map files by name
                    switch (file.Name)
                    {
                        case "MOMAttachments":
                            if (!Directory.Exists(folderpath))
                            {
                                Directory.CreateDirectory(folderpath);
                            }

                            FileExtensionName1 = Path.GetExtension(file.FileName);

                            filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "MOMAttachment" + FileExtensionName1;

                            filePath1 = Path.Combine(folderpath, filename);

                            using (var stream = new FileStream(filePath1, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            encryptedPath = Models.CheckFile.Encrypt(filePath1);

                            newPath = folderpath + "/" + filename;

                            newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;


                            attachment.ApplicationCode = eAC_Details.ApplicationCode;
                            attachment.uploadFile.FileType = "EAC_APC";
                            attachment.isActive = true;
                            attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                            attachment.uploadFile.FolderPath = newPath1;
                            attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                            var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            eAC_Details.EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                            break;

                        case "RR_EAC_MoM_FilePath":
                            if (!Directory.Exists(folderpath))
                            {
                                Directory.CreateDirectory(folderpath);
                            }

                            FileExtensionName1 = Path.GetExtension(file.FileName);

                            filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RR_EAC_MoM_FilePath" + FileExtensionName1;

                            filePath1 = Path.Combine(folderpath, filename);

                            using (var stream = new FileStream(filePath1, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            encryptedPath = Models.CheckFile.Encrypt(filePath1);

                            newPath = folderpath + "/" + filename;

                            newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                            attachment.ApplicationCode = eAC_Details.ApplicationCode;
                            attachment.uploadFile.FileType = "EAC_APPROVE";
                            attachment.isActive = true;
                            attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                            attachment.uploadFile.FolderPath = newPath1;
                            attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                            rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            eAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                            break;

                        case "RR_PP_RevisedReportFilePath":
                            if (!Directory.Exists(folderpath))
                            {
                                Directory.CreateDirectory(folderpath);
                            }

                            FileExtensionName1 = Path.GetExtension(file.FileName);

                            filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RR_PP_RevisedReportFilePath" + FileExtensionName1;

                            filePath1 = Path.Combine(folderpath, filename);

                            using (var stream = new FileStream(filePath1, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            encryptedPath = Models.CheckFile.Encrypt(filePath1);

                            newPath = folderpath + "/" + filename;

                            newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                            attachment.ApplicationCode = eAC_Details.ApplicationCode;
                            attachment.uploadFile.FileType = "EAC_RR_BY_PP";
                            attachment.isActive = true;
                            attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                            attachment.uploadFile.FolderPath = newPath1;
                            attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                            rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            eAC_Details.RR_PP_RevisedReportFilePath = Convert.ToString(rData.Item1.AttachmentID);
                            break;

                        case "RAD_EAC_MoM_FilePath":
                            if (!Directory.Exists(folderpath))
                            {
                                Directory.CreateDirectory(folderpath);
                            }

                            FileExtensionName1 = Path.GetExtension(file.FileName);

                            filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RAD_EAC_MoM_FilePath" + FileExtensionName1;

                            filePath1 = Path.Combine(folderpath, filename);

                            using (var stream = new FileStream(filePath1, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            encryptedPath = Models.CheckFile.Encrypt(filePath1);

                            newPath = folderpath + "/" + filename;

                            newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                            attachment.ApplicationCode = eAC_Details.ApplicationCode;
                            attachment.uploadFile.FileType = "RAD_EAC_MoM_FilePath";
                            attachment.isActive = true;
                            attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                            attachment.uploadFile.FolderPath = newPath1;
                            attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                            rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            eAC_Details.RAD_EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                            break;

                        case "RAD_PP_RevisedReportFilePath":
                            if (!Directory.Exists(folderpath))
                            {
                                Directory.CreateDirectory(folderpath);
                            }

                            FileExtensionName1 = Path.GetExtension(file.FileName);

                            filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RAD_PP_RevisedReportFilePath" + FileExtensionName1;

                            filePath1 = Path.Combine(folderpath, filename);

                            using (var stream = new FileStream(filePath1, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            encryptedPath = Models.CheckFile.Encrypt(filePath1);

                            newPath = folderpath + "/" + filename;

                            newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                            attachment.ApplicationCode = eAC_Details.ApplicationCode;
                            attachment.uploadFile.FileType = "RAD_PP_RevisedReportFilePath";
                            attachment.isActive = true;
                            attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                            attachment.uploadFile.FolderPath = newPath1;
                            attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                            rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                            eAC_Details.RAD_PP_RevisedReportFilePath = Convert.ToString(rData.Item1.AttachmentID);
                            break;
                    }
                }
            }

            var EacData = await _internal.EACNew.sp_IN_EAC_Details_Update(eAC_Details,"EAC_DETAILS_UPDATE");

            if (EacData.Item2 == 1)
            {
                ViewData["ReturnValue"] = EacData.Item2;
                ViewData["ReturnMessage"] = EacData.Item3;
            }
            else
            {
                TempData["Return_Error"] = EacData.Item3;
                return View();
            }

            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            return RedirectToAction("EAC_Modification");
        }

        #endregion

        #region FORCED EAC (ANKUR 28-06-2025)

        [HttpGet]
        public async Task<IActionResult> Forced_EAC()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_POST_EAC_Form("POST_EAC");
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Forced_EAC(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                await GetAllAppTypeName();
                ValidateUser();
                applicationBasicDetails.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Update(applicationBasicDetails, "FORCED_EAC_UPDATE");
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return RedirectToAction("Forced_EAC");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        #endregion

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

        private async Task<ActionResult> GetAllStateGWRE()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("GWRE");
            ViewBag.State = data;
            return Json(data);
        }

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> AllGWREReport(int StateCode, int DistrictCode)
        {
            ApplicationBasicDetails ListOfData = new ApplicationBasicDetails();
            try
            {
                await GetAllStateGWRE();
                var gwre = await _formApplicationSubType.GetGWREReport(StateCode, DistrictCode);
                if (gwre.Item2 > 0)
                {
                    ViewData["GwreReport"] = gwre.Item1;
                    //ListOfData = gwre.Item1; 
                }
                else
                {
                    TempData["ReturnError"] = gwre.Item3;
                }

                return View(ListOfData);  
            }
            catch (Exception)
            {
                return View(ListOfData);
            }
        }

        public async Task<ActionResult> GetAllDistrict(int stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts(stateCode, "GWRE");
            ViewBag.Disticts = data;
            return Json(data);
        }


        public async Task<IActionResult> NewDashboardData()
        {
            eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData = new DashBoardSearchData();
			//DateTime startDate = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime startDate = new DateTime(2024, 10, 30);
            DateTime endDate = DateTime.Today;
			objData.FromDateOrgDashboard = startDate;
			objData.ToDateOrgDashboard = endDate;
            objData.OfficeId = null;
            objData.ApplicationStatusType = "NOC_App_SeacheBy_Office_And_Date";
            objData.PageType = "NOC";
			try
            {
                await GetAllTypeOfOffice();
				var result = await _internal.orgDashboard.GetCountForDashboard(objData, objData.ApplicationStatusType);
				if (result.Item2 == 1)
				{
					objData = result.Item1;
				}
				return View(objData);
            }
            catch (Exception ex)
            {
                return View(objData);
            }

        }
        [HttpPost]
        public async Task<IActionResult> NewDashboardData(eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData)
        {
            try
            {  
                await GetAllTypeOfOffice();
                var result = await _internal.orgDashboard.GetCountForDashboard(objData, objData.ApplicationStatusType);
                if (result.Item2 == 1)
                {
                    objData = result.Item1;
                } 
                return View(objData);
				

			}
            catch (Exception ex)
            {
				return View(objData);
			}
        }

		//[HttpPost]
		public async Task<IActionResult> DashboardNOCFilerDetail(int OfficeId, DateTime FromDateOrgDashboard, DateTime ToDateOrgDashboard, int AppTypeCode, string ApplicationStatusType,string Query)
		{
            eNiwarn.Domain.Entities.Internal.DashBoardSearchData objSD = new DashBoardSearchData();
            objSD.OfficeId = OfficeId;
            objSD.FromDateOrgDashboard = FromDateOrgDashboard;
            objSD.ToDateOrgDashboard = ToDateOrgDashboard;
            objSD.AppTypeCode = AppTypeCode;
            objSD.ApplicationStatusType = ApplicationStatusType;
            string QueryType = "NOC_App_Filert";
			if (Query == "NOC")
			{
                objSD.PageType = "NOC";
				QueryType = "NOC_App_Filert";
			}
			if (Query == "EXEMPTION")
            {
				objSD.PageType = "EXEMPTION";
				QueryType = "Exemption_App_Filert";
			}
			if (Query == "CHARGE_VERIFICATION")
			{
				objSD.PageType = "CHARGE_VERIFICATION";
				QueryType = "NOCAP_ChargeVerification_Filert";
			}
			try
			{
				await GetAllTypeOfOffice();
				await GetAllAppTypeName();
				var dataAll = await _internal.orgDashboard.GetDashboardFilerDetail(OfficeId, FromDateOrgDashboard, ToDateOrgDashboard, AppTypeCode, ApplicationStatusType, QueryType);
				if (dataAll.Item2 == 0)
				{
					TempData["Return_Error"] = dataAll.Item3;
				}
                objSD.ListOfFilterData = dataAll.Item1;
				return View(objSD);
			}
			catch (Exception ex)
			{
				TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
			}
			return View(objSD);
		}

        public async Task<ActionResult> GetBlOCKGWRE(int distictCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllBlockGwre(distictCode, "");
            ViewBag.Blocks = data;
            return Json(data);
        }
        public async Task<ActionResult> ATCategory_GWREDropdown()
        {
            var data = await _unitOfWork.CommonRepository.ATCategory_GWRE();
            ViewBag.Category_GWRE = data;
            return Json(data);
        }


        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> ChangeGWREAppTypeCateCode(ApplicationBasicDetails applicationBasic, string Query)
        {
            var user = JsonConvert.DeserializeObject<Users>(HttpContext.Session.GetString("SessionUser") ?? "");
            applicationBasic.UserID = user?.UserID ?? 0;
            ApplicationBasicDetails ListOfData = new ApplicationBasicDetails();
            try
            {
                await GetAllStateGWRE();
                await ATCategory_GWREDropdown();
                var gwre = await _formApplicationSubType.ChangeGWREAppType(applicationBasic, Query);
                if (gwre.Item2 > 0)
                {
                    ViewData["ChangeGWRE"] = gwre.Item1;
                    if (Query == "UPDATEGWRE")
                    {
                        TempData["Return_Success"] = gwre.Item3;
                        return RedirectToAction("ChangeGWREAppTypeCateCode", new { applicationBasic = gwre.Item1, Query = "GETAll_GWRE" });
                    }
                }
                else
                {
                    TempData["ReturnError"] = gwre.Item3;
                }

                return View(ListOfData);
            }
            catch (Exception)
            {
                return View(ListOfData);
            }
        }


        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> SearchApplicationExternal(int ApplicationTypeId, string ProjectName, string ApplicationNumber, string FromDate, string ToDate, long ApplicationCode)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                DateTime FDtae = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                if (ApplicationNumber != null || ProjectName != null || ApplicationCode != 0)
                {
                    var result = await _internal.orgDashboard.GetApplicationForAdmin(ApplicationTypeId, ApplicationNumber, FDtae, TDate, ProjectName, ApplicationCode);
                    if (result.Item2 == 1)
                    {
                        result.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                        return View(result.Item1);
                    }
                    else
                    {
                        return View(result.Item1);
                    }
                }
                else
                {
                    //return View(new List<ListOfData>());
                    return View(ListOfData);

                }
            }
            catch (Exception)
            {
                return View(ListOfData);
            }
        }


    }
}
