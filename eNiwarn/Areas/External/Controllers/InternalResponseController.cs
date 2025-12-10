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
using eNiwarn.Areas.Internal.Controllers;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Schema;
using System.Net.Mail;
using eNiwarn.Domain.Entities.Internal.EAC;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using Newtonsoft.Json.Linq;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.External.Controllers
{
    public class InternalResponseController : BaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public InternalResponseController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
        }
        //public void ViewDataSample(int id)
        //{
        //    va vMUsers = new Users();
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

        //    HttpContext.Session.SetString("ExtUserID", Convert.ToString(((eNiwarn.Domain.Entities.User.Users)ViewData["UserData"]).UserID));
        //}


        public async Task<IActionResult> External_Schedule_EAC_Grid(string ApplicationCode, string Remarks, string Type)
        {
            try
            {
                //var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "Schedule_EAC_For_PP", System.DateTime.Now, 0);
                Data.Result.ToList().ForEach(e => e.DecodeId = _unitOfWork.customIDataProtection.Decode(e.ApplicationCode.ToString()));
                return View(Data.Result);
            }
            catch (Exception Ex)
            {

                throw;
            }
        }

        public async Task<IActionResult> EACScheduleResponse(string ApplicationCode)
        {
            //var userID = HttpContext.Session.GetInt32("_UserID");
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

            var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(lng_AppCode, Convert.ToInt32(userID), 0, 0, "Get_Schedule_EAC_For_PP_By_AppCode");
            Data.Result.EAC_Schedule.EAC_MeetingModeTypeName = Enum.GetName(typeof(enumMeetingTypeCode), Data.Result.EAC_Schedule.EAC_MeetingModeTypeCode);
            Data.Result.DecodeId = ApplicationCode;
            return View(Data.Result);
        }
        [HttpPost]
        public async Task<IActionResult> EACScheduleResponse(ApplicationBasicDetails AppDetail, string submitButton)
        {
            try
            {



                if (submitButton == "Accept")
                {
                    AppDetail.EAC_Schedule.Query = "ScheduleAcceptByPP";
                    AppDetail.EAC_ActionHistory.EAC_ActionID = 2;
                }
                else if (submitButton == "ReSchedule")
                {
                    AppDetail.EAC_Schedule.Query = "ReScheduleByPP";
                    AppDetail.EAC_ActionHistory.EAC_ActionID = 3;
                }
                else if (submitButton == "Regret")
                {
                    AppDetail.EAC_Schedule.Query = "RejectByPP";
                    AppDetail.EAC_ActionHistory.EAC_ActionID = 4;
                }
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                // var userID = HttpContext.Session.GetInt32("_UserID");

                AppDetail.EAC_Schedule.CreatedBy = Convert.ToInt32(userID);
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppDetail.DecodeId));

                var Data1 = await _internal.EACNew.SP_IN_EAC_Schedule(AppDetail);

                ViewData["ReturnValue"] = AppDetail.OutputID;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, Convert.ToInt32(userID), 0, 0, "Get_Schedule_EAC_For_PP_By_AppCode");
                if (AppDetail.OutputID == 1)
                {
                    TempData["Return_Success"] = AppDetail.ErrorMessage;//vinita
                    //return RedirectToAction("External_Schedule_EAC_Grid", "InternalResponse");
                    return RedirectToAction("EACForPPView", "InternalResponse");
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;
                }

                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }


        }
        public async Task<IActionResult> ScheduleEAC_View(Int64 ApplicationCode)
        {
            //var UserId = HttpContext.Session.GetInt32("_UserID");
            var UserId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

            var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, Convert.ToInt32(UserId), 0, 0, "NEW_EAC_View");
            ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
            return View(Data.Result);
        }

        public async Task<IActionResult> External_EAC_RAD_Report()
        {
            try
            {
                // var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "RADEACForPP", System.DateTime.Now, 0);
                return View(Data.Result);
            }
            catch (Exception Ex)
            {
                throw;
            }
        }

        public IActionResult External_EAC_RAD_Report_View(Int64 ApplicationCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var userID = HttpContext.Session.GetInt32("_UserID");

                var Data = _internal.EACNew.sp_IN_EAC_ListForm1(ApplicationCode, Convert.ToInt32(userID), 0, 0, "GetRADEACDetailsForPP");
                if (Data.Result.FullPath != "")
                {
                    Data.Result.FullPath = Models.CheckFile.Encrypt(Data.Result.FullPath);
                }
                return View(Data.Result);
            }
            catch (Exception Ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> External_EAC_RAD_Report_Submitted(ApplicationBasicDetails objModel)
        {
            try
            {
                //var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var Data = await _internal.EACNew.SP_IN_UPSERT_RAD(objModel.ApplicationCode, true, objModel.EAC_Details.RR_PP_Remarks, Convert.ToInt32(userID), "RevisedReportSubmitByPP", 10);

                string msg = Data.Item2;

                if (Data.Item1 == 1)
                {
                    ViewData["ReturnValue"] = Data.Item1;
                    TempData["Return_Success"] = Data.Item2;//vinita
                    ViewData["ReturnMessage"] = Data.Item2;
                    return RedirectToAction("External_EAC_RAD_Report");
                }
                else
                {
                    ViewData["ReturnValue"] = Data.Item1;
                    TempData["Return_Error"] = Data.Item2;
                    ViewData["ReturnMessage"] = Data.Item2;
                    return View(Data);
                }

            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message + " " + Ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> External_EAC_Revise_Report()
        {
            try
            {
                // var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "RevisedReportEACForPP", System.DateTime.Now, 0);
                return View(Data.Result);
            }
            catch (Exception Ex)
            {
                throw;
            }
        }


        public IActionResult External_EAC_Revise_Report_View(Int64 ApplicationCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //var userID = HttpContext.Session.GetInt32("_UserID");

                var Data = _internal.EACNew.sp_IN_EAC_ListForm1(ApplicationCode, Convert.ToInt32(userID), 0, 0, "GetRevisedReportEACDetailsForPP");
                if (Data.Result.FullPath != "")
                {
                    Data.Result.FullPath = Models.CheckFile.Encrypt(Data.Result.FullPath);
                }
                if (Data.Result.EAC_Details.EAC_MoM_FilePath != "")
                {
                    Data.Result.EAC_Details.EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Result.EAC_Details.EAC_MoM_FilePath);
                }
                return View(Data.Result);
            }
            catch (Exception Ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> External_EAC_Revise_Report_Submitted(ApplicationBasicDetails objModel)
        {
            try
            {
                //var userID = HttpContext.Session.GetInt32("_UserID");
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))); 
                var Data = await _internal.EACNew.SP_IN_UPSERT_APC(objModel.ApplicationCode, true, objModel.EAC_Details.RR_PP_Remarks, Convert.ToInt32(userID), "RevisedReportSubmitByPP");

                string msg = Data.Item2;

                if (Data.Item1 == 1)
                {
                    ViewData["ReturnValue"] = Data.Item1;
                    TempData["Return_Success"] = Data.Item2;//vinita
                    ViewData["ReturnMessage"] = Data.Item2;
                    return RedirectToAction("External_EAC_Revise_Report");
                }
                else
                {
                    ViewData["ReturnValue"] = Data.Item1;
                    TempData["Return_Error"] = Data.Item2;
                    ViewData["ReturnMessage"] = Data.Item2;
                    return View(Data);
                }

            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message + " " + Ex.InnerException?.ToString();
                return View();
            }
        }


        public IActionResult AppAttachment(UploadFile ObjModel)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            //string decrypted;
            string filename;
            string AppBasicFile;
            string newPath1;
            string newPath;
            string filePath1;
            string encryptedPath;
            string Query = "";
            if (ObjModel.AttachmentName == "EAC_RAD_BY_PP")
            {
                Query = "RAD_REPORT_ATTACHMENT";
            }
            else if (ObjModel.AttachmentName == "EAC_RR_BY_PP")
            {
                Query = "REVISED_REPORT_ATTACHMENT";
            }
            Boolean isFileType = false;

            isFileType = IsPdfFile(ObjModel);

            if (isFileType == true)
            {
                if (ObjModel.FileName.FileName != "" && ObjModel.FileName != null && ObjModel.FileName.Length > 0)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    string StateCode = Convert.ToString(SessionUser.StateCode);
                    var workingDirectory = Environment.CurrentDirectory;
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, ObjModel.StateCode.ToString(), DateTime.Now.Year.ToString(), ObjModel.ApplicationCode.ToString());

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string FileExtensionName1 = Path.GetExtension(ObjModel.FileName.FileName);

                    filename = ObjModel.AttachmentName + "_" + ObjModel.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtensionName1;

                    filePath1 = Path.Combine(folderpath, filename);

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        ObjModel.FileName.CopyTo(stream);
                    }

                    encryptedPath = Models.CheckFile.Encrypt(filePath1);

                    newPath = folderpath + "/" + filename;

                    newPath1 = appSettings.Value.FolderLocation + "/" + ObjModel.StateCode + "/" + DateTime.Now.Year + "/" + ObjModel.ApplicationCode.ToString() + "/" + filename;

                    if (ObjModel.OldPath != null)
                    {
                        string decryptedPath = Models.CheckFile.Decrypt(ObjModel.OldPath);
                        string filename1 = Path.GetFileName(decryptedPath);
                        var filescheck1 = Path.Combine(folderpath, filename1);
                        if (System.IO.File.Exists(filescheck1))
                        {
                            System.IO.File.Delete(filescheck1);
                        }
                    }
                    ObjModel.NewFileName = filename;
                    ObjModel.FilePath = "";
                    ObjModel.FileType = ObjModel.AttachmentName;
                    ObjModel.isActive = true;
                    ObjModel.CreatedBy = SessionUser.UserID;
                    ObjModel.FolderPath = newPath1;
                    ObjModel.FileDrive = appSettings.Value.DriveLocation;
                    _internal.EACNew.sp_RevisedReportAttachment(ObjModel, Query);
                    return Json(encryptedPath);
                }
            }

            return BadRequest("No file was uploaded");
        }

        //public string Decrypt(string cipherText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    if (cipherText != null)
        //    {
        //        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //        using (Aes encryptor = Aes.Create())
        //        {
        //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //                {
        //                    cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                    cs.Close();
        //                }
        //                cipherText = Encoding.Unicode.GetString(ms.ToArray());
        //            }
        //        }
        //    }
        //    return cipherText;
        //}

        //public string Encrypt(string clearText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(clearBytes, 0, clearBytes.Length);
        //                cs.Close();
        //            }
        //            clearText = Convert.ToBase64String(ms.ToArray());
        //        }
        //    }
        //    return clearText;
        //}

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

        static bool IsPdfFile(UploadFile filePath)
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

        public async Task<IActionResult> DeleteEACReviseReport(long ApplicationCode, string filepath, int StateCode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString());

            string decryptedPath = Models.CheckFile.Decrypt(filepath);
            string filename1 = Path.GetFileName(decryptedPath);
            var filescheck1 = Path.Combine(folderpath, filename1);
            if (System.IO.File.Exists(filescheck1))
            {
                System.IO.File.Delete(filescheck1);
            }

            UploadFile objmodel = new UploadFile();
            objmodel.ApplicationCode = ApplicationCode;
            objmodel.FileDrive = appSettings.Value.DriveLocation;
            objmodel.FolderPath = appSettings.Value.FolderLocation;
            objmodel.FileType = objmodel.FileType;
            var Data = await _internal.EACNew.sp_RevisedReportAttachment(objmodel, "DELETE_REVISED_REPORT_ATTACHMENT");
            int rv = Data.Item2;
            string msg = Data.Item3;

            if (rv == 1)
            {
                TempData["ToastrStatus"] = "success";
                TempData["ToastrMessage"] = "File Deleted Successfully";
            }
            else
            {
                TempData["ToastrStatus"] = "error";
                TempData["ToastrMessage"] = "File Not Exist";
            }
            return RedirectToAction("External_EAC_Revise_Report_View", "InternalResponse", new { ApplicationCode = ApplicationCode });
        }
        public async Task<IActionResult> DeleteEACRADReport(long ApplicationCode, string filepath, int StateCode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString());

            string decryptedPath = Models.CheckFile.Decrypt(filepath);
            string filename1 = Path.GetFileName(decryptedPath);
            var filescheck1 = Path.Combine(folderpath, filename1);
            if (System.IO.File.Exists(filescheck1))
            {
                System.IO.File.Delete(filescheck1);
            }

            UploadFile objmodel = new UploadFile();
            objmodel.ApplicationCode = ApplicationCode;
            objmodel.FileDrive = appSettings.Value.DriveLocation;
            objmodel.FolderPath = appSettings.Value.FolderLocation;
            objmodel.FileType = objmodel.FileType;
            var Data = await _internal.EACNew.sp_RevisedReportAttachment(objmodel, "DELETE_RAD_REPORT_ATTACHMENT");
            int rv = Data.Item2;
            string msg = Data.Item3;

            if (rv == 1)
            {
                TempData["ToastrStatus"] = "success";
                TempData["ToastrMessage"] = "File Deleted Successfully";
            }
            else
            {
                TempData["ToastrStatus"] = "error";
                TempData["ToastrMessage"] = "File Not Exist";
            }
            return RedirectToAction("External_EAC_Revise_Report_View", "InternalResponse", new { ApplicationCode = ApplicationCode });
        }
        public async Task<IActionResult> EACForPPView()
        {
            try
            {
                eNiwarn.Domain.Entities.PP.ApplicationBasicDetails objD = new ApplicationBasicDetails();
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "EAC_For_PP_View", System.DateTime.Now, 0);
                Data.Result.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.EAC_Details.EAC_MoM_FilePath = Models.CheckFile.Encrypt(i.EAC_Details.EAC_MoM_FilePath));
                Data.Result.ToList().ForEach(e => e.DecodeId = _unitOfWork.customIDataProtection.Decode(e.ApplicationCode.ToString()));
                ViewBag.EAC_PP_ViewDetail = Data.Result;
                return View(objD);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }

        }

    }
}
