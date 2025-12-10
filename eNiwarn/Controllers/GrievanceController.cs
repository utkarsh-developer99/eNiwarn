using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Models.Comman;
using System.Reflection;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using eNiwarn.Domain.Entities.PP;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using iText.StyledXmlParser.Jsoup.Safety;

namespace eNiwarn.Controllers
{
    public class GrievanceController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfWork _unitOfWork;
        public GrievanceController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {


            _configuration = configuration;
            _ppUnitOfWork = ppUnitOfWork;
            _unitOfWork = unitOfWork;
        }



        #region Grievance

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Grievance()
        {
            ShowMinistryDetails();
            string? Mobile = TempData["Mobile"]?.ToString();
            TempData.Keep("Mobile");
            var data = await _ppUnitOfWork.grievance.GetListForMobile(Mobile, "");
            return View(data.Item1);

        }
        [HttpGet]
        public async Task<IActionResult> TrackGrievance(string GrievRefNumber = "fdg")
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            ShowMinistryDetails();
            TempData.Keep("Mobile");

            var data = await _ppUnitOfWork.grievance.GetListForMobile("", GrievRefNumber);
            if (data.Item2 == 1)
            {
                var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
                eNiwarn.Domain.Entities.Grievance.Grievance obj = new Domain.Entities.Grievance.Grievance();
                obj = data.Item1.FirstOrDefault();
                string filePath1 = Path.Combine(folderpath, obj.InternalFileName);



                TempData["FileData"] = Models.CheckFile.Encrypt(filePath1);
                // return Json(encryptedPath);
                return View(data.Item1);

            }
            return View(null);
        }
        [HttpGet]
        public async Task<IActionResult> PopGrievance(string GrievRefNumber = "")
        {
            ShowMinistryDetails();
            var data = await _ppUnitOfWork.grievance.GetListForMobile("", GrievRefNumber);
            if (data.Item2 == 1)
            {

                return Json(new { success = true, data = data.Item1 });
            }
            return Json(new { success = false, message = "No records found for the given reference number." });
        }
        [HttpGet]
        public async Task<IActionResult> GetGrievanceDetail(string GrievRefNumber = "", string FileData = "")
        {
            ShowMinistryDetails();
            // TempData.Keep("Mobile");
            ViewBag.FileData = FileData;
            var data = await _ppUnitOfWork.grievance.GetListForMobile("", GrievRefNumber);
            return View(data.Item1);

        }

        [HttpGet]

        public async Task<ActionResult> AddGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance, string ApplicantName = "")
        {
            ShowMinistryDetails();
            TempData.Keep("Mobile");
            await GetAllState();
            await GetAllDistrict(obj_Grievance.StateCode, "GWRE");
            await GetAllSubDistrictBlocks(obj_Grievance.StateCode, obj_Grievance.DistrictCode);
            await GetAllGrievanceCat();
            await GetAllGrievanceSubCat(obj_Grievance.GrievanceCatCode);
            TempData["ApplicantName"] = ApplicantName;
            string? Mobile = TempData["GrievanceRefNumber"]?.ToString();
            TempData.Keep("GrievanceRefNumber");
            return View("AddGrievance", new eNiwarn.Domain.Entities.Grievance.Grievance());

        }
        [HttpGet]

        public async Task<ActionResult> AddAgainGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            ShowMinistryDetails();
            //TempData.Keep("Mobile");

            //TempData["ApplicantName"] = ApplicantName;
            //string? Mobile = TempData["GrievanceRefNumber"]?.ToString();
            //TempData.Keep("GrievanceRefNumber");
            return View("AddAgainGrievance", new eNiwarn.Domain.Entities.Grievance.Grievance());

        }
        [HttpPost]
        public async Task<IActionResult> AddUpdateGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        {

            try
            {
                var data = (0, "", "");
                if (obj_Grievance.GrievanceRefNumber != "" && obj_Grievance.GrievanceRefNumber != null)
                    data = await _ppUnitOfWork.grievance.Update(obj_Grievance,"");
                else
                    data = await _ppUnitOfWork.grievance.Add(obj_Grievance);
                if (data.Item1 != 0)
                    return Json(new { success = true, grieRef = data.Item2.ToString(), message = "Grievance has been submitted successfully." + "Grievance Reference Number is-" + data.Item2.ToString(), redirectUrl = Url.Action("AddGrievance", "Grievance", new { Mobile = obj_Grievance.Mobile }) });
                else
                    return Json(new { success = false, message = "Grievance has not benn submitted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while submitting the grievance." });
            }
        }
        [HttpPost]
        public async Task<IActionResult> FinalSubmitGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            try
            {

                var data = await _ppUnitOfWork.grievance.Submit(obj_Grievance);
                if (data.Item1 != 0)
                    return Json(new { success = true, message = "Grievance has been submitted successfully." + "Grievance Reference Number is-" + obj_Grievance.GrievanceRefNumber, redirectUrl = Url.Action("Website", "Home") });

                else
                    return Json(new { success = false, message = "Grievance has not benn submitted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while submitting the grievance." });
            }
        }
        //public async Task<IActionResult> SubmitGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        //{
        //    //if (!ModelState.IsValid)
        //    //{
        //    //    var errors = ModelState.Values
        //    //                .SelectMany(v => v.Errors)
        //    //                .Select(e => e.ErrorMessage)
        //    //                .ToList();

        //    //    return Json(new { success = false, message = "Validation failed", errors });

        //    //}
        //   // ShowMinistryDetails();
        //   // RandomNoGenrate();


        //    var data = await _ppUnitOfWork.grievance.Add(obj_Grievance);

        //    return RedirectToAction("Grievance", "Grievance", new { Mobile = obj_Grievance.Mobile });
        //}

        #endregion

        #region Attachment
        [HttpPost]
        [Consumes("multipart/form-data")]

        public IActionResult AppAttachment(eNiwarn.Domain.Entities.Grievance.Grievance attachment)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            //string decrypted;
            string filename;
            string AppBasicFile;
            string newPath1;
            //string newPath;
            string filePath1;
            string encryptedPath;
            Boolean isFileType = false;
            isFileType = IsPdfFile(attachment);

            if (isFileType == true)
            {
                if (attachment.ExternalFile.FileName != "" && attachment.ExternalFile.FileName != null && attachment.ExternalFile.Length > 0)
                {
                    // var workingDirectory = Environment.CurrentDirectory;                   
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    //string FileExtensionName1 = Path.GetExtension(attachment.ExternalFileName.FileName);
                    //AppBasicFile = attachment.GrievanceRefNumber + FileExtensionName1;

                    filename = Regex.Replace(attachment.GrievanceRefNumber, "[^a-zA-Z0-9]", "");
                    attachment.InternalFileName = filename;
                    filePath1 = Path.Combine(folderpath, filename);



                    encryptedPath = Models.CheckFile.Encrypt(filePath1);

                    // newPath = folderpath + "/" + filename;
                    // newPath1 = appSettings.Value.FolderLocation + "/" + attachment.GrievanceRefNumber + "/" + DateTime.Now.Year + "/" + attachment.GrievanceRefNumber.ToString() + "/" + "attachment" + "/" + filename;
                    // newPath1 = appSettings.Value.FolderLocation + "/" + "GrievanceAttachment" + "/" + filename;


                    //string decryptedPath = Models.CheckFile.Decrypt(attachment.GrievanceRefNumber);
                    //string filename1 = Path.GetFileName(decryptedPath);


                    // var filescheck1 = Path.Combine(folderpath, filename);

                    if (System.IO.File.Exists(filePath1))
                    {

                        System.IO.File.Delete(filePath1);
                    }
                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.ExternalFile.CopyTo(stream);
                    }

                    // attachment.FilePath = "";
                    // attachment.uploadFile.FileType = "Attachment";

                    // attachment.uploadFile.FolderPath = newPath1;
                    // attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    _ppUnitOfWork.grievance.UploadAtt(attachment);
                    return Json(encryptedPath);
                }
            }

            return BadRequest("No file was uploaded");
        }
        [HttpPost]
        public async Task<ActionResult> DeleteAttachmentFile(string GrievanceReNo, string ImageUrl)
        {
            var data = await _ppUnitOfWork.grievance.DeleteAttachmentFile(GrievanceReNo);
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
        public IActionResult ViewFile(string fileName, string externalFileName)
        {

            fileName = Models.CheckFile.Decrypt(fileName);
            //  string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
            // string decryptedFileName = BaseUrl + Models.CheckFile.Decrypt(fileName);

            // Assuming decryptedFileName is the correct file path after decryption
            if (System.IO.File.Exists(fileName))
            {
                return PhysicalFile(fileName, "application/pdf", externalFileName);
            }

            return NotFound();
        }
        #endregion

        #region Mobile OTP

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> SendOTP(string Mobile)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                ShowMinistryDetails();
                if (Mobile != null)
                {

                    if (IsSMSFired)
                    {
                        objEmailBodyContant.MobileNo = Mobile;
                        objEmailBodyContant.SMSOTP = "111111";//CreateRandomKey();
                        objEmailBodyContant.QueryEvent = enumQueryEvent.OTPlogin;
                        // var data = await _mailLogRepository.SendSms(objEmailBodyContant);
                        // if (data.Item1.IsSmsSent==true)
                        if (true)
                        {
                            TempData["Mobile"] = Mobile;
                            TempData["SMSOTP"] = objEmailBodyContant.SMSOTP;
                            TempData["SMSOTPTimestamp"] = DateTime.Now; // Store the current timestamp
                            TempData.Keep("SMSOTP");
                            TempData.Keep("SMSOTPTimestamp");
                            TempData["Return_Success"] = " OTP sent at your mobile number";
                            return RedirectToAction("OTP_Verify", "Grievance");
                        }
                    }
                }
                else
                {
                    //TempData["Return_Warning"] = "Please enter mobile number";
                    return View();
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> OTP_Verify()
        {
            try
            {
                ShowMinistryDetails();
                string Mobile = TempData["Mobile"]?.ToString();
                TempData.Keep("Mobile");
                TempData["maskMobile"] = CommonStaticMethod.MaskMobileNumber(Mobile.Trim());
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> OTP_Verify(string OTP)
        {
            try
            {
                string SMS_msg = "";
                string? storedOTP = TempData["SMSOTP"]?.ToString();
                string? Mobile = TempData["Mobile"]?.ToString();
                TempData.Keep("Mobile");
                if (TempData["SMSOTPTimestamp"] != null && storedOTP != null)
                {
                    DateTime timestamp = (DateTime)TempData["SMSOTPTimestamp"];
                    if ((DateTime.Now - timestamp).TotalMinutes > 1)
                    {
                        TempData.Remove("SMSOTP");
                        TempData.Remove("SMSOTPTimestamp");
                    }
                    storedOTP = TempData["SMSOTP"]?.ToString();
                    if (OTP == storedOTP)
                        SMS_msg = "1";
                    else
                        SMS_msg = "0";
                    TempData["SMS_OTP_msg_"] = SMS_msg;

                }
                if (SMS_msg == "1")
                {
                    TempData["Return_Success"] = "OTP Verified Successfully";
                    return RedirectToAction("AddGrievance", "Grievance");
                }
                else
                {
                    TempData["Return_Error"] = "OTP not verified ";
                    return RedirectToAction("OTP_Verify", "Grievance");
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("OTP_Verify", "Grievance");
            }
        }
        #endregion

        #region Private
        private static string CreateRandomKey()
        {
            string _allowedChars = "0987654321234567890";
            Random randNum = new Random();
            char[] chars = new char[6];
            for (int i = 0; i < 6; i++)
            {
                chars[i] = _allowedChars[randNum.Next(_allowedChars.Length)];
            }
            return new string(chars);
        }
        private IActionResult RandomNoGenrate()
        {
            string strCaptcha = "";
            Random random = new Random();
            string tempData = random.Next(100000, 999999).ToString(); //generate();
            TempData["InternalCapture"] = tempData;
            TempData.Keep();
            return RedirectToAction("Grievance");
        }
        private async void ShowMinistryDetails()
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
        private async Task<ActionResult> GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("Full");
            //var stateList = data.Select(state => new { state.StateCode, state.StateName }).ToList();
            var stateList = data.Select(district => new SelectListItem
            {
                Value = district.StateCode.ToString(),
                Text = district.StateName
            }).ToList();
            // Add the default "--Select--" option
            stateList.Insert(0, new SelectListItem { Value = "0", Text = "--Select--" });

            ViewBag.State = stateList;// SelectList(stateList, "StateCode", "StateName");


            ViewBag.Disticts = null;
            ViewBag.SubDisticts = null;
            return Json(data);

        }
        public async Task<ActionResult> GetAllDistrict(int stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts(stateCode, "GWRE");
            // var distList = data.Select(district => new { district.DistrictCode, district.DistrictName }).ToList();
            var distList = data.Select(district => new SelectListItem
            {
                Value = district.DistrictCode.ToString(),
                Text = district.DistrictName
            }).ToList();
            // Add the default "--Select--" option

            distList.Insert(0, new SelectListItem { Value = "0", Text = "--Select--" });
            ViewBag.Disticts = distList;
            ViewBag.SubDisticts = null;
            return Json(distList);
        }
        public async Task<ActionResult> GetAllSubDistrictBlocks(int stateCode, int DistrictCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks(stateCode, DistrictCode);

            var subdistList = data.Select(district => new SelectListItem
            {
                Value = district.BlockCode.ToString(),
                Text = district.BlockName
            }).ToList();
            // Add the default "--Select--" option

            subdistList.Insert(0, new SelectListItem { Value = "0", Text = "--Select--" });

            ViewBag.SubDisticts = subdistList;
            return Json(subdistList);
        }
        private async Task<ActionResult> GetAllGrievanceCat()
        {
            var data = await _unitOfWork.CommonRepository.GetAllGrievanceCat("All");
            var stateList = data.Select(GrievanceCat => new { GrievanceCat.GrievanceCatCode, GrievanceCat.GrievanceCatDesc }).ToList();
            // Add the default "--Select--" option
            stateList.Insert(0, new { GrievanceCatCode = 0, GrievanceCatDesc = "--Select--" });
            ViewBag.GrievanceCat = new SelectList(stateList, "GrievanceCatCode", "GrievanceCatDesc");
            //ViewBag.GrievanceCat = data.Select(GrievanceCat => new GrievanceCategory
            //{
            //    GrievanceCatCode = GrievanceCat.GrievanceCatCode,
            //    GrievanceCatDesc = GrievanceCat.GrievanceCatDesc
            //}).ToList();

            return Json(data);

        }
        //public async Task<ActionResult> GetAllGrievanceSubCat2(int int_GrievanceSubCatCode)
        //{
        //    var data = await _unitOfWork.CommonRepository.GetAllGrievanceSubCat(int_GrievanceSubCatCode);
        //    var stateList = data.Select(GrievanceCat => new { GrievanceCat.GrievanceSubCatCode, GrievanceCat.GrievanceSubCatDesc }).ToList();
        //    // Add the default "--Select--" option
        //    stateList.Insert(0, new { GrievanceSubCatCode = 0, GrievanceSubCatDesc = "--Select--" });
        //    ViewBag.GrievanceSubCat = new SelectList(stateList, "GrievanceSubCatCode", "GrievanceSubCatDesc");            
        //    return Json(stateList);

        //}

        public async Task<ActionResult> GetAllGrievanceSubCat(int int_GrievanceSubCatCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllGrievanceSubCat(int_GrievanceSubCatCode);
            // var distList = data.Select(district => new { district.DistrictCode, district.DistrictName }).ToList();
            var GrievanceSubCategoryList = data.Select(GrievanceSubCategory => new SelectListItem
            {
                Value = GrievanceSubCategory.GrievanceSubCatCode.ToString(),
                Text = GrievanceSubCategory.GrievanceSubCatDesc
            }).ToList();
            // Add the default "--Select--" option

            GrievanceSubCategoryList.Insert(0, new SelectListItem { Value = "0", Text = "--Select--" });
            ViewBag.GrievanceSubCat = GrievanceSubCategoryList;            
            return Json(GrievanceSubCategoryList);
        }
        private bool IsPdfFile(eNiwarn.Domain.Entities.Grievance.Grievance filePath)
        {
            try
            {
                if (filePath.ExternalFile.FileName != "" && filePath.ExternalFile.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.ExternalFile.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.ExternalFile.OpenReadStream());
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
        #endregion

    }
}
