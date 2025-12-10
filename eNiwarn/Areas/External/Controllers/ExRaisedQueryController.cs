using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Reflection.Emit;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.User;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Data;
using System.Collections.Generic;
using eNiwarn.Controllers;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Web.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace eNiwarn.Areas.External.Controllers
{
    public class ExRaisedQueryController : BaseController
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public ExRaisedQueryController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _configuration = configuration;
        }

        public async Task<IActionResult> QueryraisedAction(long ApplicationCode, string ApplicationNumber)
        {
            try
            {
                // var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                if (ApplicationCode != 0)
                {
                    var RaiseInspectionData = await _ppUnitOfWork.RaiseQueryDetail.GetRaiseQuerySelfInspection(ApplicationCode, userID);
                    var data = await _ppUnitOfWork.RaiseQueryDetail.SP_IN_RaisedQueryResponse1(Convert.ToInt64(ApplicationCode), Convert.ToString(ApplicationNumber));
                    data.Item1.Where(x => x.NewFilePath != null).ToList().ForEach(x => x.NewFilePath = Models.CheckFile.Encrypt(x.NewFilePath));
                    //applicationBasicDetails.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Encrypt(x.FilePath));
                    ViewBag.statecode = data.Item4;
                    var data1 =await _ppUnitOfWork.RaiseQueryDetail.SP_RaiseQueryApplicationdetail(ApplicationCode);
                    ViewBag.RaiseQueryApplicationDetail = data1.Item1;
                    if (data.Item2 == 1)
                    {
                        if (RaiseInspectionData.Item1 != null && RaiseInspectionData.Item1.Count > 0)
                        {
                            RaiseInspectionData.Item1 = RaiseInspectionData.Item1.OrderByDescending(x => x.QueryRaiseDate).ThenBy(x => x.SelfInspectionHeadId).ToList();
                        }
                        ViewBag.RaiseQueryInspectionData = RaiseInspectionData.Item1;
                        return View(data.Item1);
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
        [Microsoft.AspNetCore.Mvc.HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> QueryraisedAction(EO_AttachmentRemarks attachment)
        {
           bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
           EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                List<Attachments> objList = new List<Attachments>();
                List<EO_AttachmentRemarks> EoDatalistValues = new List<EO_AttachmentRemarks>();
                EoDatalistValues = JsonConvert.DeserializeObject<List<EO_AttachmentRemarks>>(attachment.JsonData);

                EoDatalistValues.ForEach(x => { x.DataFiles = Request.Form.Files.GetFile(x.FileAttName); });
               // var applicationCode = EoDatalistValues.Select(a => a.ApplicationCode).FirstOrDefault();
                var applicationCode = EoDatalistValues.FirstOrDefault()?.ApplicationCode;
                //applicationCode = Convert.ToInt64(applicationCode);
                foreach (var item in EoDatalistValues)
                {
                    Attachments listValues = new Attachments();
                    if (item.DataFiles != null)
                    {
                        if (Models.CheckFile.IsPdfFile(item.DataFiles.FileName, item.DataFiles))
                        {
                            listValues.ApplicationCode = Convert.ToInt64(item.ApplicationCode);
                            listValues.AttachmentID = Convert.ToInt64(item.AttachmentID);
                            listValues.FileName = item.DataFiles;
                            //listValues.FileName = item.DataFiles;
                            listValues.AttachmentTypeCode = item.AttachmentTypeCode;
                            listValues.Remark = item.Remark;
                            listValues.StateCode = item.StateCode;
                            objList.Add(listValues);
                        }
                        else
                        {
                            TempData["ReturnMessage"] = item.DataFiles.FileName + "File Is Nota a Pdf ";
                            break;
                        }
                    }
                }

                foreach (var item in objList)
                {
                    await AppAttachment(item);
                }

                var AppDataByAppCode = await _unitOfWork.ApplicationBasicDetails.FindAsync(Convert.ToInt64(applicationCode));
                var allUserDetails = ViewData["UserData"] as Users;
                if (IsSMSFired)
                {
                    objEmailBodyContant.ApplicationCode = Convert.ToInt64(applicationCode);
                    objEmailBodyContant.UserID = userID;
                    objEmailBodyContant.UserEmail = allUserDetails.Email;
                    objEmailBodyContant.MobileNo = allUserDetails.Mobile;
                    objEmailBodyContant.Name = allUserDetails.FirstName + " " + allUserDetails.LastName;
                    objEmailBodyContant.ApplicationNumber = AppDataByAppCode.ApplicationNumber;
                    objEmailBodyContant.ProjectName = AppDataByAppCode.ProjectName;
                    objEmailBodyContant.MailCC = AppDataByAppCode.OfficeEmail;
                }
               

                var data = await _ppUnitOfWork.RaiseQueryDetail.SP_Ex_RaisedQueryResponse(Convert.ToInt64(attachment.ApplicationCode), Request.Form["item.QueryResponse"][0], userID);
                if (data.Item2 == 1)
                {
                    TempData["Return_Success"] = data.Item3;//vinita
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.QueryResponseByPP;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("RaisedQueryEo");
                }
                else
                {
                    @TempData["ReturnValue"] = 0;
                    TempData["ReturnValue"] = data.Item3;
                    TempData["Return_Error"] = data.Item3;
                    return View(Convert.ToInt64(attachment.ApplicationCode));
                }


            }
            catch (Exception ex)
            {
                @TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                TempData["ReturnMessage"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }


        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> ApplicationAttachmentsByAppCode(long ApplicationCode, string ApplicationNumber)
        {
            if (ApplicationCode != 0)
            {
                var Data = await _ppUnitOfWork.RaiseQueryDetail.sp_Pp_ApplicationsAttachmentForm1(Convert.ToInt64(ApplicationCode), Convert.ToString(ApplicationNumber));
                return Json(Data.Item1);
                //return View(Data.Item1);
            }
            else
            {
                return View();
            }
        }
        public async Task<IActionResult> RaisedQueryEo()
        {
            try
            {
                // var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var data = await _ppUnitOfWork.RaiseQueryDetail.SP_IN_RaisedQueryResponse(Convert.ToInt64(userID));
                if (data.Item2 == 1)
                {
                    return View(data.Item1);
                }
                else
                {
                    TempData["msg"] = data.Item3;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> FinalSubmissionByQueryRaised(long ApplicationCode, String Remarks, Int64 CreatedBy)
        {
            if (ApplicationCode != 0)
            {
                var data = await _ppUnitOfWork.RaiseQueryDetail.SP_Ex_RaisedQueryResponse(Convert.ToInt64(ApplicationCode), Convert.ToString(Remarks), CreatedBy);
                return Json(data.Item1);
            }
            return BadRequest("App Code Not Found..");
        }
        public async Task<IActionResult> AppAttachment(Attachments attachment)
        {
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

                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    //decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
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

                    //  var a = attachment.OldPath;
                    if (attachment.AttachmentTypeCode != "undefined")
                    {
                        attachment.AttachmentTypeCode = attachment.AttachmentTypeCode;
                        attachment.NewFileName = filename;
                        attachment.FilePath = "";
                        attachment.Remark = attachment.Remark;
                        attachment.uploadFile.FileType = "Raise Query";
                        attachment.uploadFile.FolderPath = newPath1;
                        attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                        attachment.isActive = true;
                        attachment.CreatedBy = SessionUser.UserID;
                        await _ppUnitOfWork.RaiseQueryDetail.sp_Pp_ApplicationsAttachmentForm(attachment);
                        return Json(encryptedPath);
                    }
                }

                return BadRequest("No file was uploaded");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public IActionResult ViewFile(string fileName)
        {
            string decryptedFileName = Models.CheckFile.Decrypt(fileName);

            // Assuming decryptedFileName is the correct file path after decryption
            if (System.IO.File.Exists(decryptedFileName))
            {
                return PhysicalFile(decryptedFileName, "application/pdf");
            }

            return NotFound();
        }

        public async Task<IActionResult> RaisedQueryAtPP()
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var resultD = await _ppUnitOfWork.RaiseQueryDetail.RaiseQueryAtPPList(userID);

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
                    ListOfData = resultD.Item1.ToList();
                    return View(ListOfData);
                }
                else
                {
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(resultD.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> RaiseQueryViewATPP(string ApplicationCode)
        {
            ApplicationBasicDetails datas = new ApplicationBasicDetails();
            try
            {
				long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
				var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var aa = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(lng_AppCode, userID,0);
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
                ViewBag.raisequerydetail = datas.iN_EvaluationOfficerActionDetailsS.ToList();
				return View(datas);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
    }

        public async Task<IActionResult> RaiseQueryReport(string ApplicationCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                if (lng_AppCode != 0)
                {
                    ViewBag.ApplicationCode_ForPartial = lng_AppCode;
                }
                return View();
            }
            catch (Exception ex)
            {
                return View();
            }
        }
}

}
