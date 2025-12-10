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
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Controllers;
using System.Data;
using NuGet.Protocol.Core.Types;
using Newtonsoft.Json.Converters;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.Payment;

using System.Globalization;
using static NuGet.Packaging.PackagingConstants;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;
using AspNetCore.Reporting;
using eNiwarn.Models;
using Microsoft.AspNetCore.Hosting;
using eNiwarn.Infrastructure.Data.DataAccess.Internal;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class RenewableNOCAPPaymentController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        const string SessionUserID = "_UserID";

        public RenewableNOCAPPaymentController(IAdminUnitOfWork AdminUnitOfWork, IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _configuration = configuration;
            _AdunitOfWork = AdminUnitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            try
            {

                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var resultD = await _internal.renewableCapPayment.GetAllNoCapRenewList(UserId, "EO");
                var CompletedListCount = await _internal.renewableCapPayment.GetAllNoCapRenewCompletedList(UserId, "EO");
                var dateAndTime = DateTime.Now;
                var regularDate = dateAndTime.Date;

                foreach (var item in resultD.Item1)
                {
                    item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                    item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
                }
                ViewBag.ListOfRenewableCapPaymentList = resultD.Item1;
                ViewBag.CompletedListCount = CompletedListCount.Item1.Count();
                ViewBag.VerifyNoCapRenewListCount = resultD.Item1.Count();
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }
        public async Task<IActionResult> OutIndex()
        {
            try
            {
                //ValidateUser();
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var resultD = await _internal.renewableCapPayment.GetAllNoCapRenewCompletedList(UserId, "EO");
                var VerifyNoCapRenewListCount = await _internal.renewableCapPayment.GetAllNoCapRenewList(UserId, "EO");
                var dateAndTime = DateTime.Now;
                var regularDate = dateAndTime.Date;

                foreach (var item in resultD.Item1)
                {
                    item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                    item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
                }
                ViewBag.ListOfRenewableCapPaymentList = resultD.Item1;
                ViewBag.VerifyNoCapRenewListCount = VerifyNoCapRenewListCount.Item1.Count();
                ViewBag.CompletedListCount = resultD.Item1.Count();
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public async Task<IActionResult> PaymentHead(long AppCode, string MType)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                if (GetNOCAP_Charge_Action.Item2 == 1)
                {
                    await GetAllAppTypeName();
                    await GetAllWaterQuality();

                    ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;

                    var GetAllPaymentHeads = await _unitOfWork.CommonRepository.GetAllPaymentHeads("ChargeVerification");
                    ViewBag.GetAllPaymentHeads = GetAllPaymentHeads;

                    var GetAllGeology = await _unitOfWork.CommonRepository.SP_M_GetGeology();
                    ViewBag.GetAllGeology = GetAllGeology.Item1;

                    var GetAllRebatePercentageScheme = await _unitOfWork.CommonRepository.GetAllRebatePercentageScheme();
                    ViewBag.GetAllRebatePercentageScheme = GetAllRebatePercentageScheme.Item1;

                    ViewBag.ApplicationCode = AppCode;


                    var result = await _internal.renewableCapPayment.Get_NOCAP_PendingChargeDetails(AppCode, UserId, "EO");
                    var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(AppCode, "");
                    ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;

                    ViewBag.IsSubmitted = result.Item7;
                    if (result.Item3 == 1)
                    {
                        ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(AppCode.ToString());
                        ViewBag.ListOfPaymentHead = result.Item1;
                        if (result.Item6.FullNocapNOCFilePath != null)
                        {
                            var NOCFilePath = Models.CheckFile.Encrypt(result.Item6.FullNocapNOCFilePath);
                            //ViewBag.NocapNOCFilePathID = NOCFilePath;
                            result.Item6.FullNocapNOCFilePath = NOCFilePath;
                        }
                        if (result.Item6.FullSelfComplianceFilePath != null)
                        {
                            var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item6.FullSelfComplianceFilePath);
                            // ViewBag.SelfComplienceFilePath = SelfCompliencePath;
                            result.Item6.FullSelfComplianceFilePath = SelfCompliencePath;
                        }
                        if (result.Item6.FullPenaltiesWaveOffRequestFilePath != null)
                        {
                            result.Item6.FullPenaltiesWaveOffRequestFilePath = Models.CheckFile.Encrypt(result.Item6.FullPenaltiesWaveOffRequestFilePath);

                        }
                        if (result.Item6.SelfComplianceSubmitted == "Y")
                        {
                            ViewBag.SelfComplianceSubmitted = "Yes";
                        }
                        else
                        {
                            ViewBag.SelfComplianceSubmitted = "No";
                        }
                        if (result.Item5.NOC_ValidUpto != null)
                        {
                            ViewBag.NOC_ValidUpto = Convert.ToDateTime(result.Item5.NOC_ValidUpto);
                        }
                        else
                        {
                            ViewBag.SelfComplianceSubmitted = "No";
                        }
                        ViewBag.OldNocSelfComplianceSubmitted = result.Item5.IsSelfComplianceSubmitted;
                        ViewData["TotalCharge"] = result.Item2;
                        ViewData["NOCNumberAllData"] = result.Item5;
                        ViewData["RenewNocapForApplication"] = result.Item6;

                        var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(AppCode, UserId, 0);
                        if (datas.Item1.FullPath != null)
                        {
                            datas.Item1.FullPath = Models.CheckFile.Encrypt(datas.Item1.FullPath);
                        }
                        if (datas.Item2 == 1)
                        {
                            if (MType == "Modify")
                            {
                                datas.Item1.IsNocapQuantumVerified = false;
                            }
                            ViewBag.ApplicationBasicDetail = datas.Item1;
                            await GetAllApplicationSubType(datas.Item1.ApplicationTypeCode);
                            ViewBag.AppSubTypeCode1 = datas.Item1.AppSubTypeCode;
                        }

                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateNocapQuantumVerification(Domain.Entities.PP.ApplicationBasicDetails obj, string ModeType)
        {
            try
            {
                TempData["WaterQualityTypeCode"] = obj.WaterQualityTypeCode;
                if (ModeType == "Modify")
                {
                    return RedirectToAction("PaymentHead", "RenewableNOCAPPayment", new { Area = "Internal", AppCode = obj.ApplicationCode, MType = ModeType });
                }
                else
                {
                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    obj.UserID = UserId;
                    bool IsVerified = ModeType == "Verify" ? true : false;
                    var datas = await _internal.renewableCapPayment.UpdateNocapQuantumVerification(obj, IsVerified);
                    if (datas.Item3 == 1)
                    {
                        if (datas.Item1 == 1)
                        {
                            TempData["Return_Success"] = datas.Item2;
                            return RedirectToAction("PaymentHead", "RenewableNOCAPPayment", new { Area = "Internal", AppCode = obj.ApplicationCode });
                        }
                        else
                        {
                            TempData["Return_Error"] = datas.Item2;
                            return RedirectToAction("PaymentHead", "RenewableNOCAPPayment", new { Area = "Internal", AppCode = obj.ApplicationCode });
                        }
                    }
                    else
                    {
                        TempData["Return_Success"] = datas.Item2;
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PaymentHead", "RenewableNOCAPPayment", new { Area = "Internal", AppCode = obj.ApplicationCode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PaymentHead(InternalPaymentHead orders, long ApplicationCode, int StateCode, int DistrictCode, string isSelfComplinesVerified, int ApplicationTypeCode1, int AppSubTypeCode1, bool DrinkingDomesticUse1, bool isSubmitted, string FinalModeType, string Remarks, string EO_Remarks, int WaterQualityCode1, string DateLessThan, bool IsDoubleTaxationApplicableVerify,bool IsDoubleTaxationApplicable)
        {
            try
            {

                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");

                //ValidateUser();
                if ((orders.FromDate == null || orders.ToDate == null) && orders != null)
                {
                    orders.FromDate = DateTime.Now;
                    orders.ToDate = DateTime.Now;
                }
                var format = "dd/MM/yyyy"; // your datetime format
                var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = format };

                if (isSelfComplinesVerified == null)
                {
                    orders.isSelfComplinesVerified = "0";
                }
                List<InternalPaymentHead> listOfData = new List<InternalPaymentHead>();
                if (orders.JsonData != null)
                {
                    listOfData = JsonConvert.DeserializeObject<List<InternalPaymentHead>>(orders.JsonData, new JsonSerializerSettings
                    {
                        DateFormatString = format // specifying the format for date
                    });
                }
                else
                {
                    return RedirectToAction("PaymentHead", new { AppCode = ApplicationCode, MType = "" });
                }
                var dateAndTime = DateTime.Now;
                var regularDate = dateAndTime.Date;
                foreach (var item in listOfData)
                {
                    if (item.ApplicationInvoicePendingChargeDetailId == null)
                    {
                        item.ApplicationInvoicePendingChargeDetailId = new Guid();
                    }
                    if (item.QuantumKLD == null)
                    {
                        item.QuantumKLD = 0;
                        item.QuantumKLY = 0;
                    }
                    item.FromDate = item.FromDate ?? regularDate;
                    item.ToDate = item.ToDate ?? regularDate;
                    if (item.InvoiceId == null)
                    {
                        item.InvoiceId = 0;
                    }
                }


                decimal TotalPaymentCharge = Convert.ToDecimal(orders.TotalPaymentCharge);
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var result = await _internal.renewableCapPayment.InsertPaymentHead(listOfData, UserId, ApplicationCode, TotalPaymentCharge, SystemIP, (isSelfComplinesVerified == "1" ? true : false), ApplicationTypeCode1, AppSubTypeCode1, DrinkingDomesticUse1, isSubmitted, Remarks, EO_Remarks, WaterQualityCode1, IsDoubleTaxationApplicableVerify);
                if (result.Item1 == 1)
                {
                    var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(ApplicationCode);
                    //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);
                    if (IsSMSFired && FinalModeType == "Submit")
                    {
                        objEmailBodyContant.ApplicationCode = ApplicationCode;
                        objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                        objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                        ///objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;

                        objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                        objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                        objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                        objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                        objEmailBodyContant.QueryEvent = enumQueryEvent.AssignToHODForPendingChargesVerification;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    TempData["Return_Success"] = result.Item2;
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                }
                if (result.Item1 == 1 && FinalModeType == "Submit")
                {
                    return RedirectToAction("Index");
                }
                //var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                //if (GetNOCAP_Charge_Action.Item2 == 1)
                //{
                //    ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;
                //}
                //var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                //if (datas.Item2 == 1)
                //{
                //    ViewBag.ApplicationBasicDetail = datas.Item1;
                //}
                //await GetAllAppTypeName();
                //await GetAllApplicationSubType(datas.Item1.ApplicationTypeCode);
                //ViewBag.AppSubTypeCode1 = AppSubTypeCode1;

                return RedirectToAction("PaymentHead", new { AppCode = ApplicationCode, MType = "" });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePaymentDetail(long AppCode, decimal TotalChargeAmount, decimal TotalPaymentAmount)
        {
            try
            {

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);

                var resultD = await _internal.renewableCapPayment.UpdatePaymentDetails(AppCode, TotalChargeAmount, TotalPaymentAmount, UserId, SystemIP);

                var GetAllPaymentHeads = await _unitOfWork.CommonRepository.GetAllPaymentHeads("SELECT_LIST_DATA");
                ViewBag.GetAllPaymentHeads = GetAllPaymentHeads;
                ViewBag.ApplicationCode = AppCode;
                if (resultD.Item1 == 1) // Replace with your actual success condition
                {
                    return RedirectToAction("PaymentHead", AppCode);
                }
                else
                {
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> UPSERTPendingChargeVerificationForApproval(long AppCode, string MType)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;
                var result = await _internal.renewableCapPayment.GetPendingChargeVerificationForApprovalByAppCode(AppCode, UserId, "HOD");
                result.Item1.DecodeID = _unitOfWork.customIDataProtection.Decode(result.Item1.ApplicationCode.ToString());

                await GetAllAppTypeName();
                var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(AppCode, UserId, 0);
                if (datas.Item1.FullPath != null)
                {
                    datas.Item1.FullPath = Models.CheckFile.Encrypt(datas.Item1.FullPath);
                }
                ViewBag.ApplicationBasicDetail = datas.Item1;
                await GetAllApplicationSubType(datas.Item1.ApplicationTypeCode);
                var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(AppCode, MType);
                ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;

                ViewBag.AppSubTypeCode1 = datas.Item1.AppSubTypeCode;
                if (result.Item5.FullNocapNOCFilePath != null)
                {
                    var NOCFilePath = Models.CheckFile.Encrypt(result.Item5.FullNocapNOCFilePath);
                    //  ViewBag.NocapNOCFilePathID = NOCFilePath;
                    result.Item5.FullNocapNOCFilePath = NOCFilePath;
                }
                if (result.Item5.FullSelfComplianceFilePath != null)
                {
                    var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item5.FullSelfComplianceFilePath);
                    //ViewBag.SelfComplienceFilePath = SelfCompliencePath;
                    result.Item5.FullSelfComplianceFilePath = SelfCompliencePath;
                }
                if (result.Item5.FullPenaltiesWaveOffRequestFilePath != null)
                {
                    result.Item5.FullPenaltiesWaveOffRequestFilePath = Models.CheckFile.Encrypt(result.Item5.FullPenaltiesWaveOffRequestFilePath);
                }
                ViewData["NOCNumberAllData"] = result.Item4;
                ViewData["RenewNocapForApplication"] = result.Item5;
                ViewData["ReturnValue"] = result.Item2;
                ViewData["ReturnMessage"] = result.Item3;
                return View(result.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UPSERTPendingChargeVerificationForApproval(NOCAP_Charge_Verification ObjData)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(ObjData.ApplicationCode);
                //ValidateUser();
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                ObjData.Hod_UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");

                var result = await _internal.renewableCapPayment.UPSERTPendingChargeVerificationForApproval(ObjData, SystemIP, "HOD");

                ViewData["ReturnValue"] = result.Item1;
                ViewData["ReturnMessage"] = result.Item2;
                if (IsSMSFired)
                {
                    objEmailBodyContant.ApplicationCode = ObjData.ApplicationCode;
                    objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                    objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                    objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                    objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                    objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                    objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                    objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                    objEmailBodyContant.Amount = ObjData.TotalPendingCharge.ToString();
                    objEmailBodyContant.EACTemplateBody = ObjData.Remarks;
                }

                if (result.Item1 == 1)
                {
                    if (ObjData.ActionId == 3) // Approved
                    {
                        if (result.Item3 != 0)
                        {
                            var rData = await GenerateNocapVerification_Invoice(ObjData.ApplicationCode, result.Item3);
                        }
                        if (IsSMSFired)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.ChargesApprovedByHODForPendingChargesVerification;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                    }
                    else if (ObjData.ActionId == 5)  // Rejected
                    {
                        if (IsSMSFired)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.NOCAPChargesVerificationRejected;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                    }
                    TempData["Return_Success"] = result.Item2;
                    return RedirectToAction("Hod_Index");
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("Hod_Index");
                }
                //return RedirectToAction("Hod_Index");
                return RedirectToAction("UPSERTPendingChargeVerificationForApproval", new { AppCode = ObjData.ApplicationCode });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("UPSERTPendingChargeVerificationForApproval", new { AppCode = ObjData.ApplicationCode });
            }
        }

        private async Task<(int, string)> GenerateNocapVerification_Invoice(long ApplicationCode, long InvoiceId)
        {
            int RetValue = 0;
            string RetMessage = "";
            try
            {
                var applicationBasicDetails = await _AdunitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(ApplicationCode, InvoiceId, "Invoice");
                applicationBasicDetails.Item1.ForEach(x => x.AmountPendingInWord = eNiwarn.Infrastructure.Data.DataAccess.Common.GenericListToDataTableConverter.ConvertNumberToWords(Convert.ToDouble(x.AmountPending)));
                string mimeType = "application/pdf";
                string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoice.rdlc";
                var localReport = new LocalReport(reportPath);
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                localReport.AddDataSource("DS_Invoice", applicationBasicDetails.Item1);
                var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                string stateCode = applicationBasicDetails.Item1[0].StateCode.ToString();
                byte[] pdfBytes = res.MainStream.ToArray();
                var (returnValue, returnMessage) = await SaveInvoicePdfToFile(ApplicationCode, InvoiceId, stateCode, pdfBytes);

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

        public async Task<IActionResult> PendingChargeVerificationView(long AppCode,string ChargeId)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                // var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                //ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;

                ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(AppCode.ToString());
                var result = await _internal.renewableCapPayment.GetPendingChargeVerificationForApprovalByAppCode(AppCode, UserId, "View");

                if (result.Item5.FullNocapNOCFilePath != null)
                {
                    var NOCFilePath = Models.CheckFile.Encrypt(result.Item5.FullNocapNOCFilePath);
                    //  ViewBag.NocapNOCFilePathID = NOCFilePath;
                    result.Item5.FullNocapNOCFilePath = NOCFilePath;
                }
                if (result.Item5.FullSelfComplianceFilePath != null)
                {
                    var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item5.FullSelfComplianceFilePath);
                    //ViewBag.SelfComplienceFilePath = SelfCompliencePath;
                    result.Item5.FullSelfComplianceFilePath = SelfCompliencePath;
                }
                if (result.Item5.FullPenaltiesWaveOffRequestFilePath != null)
                {
                    result.Item5.FullPenaltiesWaveOffRequestFilePath = Models.CheckFile.Encrypt(result.Item5.FullPenaltiesWaveOffRequestFilePath);
                }
                ViewData["NOCNumberAllData"] = result.Item4;
                ViewData["RenewNocapForApplication"] = result.Item5;

                ViewData["ReturnValue"] = result.Item2;
                ViewData["ReturnMessage"] = result.Item3;

                // await GetAllAppTypeName();
                var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(AppCode, UserId, 0);
                if (datas.Item1.FullPath != null)
                {
                    datas.Item1.FullPath = Models.CheckFile.Encrypt(datas.Item1.FullPath);
                }
                ViewBag.ApplicationBasicDetail = datas.Item1;
                //await GetAllApplicationSubType(datas.Item1.ApplicationTypeCode);

                //ViewBag.AppSubTypeCode1 = datas.Item1.AppSubTypeCode;
                if (ChargeId != null)
                {
                    var nocCharge = await _internal.renewableCapPayment.NOCVCalculateCharge(ChargeId, "");
                    if (nocCharge.Item2 != 0)
                    {
                        ViewData["NOCVCharge"] = nocCharge.Item1;
                    }
                }
                return View(result.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public IActionResult ViewFile(string fileName)
        {
            try
            {
                fileName = Models.CheckFile.Decrypt(fileName);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string decryptedFileName = BaseUrl + fileName;
                if (System.IO.File.Exists(fileName))
                {
                    return PhysicalFile(fileName, "application/pdf");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return NotFound();
        }

        public async Task<ActionResult> GetAllAppTypeName()
        {
            try
            {
                var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
                ViewBag.AllAppTypeName = data;
                ViewBag.AllApplicationSubType = null;
                return Json(data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public async Task<ActionResult> GetAllWaterQuality()
        {
            var data = await _unitOfWork.CommonRepository.GetAllWaterQuality();
            ViewBag.AllWaterQuality = data;
            return Json(data);
        }

        [HttpPost]
        public async Task<ActionResult> OfficeChangeByAppCode(long AppCode, decimal TotalQuantumKLD, int CreateBy)
        {
            var resultD = await _internal.renewableCapPayment.OfficeChangeForQuantunKLD(AppCode, TotalQuantumKLD, CreateBy);
            var officeName = await _AdunitOfWork.formOffice.GetAllAsync();
            var offNmae = officeName.Where(x => x.OfficeID == resultD.Item3).FirstOrDefault();
            return Json(new { result = resultD.Item3, output = resultD.Item1, officeName = offNmae.OfficeTypeName });
            //return Json(resultD);
        }

        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            try
            {
                var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
                ViewBag.AllApplicationSubType = data;
                return Json(data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> PaymentHeadCalculate(string formData)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<NocapPendingChargeVerificationDetails>(formData);
                var result = await _internal.renewableCapPayment.SP_IN_CalculateNOCAPPendingCharges(data);
                // var result = PaymentDetail;
                ViewBag.NocapPendingChargeVerificationDetails = result.Item4;
                return Json(new { success = true, message = "Data saved successfully", result.Item3, result.Item4 });

            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message });
            }

        }

        #region PENDING CHARGE VERIFICATION COMPLETED (ANKUR 07-10-2024)
        public async Task<IActionResult> PendingChargeVerificationCompleted()
        {
            try
            {
                //ValidateUser();
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var resultD = await _internal.renewableCapPayment.GetAllNoCapRenewCompletedList(UserId, "EO");
                var dateAndTime = DateTime.Now;
                var regularDate = dateAndTime.Date;

                foreach (var item in resultD.Item1)
                {
                    item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                    item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
                }
                ViewBag.ListOfRenewableCapPaymentList = resultD.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion

        [HttpPost]
        public async Task<IActionResult> PendingChargeVerificationPullBack(long AppCode, string PullBackRemarks)
        {
            try
            {
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                Int64 ReturnInvoiceId = 0;
                bool IsFinalPaymentSubmit = true;
                var returnVal = await _internal.renewableCapPayment.PullBackAction(AppCode, "Edit_Action", PullBackRemarks, SystemIP, UserId, IsFinalPaymentSubmit);
                if (returnVal.Item2 == 1)
                {
                    TempData["Return_Success"] = returnVal.Item3;
                    return RedirectToAction("Hod_OutIndex");
                }
                else
                {
                    TempData["Return_Warning"] = returnVal.Item3;
                    return RedirectToAction("Hod_Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message} {ex.InnerException?.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> PendingChargeVerificationPullBack(long AppCode)
        {

            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                // var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                //ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;

                ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(AppCode.ToString());
                var result = await _internal.renewableCapPayment.GetPendingChargeVerificationForApprovalByAppCode(AppCode, UserId, "View");
                var Nocapchargeverification = await _internal.renewableCapPayment.GetAllNOCAPChargeVerification(AppCode, "");
                ViewBag.Nocapchargeverification = Nocapchargeverification.Item1;

                if (result.Item5.FullNocapNOCFilePath != null)
                {
                    var NOCFilePath = Models.CheckFile.Encrypt(result.Item5.FullNocapNOCFilePath);
                    //  ViewBag.NocapNOCFilePathID = NOCFilePath;
                    result.Item5.FullNocapNOCFilePath = NOCFilePath;
                }
                if (result.Item5.FullSelfComplianceFilePath != null)
                {
                    var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item5.FullSelfComplianceFilePath);
                    //ViewBag.SelfComplienceFilePath = SelfCompliencePath;
                    result.Item5.FullSelfComplianceFilePath = SelfCompliencePath;
                }
                if (result.Item5.FullPenaltiesWaveOffRequestFilePath != null)
                {
                    result.Item5.FullPenaltiesWaveOffRequestFilePath = Models.CheckFile.Encrypt(result.Item5.FullPenaltiesWaveOffRequestFilePath);
                }
                ViewData["NOCNumberAllData"] = result.Item4;
                ViewData["RenewNocapForApplication"] = result.Item5;

                ViewData["ReturnValue"] = result.Item2;
                ViewData["ReturnMessage"] = result.Item3;
                var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(AppCode, UserId, 0);
                ViewBag.ApplicationBasicDetail = datas.Item1;
                return View(result.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        public IActionResult AppAttachment(Attachments attachment)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            //string decrypted;
            string filename;
            string AppBasicFile;
            string newPath1;
            string newPath;
            string filePath1;
            string encryptedPath;

            Boolean isFileType = false;

            //attachment.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(attachment.DecodeId));

            isFileType = IsPdfFile(attachment);

            if (isFileType == true)
            {
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                {
                    //var data = HttpContext.Session.GetString("SessionUser");
                    //var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    //string StateCode = Convert.ToString(SessionUser.StateCode);
                    var workingDirectory = Environment.CurrentDirectory;
                    // decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, attachment.StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString(), "NOCAP");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string FileExtensionName1 = Path.GetExtension(attachment.FileName.FileName);
                    AppBasicFile = attachment.AttachmentTypeCode + FileExtensionName1;

                    filename = attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;

                    filePath1 = Path.Combine(folderpath, filename);

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }

                    encryptedPath = Models.CheckFile.Encrypt(filePath1);

                    newPath = folderpath + "/" + filename;

                    newPath1 = appSettings.Value.FolderLocation + "/" + attachment.StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + "NOCAP" + "/" + filename;

                    if (attachment.OldPath != null)
                    {
                        string decryptedPath = Models.CheckFile.Decrypt(attachment.OldPath);
                        string filename1 = Path.GetFileName(decryptedPath);
                        var filescheck1 = Path.Combine(folderpath, filename1);

                        if (System.IO.File.Exists(filescheck1))
                        {
                            System.IO.File.Delete(filescheck1);
                        }
                    }

                    attachment.AttachmentTypeCode = attachment.AttachmentTypeCode;
                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = "NOCAP_ADD_DOC";
                    attachment.isActive = true;
                    attachment.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    _internal.renewableCapPayment.UploadMasterFile(attachment);
                    return Json(encryptedPath);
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

        [HttpGet]
        public IActionResult GetAttachment(string path)
        {
            if (string.IsNullOrEmpty(path))
                return BadRequest();

            var decryptedPath = Models.CheckFile.Decrypt(path);
            if (!System.IO.File.Exists(decryptedPath))
                return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(decryptedPath);
            return File(fileBytes, "application/pdf");
        }

        #region NOCAP PENDING CHARGE HOD INBOX (ANKUR 09-06-2025)
        public async Task<IActionResult> Hod_Index()
        {
            // ValidateUser();
            Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            var Inbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproval(UserId, "GET_ALL_NOCAP_RENEW_LIST", "HOD");
            foreach (var item in Inbox.Item1)
            {
                item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
            }
            var Approved = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForCompletedApproved(UserId, "GET_ALL_NOCAP_RENEW_COMPLETED_LIST", "HOD");
            var Rejected = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForRejected(UserId, "GET_ALL_NOCAP_RENEW_REJECTED_LIST", "HOD");
            var Outbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproved(UserId, "GET_ALL_NOCAP_RENEW_APPROVED_LIST", "HOD");
            ViewBag.HODInboxListCount = Inbox.Item1.Count();
            ViewBag.HODOutboxListCount = Outbox.Item1.Count();
            ViewBag.HODApprovedListCount = Approved.Item1.Count();
            ViewBag.HODRejectedListCount = Rejected.Item1.Count();
            return View(Inbox.Item1);
        }
        #endregion

        #region NOCAP PENDING CHARGE HOD OUTBOX (ANKUR 09-06-2025)
        public async Task<IActionResult> Hod_OutIndex()
        {
            //ValidateUser();
            Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            var Outbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproved(UserId, "GET_ALL_NOCAP_RENEW_APPROVED_LIST", "HOD");
            foreach (var item in Outbox.Item1)
            {
                item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
            }
            var Inbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproval(UserId, "GET_ALL_NOCAP_RENEW_LIST", "HOD");
            var Approved = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForCompletedApproved(UserId, "GET_ALL_NOCAP_RENEW_COMPLETED_LIST", "HOD");
            var Rejected = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForRejected(UserId, "GET_ALL_NOCAP_RENEW_REJECTED_LIST", "HOD");
            ViewBag.HODInboxListCount = Inbox.Item1.Count();
            ViewBag.HODOutboxListCount = Outbox.Item1.Count();
            ViewBag.HODApprovedListCount = Approved.Item1.Count();
            ViewBag.HODRejectedListCount = Rejected.Item1.Count();
            return View(Outbox.Item1);
        }
        #endregion

        #region NOCAP PENDING CHARGE HOD APPROVE (ANKUR 09-06-2025)
        public async Task<IActionResult> Hod_Approve()
        {
            //ValidateUser();
            Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            var Approved = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForCompletedApproved(UserId, "GET_ALL_NOCAP_RENEW_COMPLETED_LIST", "HOD");
            foreach (var item in Approved.Item1)
            {
                item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
            }
            var Inbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproval(UserId, "GET_ALL_NOCAP_RENEW_LIST", "HOD");
            var Rejected = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForRejected(UserId, "GET_ALL_NOCAP_RENEW_REJECTED_LIST", "HOD");
            var Outbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproved(UserId, "GET_ALL_NOCAP_RENEW_APPROVED_LIST", "HOD");
            ViewBag.HODInboxListCount = Inbox.Item1.Count();
            ViewBag.HODOutboxListCount = Outbox.Item1.Count();
            ViewBag.HODApprovedListCount = Approved.Item1.Count();
            ViewBag.HODRejectedListCount = Rejected.Item1.Count();
            return View(Approved.Item1);
        }
        #endregion

        #region NOCAP PENDING CHARGE HOD REJECTION (ANKUR 09-06-2025)
        public async Task<IActionResult> Hod_Reject()
        {
            //ValidateUser();
            Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            var Rejected = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForRejected(UserId, "GET_ALL_NOCAP_RENEW_REJECTED_LIST", "HOD");
            foreach (var item in Rejected.Item1)
            {
                item.DecodeID = _unitOfWork.customIDataProtection.Decode(item.ApplicationCode.ToString());
                item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
            }
            var Inbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproval(UserId, "GET_ALL_NOCAP_RENEW_LIST", "HOD");
            var Outbox = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForApproved(UserId, "GET_ALL_NOCAP_RENEW_APPROVED_LIST", "HOD");
            var Approved = await _internal.renewableCapPayment.GetAllPendingChargeVerificationForCompletedApproved(UserId, "GET_ALL_NOCAP_RENEW_COMPLETED_LIST", "HOD");
            ViewBag.HODInboxListCount = Inbox.Item1.Count();
            ViewBag.HODOutboxListCount = Outbox.Item1.Count();
            ViewBag.HODApprovedListCount = Approved.Item1.Count();
            ViewBag.HODRejectedListCount = Rejected.Item1.Count();
            return View(Rejected.Item1);
        }

        public async Task<IActionResult> PendingChargeVerificationRejectedView(long AppCode)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(AppCode.ToString());
                var result = await _internal.renewableCapPayment.GetPendingChargeVerificationForApprovalByAppCode(AppCode, UserId, "HOD_View_Rejected");

                if (result.Item5.FullNocapNOCFilePath != null)
                {
                    var NOCFilePath = Models.CheckFile.Encrypt(result.Item5.FullNocapNOCFilePath);
                    result.Item5.FullNocapNOCFilePath = NOCFilePath;
                }
                if (result.Item5.FullSelfComplianceFilePath != null)
                {
                    var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item5.FullSelfComplianceFilePath);
                    result.Item5.FullSelfComplianceFilePath = SelfCompliencePath;
                }
                ViewData["NOCNumberAllData"] = result.Item4;
                ViewData["RenewNocapForApplication"] = result.Item5;

                ViewData["ReturnValue"] = result.Item2;
                ViewData["ReturnMessage"] = result.Item3;

                var datas = await _internal.renewableCapPayment.sp_IN_ApplicationBasicDetailWithNOCAP_Rejected(AppCode, UserId, 0);
                if (datas.Item1.FullPath != null)
                {
                    datas.Item1.FullPath = Models.CheckFile.Encrypt(datas.Item1.FullPath);
                }
                ViewBag.ApplicationBasicDetail = datas.Item1;
                return View(result.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion
        public async Task<IActionResult> GetPullBackNCV(long AppCode, string PullBackRemarks)
        {
            try
            {
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var pullback = await _internal.renewableCapPayment.GetAllPullBackNCV(UserId, " " );
                if (pullback.Item2 == 1)
                {
                    TempData["ReturnSuccess"] = pullback.Item3;
                    return View(pullback.Item1);
                }
                else
                {
                    TempData["ReturnWarning"] = pullback.Item3;
                    return RedirectToAction("Hod_Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message} {ex.InnerException?.Message}";
                return View("Error");
            }
        }

    }
}

