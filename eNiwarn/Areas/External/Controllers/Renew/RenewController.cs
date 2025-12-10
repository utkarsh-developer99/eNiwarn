using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using Newtonsoft.Json;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP.Renew;
using System.Text;
using Microsoft.Extensions.Options;
using System.Data;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using eNiwarn.Models.Comman;
using eNiwarn.Infrastructure.Interface.Admin;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eNiwarn.Controllers;
using Microsoft.Exchange.WebServices.Data;
using static iText.Svg.SvgConstants;
using eNiwarn.Domain.Entities.Common.SelfCompliance;


namespace eNiwarn.Areas.External.Controllers.Renew
{
    public class RenewController : BaseController
    {
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public RenewController(IAdminUnitOfWork AdminUnitOfWork, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IOptions<AppSettings> appSettings)
        {
            _AdunitOfWork = AdminUnitOfWork;
            _unitOfWork = unitOfWork;
            _appSettings = appSettings;
            _ppUnitOfWork = ppUnitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        //public void ViewDataSample(int id)
        //{
        //	Users vMUsers = new Users();
        //	vMUsers = _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(id));

        //	ViewData["UserData"] = new Users
        //	{
        //		UserID = vMUsers.UserID,
        //		CompanyName = vMUsers.CompanyName,
        //		Email = vMUsers.Email,
        //		Mobile = vMUsers.Mobile,
        //		PANCardNo = vMUsers.PANCardNo,
        //		FirstName = vMUsers.FirstName,
        //		LastName = vMUsers.LastName,
        //		LastLogin = vMUsers.LastLogin,
        //		isActive = vMUsers.isActive

        //	};
        //}

        [HttpPost]
        public ActionResult ClearTempData()
        {
            TempData["MaskedEmail"] = null;
            TempData["MaskedMobileNumber"] = null;
            TempData["RefApplicationNOCNumber"] = null;
            TempData.Clear();
            //	return RedirectToAction("RenewNocapApplication");
            //return View("RenewNocapApplication");
            return Json(new { success = true }); // Or any appropriate response
        }

        public async Task<IActionResult> RenewNocapApplication(string RefApplicationNOCNumber, string RefEmail, string RefMobile)
        {
            try
            {
                bool verify = false;
                string maskedUserEmail = "";
                string maskedUserMobileNumber = "";
                
                string maskedEmail = "";
                string maskedMobileNumber = "";
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                if (RefApplicationNOCNumber != null && RefEmail != null && RefMobile != null)
                {
                    var findDataForDB = await _ppUnitOfWork.applicationNOCAP.FindNocapRenewByNOCNumber(RefApplicationNOCNumber);
                    if (findDataForDB.Item1 != null)
                    {
                        TempData["Return_Warning"] = "Record already Add Renew For NOC Number - " + RefApplicationNOCNumber;
                        return View();
                    }
                    

                    var data = await _ppUnitOfWork.applicationNOCAP.GetNocapAllDataDetails(RefApplicationNOCNumber);
                    if (data.Item2 == 1)
                    {
                        string emailData = "";
                        string MobileData = "";
                        string UserEmailData = "";
                        string UserMobileData = "";
                        if ((TempData["Email"] != null || TempData["UserEmailID"] != null) && (TempData["MobileNumber"] != null || TempData["UserMobileNo"] != null))
                        {
                            emailData = TempData["Email"].ToString().ToLower();
                            MobileData = TempData["MobileNumber"].ToString();

                            UserEmailData = TempData["UserEmailID"].ToString().ToLower();
                            UserMobileData = TempData["UserMobileNo"].ToString();
                        }
                        else
                        {
                            TempData["MaskedEmail"] = null;
                            TempData["MaskedMobileNumber"] = null;
                            TempData["Email"] = null;
                            TempData["MobileNumber"] = null; 
                            TempData["UserEmailID"] = null;
                            TempData["UserMobileNo"] = null; 
                            TempData["RefApplicationNOCNumber"] = null;
                            TempData["Return_Warning"] = "Please try again enter the NOC Number";
                            return View();
                        }
                        if ((RefEmail.ToLower() == emailData || RefEmail.ToLower() == UserEmailData) && (RefMobile == MobileData || RefMobile == UserMobileData))
                        {
                            TempData["MaskedEmail"] = null;
                            TempData["MaskedMobileNumber"] = null;

                            TempData["Email"] = null;
                            TempData["MobileNumber"] = null;

                            TempData["UserEmailID"] = null;
                            TempData["UserMobileNo"] = null;

                           // TempData["RefApplicationNOCNumber"] = null;
                            TempData["Return_Success"] = data.Item3;
                            ViewData["NOCNumberAllData"] = data.Item1;
                            return View();

                        }
                        else
                        {
                            TempData.Peek("Email").ToString();
                            TempData.Peek("MobileNumber").ToString();
                            TempData.Peek("UserEmailID").ToString();
                            TempData.Peek("UserMobileNo").ToString();
                            TempData.Peek("MaskedEmail").ToString();
                            TempData.Peek("MaskedMobileNumber").ToString();
                            TempData.Peek("RefApplicationNOCNumber").ToString();

                            TempData.Keep("RefApplicationNOCNumber");
                            TempData.Keep("MaskedEmail");
                            TempData.Keep("MaskedMobileNumber");
                            TempData.Keep("Email");
                            TempData.Keep("MobileNumber");
                            TempData.Keep("UserEmailID");
                            TempData.Keep("UserMobileNo");


                            string returmMsg = "";

                            bool boolEmail = (RefEmail == data.Item1.Email.Trim() || RefEmail == data.Item1.UserEmailID.Trim());
                            returmMsg = boolEmail ? "" : "Email Id Record  do not match - " + RefEmail + ",";
                            bool boolMobile = (RefMobile == data.Item1.Mobile.Trim() || RefMobile == data.Item1.UserMobileNo.Trim());
                            returmMsg += boolMobile ? "" : " Mobile Number Record do not match - " + RefMobile;
                            TempData["Return_Warning"] = returmMsg;

                            return View();
                        }
                    }
                }

                if (RefApplicationNOCNumber != null)
                {
                    string pattern = @"^CGWA\/NOC\/[A-Z]{3}\/(ORIG|EXP|REN)(\/\d+)?\/\d{4}\/\d+$";
                    Regex regex = new Regex(pattern);
                    if (!regex.IsMatch(RefApplicationNOCNumber.Trim()))
                    {
                        TempData["Return_Warning"] = $"{RefApplicationNOCNumber} does not match the pattern.";
                        return View();
                    }

                    var findDataForDB = await _ppUnitOfWork.applicationNOCAP.FindNocapRenewByNOCNumber(RefApplicationNOCNumber);
                    if (findDataForDB.Item2 ==0)
                    {
                        TempData["Return_Warning"] = findDataForDB.Item3;
                        return View();
                    }

                    var data = await _ppUnitOfWork.applicationNOCAP.GetNocapAllDataDetails(RefApplicationNOCNumber);
                    if (data.Item2 == 1)
                    {
                        if (data.Item1 == null)
                        {
                            TempData["Return_Warning"] = data.Item3;
                            //ViewBag.DataNotFound = "No Record Found!! For NOC Number - " + RefApplicationNOCNumber;
                            return View();
                        }
                        else
                        {
                            var userLogindata = ViewData["UserData"] as Users;
                            bool NOC_EM = false;
                            if ((data.Item1.Email.Trim() != "" && data.Item1.Email.Trim() != null || data.Item1.UserEmailID != null) && (data.Item1.Mobile.Trim() != null && data.Item1.Mobile.Trim() != "" || data.Item1.UserMobileNo != null))
                            {
                                if ((userLogindata.Email.Trim() == data.Item1.Email.Trim() || userLogindata.Email.Trim() == data.Item1.UserEmailID) && (userLogindata.Mobile.Trim() == data.Item1.Mobile.Trim() || userLogindata.Mobile.Trim() == data.Item1.UserMobileNo))
                                {
                                    NOC_EM = true;
                                }
                            }
                            else
                            {
                                TempData["Return_Warning"] = "User Email And User Mobile and NOC Email and NOC mobile is Null Please mail For CGWA - ";
                                return View();
                            }

                            if (NOC_EM)
                            {
                                TempData["Return_Success"] = data.Item3;
                                ViewData["NOCNumberAllData"] = data.Item1;
                                return View();
                            }
                            else
                            {
                                TempData["RefApplicationNOCNumber"] = RefApplicationNOCNumber;
                                TempData.Keep("RefApplicationNOCNumber");
                                if ((data.Item1.Email.Trim() != "" && data.Item1.Email.Trim() != null || data.Item1.UserEmailID != null) && (data.Item1.Mobile.Trim() != "" && data.Item1.Mobile.Trim() != null || data.Item1.UserMobileNo != null))
                                {
									//maskedUserEmail = CommonStaticMethod.MaskEmail(data.Item1.UserEmailID.Trim());
									//maskedUserMobileNumber = CommonStaticMethod.MaskMobileNumber(data.Item1.UserMobileNo.Trim());

									//maskedEmail = CommonStaticMethod.MaskEmail(data.Item1.Email.Trim());
									//maskedMobileNumber = CommonStaticMethod.MaskMobileNumber(data.Item1.Mobile.Trim());

									maskedUserEmail = (data.Item1.UserEmailID.Trim() == null ? false : true) == false ? "" : CommonStaticMethod.MaskEmail(data.Item1.UserEmailID.Trim());
									maskedUserMobileNumber = (data.Item1.UserMobileNo.Trim() == null ? false : true) == false ? "" : CommonStaticMethod.MaskMobileNumber(data.Item1.UserMobileNo.Trim());
									maskedEmail = (data.Item1.Email.Trim() == "" ? false : true && data.Item1.Email.Trim() == null ? false : true) == false ? "" : CommonStaticMethod.MaskEmail(data.Item1.Email.Trim());
									maskedMobileNumber = (data.Item1.Mobile.Trim() == "" ? false : true && data.Item1.Mobile.Trim() == null ? false : true) == false ? "" : CommonStaticMethod.MaskMobileNumber(data.Item1.Mobile.Trim());



									TempData["MaskedEmail"] = maskedUserEmail +" / "+ maskedEmail;
                                    TempData.Keep("MaskedEmail");
                                    TempData["MaskedMobileNumber"] = maskedUserMobileNumber + " / " + maskedMobileNumber;
                                    TempData.Keep("MaskedMobileNumber");

                                    TempData["Email"] = data.Item1.Email.Trim();
                                    TempData.Keep("Email");
                                    TempData["MobileNumber"] = data.Item1.Mobile.Trim();
                                    TempData.Keep("MobileNumber");

                                    TempData["UserEmailID"] = data.Item1.UserEmailID.Trim();
                                    TempData.Keep("UserEmailID");
                                    TempData["UserMobileNo"] = data.Item1.UserMobileNo.Trim();
                                    TempData.Keep("UserMobileNo");
                                }
                                else
                                {
                                    TempData["Return_Warning"] = "User Email And User Mobile and NOC Email and NOC mobile is Null Please mail For CGWA - ";
                                    return View();
                                }
                                return View();
                            }
                        }
                    }
                    else
                    {
                        TempData["ReturnValue"] = 0;
                        TempData["Return_Error"] = data.Item3;
                    }
                }

                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                //TempData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RenewNocapApplication(RenewNocapForApplication renewNocap)
        {
            try
            {
                int values = 0;
                int values1 = 0;
                string filetype_str = "";

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));


                if (renewNocap.NocapNOCFilePath != null)
                {
                    filetype_str = "NOCAP_NOC_File";
                    values = AttachmetPDF(renewNocap.NocapNOCFilePath, renewNocap.NocapStateCode, renewNocap.ApplicationCode, out string newFileNocapNOCFilePath, out string newFileName, out string newFileDrive, filetype_str);
                    if (values == 1)
                    {
                        renewNocap.NocapNOCFilePathName = newFileName;
                        renewNocap.uploadNOCFile.FolderPath = newFileNocapNOCFilePath;
                        renewNocap.uploadNOCFile.ApplicationCode = renewNocap.ApplicationCode;
                        renewNocap.uploadNOCFile.FileDrive = newFileDrive;
                        renewNocap.uploadNOCFile.FileType = "NOCAP NOC File";
                        renewNocap.uploadNOCFile.CreatedBy = Convert.ToInt32(userID);
                        renewNocap.uploadNOCFile.isActive = true;
                        var newFilePath = await _ppUnitOfWork.applicationNOCAP.UploadMasterFile(renewNocap.uploadNOCFile);
                        renewNocap.NocapNOCFilePathID = newFilePath.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = "Please Attached only PDF Files !!";
                        return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                    }

                }
                else
                {
                    TempData["Return_Error"] = "Please Attached Nocap NOC Files !!";
                    return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                }

                if (renewNocap.SelfComplianceFilePath != null)
                {
                    filetype_str = "NOCAP_Self_Compliance_File";
                    values1 = AttachmetPDF(renewNocap.SelfComplianceFilePath, renewNocap.NocapStateCode, renewNocap.ApplicationCode, out string newFileSelfComplianceFilePath, out string newFileName, out string newFileDrive, filetype_str);
                    if (values1 == 1)
                    {
                        renewNocap.SelfComplianceFilePathName = newFileName;
                        renewNocap.uploadNOCFile.FolderPath = newFileSelfComplianceFilePath;
                        renewNocap.uploadNOCFile.ApplicationCode = renewNocap.ApplicationCode;
                        renewNocap.uploadNOCFile.FileDrive = newFileDrive;
                        renewNocap.uploadNOCFile.FileType = "NOCAP Self Compliance File";
                        renewNocap.uploadNOCFile.CreatedBy = Convert.ToInt32(userID);
                        renewNocap.uploadNOCFile.isActive = true;
                        var newFilePath = await _ppUnitOfWork.applicationNOCAP.UploadMasterFile(renewNocap.uploadNOCFile);
                        renewNocap.SelfComplianceFilePathID = newFilePath.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = "Please Attached only PDF Files !!";
                        return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                    }
                }

                // PenaltiesWaveOffRequestFilePath Upload File On Same Table In NOCAP_Renew_Details
                if (renewNocap.PenaltiesWaveOffRequestFilePath != null && renewNocap.PenaltiesWaveOffRequest == false)
                {

                    filetype_str = "NOCAP_Wave_Off_Attachment";
                    values1 = AttachmetPDF(renewNocap.PenaltiesWaveOffRequestFilePath, renewNocap.NocapStateCode, renewNocap.ApplicationCode, out string NOCAP_Wave_OffFilePath, out string newFileName, out string newFileDrive, filetype_str);
                    if (values1 == 1)
                    {
                        renewNocap.PenaltiesWaveOffRequestFilePathName = newFileName;
                        renewNocap.uploadNOCFile.FolderPath = NOCAP_Wave_OffFilePath;
                        renewNocap.uploadNOCFile.ApplicationCode = renewNocap.ApplicationCode;
                        renewNocap.uploadNOCFile.FileDrive = newFileDrive;
                        renewNocap.uploadNOCFile.FileType = "NOCAP_WAVE_OFF_FILE";
                        renewNocap.uploadNOCFile.CreatedBy = Convert.ToInt32(userID);
                        renewNocap.uploadNOCFile.isActive = true;
                        var newFilePath = await _ppUnitOfWork.applicationNOCAP.UploadMasterFile(renewNocap.uploadNOCFile);
                        renewNocap.PenaltiesWaveOffRequestFilePathID = newFilePath.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = "Please Attached only PDF Files !!";
                        return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                    }

                }

                var SaveData = await _ppUnitOfWork.applicationNOCAP.PostNocapDataFormAppBasicDetails(renewNocap);
                if (SaveData.Item2 == 1)
                {
                    TempData["Return_Success"] = SaveData.Item3;
                    string AppCodeID = _unitOfWork.customIDataProtection.Decode(SaveData.Item1.ToString());
                    //return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { AppCode = AppCodeID });
                    return RedirectToAction("SelfInspectionIndex", "SelfInspection");
                }
                else
                {
                    bool file1 = RemovePdfFileDrive(renewNocap.NocapNOCFilePathName, renewNocap.NocapStateCode);
                    bool file2 = RemovePdfFileDrive(renewNocap.SelfComplianceFilePathName, renewNocap.NocapStateCode);
                    await _ppUnitOfWork.applicationNOCAP.UploadMasterFileID(renewNocap.NocapNOCFilePathID);
                    await _ppUnitOfWork.applicationNOCAP.UploadMasterFileID(renewNocap.SelfComplianceFilePathID);
                    TempData["Return_Error"] = SaveData.Item3;
                }

                TempData["Return_Warning"] = SaveData.Item3;
                return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });


            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("RenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
            }


        }

        private int AttachmetPDF(IFormFile attachment, int intStateCode, long ApplicationCode, out string newFilePathLocation, out string newFileName, out string FileDrive, string filetype_str)
        {
            bool isFileType = IsPdfFile(attachment);
            string filename;
            string newPath1;
            string filePath1;
            string encryptedPath;
            FileDrive = "";
            newFileName = "";
            newFilePathLocation = "";

            if (isFileType == true)
            {
                if (attachment.FileName != "" && attachment.FileName != null && attachment.FileName.Length > 0)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    string StateCode = Convert.ToString(SessionUser.StateCode);
                    var workingDirectory = Environment.CurrentDirectory;
                    // decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    var folderpath = Path.Combine(_appSettings.Value.DriveLocation, _appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), intStateCode.ToString(), "NOCAP", "AttachmentRenew");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    //string FileExtensionName1 = Path.GetExtension(attachment.FileName);

                    filename = ApplicationCode + "_" + filetype_str + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + Path.GetExtension(attachment.FileName);

                    filePath1 = Path.Combine(folderpath, filename);

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.CopyTo(stream);
                    }
                    //	encryptedPath = Models.CheckFile.Encrypt(filePath1);
                    newFilePathLocation = _appSettings.Value.FolderLocation + "/" + DateTime.Now.Year + "/" + intStateCode + "/" + "NOCAP" + "/" + "AttachmentRenew" + "/" + filename;
                    newFileName = filename;
                    FileDrive = _appSettings.Value.DriveLocation;
                    return 1;
                }
            }

            return 0;
        }

        private static bool IsPdfFile(IFormFile filePath)
        {
            try
            {
                if (filePath.FileName != "" && filePath.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.OpenReadStream());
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

        private bool RemovePdfFileDrive(string savefilePath, int intStateCode)
        {
            try
            {
                if (savefilePath != null)
                {
                    string decryptedPath = Models.CheckFile.Decrypt(savefilePath);
                    string filename1 = Path.GetFileName(decryptedPath);

                    var folderpath = Path.Combine(_appSettings.Value.DriveLocation, _appSettings.Value.FolderLocation, intStateCode.ToString(), DateTime.Now.Year.ToString(), "NOCAP", "AttachmentRenew");

                    var filescheck1 = Path.Combine(folderpath, savefilePath);

                    if (System.IO.File.Exists(filescheck1))
                    {
                        System.IO.File.Delete(filescheck1);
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

        public async Task<IActionResult> EditRenewNocapApplication(string RefApplicationNOCNumber)
        {
            try
            {
                var findDataForDB = await _ppUnitOfWork.applicationNOCAP.FindNocapRenewByNOCNumber(RefApplicationNOCNumber);
              
                if (findDataForDB.Item1 != null)
                {
                    var result = await _ppUnitOfWork.applicationNOCAP.GetNocapAllDataDetails(RefApplicationNOCNumber);
                    if (findDataForDB.Item1.FullNocapNOCFilePath != "" && findDataForDB.Item1.FullSelfComplianceFilePath != "")
                    {
                        findDataForDB.Item1.FullNocapNOCFilePath = Models.CheckFile.Encrypt(findDataForDB.Item1.FullNocapNOCFilePath);
                        findDataForDB.Item1.FullSelfComplianceFilePath = Models.CheckFile.Encrypt(findDataForDB.Item1.FullSelfComplianceFilePath);
                    }

                    TempData["Return_Success"] = result.Item3;
                    ViewData["NOCNumberAllData"] = result.Item1;
                    return View(findDataForDB.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["Return_Error"] = findDataForDB.Item3;      
                    return View();
                }
                    
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                //TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditRenewNocapApplication(RenewNocapForApplication renewNocap)
        {
            try
            {
                int values = 0;
                int values1 = 0;
                string filetype_str = "";

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (renewNocap.FullNocapNOCFilePath != "" && renewNocap.FullNocapNOCFilePath != null)
                {
                    renewNocap.NocapNOCFilePathName = Models.CheckFile.Decrypt(renewNocap.FullNocapNOCFilePath);

                }
                if (renewNocap.FullSelfComplianceFilePath != "" && renewNocap.FullSelfComplianceFilePath != null)
                {
                    renewNocap.SelfComplianceFilePathName = Models.CheckFile.Decrypt(renewNocap.FullSelfComplianceFilePath);

                    if (renewNocap.SelfComplianceSubmitted == "N")
                    {
                        bool file1 = RemovePdfFileDrive(renewNocap.SelfComplianceFilePathName, renewNocap.NocapStateCode);                        
                    }
                }

                if (renewNocap.NocapNOCFilePath != null)
                {
                    filetype_str = "NOCAP_NOC_File";
                    values = AttachmetPDF(renewNocap.NocapNOCFilePath, renewNocap.NocapStateCode, renewNocap.ApplicationCode, out string newFileNocapNOCFilePath, out string newFileName, out string newFileDrive, filetype_str);
                    bool file1 = RemovePdfFileDrive(renewNocap.NocapNOCFilePathName, renewNocap.NocapStateCode);                    
                    if (values == 1)
                    {     
                        renewNocap.NocapNOCFilePathName = newFileName;
                        renewNocap.uploadNOCFile.Id = renewNocap.NocapNOCFilePathID;
                        renewNocap.uploadNOCFile.FolderPath = newFileNocapNOCFilePath;
                        renewNocap.uploadNOCFile.ApplicationCode = renewNocap.ApplicationCode;
                        renewNocap.uploadNOCFile.FileDrive = newFileDrive;
                        renewNocap.uploadNOCFile.FileType = "NOCAP NOC File";
                        renewNocap.uploadNOCFile.CreatedBy = Convert.ToInt32(userID);
                        renewNocap.uploadNOCFile.isActive = true;
                        var newFilePath = await _ppUnitOfWork.applicationNOCAP.RenewEditUploadMasterFile(renewNocap.uploadNOCFile);
                        
                    }
                    else
                    {
                        TempData["Return_Error"] = "Please Attached only PDF Files !!";
                        return RedirectToAction("EditRenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                    }

                }
               

                if (renewNocap.SelfComplianceFilePath != null)
                {
                    filetype_str = "NOCAP_Self_Compliance_File";
                    values1 = AttachmetPDF(renewNocap.SelfComplianceFilePath, renewNocap.NocapStateCode, renewNocap.ApplicationCode, out string newFileSelfComplianceFilePath, out string newFileName, out string newFileDrive, filetype_str);
                    bool file2 = RemovePdfFileDrive(renewNocap.SelfComplianceFilePathName, renewNocap.NocapStateCode);                   
                    if (values1 == 1)
                    {
                        renewNocap.SelfComplianceFilePathName = newFileName;
                        renewNocap.uploadNOCFile.Id = renewNocap.SelfComplianceFilePathID;
                        renewNocap.uploadNOCFile.FolderPath = newFileSelfComplianceFilePath;
                        renewNocap.uploadNOCFile.ApplicationCode = renewNocap.ApplicationCode;
                        renewNocap.uploadNOCFile.FileDrive = newFileDrive;
                        renewNocap.uploadNOCFile.FileType = "NOCAP Self Compliance File";
                        renewNocap.uploadNOCFile.CreatedBy = Convert.ToInt32(userID);
                        renewNocap.uploadNOCFile.isActive = true;
                        var newFilePath = await _ppUnitOfWork.applicationNOCAP.RenewEditUploadMasterFile(renewNocap.uploadNOCFile);
                        
                    }
                    else
                    {
                        TempData["Return_Error"] = "Please Attached only PDF Files !!";
                        return RedirectToAction("EditRenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                    }
                }
               

                var SaveData = await _ppUnitOfWork.applicationNOCAP.EditPostNocapDataFormAppBasicDetails(renewNocap);
                if (SaveData.Item1 == 1)
                {
                    TempData["Return_Success"] = SaveData.Item2;
                    string AppCodeID = _unitOfWork.customIDataProtection.Decode(SaveData.Item1.ToString());
                    //return RedirectToAction("AppBasicDetails", "ApplicationBasicDetails", new { AppCode = AppCodeID });
                    return RedirectToAction("SelfInspectionIndex", "SelfInspection");
                }
                else
                {
                  
                    TempData["Return_Error"] = SaveData.Item2;
                    return RedirectToAction("EditRenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
                }

                //return View();
            }
            catch (Exception ex)
            {

                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("EditRenewNocapApplication", new { RefApplicationNOCNumber = renewNocap.NOCNumber });
            }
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

        #region Renewal Application Form
        public async Task<IActionResult> RenewalApplication(string AppCode, int IsRevive)
        {
            try
            {
                long lng_AppCode = 0;
                if (AppCode != null)
                {
                    lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                }
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

                //Check Pending Paymet Start
                var RetValue = await CheckConditionOnRenew(lng_AppCode);
                if (RetValue.Item1 == 0)
                {
                    TempData["Return_Warning"] = RetValue.Item2;

                    //return RedirectToAction("Index", "ProfileDashboard");
                    return RedirectToAction("Index", "ProfileDashboard", new { area = "" });
                }
                else
                {
                    //Check Pending Paymet End
                    await GetAllAppTypeName();
                    await GetAllAppPurposeTypeName();
                    await GetAllWaterQuality();
                    await GetAllMSMEType();

                    await GetAllState();
                    await GetAllGeology();
                    await GetRenewalCondition();
                    GetWetLandArea();
                    GetGWCONSTRUCTION();
                    var result = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                    if (result.Item2 > 0)
                    {
                        if (result.Item1.RevivalWaiveOffFilePath != "" && result.Item1.RevivalWaiveOffFilePath != null)
                        {
                            result.Item1.RevivalWaiveOffFilePath = Models.CheckFile.Encrypt(result.Item1.RevivalWaiveOffFilePath);
                        }
                        await GetAllApplicationSubType(result.Item1.applicationType.AppTypeCode);
                        await GetAllApplicationTypeCategories(result.Item1.applicationSubType.AppSubTypeCode);
                        await GetAllDistrict(result.Item1.states.StateCode, "");
                        await GetAllSubDistrictBlocks(result.Item1.states.StateCode, result.Item1.districts.DistrictCode);
                        result.Item1.IsReviveProcessing = IsRevive;
                        return View(result.Item1);
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item3;
                        return View(result.Item1);
                    }
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpsertApplicationOnRenewal(ApplicationBasicDetails applicationBasicDetails, string SaveDraft)
        {

            var str_OutputID = _unitOfWork.customIDataProtection.Decode(applicationBasicDetails.ApplicationCode.ToString());
            var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
            applicationBasicDetails.CreatedBy = Convert.ToInt32(userID);
            try
            {
                if (applicationBasicDetails.RenewalQuantumConditionId == 1 || applicationBasicDetails.RenewalQuantumConditionId == 0)
                {
                    applicationBasicDetails.QuantumKLD = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLD);
                    applicationBasicDetails.QuantumKLY = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLY);
                }
                if (applicationBasicDetails.RenewalQuantumConditionId == 2)
                {
                    applicationBasicDetails.QuantumKLD = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLD) + Convert.ToDecimal(applicationBasicDetails.RenewalQuantum_KLD);
                    applicationBasicDetails.QuantumKLY = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLY) + Convert.ToDecimal(applicationBasicDetails.RenewalQuantum_KLY);
                }
                if (applicationBasicDetails.RenewalQuantumConditionId == 3)
                {
                    applicationBasicDetails.QuantumKLD = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLD) - Convert.ToDecimal(applicationBasicDetails.RenewalQuantum_KLD);
                    applicationBasicDetails.QuantumKLY = Convert.ToDecimal(applicationBasicDetails.Previous_Noc_Quantum_KLY) - Convert.ToDecimal(applicationBasicDetails.RenewalQuantum_KLY);
                }
                applicationBasicDetails.GWUtilizationPurposeCode = applicationBasicDetails.applicationPurpose.AppPurposeCode == 2 ? 2 : applicationBasicDetails.GWUtilizationPurposeCode;
                var result = await _ppUnitOfWork.applicationBasicDetails.UpsertApplicationOnRenewal(applicationBasicDetails);
                if (result.Item1 == 1)
                {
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


                    TempData["Return_Success"] = result.Item2;
                   
                    if (applicationBasicDetails.IsReviveProcessing == 1)
                    { 
                        return RedirectToAction("Index", "ProfileDashboard", new { area = "" });
                    }
                    if (SaveDraft == "Next")
                    {

                        return RedirectToAction("AppProjectLocation", "ProjectLocation", new { Area = "External", AppCode = str_OutputID });
                    }
                    else
                    {

                        return RedirectToAction("RenewalApplication", "Renew", new { Area = "External", AppCode = str_OutputID });
                    }
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("RenewalApplication", "Renew", new { Area = "External", AppCode = str_OutputID });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("RenewalApplication", "Renew", new { Area = "External", AppCode = str_OutputID });
            }
        }
        public async Task<(int, string)> CheckConditionOnRenew(long AppCode)
        {
            try
            {
                if (AppCode != 0)
                {
                    var result_CheckConditionOnRenew = await _ppUnitOfWork.applicationBasicDetails.CheckConditionOnRenew(AppCode);
                    return (result_CheckConditionOnRenew.Item1, result_CheckConditionOnRenew.Item2);
                }
                else
                {
                    return (0, "Application code issue");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }
        #endregion
        public async Task<ActionResult> GetAllGeology()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_GetGeology();
            ViewBag.AllGeology_PP = data.Item1;
            return Json(data);
        }
        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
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
        public async Task<ActionResult> GetRenewalCondition()
        {
            var data = await _AdunitOfWork.formRenewal_Quantum_Conditions.GetRenewalQuantamCondition(0);
            ViewBag.Renewal_Quantam_Condition = data.Item1;
            return Json(data.Item1);
        }

        #region Renew Payment Grid (ANKUR 25-07-2024)

        public async Task<ActionResult> Renew_Pending_Payment_Grid()
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var resultD = await _ppUnitOfWork.applicationNOCAP.GetAllNoCapRenewList();
            ViewBag.ListOfRenewableCapPaymentList = resultD.Item1;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddChargePaymentGrid(long AppCode, int StateCode, string IsPayment)
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            ApplicationInvoiceMaster entity = new ApplicationInvoiceMaster();
            entity.PartialPayments = JsonConvert.DeserializeObject<List<PartialPayment>>(IsPayment);
            entity.ApplicationCode = AppCode;
            entity.CreatedBy = Convert.ToInt64(userID);
            entity.IsPaymentDone = true;
            entity.InvoiceId = 0;
            entity.Query = "";
            var Data = await _ppUnitOfWork.applicationChargeCalculation.SP_IsPaymentDone_Update(entity);
            var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoiceOnlinePaymentDetails(AppCode, userID);
            if (resultD.Item1 == 1) // Replace with your actual success condition
            {
                TempData["ReturnValue"] = Data.Item2;
                TempData["ReturnMessage"] = Data.Item3;
                ViewBag.ApplicationCode = AppCode;
                ViewBag.StateCode = StateCode;
                ViewBag.ReceiptId = Data.Item4;
                return View(Data.Item1);

                // Return a JSON response indicating success
                //return Json(new
                //{
                //    success = true,
                //    ApplicationCode = AppCode,
                //    StateCode = StateCode,
                //    ReceiptId = Data.Item4
                //});
            }
            else
            {
                // Return a JSON response indicating failure
                TempData["ReturnValue"] = Data.Item2;
                TempData["ReturnMessage"] = Data.Item3;
                return View(Data);
            }
        }

        public async Task<IActionResult> PaymentReceipts(long ApplicationCode, int StateCode, string ReceiptId)
        {
            try
            {
                //long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var data = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
                ViewData["CompanyProfile"] = data;

                var chargeCalculationData = await _ppUnitOfWork.applicationBasicDetails.PaymentReceiptsDetailsRenew(ApplicationCode, ReceiptId);


                return View(chargeCalculationData);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> ExportPaymentReceipt(IFormFile pdf, string ApplicationCode, string StateCode)
        {
            //long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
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

                    string filename = ApplicationCode + "_" + "Receipt.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Receipt");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice",
                        filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = Convert.ToInt64(ApplicationCode),
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "Invoice",
                        isActive = true,
                        IsDeleted = false,
                        CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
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

        public async Task<ActionResult> AddChargePaymentGrid(long AppCode, string StateCode)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //ViewDataSample(Convert.ToInt32(userID));
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(AppCode, Convert.ToInt64(userID));
                ViewData["AppBasicDetails"] = getDataAppBasic.Item1;

                if (AppCode != 0)
                {
                    ViewData["ApplicationCode"] = AppCode;
                    ViewData["StateCode"] = StateCode;
                    ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(AppCode);
                    var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(AppCode, "Partical", "");
                    ViewData["ChargeCalculation"] = result_ApplicationChargeCalculate.Item1;
                    return View();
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
        #endregion

    }
}
