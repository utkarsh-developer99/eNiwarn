using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Admin;
using Newtonsoft.Json;
using eNiwarn.Domain.Base;
using Microsoft.Extensions.Options;
using System.IO;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Domain.Entities.Security;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Controllers;
using Microsoft.EntityFrameworkCore.Storage;
using Dapper;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using System.Data;
using eNiwarn.Domain.Entities.Admin.Form;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.External.Controllers
{
    public class ApplicationBasicDetailsController : BaseController
    {
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;

        public ApplicationBasicDetailsController(IAdminUnitOfWork AdminUnitOfWork, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _AdunitOfWork = AdminUnitOfWork;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }

        public async Task<IActionResult> AppBasicDetails(string AppCode, int IsRevive)
        {

            try
            {
                long lng_AppCode = 0;
                if (AppCode != null)
                {
                    lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                }

                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                await GetAllAppTypeName("");
                await GetAllAppPurposeTypeName();
                await GetAllWaterQuality();
                await GetAllMSMEType();
                await GetAllGroundWaterUtilization();
                await GetAllState();
                await GetAllGeology();
                await GetIntegratedTypes();
                GetWetLandArea();
                GetGWCONSTRUCTION();
                if (lng_AppCode != 0)
                {
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    if (result.Item2 > 0)
                    {
                        result.Item1.IsReviveProcessing = IsRevive;
                        if (result.Item1.ExistingNOCAttachmentFilePath != "" && result.Item1.OtherCGWAAttachmentFilePath != "")
                        {
                            result.Item1.ExistingNOCAttachmentFilePath = Models.CheckFile.Encrypt(result.Item1.ExistingNOCAttachmentFilePath);
                            result.Item1.OtherCGWAAttachmentFilePath = Models.CheckFile.Encrypt(result.Item1.OtherCGWAAttachmentFilePath);
                        }
                        if (result.Item1.constructionCompletionM.CompletionCertificateFilePath != "")
                        {
                            result.Item1.constructionCompletionM.CompletionCertificateFilePath = Models.CheckFile.Encrypt(result.Item1.constructionCompletionM.CompletionCertificateFilePath);
                        }
                        if (result.Item1.RevivalWaiveOffFilePath != "" && result.Item1.RevivalWaiveOffFilePath != null)
                        {
                            result.Item1.RevivalWaiveOffFilePath = Models.CheckFile.Encrypt(result.Item1.RevivalWaiveOffFilePath);
                        }
                        // Set applicationPurpose.AppPurposeCode=1 Always fixed as previous
                        //  result.Item1.applicationPurpose.AppPurposeCode = 1;
                        //--------
                        ViewData["AppBasicDetails"] = result.Item1;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);

                        await BindData(result.Item1, Convert.ToInt32(userID));
                        return View(result.Item1);
                    }
                    else
                    {
                        // Set applicationPurpose.AppPurposeCode=1 Always fixed as previous
                        result.Item1.applicationPurpose.AppPurposeCode = 1;
                        //--------------------
                        ViewData["AppBasicDetails"] = null;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                        TempData["ReturnValue"] = result.Item2;
                        TempData["ReturnMessage"] = result.Item3;
                        return View(result.Item1);
                    }
                }
                else
                {
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    // Set applicationPurpose.AppPurposeCode=1 Always fixed as previous
                    result.Item1.applicationPurpose.AppPurposeCode = 1;
                    //--------------------
                    ViewData["AppBasicDetails"] = null;
                    ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                    return View(result.Item1);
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
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDF(Attachments filePath)
        {
            try
            {
                bool IsPdfFile = Models.CheckFile.IsPdfFile(filePath.FileName.FileName, filePath.FileName);
                if (IsPdfFile)
                {
                    ViewBag.FileMessageOnCheckPdf = "Pdf file upload successfully";
                    return Json("true");
                }
                else
                {
                    ViewBag.FileMessageOnCheckPdf = "file is not pdf";
                    return Json("false");
                }
            }
            catch (Exception ex)
            {
                ViewBag.FileMessageOnCheckPdf = ex.Message;
                return Json("false");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AppBasicDetails(ApplicationBasicDetails applicationBasicDetails, string SaveDraft)
        {
            long userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            applicationBasicDetails.UserID = userID;
            try
            {
                if (applicationBasicDetails.CGWA_NOC == true && applicationBasicDetails.IntegratedTypeId==3)
                {
                    var dataR = await _ppUnitOfWork.appBasicDetails.sp_ExistingNOCCheckForNOCAPAndSamePortal(applicationBasicDetails.ExistingNOCNumber);
                    if (dataR.Item1 == 1)
                    {
                        TempData["Return_Warning"] = "CGWA NOC eniwaran portal Please Renew For NOC Number this page - " + applicationBasicDetails.ExistingNOCNumber;
                        return RedirectToAction("RenewNocapApplication", "Renew");
                    }
                    else if (dataR.Item1 == 2)
                    {
                        TempData["Return_Warning"] = "CGWA NOC NOCAP portal Please Renew For NOC Number this page - " + applicationBasicDetails.ExistingNOCNumber;
                        return RedirectToAction("RenewNocapApplication", "Renew");
                    }
                    else
                    {
                        TempData["Return_Warning"] = dataR.Item2 + " - " + applicationBasicDetails.ExistingNOCNumber;
                        return RedirectToAction("RenewNocapApplication", "Renew");
                    }
                }
                else
                {
                    applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE_FileName = applicationBasicDetails.COMPLETIONCERTIFICATE_FileName;
                    if (!(applicationBasicDetails.applicationType.AppTypeCode == 3 && (applicationBasicDetails.applicationSubType.AppSubTypeCode == 3 || applicationBasicDetails.applicationSubType.AppSubTypeCode == 5) && applicationBasicDetails.DrinkingDomesticUse == true && applicationBasicDetails.CommercialUse == false && applicationBasicDetails.DewateringUse == false))
                    {
                        if (applicationBasicDetails.IsReviveProcessing != 1)
                        {
                            await DeleteConstructionUserIfNotUse(applicationBasicDetails.ApplicationCode);
                        }
                        applicationBasicDetails.constructionCompletionM = new ConstructionCompletionM();
                    }
                    var result = await _ppUnitOfWork.appBasicDetails.UpsertAppBasicDetails(applicationBasicDetails);
                    if (result.Item2 > 0)
                    {
                        HttpContext.Session.SetString("SessionAppID", Convert.ToString(applicationBasicDetails.OutputID));
                        if (applicationBasicDetails.OutputID != 0)
                        {
                            // Update ConstructionCompletion
                            if (applicationBasicDetails.constructionCompletionM.GWCONSTRUCTION != "" && applicationBasicDetails.constructionCompletionM.GWCONSTRUCTION != null)
                            {
                                applicationBasicDetails.constructionCompletionM.ApplicationCode = applicationBasicDetails.OutputID;
                                if (applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE_FileName != null)
                                {
                                    Attachments objComCert = new Attachments();
                                    objComCert.FileName = applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE_FileName;
                                    objComCert.ApplicationCode = applicationBasicDetails.OutputID;
                                    var rData = await UploadFileAttacment(objComCert, applicationBasicDetails.states.StateCode, "COM_CERT");
                                    if (rData.Item2 == 1)
                                    {
                                        var result_ConCom = _ppUnitOfWork.appBasicDetails.sp_ConstructionCompletionDetails(applicationBasicDetails.constructionCompletionM, rData.Item1);
                                    }
                                }
                                else
                                {
                                    Attachments objComCert = new Attachments();
                                    var result_ConCom = _ppUnitOfWork.appBasicDetails.sp_ConstructionCompletionDetails(applicationBasicDetails.constructionCompletionM, objComCert);
                                }
                            }
                           if (applicationBasicDetails.IsReviveProcessing != 1) 
                            {
                                if (applicationBasicDetails.IsRevivalFeeApplicable == true || (applicationBasicDetails.IsRevivalFeeApplicable == false && applicationBasicDetails.RevivalWaiveOffFilePdf != null))
                                {

                                    string PathRWO = Models.CheckFile.Decrypt(applicationBasicDetails.RevivalWaiveOffFilePath);
                                    if (System.IO.File.Exists(PathRWO))
                                    {
                                        System.IO.File.Delete(PathRWO);
                                    }
                                }
                            }
                            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                            if (applicationBasicDetails.RevivalWaiveOffFilePdf != null)
                            {
                                // PDF 
                                var DataEWO = await Models.CheckFile.UploadFileForRevivalWOff(applicationBasicDetails.ApplicationCode.ToString(), "PP_REVIVAL_WAIVE_OFF_PDF", applicationBasicDetails.states.StateCode.ToString(), applicationBasicDetails.RevivalWaiveOffFilePdf, appSettings);
                                if (DataEWO.Item1 == 1)
                                {
                                    applicationBasicDetails.RevivalWaiveOffFilePath = DataEWO.Item3;
                                }
                                else
                                {
                                    TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataEWO.Item2;
                                }
                            }
                            RevivalWaiveOff objRWOData = new RevivalWaiveOff();
                            objRWOData.ApplicationCode = applicationBasicDetails.ApplicationCode;
                            objRWOData.IsRevivalFeeApplicable = Convert.ToBoolean(applicationBasicDetails.IsRevivalFeeApplicable);
                            objRWOData.RevivalWaiveOffRemarks = applicationBasicDetails.RevivalWaiveOffRemarks;
                            objRWOData.RevivalWaiveOffFilePath = applicationBasicDetails.RevivalWaiveOffFilePdf != null ? applicationBasicDetails.RevivalWaiveOffFilePath : null;
                              if (applicationBasicDetails.IsReviveProcessing == 1 || applicationBasicDetails.RevivalRefAppCode > 0)
                            {
                            var res = await _ppUnitOfWork.appBasicDetails.RevivalFeeOff(objRWOData, "PP");
                            }


                            // Update File If Exists
                            if (applicationBasicDetails.NocFileName != null)
                            {
                                Attachments objAtt = new Attachments();
                                objAtt.FileName = applicationBasicDetails.NocFileName;
                                objAtt.ApplicationCode = applicationBasicDetails.OutputID;
                                var rData = await UploadFileAttacment(objAtt, applicationBasicDetails.states.StateCode, "EXISTING_NOC");
                                if (rData.Item2 == 1)
                                {
                                    var result_Att = await _ppUnitOfWork.appBasicDetails.sp_EvaluationAttachment(rData.Item1);
                                }

                            }
                            if (applicationBasicDetails.OtherCGWAFileName != null)
                            {
                                var objAtt = new Attachments();
                                objAtt.FileName = applicationBasicDetails.OtherCGWAFileName;
                                objAtt.ApplicationCode = applicationBasicDetails.OutputID;
                                var rData = await UploadFileAttacment(objAtt, applicationBasicDetails.states.StateCode, "EXISTING_OTHER_CGWA_NOC");
                                if (rData.Item2 == 1)
                                {
                                    var result_Att = await _ppUnitOfWork.appBasicDetails.sp_EvaluationOtherCGWAAttachment(rData.Item1);
                                }

                            }
                            if (applicationBasicDetails.isExistingNOC.ToString() == "" || applicationBasicDetails.isExistingNOC == 'N')
                            {
                                string Noc_Path = Models.CheckFile.Decrypt(applicationBasicDetails.ExistingNOCAttachmentFilePath);
                                if (System.IO.File.Exists(Noc_Path))
                                {
                                    System.IO.File.Delete(Noc_Path);
                                }
                            }

                            var str_OutputID = _unitOfWork.customIDataProtection.Decode(applicationBasicDetails.OutputID.ToString());

                            if (SaveDraft == "Next")
                            {
                                return RedirectToAction("AppProjectLocation", "ProjectLocation", new { Area = "External", AppCode = str_OutputID });
                            }
                            else
                            {

                                return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { Area = "External", AppCode = str_OutputID });
                            }
                        }
                        else
                        {
                            TempData["ReturnMessage"] = applicationBasicDetails.ErrorMessage;

                            TempData["ReturnValue"] = applicationBasicDetails.OutputID;
                            await BindData(applicationBasicDetails, userID);
                            return View(applicationBasicDetails);
                        }
                    }
                    else
                    {
                        TempData["ReturnMessage"] = result.Item3;

                        TempData["ReturnValue"] = result.Item2;
                        await BindData(applicationBasicDetails, userID);
                        return View(applicationBasicDetails);
                    }
                }



            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;

                return View(applicationBasicDetails);
            }

        }

        public async Task<(Attachments, int, string)> UploadFileAttacment(Attachments attachment, int StateCode, string PrefixName)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                //string decrypted;
                string filename;
                string AppBasicFile;
                string newPath1;
                string newPath;
                string filePath1;
                string encryptedPath;
                bool IsPdfFile = Models.CheckFile.IsPdfFile(attachment.FileName.FileName, attachment.FileName);
                if (IsPdfFile == true && attachment.FileName.Length > 0)
                {
                    int UserId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var workingDirectory = Environment.CurrentDirectory;
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString());
                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }
                    string FileExtensionName1 = Path.GetExtension(attachment.FileName.FileName);
                    AppBasicFile = attachment.AttachmentTypeCode + FileExtensionName1;

                    filename = PrefixName + "_" + attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + AppBasicFile;

                    filePath1 = Path.Combine(folderpath, filename);

                    try
                    {
                        Directory.EnumerateFiles(folderpath, PrefixName + "*").ToList().ForEach(x => System.IO.File.Delete(x));
                    }
                    catch (Exception)
                    {

                    }

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }
                    encryptedPath = Models.CheckFile.Encrypt(filePath1);
                    newPath = folderpath + "/" + filename;
                    newPath1 = appSettings.Value.FolderLocation + "/" + StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + filename;


                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = PrefixName;
                    attachment.isActive = true;
                    attachment.CreatedBy = UserId;
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;

                    ReturnValue = 1;
                    ReturnMessage = "Success";
                }
            }
            catch (Exception ex)
            {
                ReturnValue = 0;
                ReturnMessage = ex.Message;
            }
            return (attachment, ReturnValue, ReturnMessage);

        }

        public async Task<IActionResult> DeleteConstructionUserIfNotUse(long AppCode)
        {
            var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
            try
            {
                var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(AppCode, Convert.ToInt64(userID));
                if (result.Item2 > 0)
                {
                    if (System.IO.File.Exists(result.Item1.constructionCompletionM.CompletionCertificateFilePath))
                    {
                        System.IO.File.Delete(result.Item1.constructionCompletionM.CompletionCertificateFilePath);
                    }
                    var Data = await _ppUnitOfWork.appBasicDetails.sp_DeleteConstructionUserIfNotUse(AppCode);
                    if (Data.Item1 == 1)
                    {
                        return Json("true");
                    }
                    else
                    {
                        return Json("false");
                    }
                }
                else
                {
                    return Json("true");
                }
            }
            catch (Exception ex)
            {
                return Json("false");
            }
        }

        public async Task<ActionResult> CheckConditionOfRevival(string AppCode)
        {
            try
            {
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                long lng_AppCode = 0;
                if (AppCode != null)
                {
                    lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                }
                var AppBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                ApplicationBasicDetails objABD = new ApplicationBasicDetails();
                objABD = AppBasicDetails.Item1;

                var result = await _ppUnitOfWork.applicationBasicDetails.CheckConditionOnRevival(lng_AppCode);
                if (result.Item1 == 1)
                {
                    // return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { Area = "External", AppCode = AppCode, IsRevive=1 });

                    if ((objABD.IsInspectionDone == true && objABD.applicationPurpose.AppPurposeCode == 2)|| objABD.RevivalRefApplicationPurposeCode == 2)
                    {
                        return RedirectToAction("RenewalApplication", "Renew", new { Area = "External", AppCode = AppCode, IsRevive = 1 });

                    }
                    else
                    {
                        //if (objABD.applicationPurpose.AppPurposeCode == 1)
                        //{

                        //}
                        return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { Area = "External", AppCode = AppCode, IsRevive = 1 });
                    }
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("Index", "ProfileDashboard", new { Area = "", FilterType = "Completed", AppTypeCode = 0 });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("Index", "ProfileDashboard", new { Area = "", FilterType = "Completed", AppTypeCode = 0 });
            }
        }

        public async Task<ActionResult> CheckNocapNocNumberForIntegratedType(string OldNocNumber,int AppTypeCode,int IntegratedTypeId,int WaterQualityCode)
        {
            try
            {
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")); 
                var result = await _ppUnitOfWork.applicationBasicDetails.CheckNocapNocNumberForIntegratedType(OldNocNumber, AppTypeCode, IntegratedTypeId, WaterQualityCode);
                if (result.Item1 == 1)
                { 
                    return Json(new { result = true, message = result.Item2 });
                }
                else
                { 
                    return Json(new { result = false, message = result.Item2 });
                }
            }
            catch (Exception ex)
            { 
                return Json(new { result = false, message = ex.Message+" "+ex.InnerException?.ToString() });
            }
        }

        public async Task<ActionResult> GetAllAppTypeName(string Type)
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            if (Type == "Exp")
            {
                ViewBag.AllAppTypeName = data.Where(x => x.AppTypeCode >= 5).ToList();
            }
            else
            {
                ViewBag.AllAppTypeName = data;
            }

            ViewBag.AllApplicationSubType = null;
            ViewBag.AllApplicationTypeCategories = null;
            ViewBag.AppPurposeTypeName = null;
            return Json(data);

        }
        public async Task<ActionResult> GetAllAppPurposeTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationPurpose();
            ViewBag.AppPurposeTypeName = data;
            return Json(data);

        }

        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
            ViewBag.AllApplicationSubType = data;
            return Json(data);
        }

        public async Task<ActionResult> GetAllApplicationTypeCategories(int ApplicationSubTypeCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypeCategories(Convert.ToInt32(ApplicationSubTypeCode));
            ViewBag.AllApplicationTypeCategories = data;
            return Json(data);
        }

        public async Task<ActionResult> GetAllGroundWaterUtilization()
        {
            var data = await _unitOfWork.CommonRepository.GetAllGWUtilizationFor();
            ViewBag.AllGroundWaterUtilization = data;
            return Json(data);
        }

        public async Task<ActionResult> GetAllWaterQuality()
        {
            var data = await _unitOfWork.CommonRepository.GetAllWaterQuality();
            ViewBag.AllWaterQuality = data;
            return Json(data);
        }
        public async Task<ActionResult> GetAllMSMEType()
        {
            var data = await _unitOfWork.CommonRepository.GetAllMSMEType();
            ViewBag.AllMSMEType = data;
            return Json(data);
        }

        public async Task<ActionResult> BindData(ApplicationBasicDetails applicationBasicDetails, Int64 userID)
        {
            GetWetLandArea();
            GetGWCONSTRUCTION();
            await GetAllAppTypeName("");
            await GetAllAppPurposeTypeName();
            await GetAllApplicationSubType(applicationBasicDetails.applicationType.AppTypeCode);
            await GetAllApplicationTypeCategories(applicationBasicDetails.applicationSubType.AppSubTypeCode);
            await GetAllGroundWaterUtilization();
            await GetAllWaterQuality();
            await GetAllMSMEType();
            await GetAllState();
            await GetAllGeology();
            await GetIntegratedTypes();
            await GetAllDistrict(applicationBasicDetails.states.StateCode, "GWRE");
            await GetAllSubDistrictBlocks(applicationBasicDetails.states.StateCode, applicationBasicDetails.districts.DistrictCode);
            await GetWetLandAreaCode(applicationBasicDetails.districts.DistrictCode);
            return Json("");
        }
        public async Task<ActionResult> GetAllGeology()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_GetGeology();
            ViewBag.AllGeology_PP = data.Item1;
            return Json(data);
        }

        public async Task<ActionResult> GetIntegratedTypes()
        {
            var data = await _unitOfWork.CommonRepository.GetIntegratedTypes(0);
            ViewBag.AllIntegratedTypes = data.Item1;
            return Json(data);
        }

        public async Task<ActionResult> GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("GWRE");
            ViewBag.State = data;
            ViewBag.Disticts = null;
            ViewBag.SubDisticts = null;
            return Json(data);
        }
        public async Task<ActionResult> GetAllDistrict(int stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts(stateCode, "GWRE");
            ViewBag.Disticts = data;
            return Json(data);
        }

        public async Task<ActionResult> GetAllSubDistrictBlocks(int stateCode, int DistrictCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks(stateCode, DistrictCode);
            ViewBag.SubDisticts = data;
            await GetWetLandAreaCode(DistrictCode);
            return Json(data);
        }
        public void GetWetLandArea()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "Y",B_Value=true},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "N",B_Value=false}
                };
            ViewBag.WetLandArea = CommonChar;
        }
        public void GetGWCONSTRUCTION()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "Y"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "N"}
                };
            ViewData["GWCONSTRUCTION"] = CommonChar;
        }

        public async Task<ActionResult> GetWetLandAreaCode(int DistrictCode)
        {
            var data = await _unitOfWork.CommonRepository.sp_GetWetLandArea(DistrictCode);
            ViewBag.WetLandCodeData = data.Item1;
            return Json(data.Item1);
        }

        public IActionResult ViewFile(string fileName)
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

        public async Task<ActionResult> GetLatitudeAndLongitude(int BlockCode)
        {
            var (blocksList, returnValue, returnMessage) = await _unitOfWork.CommonRepository.GetAllLatitudeAndLongitude(BlockCode);
            return Json(blocksList);
        }

        public async Task<ActionResult> RediredctToExemptionGroundWaterDetails(int AppTypeCode)
        {
            try
            {
                return RedirectToAction("ExemptionGroundWaterDetails", "ApplicationBasicDetails", new { Area = "External", AppTypeCode = AppTypeCode });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { Area = "External" });
            }
        }

        public async Task<ActionResult> ExemptionGroundWaterDetails(int? AppTypeCode, string AppCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                applicationBasicDetails.ApplicationTypeCode = Convert.ToInt32(AppTypeCode);
                long lng_AppCode = 0;
                if (AppCode != null)
                {
                    lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                }
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var CompanyDetail = await _ppUnitOfWork.ProjectLocation.GetUserByIDCompanyList(Convert.ToInt32(userID));
                applicationBasicDetails.companyProfile = CompanyDetail;
                await GetAllAppTypeName("Exp");
                await GetAllAppPurposeTypeName();
                await GetAllWaterQuality();
                await GetAllMSMEType();
                await GetAllGroundWaterUtilization();
                await GetAllState();
                await GetAllGeology();
                GetWetLandArea();
                GetGWCONSTRUCTION();
                if (lng_AppCode != 0)
                {
                    var result = await _ppUnitOfWork.appBasicDetails.GetExemptionGroundWaterDetails(lng_AppCode, Convert.ToInt64(userID));
                    if (result.Item2 > 0)
                    {
                        var CompanyDetails = await _ppUnitOfWork.ProjectLocation.GetUserByIDCompanyList(Convert.ToInt32(userID));
                        result.Item1.companyProfile = CompanyDetails;
                        await BindData(result.Item1, Convert.ToInt32(userID));
                        return View(result.Item1);
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item3;
                        await BindData(result.Item1, Convert.ToInt32(userID));
                        return View(result.Item1);
                    }

                }
                else
                {
                    applicationBasicDetails.ApplicationCode = lng_AppCode;
                    applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(AppTypeCode);
                    return View(applicationBasicDetails);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(AppTypeCode);
                return View(applicationBasicDetails);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExemptionGroundWaterDetails(ApplicationBasicDetails applicationBasicDetails, string SaveDraft)
        {
            int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            applicationBasicDetails.UserID = Convert.ToInt64(userID);
            try
            {
                var result = await _ppUnitOfWork.appBasicDetails.UpsertApplicationExemptionGWD(applicationBasicDetails);
                var str_OutputID = _unitOfWork.customIDataProtection.Decode(result.Item1.ToString());
                if (result.Item2 == 1)
                {
                    HttpContext.Session.SetString("SessionAppID", Convert.ToString(result.Item1));
                    if (SaveDraft == "Next")
                    {
                        TempData["Return_Success"] = result.Item3;
                        return RedirectToAction("GwExemptionStructureAndAttachement", "ApplicationBasicDetails", new { Area = "External", AppCode = str_OutputID });
                    }
                    else
                    {
                        TempData["Return_Success"] = result.Item3;
                        return RedirectToAction("ExemptionGroundWaterDetails", "ApplicationBasicDetails", new { Area = "External", AppTypeCode = applicationBasicDetails.ApplicationTypeCode, AppCode = str_OutputID });
                    }
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return RedirectToAction("ExemptionGroundWaterDetails", "ApplicationBasicDetails", new { Area = "External", AppTypeCode = applicationBasicDetails.ApplicationTypeCode, AppCode = str_OutputID });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(applicationBasicDetails);
            }
        }

        public async Task<IActionResult> GwExemptionStructureAndAttachement(string appCode)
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
                        await GetAttachment(appCode, ln_AppCode, getDataAppBasic.Item1.states.StateCode);
                        ViewData["AppBasicDetails"] = getDataAppBasic.Item1;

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
                    TempData["Return_Error"] = "App code issue";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async System.Threading.Tasks.Task GetAttachment(string appCode, long lng_AppCode, int StateCode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            try
            {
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
}
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        } 
     
        [HttpPost]
        public async Task<IActionResult> GwExemptionStructureAndAttachement(string appCode, string Type,string dataJsonString, string State)
        {
            long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(appCode));
            if (ln_AppCode != 0)
            {
                List<Attachments> objAttachment = new List<Attachments>();
                objAttachment = JsonConvert.DeserializeObject<List<Attachments>>(dataJsonString);
                objAttachment.ForEach(i => i.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(i.DecodeId)));

                foreach (Domain.Entities.PP.Attachments item in objAttachment)
                {
                    _ppUnitOfWork.applicationAttachments.UpdateAsyncRemarks(item);
                }
                var NewUrl = "";
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.FindAsync(ln_AppCode);
                if (Type == "Next")
                {
                    var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(objAttachment[0].ApplicationCode);
                    if (Exemption.Result.Item2.ToUpper() == "EXEMPTED")
                    {
                        NewUrl = @Url.Action("ViewFinalSubmissionForExemption", "ApplicationBasicDetails", new { Area = "External", AppCode = appCode });
                        return Json(new { result = "Redirect", url = NewUrl });
                        // return RedirectToAction("ViewFinalSubmissionByCode", "AppBasicDetails", new { Area = "External", AppCode = appCode, StateCode = State }); 
                    }
                    else
                    {
                        return RedirectToAction("GwExemptionStructureAndAttachement", "ApplicationBasicDetails", new { Area = "External", AppCode = appCode });
                    } 
                }
                else
                {
                    return RedirectToAction("GwExemptionStructureAndAttachement", "ApplicationBasicDetails", new { Area = "External", AppCode = appCode });
                }
            }
            return RedirectToAction("GwExemptionStructureAndAttachement", "ApplicationBasicDetails", new { Area = "External", AppCode = appCode });

            // return View();
        }

        [HttpGet]
        public async Task<IActionResult> ViewFinalSubmissionForExemption(string AppCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (lng_AppCode != 0)
                {
                    var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(lng_AppCode, Convert.ToInt32(userID));

                    //------------ GetPayment List------
                    var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(lng_AppCode, userID);
                    // var resultPLD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(lng_AppCode, userID);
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
                    TempData["Return_Error"] = "Application code issue";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> GetAdditionalAttachment(string AppCode)
        {
            List<Domain.Entities.PP.AdditionalAttachments> ListOfAttachment = new List<AdditionalAttachments>();
            try
            {
                long lng_AppCode = 0;
                if (AppCode != null)
                {
                    lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                }
				var result1 = await _ppUnitOfWork.applicationBasicDetails.GetDocumentCategory("DOC_Category");
				ViewBag.DocumentCategory = result1.Item1;
                ViewBag.AppCode = lng_AppCode;


                var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(lng_AppCode);
				result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));

				ViewBag.FormModel = new AdditionalAttachments();
				ViewBag.GetAdditionAttach = result.Item1; 
				return View(result.Item1); 
			}
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View(new List<AdditionalAttachments>());

            }
        }
        [HttpPost]
        public async Task<IActionResult> GetAdditionalAttachment(AdditionalAttachments additiona,long appCode)
        {
            var DecodeId = _unitOfWork.customIDataProtection.Decode(appCode.ToString());
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (additiona.AdditionAttachement != null)
                {
                    //PDF 
                    var DataFU = await Models.CheckFile.UploadFileForAdditionalDoc(appCode.ToString(), Models.FilePrefixName.Add_Doc_DATA_PDF, additiona.AdditionAttachement, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        additiona.FilePath = DataFU.Item3;
                        additiona.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                        additiona.ApplicationCode = appCode;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                        return RedirectToAction("GetAdditionalAttachment", "ApplicationBasicDetails");
                    }
                }
                var result = await _ppUnitOfWork.applicationBasicDetails.UpsertAdditionalAttachment(additiona);
                if (result.Item1 == 1)
                {
                    TempData["Return_Success"] = result.Item2;
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                }
				return RedirectToAction("GetAdditionalAttachment", "ApplicationBasicDetails", new { AppCode = DecodeId });
			}
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message}";
                return RedirectToAction("GetAdditionalAttachment", "ApplicationBasicDetails", new { AppCode = DecodeId });
            }
        }
        public async Task<IActionResult> DeleteAdditionalAttach(long AdditionalAttachmentId,string appCode)
		{
            try
			{
				var result = await _ppUnitOfWork.applicationBasicDetails.DeleteAdditionalAttachment(AdditionalAttachmentId);
				TempData["ReturnValue"] = result.Item2;
                TempData["Return_Success"] = result.Item3;
				return RedirectToAction("GetAdditionalAttachment", "ApplicationBasicDetails", new { AppCode = appCode });
			}
			catch (Exception ex)
			{
				TempData["Return_Error"] = $"Error: {ex.Message}";
                return RedirectToAction("GetAdditionalAttachment", "ApplicationBasicDetails", new { AppCode = appCode });
            }
		}

    }
}
