using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.PP;


using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Models;
using System.Collections.Generic;
using System.Xml.Linq;
using NuGet.Protocol.Plugins;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Domain.Base;
using Microsoft.AspNetCore.Authorization;
using eNiwarn.Domain.Helpers;
using eNiwarn.Infrastructure.Interface.Internal;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGeneration;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Drawing;
using QRCoder;
using System.Security.Cryptography;
using System.Net.Mail;
using eNiwarn.Domain.Entities.Admin.Form;
using Dapper;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using System.Data;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess;
using Microsoft.DotNet.MSIdentity.Shared;
using eNiwarn.Infrastructure.Data.DataAccess.ApiLayer;
using Microsoft.AspNetCore.Http;
using eNiwarn.Controllers;
using Newtonsoft.Json.Converters;
using Microsoft.EntityFrameworkCore.Storage;
using eNiwarn.Domain.Entities.Payment;
using NuGet.Protocol;
using AspNetCore.Reporting;
using Microsoft.AspNetCore.Hosting;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;
using NuGet.Packaging.Licenses;
using Microsoft.AspNetCore.Http.HttpResults;
using eNiwarn.Domain.Entities.Internal;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;
using eNiwarn.Domain.Entities.Common.SelfCompliance;

namespace eNiwarn.Areas.External.Controllers
{
    [Authorize]
    public class AppBasicDetailsController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IOptions<OnlinePaymentKeys> _onlinePaymentKeys;

        public int appCode { get; set; }

        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfinternal _internal;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        public AppBasicDetailsController(IConfiguration configuration, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IUnitOfinternal iunternal, IAdminUnitOfWork AdminUnitOfWork, IWebHostEnvironment webHostEnvironment, IOptions<AppSettings> appSettings, IOptions<OnlinePaymentKeys> onlinePaymentKeys)
        {
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _internal = iunternal;
            _appSettings = appSettings;
            _onlinePaymentKeys = onlinePaymentKeys;
            _AdunitOfWork = AdminUnitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();

        }


        public async Task<IActionResult> PaymentReceipts(string ApplicationCode, int StateCode, string ReceiptId)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var data = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
                ViewData["CompanyProfile"] = data;

                var chargeCalculationData = await _ppUnitOfWork.applicationBasicDetails.PaymentReceiptsDetails(lng_AppCode, ReceiptId);

                TempData["ReceiptId"] = ReceiptId;
                TempData.Keep("ReceiptId");

                return View(chargeCalculationData);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }




        #region construction Completion details
        public async Task<IActionResult> ConstCompletionDetails(long appCode)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (!string.IsNullOrEmpty(data))
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(appCode, Convert.ToInt64(userID));

                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;

                        TempData["ReturnValue"] = 1;
                        TempData["ReturnMessage"] = "";
                        return View();
                    }
                    else
                    {
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                    ViewData["AppBasicDetails"] = null;
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "Data not found";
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
        [HttpPost]
        public async Task<IActionResult> ConstCompletionDetailsNext(long ApplicationCode, String ConstructionYes, String NOCTakenYes, String NOCNo, DateTime DateConstructionValid, Int32 ConstructionQuantum, DateTime StartDateConstruction, DateTime DateOfCompletion, long OutputID)
        {
            try
            {
                int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var User_data = _unitOfWork.CompanyRepository.GetUserByIDCompanyList(userID);
                var data = HttpContext.Session.GetString("SessionAppID");
                if (OutputID == 0)
                {
                    var Data = await _ppUnitOfWork.constructionCompletionDetails.constructionCompletionDetails(ApplicationCode, ConstructionYes, NOCTakenYes, NOCNo, DateConstructionValid, ConstructionQuantum, StartDateConstruction, DateOfCompletion, OutputID);

                    //  return View(Data);
                    // return RedirectToAction("ConstructionGet");
                    //var NewUrl = @Url.Action("AppProjectLocationDetails", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });

                    var NewUrl = @Url.Action("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }
                else
                {
                    var Data = await _ppUnitOfWork.constructionCompletionDetails.updateConstructionCompletionDetails(ApplicationCode, ConstructionYes, NOCTakenYes, NOCNo, DateConstructionValid, ConstructionQuantum, StartDateConstruction, DateOfCompletion, OutputID);

                    //  return View(Data);
                    // return RedirectToAction("ConstructionGet");
                    // var NewUrl = @Url.Action("AppProjectLocationDetails", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });

                    var NewUrl = @Url.Action("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }

            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message;

                throw;
            }
        }

        [HttpPost]

        public async Task<IActionResult> GetConstructionCompletionDetails(long AppCode)
        {
            var Data = await _ppUnitOfWork.constructionCompletionDetails.GetConstructionCompletionDetails(AppCode);
            //ViewBag.DeWateringGroundAbstractionStructureExisting = Data.Result;

            return Json(Data.Item1);
        }
        #endregion

        #region Renew Application

        public async Task<IActionResult> ApplicationRenewApply()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationRenewApply(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                // ViewDataSample(Convert.ToInt32(userID));
                //if (appCode != 0)

                if (applicationBasicDetails.ApplicationNumber != "")
                {
                    var dataList = await _ppUnitOfWork.applicationBasicDetails.GetAllListByUserID(Convert.ToInt64(userID));
                    if (dataList.Item2 == 1)
                    {
                        ApplicationBasicDetails findData = dataList.Item1.ToList().Where(x => x.ApplicationNumber == applicationBasicDetails.ApplicationNumber).FirstOrDefault();

                        if (findData != null)
                        {
                            findData.OldApplicationNumber = applicationBasicDetails.ApplicationNumber;
                            findData.ApplicationNumber = "";
                            findData.ApplicationCode = 0;
                            findData.applicationPurpose.AppPurposeCode = 2;
                            var result = await _ppUnitOfWork.applicationBasicDetails.InsertAsyncs(findData);
                            if (result.Item2 == 1)
                            {
                                return RedirectToAction("ApplicationBasicDetails", "AppBasicDetails", new { area = "External", AppCode = findData.OutputID });
                            }
                            else
                            {
                                TempData["msg"] = result.Item3;
                                return View();
                            }
                        }
                        else
                        {
                            TempData["msg"] = "Application Number Not Found!";
                            return View();
                        }
                    }
                    else
                    {
                        TempData["msg"] = dataList.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["msg"] = "Please Enter Application Number !";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
                return View();
            }

        }

        #endregion


        #region Application basic Details Function

        public async Task<IActionResult> ApplicationBasicDetails(long appCode)
        {
            try
            {
                HttpContext.Session.SetString("ProjectAppCode", appCode.ToString());
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (appCode != 0)
                {
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(appCode, Convert.ToInt64(userID));
                    if (result.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = result.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                    }
                    else
                    {
                        TempData["ReturnValue"] = result.Item2;
                        TempData["ReturnMessage"] = result.Item3;
                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        [HttpPost]
        public async Task<IActionResult> EditApplicationBasicDetail(long AppCode)
        {
            var data = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);

            return Json(data);
        }

        [HttpPost]
        public IActionResult ApplicationBasicAttachmentsCheckedPDF(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader r = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
                    string fileclass = "";
                    byte buffer;

                    if (fileExtension != null && fileExtension != "")
                    {
                        buffer = r.ReadByte();
                        fileclass = buffer.ToString();
                        buffer = r.ReadByte();
                        fileclass += buffer.ToString();
                        if (fileclass == "3780")
                        {
                            return Json("true");
                            //  return true;
                        }
                    }
                }
                return Json("false");


            }
            catch (Exception)
            {
                return Json("false");
            }

        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult AppAttachmentBasicDetails(Attachments attachment)
        {
            try
            {
                string decrypted;
                string filename = null;
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    var workingDirectory = Environment.CurrentDirectory;
                    decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    //string decry = EncryptAndDecryptStaticClass.Decrypt(decrypted);
                    var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year);  //+ decrypted);
                    Directory.CreateDirectory(folderpath);

                    deleteAppBasicAtt(attachment);

                    if (attachment.FileName != null && attachment.FileName.Length > 0)
                    {
                        string AppBasicFile = null;
                        string FileExtensionName = Path.GetExtension(attachment.FileName.FileName);

                        AppBasicFile = "OldNOCAttatchment.pdf";


                        filename = attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
                        var filePathCheck = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year, filename);

                        var filePath = Path.Combine("UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year, filename);
                        using (var stream = new FileStream(filePathCheck, FileMode.Create))
                        {
                            attachment.FileName.CopyTo(stream);
                        }

                        string newPath = SessionUser.StateCode + "/" + DateTime.Now.Year + "/" + filename;
                        // attachment.


                        //attachment.NewFileName = filename;
                        //attachment.FilePath = filePath;
                        //attachment.isActive = true;
                        //attachment.CreatedBy = SessionUser.UserID;
                        var databinding = _ppUnitOfWork.applicationBasicDetails.FindAsync(attachment.ApplicationCode);
                        // databinding = newPath;

                        ApplicationBasicDetails applicationBasicDetails = databinding.Result;
                        applicationBasicDetails.ExistingNOCFilePath = filePath;

                        _ppUnitOfWork.applicationBasicDetails.UpdateAsync(applicationBasicDetails);

                        return Json(newPath);
                    }
                    else
                    {
                        return BadRequest("File name not found");
                    }
                }
                else
                {
                    deleteAppBasicAtt(attachment);
                    return BadRequest("No file was uploaded");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        private void deleteAppBasicAtt(Attachments attachment)
        {
            try
            {
                string decrypted;
                string filename = null;

                if (attachment.OldPath != null)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    var workingDirectory = Environment.CurrentDirectory;
                    decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    //string decry = EncryptAndDecryptStaticClass.Decrypt(decrypted);
                    var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + decrypted);
                    Directory.CreateDirectory(folderpath);


                    var checkpath = Path.Combine(workingDirectory + "\\wwwroot\\" + attachment.OldPath);

                    filename = Path.GetFileName(checkpath);
                    var filescheck1 = Path.Combine(folderpath, filename);
                    if (System.IO.File.Exists(filescheck1))
                    {
                        //string TempAttachmentTypeCode = attachment.AttachmentTypeCode;
                        // attachment.AttachmentTypeCode = attachment.AttachmentTypeCode.Remove(0, 9);
                        // _ppUnitOfWork.applicationAttachments.DeleteAsyncWithAppCodeAndFileCode(attachment.ApplicationCode, attachment.AttachmentTypeCode);
                        // attachment.AttachmentTypeCode = TempAttachmentTypeCode;
                        System.IO.File.Delete(filescheck1);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }


        [HttpPost]
        // [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddApplicationBasicDetails(string usersJson, string sInvestorSwsId, string sInvestorReqId, string sProjectId, string sApprovalId)
        {
            try
            {
                int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //  var User_data = _unitOfWork.CompanyRepository.GetUserByIDCompanyList(userID);

                var applicationBasicDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);
                //applicationBasicDetails.ApplicationCode = 0;
                if (applicationBasicDetails.ApplicationCode <= 0)
                {
                    // appli.UserID
                    var result = await _ppUnitOfWork.applicationBasicDetails.InsertAsyncs(applicationBasicDetails);
                    if (result.Item2 > 0)
                    {
                        HttpContext.Session.SetString("SessionAppID", Convert.ToString(applicationBasicDetails.OutputID));
                        // update app Code in usernws table
                        if (sInvestorSwsId != null && sInvestorSwsId != null && sProjectId != null && sApprovalId != null)
                        {
                            _unitOfWork.UserNWS.updateUserNswsDetails(sInvestorSwsId, sInvestorReqId, sProjectId, sApprovalId, applicationBasicDetails.OutputID);
                        }

                        if (applicationBasicDetails.OutputID != 0)
                        {
                            var NewUrl = "";
                            if ((applicationBasicDetails.applicationPurpose.AppPurposeDesc == "New" || applicationBasicDetails.applicationPurpose.AppPurposeDesc == "Renew") && applicationBasicDetails.applicationType.AppTypeDesc == "Bulk Water Supply")
                            {

                                NewUrl = @Url.Action("AppFinalSubmission", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                                return Json(new { result = "Redirect", url = NewUrl });
                            }
                            else
                            {
                                //  NewUrl = @Url.Action("AppProjectLocationDetails", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });

                                NewUrl = @Url.Action("AppProjectLocation", "ProjectLocation", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                                return Json(new { result = "Redirect", Modal = applicationBasicDetails, url = NewUrl });
                            }


                        }
                        else
                        {

                            return Json(applicationBasicDetails);
                        }
                    }
                    else
                    {
                        return BadRequest(result.Item3);
                    }

                }

                return BadRequest("Application Code Does Not Exists");

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicationBasicDetails(string usersJson)
        {
            try
            {
                int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var User_data = _unitOfWork.CompanyRepository.GetUserByIDCompanyList(userID);

                var applicationBasicDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);
                //applicationBasicDetails.ApplicationCode = 0;
                var data = HttpContext.Session.GetString("SessionAppID");
                if (applicationBasicDetails.ApplicationCode != null && applicationBasicDetails.ApplicationCode != 0)  // Convert.ToInt64(data))
                {
                    var resultD = await _ppUnitOfWork.applicationBasicDetails.UpdateAsyncs(applicationBasicDetails);

                    // return Json(new { result = "Redirect", url = Url.Action("BreakupWaterRequirements", "AppBasicDetails") });

                    if (applicationBasicDetails.OutputID != 0 && resultD.Item2 != 0)
                    {
                        var NewUrl = "";
                        if ((applicationBasicDetails.applicationPurpose.AppPurposeDesc == "New" || applicationBasicDetails.applicationPurpose.AppPurposeDesc == "Renew") && applicationBasicDetails.applicationType.AppTypeDesc == "Bulk Water Supply")
                        {

                            NewUrl = @Url.Action("AppFinalSubmission", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                            return Json(new { result = "Redirect", url = NewUrl });
                        }
                        else
                        {

                            NewUrl = @Url.Action("AppProjectLocation", "ProjectLocation", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                            return Json(new { result = "Redirect", Modal = applicationBasicDetails, url = NewUrl });
                        }

                    }
                    else
                    {

                        return Json(applicationBasicDetails);
                    }

                }
                else
                {
                    return BadRequest("Application Code Does Not Exists");
                }

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region Communication Location Details
        public async Task<IActionResult> AppProjectLocationDetails(long appCode)
        {
            try
            {
                var ProjectAppCode = HttpContext.Session.GetInt32("ProjectAppCode");

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (appCode != 0)
                {
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(appCode, Convert.ToInt64(userID));
                    if (result.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = result.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = result.Item2;
                        TempData["ReturnMessage"] = result.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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

        [HttpPost]
        public async Task<IActionResult> UpdateAppLocationDetails(string usersJson)
        {
            try
            {
                int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var User_data = _unitOfWork.CompanyRepository.GetUserByIDCompanyList(userID);

                var LocationDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);
                //applicationBasicDetails.ApplicationCode = 0;
                var data = HttpContext.Session.GetString("SessionAppID");
                if (LocationDetails.ApplicationCode != null && LocationDetails.ApplicationCode != 0)  // Convert.ToInt64(data))
                {

                    ApplicationBasicDetails applicationBasicDetails = await _ppUnitOfWork.applicationBasicDetails.FindAsync(LocationDetails.ApplicationCode);
                    applicationBasicDetails.ProjectName = LocationDetails.ProjectName;
                    applicationBasicDetails.states.StateCode = LocationDetails.states.StateCode;
                    applicationBasicDetails.districts.DistrictCode = LocationDetails.districts.DistrictCode;
                    applicationBasicDetails.isWetLandArea = LocationDetails.isWetLandArea;
                    applicationBasicDetails.subDistrictBlocks.BlockCode = LocationDetails.subDistrictBlocks.BlockCode;

                    applicationBasicDetails.Address = LocationDetails.Address;
                    applicationBasicDetails.Pincode = LocationDetails.Pincode;
                    applicationBasicDetails.Latitude = LocationDetails.Latitude;
                    applicationBasicDetails.Longitude = LocationDetails.Longitude;

                    applicationBasicDetails.GreenBeltArea = LocationDetails.GreenBeltArea;

                    var resultD = await _ppUnitOfWork.applicationBasicDetails.UpdateAsyncs(applicationBasicDetails);

                    // return Json(new { result = "Redirect", url = Url.Action("BreakupWaterRequirements", "AppBasicDetails") });

                    var NewUrl = "";
                    if (applicationBasicDetails.OutputID != 0 && resultD.Item2 != 0)
                    {
                        if (applicationBasicDetails.applicationType.AppTypeDesc == "Infrastructure")
                        {
                            if (applicationBasicDetails.applicationSubType.AppSubTypeCode == 3 || applicationBasicDetails.applicationSubType.AppSubTypeCode == 5)
                            {
                                if (applicationBasicDetails.CommercialUse == false && applicationBasicDetails.DrinkingDomesticUse == true && applicationBasicDetails.DewateringUse == false)
                                {


                                    NewUrl = @Url.Action("ConstCompletionDetails", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                                    return Json(new { result = "Redirect", url = NewUrl });
                                }
                            }

                        }

                        if (applicationBasicDetails.DrinkingDomesticUse == true)
                        {

                            NewUrl = @Url.Action("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                            return Json(new { result = "Redirect", url = NewUrl });
                        }
                        else
                        {
                            NewUrl = @Url.Action("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = applicationBasicDetails.OutputID });
                            return Json(new { result = "Redirect", url = NewUrl });
                        }
                    }
                    else
                    {

                        return Json(applicationBasicDetails);
                    }

                }
                else
                {
                    return BadRequest("Application Code Does Not Exists");
                }

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }

        public async Task<IActionResult> AppProjectLocationDetailsPost(long appCode)
        {
            if (appCode != 0)
            {
                var NewUrl = @Url.Action("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");
        }

        #endregion

        #region Breakup Water Requirements Fun
        public async Task<IActionResult> BreakupWaterRequirements(string appCode)
        {
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));

                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                if (ln_AppCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(ln_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = appCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(ln_AppCode);
                        var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ln_AppCode);
                        BreakupGWFormBinding.DecodeId = appCode;
                        ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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
        [HttpPost]
        public async Task<IActionResult> BreakupWaterRequirementsPost(string ApplicationWaterRequirement, string Save_Type)
        {
            ApplicationWaterRequirements ObjApplicationWaterRequirements = new ApplicationWaterRequirements();
            try
            {
                ObjApplicationWaterRequirements = JsonConvert.DeserializeObject<ApplicationWaterRequirements>(ApplicationWaterRequirement);
                long ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ObjApplicationWaterRequirements.GroundWaterRequirement[0].DecodeId));

                ObjApplicationWaterRequirements.GroundWaterRequirement[0].ApplicationCode = ApplicationCode;


                ObjApplicationWaterRequirements.GroundWaterRequirement.Where(x => x.DecodeId != "").ToList().ForEach(i => i.ApplicationCode = ApplicationCode);
                ObjApplicationWaterRequirements.WaterAvailability.Where(x => x.DecodeId != "").ToList().ForEach(i => i.ApplicationCode = ApplicationCode);
                ObjApplicationWaterRequirements.WaterUsage.Where(x => x.DecodeId != "").ToList().ForEach(i => i.ApplicationCode = ApplicationCode);


                if (ObjApplicationWaterRequirements.GroundWaterRequirement[0].ApplicationCode != 0)
                {
                    ObjApplicationWaterRequirements.isActive = true;
                    ObjApplicationWaterRequirements.IsDeleted = 0;
                    ObjApplicationWaterRequirements.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var data = await _ppUnitOfWork.applicationWaterRequirement.InsertAsyncs(ObjApplicationWaterRequirements);

                    if (ObjApplicationWaterRequirements.Status == "Allowed" || ObjApplicationWaterRequirements.Status == "Exempted")
                    {
                        var NewUrl = "";
                        if (Save_Type == "Draft")
                        {
                            NewUrl = @Url.Action("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = ObjApplicationWaterRequirements.GroundWaterRequirement[0].DecodeId });
                        }
                        else
                        {

                            NewUrl = @Url.Action("GroundWaterAbstractionStructureExisting", "AppBasicDetails", new { Area = "External", AppCode = ObjApplicationWaterRequirements.GroundWaterRequirement[0].DecodeId });
                        }
                        return Json(new { result = "Redirect", url = NewUrl, status = ObjApplicationWaterRequirements.Status, remark = ObjApplicationWaterRequirements.Remark });
                    }
                    await BreakupWaterRequirements(ObjApplicationWaterRequirements.GroundWaterRequirement[0].DecodeId);
                }
                return Json(ObjApplicationWaterRequirements);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;

                TempData["ReturnMessage"] = ex.Message + " " + ex.InnerException?.ToString();
                ObjApplicationWaterRequirements.OutputID = 0;
                ObjApplicationWaterRequirements.ErrorMessage = ex.Message;
                return Json(ObjApplicationWaterRequirements);
            }
        }


        #endregion

        #region Export (ANKUR 09-02-2024)

        [HttpPost]
        public async Task<ActionResult> Export(IFormFile pdf, string ApplicationCode, string StateCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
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
                    // Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
                    long userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                    string filename = lng_AppCode + "_" + "NOC.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

                    CreateQRCode(filePath);

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = lng_AppCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "NOC",
                        isActive = true,
                        IsDeleted = false,
                        CreatedBy = userID // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadGenerateInvoice(objModel);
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
        public async Task<ActionResult> ExportPaymentReceipt(IFormFile pdf, string ApplicationCode, string StateCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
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
                    // Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
                    var UserId = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

                    string filename = lng_AppCode + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "Receipt.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                    // CreateQRCode(filePath);

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    string ReceiptId = TempData["ReceiptId"].ToString();

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = lng_AppCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "Receipt",
                        isActive = true,
                        IsDeleted = false,
                        ReceiptId = ReceiptId,
                        CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadReceiptFileMaster(objModel);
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
        public async Task<ActionResult> ExportInvoice(IFormFile pdf, string ApplicationCode, string StateCode, long InvoiceId)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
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
                    long userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                    string filename = lng_AppCode + "_" + "Invoice.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Invoice");

                    // CreateQRCode(filePath);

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
                        InvoiceId = InvoiceId, // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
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

        #endregion



        #region GW Abstraction Structure Existing Fun
        public async Task<IActionResult> GroundWaterAbstractionStructureExisting(string appCode)
        {
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                if (ln_AppCode != 0)
                {
                    var data = await _ppUnitOfWork.applicationBasicDetails.GetAllTypeOfAbstractionStructure(ln_AppCode);

                    data.Item1.Where(x => x.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    ViewData["TypeOfAbstractionStructure"] = data.Item1;
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(ln_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = _unitOfWork.customIDataProtection.Decode(ln_AppCode.ToString());
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(ln_AppCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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

        [HttpPost]
        public async Task<IActionResult> GroundWaterAbstractionStructureExisting(string GroundwaterAbstractionStructureProposeds, int a = 0)
        {
            try
            {

                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                List<TypeOfAbstractionStructureUpSert> Obj = new List<TypeOfAbstractionStructureUpSert>();
                Obj = JsonConvert.DeserializeObject<List<TypeOfAbstractionStructureUpSert>>(GroundwaterAbstractionStructureProposeds);
                Obj[0].CreatedBy = Convert.ToInt32(userID);

                Obj.ForEach(i => i.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(i.DecodeId)));

                var data = await _ppUnitOfWork.applicationBasicDetails.sp_IN_ApplicationProposedGWStructure(Obj);
                if (data.Item1 != 0)
                {
                    ViewData["ReturnValue"] = data.Item1;
                    ViewData["ReturnMessage"] = data.Item2;

                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                    return Json(data.Item2);
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }


        [HttpPost]
        public async Task<IActionResult> AddAppGroundAbstractionStructureExisting(ApplicationExistingGWStructure applicationGroundAbstractionStructureExisting)
        {
            try
            {
                applicationGroundAbstractionStructureExisting.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(applicationGroundAbstractionStructureExisting.DecodeId));
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationGroundAbstractionStructureExisting.ApplicationCode != 0)
                {
                    applicationGroundAbstractionStructureExisting.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationGroundAbstractionStructureExisting.InsertAsync(applicationGroundAbstractionStructureExisting);

                }
                return Json(applicationGroundAbstractionStructureExisting);
            }
            catch (Exception ex)
            {

                return Json(applicationGroundAbstractionStructureExisting);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetListForGroundwaterAbstractionStructureExisting(string AppCode)
        {
            long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            var Data = await _ppUnitOfWork.applicationGroundAbstractionStructureExisting.GetAllAsyncByAppCode(ln_AppCode);
            Data.Item1.Where(x => x.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
            return Json(Data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAppGroundAbstractionStructureExisting(ApplicationExistingGWStructure applicationGroundAbstractionStructureExisting)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            applicationGroundAbstractionStructureExisting.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(applicationGroundAbstractionStructureExisting.DecodeId));
            if (applicationGroundAbstractionStructureExisting.AppExistingGWStructure_ID != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {

                applicationGroundAbstractionStructureExisting.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                applicationGroundAbstractionStructureExisting.isActive = true;
                _ppUnitOfWork.applicationGroundAbstractionStructureExisting.DeleteAsync(applicationGroundAbstractionStructureExisting.AppExistingGWStructure_ID);

            }
            return Json(applicationGroundAbstractionStructureExisting);
        }


        [HttpPost]
        public async Task<IActionResult> GroundWaterAbstractionStructureExistingPost(string appCode, string Type)
        {
            long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (ln_AppCode != 0)
            {
                //var NewUrl = @Url.Action("GroundWaterAbstractionStructureProposed", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                //return Json(new { result = "Redirect", url = NewUrl });
                var NewUrl = "";
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.FindAsync(ln_AppCode);
                if (Type == "Next")
                {
                    if (getDataAppBasic.applicationType.AppTypeCode == 4 && getDataAppBasic.DewateringUse == true)
                    {

                        // NewUrl = @Url.Action("AppDeWateringExisting", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                        NewUrl = @Url.Action("ApplicationInfraDewateringDetails", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                        return Json(new { result = "Redirect", url = NewUrl });
                    }
                    else if (getDataAppBasic.applicationType.AppTypeCode == 2 || getDataAppBasic.applicationType.AppTypeCode == 1)
                    {
                        NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                        return Json(new { result = "Redirect", url = NewUrl });
                    }
                    else
                    {
                        NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                        return Json(new { result = "Redirect", url = NewUrl });
                    }
                }
                else
                {
                    NewUrl = @Url.Action("GroundWaterAbstractionStructureExisting", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }
            }
            return Json("");

            // return View();
        }

        #endregion

        #region GW Abstraction Structure Proposed Fun

        public async Task<IActionResult> GroundWaterAbstractionStructureProposed(long appCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (appCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(appCode, Convert.ToInt64(userID));
                    if (getDataAppBasic.Item2 == 1)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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
        [HttpPost]
        public async Task<IActionResult> GetListForGroundAbstractionStructureProposed(string AppCode)
        {
            var Data = await _ppUnitOfWork.applicationGroundAbstractionStructureProposed.GetAllAsyncByAppCode(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode)));
            Data.Item1.Where(x => x.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(AppCode));
            return Json(Data.Item1);
        }

        //[HttpPost]
        //public async Task<IActionResult> AddAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposed)
        //{
        //    try
        //    {
        //        var dataCode = HttpContext.Session.GetString("SessionAppID");
        //        if (applicationGroundAbstractionStructureProposed.ApplicationCode != 0)
        //        //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
        //        {
        //            applicationGroundAbstractionStructureProposed.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
        //            applicationGroundAbstractionStructureProposed.isActive = true;
        //            _ppUnitOfWork.applicationGroundAbstractionStructureProposed.InsertAsync(applicationGroundAbstractionStructureProposed);
        //        }
        //        return Json(applicationGroundAbstractionStructureProposed);
        //    }
        //    catch (Exception ex)
        //    {
        //        applicationGroundAbstractionStructureProposed.OutputID = 0;
        //        applicationGroundAbstractionStructureProposed.ErrorMessage = ex.Message;
        //        return Json(applicationGroundAbstractionStructureProposed);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> DeleteAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposed)
        {
            try
            {
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationGroundAbstractionStructureProposed.AppProposedGWStructureID != 0)
                //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                {
                    applicationGroundAbstractionStructureProposed.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationGroundAbstractionStructureProposed.DeleteAsync(applicationGroundAbstractionStructureProposed.AppProposedGWStructureID);

                }
                return Json(applicationGroundAbstractionStructureProposed);
            }
            catch (Exception ex)
            {
                applicationGroundAbstractionStructureProposed.ErrorMessage = ex.Message;

                applicationGroundAbstractionStructureProposed.OutputID = 0;
                return Json(applicationGroundAbstractionStructureProposed);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposedUpdate)
        {
            try
            {
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationGroundAbstractionStructureProposedUpdate.ApplicationCode != 0)
                //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                {
                    applicationGroundAbstractionStructureProposedUpdate.isActive = true;
                    applicationGroundAbstractionStructureProposedUpdate.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationGroundAbstractionStructureProposed.UpdateAsync(applicationGroundAbstractionStructureProposedUpdate);

                }
                return Json(applicationGroundAbstractionStructureProposedUpdate);
            }
            catch (Exception ex)
            {
                applicationGroundAbstractionStructureProposedUpdate.OutputID = 0;

                applicationGroundAbstractionStructureProposedUpdate.ErrorMessage = ex.Message;
                return Json(applicationGroundAbstractionStructureProposedUpdate);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GroundWaterAbstractionStructureProposedPost(long appCode)
        {
            if (appCode != 0)
            {
                var NewUrl = "";
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.FindAsync(appCode);
                if (getDataAppBasic.applicationType.AppTypeDesc == "Infrastructure")
                {

                    NewUrl = @Url.Action("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }
                else if (getDataAppBasic.applicationType.AppTypeDesc == "Industry")
                {
                    NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }
                else if (getDataAppBasic.applicationType.AppTypeDesc == "Mining" || getDataAppBasic.applicationType.AppTypeDesc == "Bulk Water Supply")
                {
                    NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                    return Json(new { result = "Redirect", url = NewUrl });
                }
            }
            return Json("");

            // return View();
        }

        #endregion

        #region NBC Detail
        public async Task<IActionResult> AppNBCDetails(string appCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));

                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

                if (lng_AppCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));

                    getDataAppBasic.Item1.DecodeId = appCode;

                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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

        [HttpPost]
        public async Task<IActionResult> AddApplicationNBCResidential(string ApplicationNBCData)
        {
            try
            {

                NBCData ObjNBCData = new NBCData();
                ObjNBCData = JsonConvert.DeserializeObject<NBCData>(ApplicationNBCData);
                ObjNBCData.NBCDataDetails.ForEach(x => x.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(x.DecodeId)));
                ObjNBCData.NonNBCDataDetails.ForEach(x => x.ApplicationCode = Convert.ToString(_unitOfWork.customIDataProtection.Encode(x.DecodeId)));

                if (ObjNBCData.NBCDataDetails[0].ApplicationCode != 0)
                {
                    ObjNBCData.NBCDataDetails[0].isActive = true;
                    ObjNBCData.NBCDataDetails[0].IsDeleted = false;
                    ObjNBCData.NBCDataDetails[0].CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationNBCDetail.InsertAsync(ObjNBCData);

                }
                return Json(String.Format("'Success':'false','Error':'{0}'"));
            }
            catch (Exception ex)
            {
                return Json(String.Format("'Success':'false','Error':'{0}'"));
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetApplicationNBCResidential(string ApplicationCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Data = _ppUnitOfWork.applicationNBCDetail.FindAsync(lng_AppCode);
            return Json(Data.Result);
        }

        public async Task<IActionResult> AppNBCDetailsPost(string appCode, string Type)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));

            if (lng_AppCode != 0)
            {
                var NewUrl = "";
                if (Type == "Next")
                {
                    NewUrl = @Url.Action("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                }
                else
                {
                    NewUrl = @Url.Action("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                }
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");
        }
        #endregion

        #region Application Existing De-Watering  Structure Details first part

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWaterStructureDetailsExisting(ApplicationDewateringExistingDetails applicationDewateringExistingDetails)
        {
            try
            {
                var Data = await _ppUnitOfWork.applicationDewateringExistingDetails.FindAsync(applicationDewateringExistingDetails.ApplicationCode);
                if (Data.ApplicationCode == 0)
                {
                    var dataCode = HttpContext.Session.GetString("SessionAppID");
                    if (applicationDewateringExistingDetails.ApplicationCode != 0)
                    //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                    {

                        applicationDewateringExistingDetails.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                        _ppUnitOfWork.applicationDewateringExistingDetails.InsertAsync(applicationDewateringExistingDetails);
                    }
                }
                else
                {
                    var dataCode = HttpContext.Session.GetString("SessionAppID");
                    if (applicationDewateringExistingDetails.ApplicationCode != 0)
                    {

                        applicationDewateringExistingDetails.ModifiedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                        _ppUnitOfWork.applicationDewateringExistingDetails.UpdateAsync(applicationDewateringExistingDetails);
                    }
                }
                if (applicationDewateringExistingDetails.OutputID != 0)
                {

                    return RedirectToAction("ScheduleEAC_Grid", "EACNEW");
                }

                return Json(applicationDewateringExistingDetails);
            }
            catch (Exception ex)
            {
                applicationDewateringExistingDetails.ErrorMessage = ex.Message;
                applicationDewateringExistingDetails.OutputID = 0;

                return Json(applicationDewateringExistingDetails);
            }
        }

        ///Add By Narendra
        [HttpPost]
        public async Task<IActionResult> GetDeWaterStructureDetailsExisting(long AppCode)
        {
            var Data = _ppUnitOfWork.applicationDewateringExistingDetails.FindAsync(AppCode);
            return Json(Data.Result);
        }

        #endregion

        #region GW De-Watering Existing
        public async Task<IActionResult> AppDeWateringExisting(string appCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {

                    var dataDewateringProposed = await _ppUnitOfWork.applicationDewateringProposedStructure.GetDewateringProposedStructurePP(lng_AppCode);
                    dataDewateringProposed.Item1.ToList().ForEach(i => i.DecodeId = appCode);
                    ViewData["DewateringProposedStructure"] = dataDewateringProposed.Item1;
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = appCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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

        [HttpPost]
        public async Task<IActionResult> AppDeWateringExisting(string DewateringProposeds, int a = 0)
        {
            try
            {
                var userID = HttpContext.Session.GetInt32("_UserID");
                List<ApplicationDewateringProposedStructureTr> Obj = new List<ApplicationDewateringProposedStructureTr>();
                Obj = JsonConvert.DeserializeObject<List<ApplicationDewateringProposedStructureTr>>(DewateringProposeds);
                Obj[0].CreatedBy = Convert.ToInt32(userID);
                var data = await _ppUnitOfWork.applicationDewateringProposedStructure.sp_IN_ApplicationDewateringProposedStructure(Obj);
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (data.Item1 != 0)
                {
                    ViewData["ReturnValue"] = data.Item1;

                    ViewData["ReturnMessage"] = data.Item2;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                    return Json(data.Item2);
                }

                return View();
            }
            catch (Exception Ex)
            {
                ViewData["ReturnValue"] = 0;

                ViewData["ReturnMessage"] = Ex.Message;
                return View();
            }

        }

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWateringStructureExisting(ApplicationDewateringExistingStructure applicationDewateringExistingStructure)
        {
            try
            {
                applicationDewateringExistingStructure.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(applicationDewateringExistingStructure.DecodeId));
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationDewateringExistingStructure.ApplicationCode != 0)
                //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                {

                    applicationDewateringExistingStructure.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationDewateringExistingStructure.InsertAsync(applicationDewateringExistingStructure);


                }
                return Json(applicationDewateringExistingStructure);
            }
            catch (Exception ex)
            {
                applicationDewateringExistingStructure.OutputID = 0;

                applicationDewateringExistingStructure.ErrorMessage = ex.Message;
                return Json(applicationDewateringExistingStructure);
            }
        }

        [HttpPost]
        ////code by me
        public async Task<IActionResult> GetAllListDeWateringStructureExisting(string AppCode)
        {

            var Data = await _ppUnitOfWork.applicationDewateringExistingStructure.GetFindAsyncByUser(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode)));
            //ViewBag.DeWateringGroundAbstractionStructureExisting = Data.Result;
            Data.Item1.ToList().ForEach(i => i.DecodeId = AppCode);
            return Json(Data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDeWaterAppExisting(long id)
        {
            if (id != 0 && id != null)
            {
                // var dataCode = HttpContext.Session.GetString("SessionAppID");
                _ppUnitOfWork.applicationDewateringExistingStructure.DeleteAsync(id);
            }
            return Json("delete succuss");
        }

        public async Task<IActionResult> AppDeWateringExistingPost(string appCode)
        {
            //if (appCode != 0)-
            //{
            //    var NewUrl = @Url.Action("AppDeWateringProposed", "AppBasicDetails", new { Area = "External", AppCode = appCode });
            //    return Json(new { result = "Redirect", url = NewUrl });
            //}
            //return Json("");
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (lng_AppCode != 0)
            {
                var NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");
        }
        #endregion

        #region GW De-Watering Proposed
        public async Task<IActionResult> AppDeWateringProposed(string appCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = appCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWateringStructureProposed(ApplicationDewateringProposedStructure applicationDewateringProposedStructure)
        {
            try
            {
                applicationDewateringProposedStructure.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(applicationDewateringProposedStructure.DecodeId));
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationDewateringProposedStructure.ApplicationCode != 0)
                //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                {

                    applicationDewateringProposedStructure.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    _ppUnitOfWork.applicationDewateringProposedStructure.InsertAsync(applicationDewateringProposedStructure);

                }
                return Json(applicationDewateringProposedStructure);
            }
            catch (Exception ex)
            {

                applicationDewateringProposedStructure.ErrorMessage = ex.Message;
                applicationDewateringProposedStructure.OutputID = 0;
                return Json(applicationDewateringProposedStructure);
            }
        }


        public async Task<IActionResult> GetAllListDeWateringStructureProposed(string AppCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            var Data = await _ppUnitOfWork.applicationDewateringProposedStructure.GetFindAsyncByUser(lng_AppCode);
            //ViewBag.DeWateringGroundAbstractionStructureExisting = Data.Result;
            Data.Item1.ToList().ForEach(i => i.DecodeId = AppCode);
            return Json(Data.Item1);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteDeWaterAppProposed(long id)
        {
            if (id != 0 && id != null)
            {
                // var dataCode = HttpContext.Session.GetString("SessionAppID");
                _ppUnitOfWork.applicationDewateringProposedStructure.DeleteAsync(id);
            }
            return Json("deleted succussfully");
        }

        public async Task<IActionResult> AppDeWateringProposedPost(string appCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (lng_AppCode != 0)
            {
                var NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");
        }
        #endregion

        #region Attachement Fun
        public async Task<IActionResult> AppAttachement(string appCode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = appCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);

                        List<Ad_Attachments> ListOfAtt = new List<Ad_Attachments>();
                        List<Domain.Entities.PP.Attachments> LIstDataA = new List<Domain.Entities.PP.Attachments>();
                        var dataAttachementBinding = await _unitOfWork.AdminUnitOfWork.formAttachments.GetAttachementsByAppCodeList(lng_AppCode);
                        dataAttachementBinding.ToList().ForEach(i => i.DecodeId = appCode);
                        ListOfAtt = dataAttachementBinding.ToList();
                        ViewBag.AttachementForm = dataAttachementBinding;
                        var Data = await _ppUnitOfWork.applicationAttachments.GetAllAsyncByAppCode(Convert.ToInt32(lng_AppCode));
                        Data.Item1.ToList().ForEach(i => i.DecodeId = appCode);
                        Data.Item1.ToList().ForEach(i => i.FullPath = Models.CheckFile.Encrypt(i.FullPath));
                        LIstDataA = Data.Item1.ToList();
                        int StateCode = getDataAppBasic.Item1.states.StateCode;
                        LIstDataA.ForEach(x => x.StateCode = StateCode);
                        var NewAtta = LIstDataA.Where(x => !ListOfAtt.Any(y => y.AttachmentShortName == x.AttachmentTypeCode)).ToList();
                        List<string> attachmentIds = new List<string>();
                        if (NewAtta.Count != 0)
                        {
                            string joined = "";
                            foreach (var item in NewAtta)
                            {
                                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, item.StateCode.ToString(), DateTime.Now.Year.ToString(), item.ApplicationCode.ToString(), "attachment");

                                string filename = item.NewFileName;

                                // Get all files in the folder that match the criteria
                                string[] filesToDelete = Directory.GetFiles(folderpath, filename);


                                // Loop through each file and delete it
                                foreach (string file in filesToDelete)
                                {
                                    System.IO.File.Delete(file);
                                    attachmentIds.Add(item.AttachmentID.ToString());
                                }
                            }
                            joined = string.Join(",", attachmentIds);
                            if (joined != "")
                            {
                                _ppUnitOfWork.applicationAttachments.DeleteApplicationAttachment(joined);
                            }
                        }
                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code Issue";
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

        [HttpPost]
        public async Task<IActionResult> ApplicationAttachmentsByAppCode(string AppCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            var Data = await _ppUnitOfWork.applicationAttachments.GetAllAsyncByAppCode(Convert.ToInt32(lng_AppCode));
            //var attachments = await Data; 
            Data.Item1.ToList().ForEach(i => i.DecodeId = AppCode);
            Data.Item1.ToList().ForEach(i => i.FullPath = Models.CheckFile.Encrypt(i.FullPath));
            return Json(Data.Item1);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]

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

            attachment.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(attachment.DecodeId));

            isFileType = IsPdfFile(attachment);

            if (isFileType == true)
            {
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    string StateCode = Convert.ToString(SessionUser.StateCode);
                    var workingDirectory = Environment.CurrentDirectory;
                    // decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, attachment.StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString(), "attachment");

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

                    newPath1 = appSettings.Value.FolderLocation + "/" + attachment.StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                    if (attachment.OldPath != null)
                    {
                        string decryptedPath = Models.CheckFile.Decrypt(attachment.OldPath);
                        string filename1 = Path.GetFileName(decryptedPath);

                        //    string decodedPath = Uri.UnescapeDataString(attachment.OldPath);

                        // Extract the file name using Path.GetFileName
                        //string filename1 = Path.GetFileName(decodedPath);

                        var filescheck1 = Path.Combine(folderpath, filename1);

                        if (System.IO.File.Exists(filescheck1))
                        {

                            System.IO.File.Delete(filescheck1);
                        }
                    }
                    attachment.AttachmentTypeCode = attachment.AttachmentTypeCode;
                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = "Attachment";
                    attachment.isActive = true;
                    attachment.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    _ppUnitOfWork.applicationAttachments.InsertAsync(attachment);
                    return Json(encryptedPath);
                }
            }

            return BadRequest("No file was uploaded");
        }




        public IActionResult ViewFile(string fileName)
        {

            fileName = Models.CheckFile.Decrypt(fileName);
            string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
            string decryptedFileName = BaseUrl + fileName;

            //string decryptedFileName = Decrypt(fileName);

            // Assuming decryptedFileName is the correct file path after decryption
            if (System.IO.File.Exists(fileName))
            {
                return PhysicalFile(fileName, "application/pdf");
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

        public bool IsPDFHeader(string fileName)
        {
            byte[] buffer = null;
            FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            long numBytes = new FileInfo(fileName).Length;
            //buffer = br.ReadBytes((int)numBytes);
            buffer = br.ReadBytes(5);

            var enc = new ASCIIEncoding();
            var header = enc.GetString(buffer);

            //%PDF−1.0
            // If you are loading it into a long, this is (0x04034b50).
            if (buffer[0] == 0x25 && buffer[1] == 0x50
                && buffer[2] == 0x44 && buffer[3] == 0x46)
            {
                return header.StartsWith("%PDF-");
            }
            return false;

        }

        [HttpPost]
        public JsonResult ReturnJSONDataToAddAttachementRemark(string dataJsonString, string Type, string State) //It will be fired from Jquery ajax call
        {
            List<Attachments> objAttachment = new List<Attachments>();
            objAttachment = JsonConvert.DeserializeObject<List<Attachments>>(dataJsonString);
            objAttachment.ForEach(i => i.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(i.DecodeId)));

            foreach (Domain.Entities.PP.Attachments item in objAttachment)
            {
                _ppUnitOfWork.applicationAttachments.UpdateAsyncRemarks(item);
            }
            if (objAttachment[0].ApplicationCode != 0)
            {
                var NewUrl = "";
                if (Type == "Next")
                {
                    var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(objAttachment[0].ApplicationCode);
                    if (Exemption.Result.Item2.ToUpper() == "EXEMPTED")
                    {
                        NewUrl = @Url.Action("ViewFinalSubmissionByCode", "AppBasicDetails", new { Area = "External", AppCode = objAttachment[0].DecodeId, StateCode = State });
                    }
                    else
                    {
                        NewUrl = @Url.Action("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", AppCode = objAttachment[0].DecodeId, StateCode = State });
                    }
                }
                else
                {
                    NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = objAttachment[0].DecodeId, StateCode = State });
                }
                return Json(new { result = "Redirect", url = NewUrl });
            }

            return Json(objAttachment, new System.Text.Json.JsonSerializerOptions());// new Newtonsoft.Json.JsonSerializerSettings());
        }


        public IActionResult AppAttachementPost(string appCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (lng_AppCode != 0)
            {
                var NewUrl = @Url.Action("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");
            // return Json(new { result = "Redirect", url = Url.Action("AppFinalSubmission", "AppBasicDetails") });

            //  return View();
        }
        #endregion

        #region Application Rate Calculation


        public async Task<IActionResult> ApplicationRateCalculated(string appCode, string StateCode, string IsUseTestParameter, DateTime DateOfSubmissionSelfInspection, DateTime DateOfSubmission, DateTime NOCAPPendingChargeApprovalDate)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = appCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                        ChargeCalculation chargeCalculation = new ChargeCalculation();
                        chargeCalculation.ApplicationCode = lng_AppCode;
                        chargeCalculation.DecodeId = appCode;
                        if (IsUseTestParameter == "1")
                        {
                            chargeCalculation.IsUseTestParameter = true;
                        }
                        else
                        {
                            chargeCalculation.IsUseTestParameter = false;
                        }

                        chargeCalculation.DateOfSubmissionSelfInspection = DateOfSubmissionSelfInspection;
                        chargeCalculation.DateOfSubmission = DateOfSubmission;
                        chargeCalculation.NOCAPPendingChargeApprovalDate = NOCAPPendingChargeApprovalDate;
                        var chargeCalculationItems = new Dictionary<string, string>
                          {
                              { "IsUseTestParameter", IsUseTestParameter },
                              { "DateOfSubmissionSelfInspection", Convert.ToString(DateOfSubmissionSelfInspection.ToString("dd/MM/yyyy")) },
                              { "DateOfSubmission", Convert.ToString(DateOfSubmission.ToString("dd/MM/yyyy")) },
                              { "NOCAPPendingChargeApprovalDate", Convert.ToString(NOCAPPendingChargeApprovalDate.ToString("dd/MM/yyyy")) }
                        };

                        ViewData["chargeCalculationItems"] = chargeCalculationItems;


                        var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                        ViewBag.PFMS_HeadWiseFinalPayment = chargeCalculationData.Item2;

                        TempData["PFMS_HeadWiseFinalPayment"] = JsonConvert.SerializeObject(chargeCalculationData.Item2);
                        TempData.Keep();
                        return View(chargeCalculationData.Item1);
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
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
        public IActionResult AppRateCalculationPost(string appCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (lng_AppCode != 0)
            {
                //var NewUrl = @Url.Action("AppFinalSubmission", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                var NewUrl = @Url.Action("ViewFinalSubmissionByCode", "AppBasicDetails", new { Area = "External", AppCode = appCode });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return Json("");


        }

        #endregion

        #region Final Submission Fun
        public async Task<IActionResult> AppFinalSubmission(long appCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (appCode != 0)
                {
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(appCode, Convert.ToInt64(userID));
                    if (getDataAppBasic.Item2 > 0)
                    {
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);

                        var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(appCode, Convert.ToInt32(userID));

                        ViewData["FinalSubmissionViewModelList"] = data.Item1;
                        foreach (var attachment in data.Item1.attachments)
                        {
                            if (attachment.FilePath != null)
                            {
                                attachment.FilePath = Models.CheckFile.Encrypt(attachment.FilePath);
                            }
                        }

                        ChargeCalculation chargeCalculation = new ChargeCalculation();
                        chargeCalculation.ApplicationCode = appCode;

                        var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                        ViewData["ChargeCalculationData"] = chargeCalculationData.Item1;

                        return View();
                    }
                    else
                    {
                        TempData["ReturnValue"] = getDataAppBasic.Item2;
                        TempData["ReturnMessage"] = getDataAppBasic.Item3;
                        return View();
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code Issue";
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

        [HttpPost]
        public async Task<IActionResult> FinalSubmissionByAppaCode(string AppCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            if (lng_AppCode != 0)
            {
                var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(lng_AppCode, Convert.ToInt32(userID));

                return Json(data.Item1);
            }

            return BadRequest("App Code Not Found..");
        }



        [HttpPost]
        public async Task<IActionResult> FinalSubmissionByAppaCodeUpdate(string AppCode, string StateCode)     // CODE BY ANKUR 09-02-2024
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            if (lng_AppCode != 0)
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var data = await _ppUnitOfWork.finalSubmission.FinalSubmit(lng_AppCode, Convert.ToInt32(userID), SystemIP);
                if (data.Item1.OutputID != 0)
                {
                    var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
                    var ExemptionRemarks = JsonConvert.SerializeObject(Exemption.Result.Item1);
                    TempData["ExemptionRemarks"] = ExemptionRemarks;
                    if (Exemption.Result.Item2.ToUpper() == "EXEMPTED")
                    {
                        return Json(new { success = true, redirectUrl = Url.Action("Generate_NOC", new { ApplicationCode = AppCode, StateCode = StateCode }) });
                    }
                    else
                    {
                        if (data.Item1.InvoiceId != 0)
                        {
                            await GenerateInvoice(lng_AppCode, data.Item1.InvoiceId);
                        }
                        var ApplicationValidate = await SP_PP_ApplicationMovementHistoryValidate(lng_AppCode);
                        if (ApplicationValidate.Item1 == 1)
                        {
                            var AppDataByAppCode = await _unitOfWork.ApplicationBasicDetails.FindAsync(lng_AppCode);
                            var allUserDetails = ViewData["UserData"] as Users;
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.ApplicationCode = lng_AppCode;
                                objEmailBodyContant.UserID = userID;
                                objEmailBodyContant.invoiceId = Convert.ToString(data.Item1.InvoiceId);
                                objEmailBodyContant.UserEmail = allUserDetails.Email;
                                objEmailBodyContant.MobileNo = allUserDetails.Mobile;
                                objEmailBodyContant.Name = allUserDetails.FirstName + " " + allUserDetails.LastName;
                                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.ApplicationNumber;
                                objEmailBodyContant.ProjectName = AppDataByAppCode.ProjectName;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationSubmitted;
                                //objEmailBodyContant.MailCC = AppDataByAppCode.OfficeEmail;
                            }

                            //var ApplicationPayments = await ApplicationPaymentBeforeFinalSubmission(lng_AppCode);
                            if (data.Item1.OutputID != 0)
                            {
                                if (AppDataByAppCode.applicationPurpose.AppPurposeCode == 2)
                                {
                                    if (IsSMSFired)
                                    {
                                        objEmailBodyContant.QueryEvent = enumQueryEvent.InvoiceGenerated;
                                        objEmailBodyContant.QueryEvent = enumQueryEvent.RenewalApplicationSubmission;
                                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                                    }
                                }
                                else
                                {
                                    if (IsSMSFired)
                                    {
                                        objEmailBodyContant.QueryEvent = enumQueryEvent.InvoiceGenerated;
                                        objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationSubmitted;
                                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                                    }
                                }
                                if (data.Item1.InvoiceId > 0)//if (data.Item1.InvoiceId > 0 && data.Item1.TotalAmount != 0)
                                {
                                    if (data.Item5 > 0)
                                    {
                                        return Json(new { outputID=1, success = true, invoiceId = data.Item1.InvoiceId, redirectUrl = Url.Action("ApplicationChargePayment", new { ApplicationCode = AppCode, InvoiceId = data.Item1.InvoiceId, StateCode = StateCode }) });
                                    }
                                    else
                                    {
                                        var FinalPayment = await _ppUnitOfWork.finalSubmission.SP_PP_ApplicationMovementHistory_After_Zero_Payment(lng_AppCode, data.Item1.InvoiceId);
                                        if (FinalPayment.Item1 == 1)
                                        {
                                            return Json(new { outputID = 1,success = true, Message = FinalPayment.Item2, redirectUrl = Url.Action("Index", "ProfileDashboard", new { Area = "" }) });
                                        }
                                        return Json(new { outputID=1, success = true, Message = FinalPayment.Item2, redirectUrl = Url.Action("Index", "ProfileDashboard", new { Area = "" }) });
                                    }
                                }
                                else
                                {
                                    return Json(new { outputID=1,success = false, redirectUrl = Url.Action("Index", "ProfileDashboard", new { Area = "" }) });
                                    // return Json(new { result = "Redirect", url = Url.Action("Index", "ProfileDashboard") });
                                }
                            }
                            else
                            {
                                return View(data.Item1);
                            }
                        }
                        else
                        {
                            return View(data.Item1);
                        }
                    }
                }
                else
                {
                    return Json(data.Item1);
                }
            }
            return BadRequest("App Code Not Found..");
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
                //foreach (var item in ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment)
                //{
                //    TotalFinalPaidAmount = TotalFinalPaidAmount + item.FinalPaidAmount;
                //}
                TotalFinalPaidAmount = ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment.Sum(x => x.FinalPaidAmount);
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

        [HttpGet]
        public async Task<IActionResult> ViewFinalSubmissionByCode(string AppCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {
                    var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(lng_AppCode, Convert.ToInt32(userID));
                    //---------Additional Attachment--------
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(lng_AppCode);
                    result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    ViewData["AdditionalDatas"] = result.Item1;

                    //------------ GetPayment List------
                    var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(lng_AppCode, userID);
                    //  var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(lng_AppCode, userID);
                    resultPLD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                    ViewBag.PaymentListRecord = resultPLD.Item1;

                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    getDataAppBasic.Item1.DecodeId = AppCode;
                    data.Item1.applicationBasicDetails.DecodeId = AppCode;
                    if (getDataAppBasic.Item2 > 0)
                    {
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

                        if (TempData["PFMS_HeadWiseFinalPayment"] != null)
                        {
                            // Retrieve and deserialize the value
                            var serializedData = TempData["PFMS_HeadWiseFinalPayment"].ToString();
                            var PFMS_HeadWiseFinalPayment = JsonConvert.DeserializeObject<List<PFMS_HeadWiseFinalPayment>>(serializedData);

                            // Now you can use PFMS_HeadWiseFinalPayment in your code
                            // Example: use PFMS_HeadWiseFinalPayment in your logic or pass it to your view
                            ViewBag.PFMS_HeadWiseFinalPayment = PFMS_HeadWiseFinalPayment;

                            // Keep TempData if you need it for further use
                            TempData.Keep("PFMS_HeadWiseFinalPayment");

                            // Return the view or do something with the retrieved data
                        }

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

        public IActionResult AppFinalSubmissionPost(string appCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            ViewBag.appCode = lng_AppCode;


            return Json(new { result = "Redirect", url = Url.Action("Index", "ProfileDashboard") });

            //  return View();
        }

        #endregion

        #region Application Charge Payment
        public async Task<IActionResult> ApplicationChargePaymentGrid(long appCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var Data = await _ppUnitOfWork.applicationBasicDetails.I_sp_Pp_ApplicationBasicDetailsForm(Convert.ToInt64(userID), "Payment");
                if (Data.Item2 == 1)
                {
                    return View(Data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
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

        public async Task<IActionResult> ApplicationChargePayment(string ApplicationCode, long InvoiceId, string StateCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                ViewData["AppBasicDetails"] = getDataAppBasic.Item1;

                if (lng_AppCode != 0)
                {
                    ShowMinistryDetails();
                    ViewData["ApplicationCode"] = ApplicationCode;
                    ViewData["StateCode"] = getDataAppBasic.Item1.states.StateCode;
                    ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                    var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail_ForPayment(lng_AppCode, "HeadWise", "", InvoiceId);
                    // var InvoiceId = result_ApplicationChargeCalculate.Item1.Select(v => v.InvoiceId).FirstOrDefault();
                    ViewData["ChargeCalculation"] = result_ApplicationChargeCalculate.Item1;
                    ViewBag.InvoiceId = InvoiceId;
                    ViewBag.InvoiceAdjustAmount = result_ApplicationChargeCalculate.Item4;
                    TempData["ReturnValue"] = 0;
                    return View();
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "Aplication code issue";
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

        public async void ShowMinistryDetails()
        {
            var jsonFilePath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "MinistryJson", "ministry.json");

            List<Comman_HeaderDetail> ministryDetails = new List<Comman_HeaderDetail>();

            if (System.IO.File.Exists(jsonFilePath))
            {
                var jsonContent = System.IO.File.ReadAllText(jsonFilePath);
                ministryDetails = JsonConvert.DeserializeObject<List<Comman_HeaderDetail>>(jsonContent);
            }

            ViewData["MinistryDetails"] = ministryDetails;
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationChargePayment(string ApplicationCode, bool IsFinalPaymentSubmit, int StateCode, string PaymentDetail, string Amount, long InvoiceId)
        {

            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            ApplicationInvoiceMaster entity = new ApplicationInvoiceMaster();
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
            try
            {
                entity.PartialPayments = JsonConvert.DeserializeObject<List<PartialPayment>>(PaymentDetail);
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));

                if (lng_AppCode != 0)
                {
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    ViewData["AppBasicDetails"] = getDataAppBasic.Item1;

                    entity.ApplicationCode = lng_AppCode;
                    entity.CreatedBy = Convert.ToInt64(userID);
                    entity.IsPaymentDone = true;
                    entity.InvoiceId = InvoiceId;
                    entity.Query = "";
                    var Data = await _ppUnitOfWork.applicationChargeCalculation.SP_IsPaymentDone_UpdateForDemo(entity);
                    var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail_ForPayment(lng_AppCode, "HeadWise", "", InvoiceId);
                    ViewData["ChargeCalculation"] = result_ApplicationChargeCalculate.Item1;
                    var AppDataByAppCode = await _unitOfWork.ApplicationBasicDetails.FindAsync(lng_AppCode);
                    var allUserDetails = ViewData["UserData"] as Users;

                    if (IsSMSFired)
                    {
                        objEmailBodyContant.ApplicationCode = lng_AppCode;
                        objEmailBodyContant.UserID = userID;
                        objEmailBodyContant.UserEmail = allUserDetails.Email;
                        objEmailBodyContant.Amount = Amount;
                        objEmailBodyContant.MobileNo = allUserDetails.Mobile;
                        objEmailBodyContant.Name = allUserDetails.FirstName + " " + allUserDetails.LastName;
                        objEmailBodyContant.ApplicationNumber = AppDataByAppCode.ApplicationNumber;
                        objEmailBodyContant.ProjectName = AppDataByAppCode.ProjectName;
                        ///objEmailBodyContant.MailCC = AppDataByAppCode.OfficeEmail;
                    }
                    ViewBag.InvoiceId = InvoiceId;
                    ShowMinistryDetails();
                    if (Data.Item2 == 1)
                    {
                        if (IsSMSFired)
                        {
                            if (AppDataByAppCode.ApplicationPurposeCode == 2)
                            {
                                objEmailBodyContant.QueryEvent = enumQueryEvent.RenewalPaymentSuccesful;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                            }
                            else
                            {
                                objEmailBodyContant.QueryEvent = enumQueryEvent.PaymentSuccesful;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                            }

                            objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationForwardedToEO;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                        TempData["ReturnValue"] = Data.Item2;
                        TempData["ReturnMessage"] = Data.Item3;
                        ViewBag.ApplicationCode = ApplicationCode;
                        ViewBag.StateCode = StateCode;
                        ViewBag.ReceiptId = Data.Item4;
                        return View(result_ApplicationChargeCalculate.Item1);
                    }
                    else
                    {
                        if (IsSMSFired)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.PaymentFailed;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                        TempData["ReturnValue"] = Data.Item2;
                        TempData["ReturnMessage"] = Data.Item3;
                        return View(result_ApplicationChargeCalculate.Item1);
                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        public async Task<IActionResult> External_Payment_Details()
        {
            try
            {
                // var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var resultD = await _unitOfWork.ApplicationBasicDetails.GetAllPendingpaymentList(Convert.ToInt32(userID));


                var NOCAP_Charge_DetailsList = new List<NOCAP_Charge_Details>();

                var PendingChargeVerificationList = new List<PendingChargeVerification>();
                if (resultD.Item2 == 1)
                {
                    foreach (var attachment in resultD.Item1)
                    {
                        if (attachment.ApplicationCode != null && attachment.ApplicationCode > 0)
                        {
                            var resultD3 = await _internal.renewableCapPayment.GetNOCAP_Charge_DetailssByAppCode(Convert.ToInt64(attachment.ApplicationCode));
                            if (resultD3.Item1 != null)
                            {
                                NOCAP_Charge_DetailsList.AddRange(resultD3.Item1);
                            }
                            PendingChargeVerificationList.Add(resultD3.Item4);

                            //NOCAP_Charge_Details.Add(nocapChargeDetails);
                            //if (resultD3.Item2 == 1)
                            //{
                            //    ViewData["NOCAPChargeDetailssByAppCode"] = resultD3.Item1;
                            //    ViewData["pendingChargeVerification"] = resultD3.Item4;

                            //}
                        }
                        if (attachment.NocFilePath != null)
                        {
                            attachment.NocFilePath = Models.CheckFile.Encrypt(attachment.NocFilePath);
                        }
                        if (attachment.PaymentReceiptFilePath != null)
                        {
                            attachment.PaymentReceiptFilePath = Models.CheckFile.Encrypt(attachment.PaymentReceiptFilePath);
                        }
                    }
                    List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
                    resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    //ListOfData = resultD.Item1.Where(x => x.Submitted == null || x.Submitted == 0).ToList();
                    //ListOfData = resultD.Item1.Where(x => x.Submitted == 1 && x.InvoiceId == 0 && x.NocNumber == "" && x.ApplicationStatus != "6").ToList();
                    ViewData["nocapChargeDetailsList"] = NOCAP_Charge_DetailsList;
                    ViewData["PendingChargeVerificationList"] = PendingChargeVerificationList;
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(resultD.Item1);
                }


                return View(resultD.Item1);
            }
            catch (Exception Ex)
            {
                throw;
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

        public async Task<IActionResult> ApplicationPaymentDetails(string ApplicationCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //  var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(lng_AppCode, userID);
                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(lng_AppCode, userID);
                // var Data = await _ppUnitOfWork.applicationBasicDetails.I_sp_Pp_ApplicationBasicDetailsForm(Convert.ToInt64(userID), "Payment");
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));
                if (resultD.Item2 == 1)
                {
                    ViewBag.ApplicationCode = ApplicationCode;
                    ViewBag.PaymentDetailsRecord = resultD.Item1;
                    return View();
                }
                else
                {
                    TempData["Return_Error"] = resultD.Item3;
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


        #endregion
        public async Task<IActionResult> Queryraised(long appCode)
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            if (appCode != 0)
            {
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.FindAsync(appCode);
                ViewData["AppBasicDetails"] = getDataAppBasic;

                ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);

                var dataAttachementBinding = await _unitOfWork.AdminUnitOfWork.formAttachments.GetAttachementsByAppCodeList(Convert.ToInt64(appCode));
                ViewBag.AttachementForm = dataAttachementBinding;
            }
            return View();
        }

        //public async void GetByUserDataSession(long AppCode)
        //{
        //    var data = HttpContext.Session.GetString("SessionUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        var SessionUser = JsonConvert.DeserializeObject<Users>(data);
        //        ViewData["UserData"] = SessionUser;
        //    }
        //    else
        //    {
        //        var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
        //        ViewDataSample(Convert.ToInt32(userID));
        //    }

        //}

        //public void ViewDataSample(int id)
        //{
        //    Users vMUsers = new Users();
        //    vMUsers = _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(id));

        //    ViewData["UserData"] = new Users
        //    {
        //        UserID = vMUsers.UserID,
        //        CompanyName = vMUsers.CompanyName,
        //        Email = vMUsers.Email,
        //        Mobile = vMUsers.Mobile,
        //        PANCardNo = vMUsers.PANCardNo,
        //        FirstName = vMUsers.FirstName,
        //        LastName = vMUsers.LastName,
        //        LastLogin = vMUsers.LastLogin,
        //        isActive = vMUsers.isActive

        //    };
        //}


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

        #region Generate NOC (ANKUR 09-02-2024)
        public async Task<IActionResult> Generate_NOC(string ApplicationCode, string StateCode)
        {
            try
            {
                if (TempData["ExemptionRemarks"] != null)
                {
                    // Retrieve and deserialize the value
                    var serializedData = TempData["ExemptionRemarks"].ToString();
                    var ExemptionRemarks = JsonConvert.DeserializeObject<List<string>>(serializedData);

                    // Now you can use PFMS_HeadWiseFinalPayment in your code
                    // Example: use PFMS_HeadWiseFinalPayment in your logic or pass it to your view
                    ViewBag.ExemptionRemarks = ExemptionRemarks;

                    // Keep TempData if you need it for further use
                    TempData.Keep("ExemptionRemarks");

                    // Return the view or do something with the retrieved data
                }

                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));

                var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = lng_AppCode + "_NOC.pdf"; // Change the filename if needed
                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
                string filePath = Path.Combine(folderpath, filename);
                string combinedPath = Path.Combine(filePath);
                CreateQRCode(filePath);



                var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(lng_AppCode, ViewBag.QrCodeUri, 1);



                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                ViewData["UserData"] = SessionUser;

                var UserId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(UserId));
                var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetExemptionDetails(lng_AppCode, Convert.ToInt64(UserId));
                if (appBasicDetails.Item2 > 0)
                {
                    //var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode); 
                    //appBasicDetails.Item1.ExemptionRemarks = Exemption.Item1;
                    appBasicDetails.Item1.ExemptionRemarks = string.Join(" ", Exemption.Item1);
                    //var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                    //string filename = lng_AppCode + "_NOC.pdf"; // Change the filename if needed
                    //string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

                    //if (!Directory.Exists(folderpath))
                    //{
                    //    Directory.CreateDirectory(folderpath);
                    //}
                    //string filePath = Path.Combine(folderpath, filename);
                    //string combinedPath = Path.Combine(filePath); 
                    //CreateQRCode(filePath);
                    return View("Generate_NOC", appBasicDetails.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = appBasicDetails.Item2;
                    TempData["ReturnMessage"] = appBasicDetails.Item3;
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
        public async Task<IActionResult> Generate_NOC_RDLC(string ApplicationCode, string StateCode)
        {
            // try
            // {
            //    if (TempData["ExemptionRemarks"] != null)
            //    {
            //        // Retrieve and deserialize the value
            //        var serializedData = TempData["ExemptionRemarks"].ToString();
            //        var ExemptionRemarks = JsonConvert.DeserializeObject<List<string>>(serializedData);

            //        // Now you can use PFMS_HeadWiseFinalPayment in your code
            //        // Example: use PFMS_HeadWiseFinalPayment in your logic or pass it to your view
            //        ViewBag.ExemptionRemarks = ExemptionRemarks;

            //        // Keep TempData if you need it for further use
            //        TempData.Keep("ExemptionRemarks");

            //        // Return the view or do something with the retrieved data
            //    }

            //    long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));

            //    var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
            //    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            //    string filename = lng_AppCode + "_NOC.pdf"; // Change the filename if needed
            //    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

            //    if (!Directory.Exists(folderpath))
            //    {
            //        Directory.CreateDirectory(folderpath);
            //    }
            //    string filePath = Path.Combine(folderpath, filename);
            //    string combinedPath = Path.Combine(filePath);
            //    CreateQRCode(filePath);



            //    var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(lng_AppCode, ViewBag.QrCodeUri, 1);



            //    var data = HttpContext.Session.GetString("SessionUser");
            //    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            //    ViewData["UserData"] = SessionUser;

            //    var UserId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            //    //var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(UserId));
            //    var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetExemptionDetails(lng_AppCode, Convert.ToInt64(UserId));
            //    if (appBasicDetails.Item2 > 0)
            //    {
            //        //var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode); 
            //        //appBasicDetails.Item1.ExemptionRemarks = Exemption.Item1;
            //        appBasicDetails.Item1.ExemptionRemarks = string.Join(" ", Exemption.Item1);
            //        //var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

            //        //string filename = lng_AppCode + "_NOC.pdf"; // Change the filename if needed
            //        //string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");

            //        //if (!Directory.Exists(folderpath))
            //        //{
            //        //    Directory.CreateDirectory(folderpath);
            //        //}
            //        //string filePath = Path.Combine(folderpath, filename);
            //        //string combinedPath = Path.Combine(filePath); 
            //        //CreateQRCode(filePath);
            //        return View("Generate_NOC", appBasicDetails.Item1);
            //    }
            //    else
            //    {
            //        TempData["ReturnValue"] = appBasicDetails.Item2;
            //        TempData["ReturnMessage"] = appBasicDetails.Item3;
            //        return View();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    TempData["ReturnValue"] = 0;
            //    TempData["ReturnMessage"] = ex.Message;
            //    return View();
            //}
            ApplicationBasicDetails objR = new ApplicationBasicDetails();
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                ViewData["UserData"] = SessionUser;
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = lng_AppCode + "_NOC.pdf";
                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC");
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
                string filePathForSave = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "NOC", filename);
                string filePath = Path.Combine(folderpath, filename);
                string combinedPath = Path.Combine(filePath);
                string QRCodeBase64 = CreateQRCodeForFilePath(filePath);
                ViewBag.QrCodeUri = QRCodeBase64;
                string QrCode = QRCodeBase64.Split(',')[1];

                if (TempData["ExemptionRemarks"] != null)
                {

                    var serializedData = TempData["ExemptionRemarks"].ToString();
                    var ExemptionRemarks = JsonConvert.DeserializeObject<List<string>>(serializedData);
                    ViewBag.ExemptionRemarks = ExemptionRemarks;
                    // Keep TempData if you need it for further use
                    TempData.Keep("ExemptionRemarks");
                }
                List<string> ExemptionData = new List<string>();

                var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
                ExemptionData = Exemption.Item1;
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ListOfABD = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                var UserId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(lng_AppCode, ViewBag.QrCodeUri, 1);
                var result = await _ppUnitOfWork.applicationBasicDetails.GetExemptionDetails(lng_AppCode, Convert.ToInt64(UserId));
                if (result.Item2 == 1)
                {
                    objR = result.Item1;
                    ListOfABD.Add(objR);
                    string mimeType = "application/pdf";
                    string reportPath = "";
                    int Ext = 1;
                    reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\Generate_Exemption.rdlc";

                    var localReport = new LocalReport(reportPath);
                    List<Comman_HeaderDetail> comman_HeaderDetails = new List<Comman_HeaderDetail>();
                    comman_HeaderDetails.Add(objR.comman_HeaderDetail);
                    List<ApplicationProposedGWStructure> applicationProposedGWStructure = new List<ApplicationProposedGWStructure>();
                    applicationProposedGWStructure.Add(objR.applicationProposedGWStructure);
                    List<ApplicationExistingGWStructure> applicationExistingGWStructure = new List<ApplicationExistingGWStructure>();
                    applicationExistingGWStructure.Add(objR.applicationExistingGWStructure);

                    ApplicationExistingGWStructure objTotalStructure = new ApplicationExistingGWStructure();
                    objTotalStructure.Existing_DWCount = objR.applicationExistingGWStructure.Existing_DWCount + objR.applicationProposedGWStructure.Proposed_DWCount;
                    objTotalStructure.Existing_DCBCount = objR.applicationExistingGWStructure.Existing_DCBCount + objR.applicationProposedGWStructure.Proposed_DCBCount;
                    objTotalStructure.Existing_BWCount = objR.applicationExistingGWStructure.Existing_BWCount + objR.applicationProposedGWStructure.Proposed_BWCount;
                    objTotalStructure.Existing_TWCount = objR.applicationExistingGWStructure.Existing_TWCount + objR.applicationProposedGWStructure.Proposed_TWCount;
                    objTotalStructure.Existing_MPuCount = objR.applicationExistingGWStructure.Existing_MPuCount + objR.applicationProposedGWStructure.Proposed_MPuCount;

                    List<ApplicationExistingGWStructure> applicationTotalGWStructure = new List<ApplicationExistingGWStructure>();
                    applicationTotalGWStructure.Add(objTotalStructure);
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
                    Dictionary<string, string> Rparam = new Dictionary<string, string>();
                    string HtmlTextForExemtion = "<tr><td colspan=\"2\"><p class=\"mb-0\" style=\"font-size:10px\">1. This is to certify that as per information furnished by the applicant, the ground water withdrawal comes under Exemption category as per S.O. 3289(E) dated 24/09/2020 by Department Of Water Resources, River Development and Ganga Rejuvenation, guidelines to regulate and control ground water extraction in India, 2020.</p><p class=\"mb-0\" style=\"font-size:10px\">2. This exemption letter is being issued under relevant provision(s) of extant guidelines.</p><p class=\"mb-0\" style=\"font-size:10px\">3. The firm shall install digital water flow meter on all ground water abstraction structures and maintain the logbook.</p><p class=\"mb-0\" style=\"font-size:10px\">4. This certificate is system generated and based on information provided by the applicant. CGWA has not verified the claim made by applicant. Any false information furnished/violation by the applicant, shall invite legal action against him/her as per S.O. 3289(E) dated 24/09/2020.</p><p class=\"mb-0\" style=\"font-size:10px\">5. If, at any stage, it is established that this exemption letter has been obtained on the basis of false/ fake document(s), the exemption letter shall be deemed cancelled and extant penal provisions shall be applied on the firm</p></td></tr>";
                    string HtmltextInHindi = "<tr><td colspan=\"2\"><p class=\"mb-0\" style=\"font-size:10px\">1. यह प्रमाणित किया जाता है कि आवेदक द्वारा दी गई जानकारी के अनुसार, भूजल निकासी एस.ओ. के अनुसार छूट श्रेणी के अंतर्गत आती है। जल संसाधन, नदी विकास और गंगा संरक्षण विभाग द्वारा 3289(ई) दिनांक 24/09/2020, भारत में भूजल निष्कर्षण को विनियमित और नियंत्रित करने के लिए दिशानिर्देश, 2020।</p><p class=\"mb-0\" style=\"font-size:10px\">2. यह इग्ज़ैमप्शन (छूट) पत्र वर्तमान दिशानिर्देशों के प्रासंगिक प्रावधानों के तहत जारी किया जा रहा है।</p><p class=\"mb-0\" style=\"font-size:10px\">3. फर्म सभी भूजल निष्कर्षण संरचनाओं पर डिजिटल जल प्रवाह मीटर स्थापित करेगी और लॉगबुक बनाए रखेगी।</p><p class=\"mb-0\" style=\"font-size:10px\">4. यह प्रमाण पत्र सिस्टम जनरेटेड है और आवेदक द्वारा प्रदान की गई जानकारी पर आधारित है। CGWA ने आवेदक द्वारा किए गए दावे का सत्यापन नहीं किया है। आवेदक द्वारा दी गई कोई भी गलत सूचना / उत्तघन, एसओ 3289 (ई) दिनांक 24/09/2020 के अनुसार उसके खिलाफ कानूनी कार्रवाई को आमंत्रित करेगा।</p><p class=\"mb-0\" style=\"font-size:10px\">5. यदि किसी भी स्तर पर यह स्थापित हो जाता है कि यह इग्ज़ैमप्शन (छूट) पत्र गलत / नकली दस्तावेज़ के आधार पर प्राप्त किया गया है, तो इग्ज़ैमप्शन (छूट) पत्र निरस्त माना जाएगा और फर्म पर मौजूदा दंडात्मक प्रावधान लागू किए जाएंगे।</p></td></tr>";

                    ListOfABD.ForEach(x => { x.NOC_Condition = HtmlTextForExemtion; x.NOC_Condition5 = HtmltextInHindi; });
                    localReport.AddDataSource("NOCDetails", ListOfABD);

                    List<Domain.Entities.Internal.EAC.EAC_Condition_Remarks> objListRemarks = new List<Domain.Entities.Internal.EAC.EAC_Condition_Remarks>();
                    foreach (string item in ExemptionData)
                    {
                        objListRemarks.Add(new Domain.Entities.Internal.EAC.EAC_Condition_Remarks { EAC_Remarks = item });
                    }
                    localReport.AddDataSource("NOCDetails4", objListRemarks);
                    var reportResult = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);


                    byte[] pdfBytes = reportResult.MainStream.ToArray();
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
                    var resultD = await NOCSavePdfToFile(lng_AppCode, filePath, filePathForSave, appSettings.Value.DriveLocation, pdfBytes);
                    TempData["Return_Success"] = result.Item3;
                    return View("Generate_NOC", objR);
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = result.Item3;
                    TempData["Return_Error"] = result.Item3;
                    return View(objR);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message + " " + ex.InnerException?.ToString();
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objR);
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
        #endregion

        #region ChargeCalculator
        public IActionResult ChargeCalculation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AppChargeCalculation(ChargeCalculation chargeCalculation)
        {
            try
            {
                var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                if (chargeCalculationData.Item3 == 1)
                {
                    TempData["ReturnValue"] = chargeCalculationData.Item3;

                    TempData["ReturnMessage"] = chargeCalculationData.Item4;
                    return Json(chargeCalculationData.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = chargeCalculationData.Item3;
                    TempData["ReturnMessage"] = chargeCalculationData.Item4;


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

        #endregion

        #region DocumentCheckList
        public IActionResult DocumentCheckList()
        {

            return View();
        }

        public async Task<IActionResult> AppDocumentCheckList(DocumentCheckList documentCheckList)
        {
            var documentCheckLists = await _ppUnitOfWork.applicationDocumentCheckList.sp_documentchecklist(documentCheckList);
            return Json(documentCheckLists.Item1);
        }
        #endregion

        public async Task<(int, string)> ApplicationPaymentBeforeFinalSubmission(long ApplicationCode)
        {
            try
            {

                ApplicationInvoiceMaster entity = new ApplicationInvoiceMaster();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                entity.ApplicationCode = Convert.ToInt64(ApplicationCode);
                entity.CreatedBy = Convert.ToInt64(userID);
                entity.SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                entity.IsFinalPaymentSubmit = true;
                var Data = await _ppUnitOfWork.applicationChargeCalculation.ApplicationPaymentBeforeFinalSubmission(entity);
                if (Data.Item2 == 1)
                {

                    //TempData["ReturnValue"] = entity.OutputID;
                    //TempData["ReturnMessage"] = entity.ErrorMessage;

                    return (Data.Item2, Data.Item3);
                }
                else
                {

                    return (0, "Error");

                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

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
        public void GetDewateringGWIntersected()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "Y",Int_Value=1},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "N",Int_Value=0}
                };
            ViewBag.DewateringGWIntersected = CommonChar;
        }
        public async Task<IActionResult> ApplicationInfraDewateringDetails(string AppCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                GetDewateringGWIntersected();
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                getDataAppBasic.Item1.DecodeId = AppCode;
                ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);

                var Data = _ppUnitOfWork.applicationDewateringExistingDetails.FindAsync(lng_AppCode);
                Data.Result.DecodeId = AppCode;
                return View(Data.Result);

            }
            catch (Exception ex)
            {
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationInfraDewateringDetails(ApplicationDewateringExistingDetails objData, string SaveDraft)
        {
            try
            {
                objData.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(objData.DecodeId));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (objData.ApplicationInfraDewateringCode == 0)
                {
                    _ppUnitOfWork.applicationDewateringExistingDetails.InsertAsync(objData);
                }
                else
                {
                    _ppUnitOfWork.applicationDewateringExistingDetails.UpdateAsync(objData);
                }
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(objData.ApplicationCode, Convert.ToInt64(userID));
                ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                if (objData.OutputID == 1)
                {
                    if (SaveDraft == "Next")
                    {
                        if (!(getDataAppBasic.Item1.applicationExistingGWStructure.Existing_MPuCount + getDataAppBasic.Item1.applicationProposedGWStructure.Proposed_MPuCount >= objData.NoOfMinePitsExisting + objData.NoOfMinePitsProposed))
                        {
                            TempData["Return_Error"] = "Total number of Pumps must be greater or equal to Total numbr of Mine Pits.";
                            return RedirectToAction("GroundWaterAbstractionStructureExisting", "AppBasicDetails", new { Area = "External", appCode = objData.DecodeId });
                        }

                        return RedirectToAction("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = objData.DecodeId });
                    }
                    else
                    {
                        return RedirectToAction("ApplicationInfraDewateringDetails", "AppBasicDetails", new { Area = "External", AppCode = objData.DecodeId });
                    }
                }
                else
                {
                    TempData["ReturnValue"] = objData.OutputID;

                    TempData["ReturnMessage"] = objData.ErrorMessage;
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


        [HttpPost]
        public JsonResult FinalSubmission_PrevButtionClick(string ApplicationCode)
        {
            var NewUrl = "";
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
            if (Exemption.Result.Item2.ToUpper() == "EXEMPTED")
            {
                NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });
            }
            else
            {
                NewUrl = @Url.Action("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", AppCode = ApplicationCode });
            }
            return Json(new { result = "Redirect", url = NewUrl });

        }

        [HttpPost]
        public async Task<ActionResult> DeleteAttachmentFile(string AttachmentTypeCode, string AppCode, string ImageUrl)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            var data = await _ppUnitOfWork.applicationBasicDetails.DeleteAttachmentFile(lng_AppCode, AttachmentTypeCode);
            string FilePath = Models.CheckFile.Decrypt(ImageUrl);

            if (data.Item1 == 1)
            {
                if (System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Delete(FilePath);
                }
            }

            return Json(data.Item1);
        }
        public async Task<ActionResult> ConvertNumberToWords(string NumberData)
        {
            string TextReturn = "";
            try
            {
                TextReturn = eNiwarn.Infrastructure.Data.DataAccess.Common.GenericListToDataTableConverter.ConvertNumberToWords(Convert.ToDouble(NumberData));
            }
            catch (Exception ex)
            {
                TextReturn = "";
            }
            return Json(TextReturn);
        }

        #region RenewChargeCalculation
        public IActionResult RenewChargeCalculation()
        {
            return View();
        }

        public async Task<IActionResult> GetdataExcessQuantam(Domain.Entities.PP.RenewChargeCalculator renewChargeCalculator)
        {
            var data = await _ppUnitOfWork.applicationRenewChargeCalculator.GetExcessQuantumWithdrawal(renewChargeCalculator);
            return Json(data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> RenewChargeCalculation(string Parameter, string ExcessQuantumData)
        {
            Domain.Entities.PP.RenewChargeCalculator objData = new Domain.Entities.PP.RenewChargeCalculator();
            List<Domain.Entities.PP.ExcessQuantumData> objEQD = new List<ExcessQuantumData>();
            try
            {
                var format = "dd/MM/yyyy"; // your datetime format
                var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = format };
                objEQD = JsonConvert.DeserializeObject<List<Domain.Entities.PP.ExcessQuantumData>>(ExcessQuantumData, dateTimeConverter);
                objData = JsonConvert.DeserializeObject<Domain.Entities.PP.RenewChargeCalculator>(Parameter);
                objData.ExcessQData = objEQD;
                string NewJson = JsonConvert.SerializeObject(objData.ExcessQData);
                objData.ExcessQuantumJson = NewJson;
                var data = await _ppUnitOfWork.applicationRenewChargeCalculator.GetRenewChargeCalculation(objData);
                if (data.Item3 == 1)
                {
                    TempData["ReturnValue"] = data.Item3;

                    TempData["ReturnMessage"] = data.Item4;
                    return Json(data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = data.Item3;
                    TempData["ReturnMessage"] = data.Item4;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion

        #region APPLICATION PAID PAYMENT DETAILS (code BY ANKUR 25-09-2024)  
        public async Task<IActionResult> Application_Paid_List()
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var resultD = await _unitOfWork.ApplicationBasicDetails.GetAllListByUserID(Convert.ToInt32(userID));
                if (resultD.Item2 == 1)
                {
                    foreach (var attachment in resultD.Item1)
                    {
                        if (attachment.NocFilePath != null)
                        {
                            attachment.NocFilePath = Models.CheckFile.Encrypt(attachment.NocFilePath);
                        }
                        if (attachment.PaymentReceiptFilePath != null)
                        {
                            attachment.PaymentReceiptFilePath = Models.CheckFile.Encrypt(attachment.PaymentReceiptFilePath);
                        }
                    }
                    List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
                    resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    ListOfData = resultD.Item1.Where(x => x.Submitted == null || x.Submitted == 0).ToList();
                    ListOfData = resultD.Item1.Where(x => x.Submitted == 1 && x.InvoiceId == 0 && x.NocNumber == "" && x.ApplicationStatus == "6").ToList();
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(ListOfData);
                }
                return View(resultD.Item1);
            }
            catch (Exception Ex)
            {
                throw;
            }
        }
        #endregion

        public async Task<(int, string)> SP_PP_ApplicationMovementHistoryValidate(long ApplicationCode)
        {
            var Data = await _ppUnitOfWork.finalSubmission.SP_PP_ApplicationMovementHistoryValidate(ApplicationCode);
            return (Data.Item1, Data.Item2);
        }
        public async Task<IActionResult> GetInvoiceReceiptDetail()
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var resultD = await _ppUnitOfWork.applicationBasicDetails.SP_InvoicePaymentDetails(userID);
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
            return View();
        }

        public async Task<IActionResult> ECPenaltyRemoval(string AppCode, int StateCode)
        {
            ECAndPenaltyRemoval objData = new ECAndPenaltyRemoval();
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
            objData.ApplicationCode = lng_AppCode;
            objData.PP_AppliedBy_StateCode = StateCode;
            try
            {
                var result = await _ppUnitOfWork.finalSubmission.GetECPenaltyRemoval(lng_AppCode);
                if (result.Item2 == 1 && result.Item1 != null)
                {
                    objData = result.Item1;
                }
                else
                {
                    TempData["ReturnMessage"] = result.Item3;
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
            string DecId = _unitOfWork.customIDataProtection.Decode(objData.ApplicationCode.ToString());
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = userID;
                objData.PP_AppliedBy = userID;
                if (SaveDraft1 == "Submit")
                {
                    if (objData.FilePathPdf != null)
                    {
                        var A_result = await UploadFileForECPenalty(objData.ApplicationCode.ToString(), objData.PP_AppliedBy_StateCode.ToString(), objData.FilePathPdf, _appSettings);
                        if (A_result.Item1 == 1)
                        {
                            objData.FilePath = A_result.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = A_result.Item2;
                            return RedirectToAction("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", appCode = DecId, StateCode = objData.PP_AppliedBy_StateCode });
                        }
                    }
                    var result = await _ppUnitOfWork.finalSubmission.UpsertECPenaltyRemoval(objData, "APPLY_BY_PP");
                    if (result.Item1 == 1)
                    {
                        TempData["Return_Success"] = result.Item2;
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item2;

                    }
                    return RedirectToAction("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", appCode = DecId, StateCode = objData.PP_AppliedBy_StateCode });
                }
                else
                {

                    return RedirectToAction("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", appCode = DecId, StateCode = objData.PP_AppliedBy_StateCode });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", appCode = DecId, StateCode = objData.PP_AppliedBy_StateCode });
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
                    string FileName = "EC_PENALTY_WAIVEOFF" + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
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
