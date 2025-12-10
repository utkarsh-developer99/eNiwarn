using eNiwarn.Controllers;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.Grievance;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;
//using System.Web.Mvc;
//using System.Web.Mvc;
namespace eNiwarn.Areas.External.Controllers
{
    [Authorize(Roles = "PPUser")]
    public class PPGrievanceController : BaseController
    {

        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfWork _unitOfWork;
        public PPGrievanceController(IPpUnitOfWork ppUnitOfWork, IUnitOfWork unitOfWork)
        {

            _ppUnitOfWork = ppUnitOfWork;
            _unitOfWork = unitOfWork;

        }

        #region Get Methods   

        public async Task<IActionResult> ResponseDetails(string GrievRefNumber)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            var data = await _ppUnitOfWork.grievanceResponse.GetClosedGrievance(GrievRefNumber);

            var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(GrievRefNumber);
            if (data.Item1.InternalFileName != "")
                data.Item1.EncryptedFilePath = Models.CheckFile.Encrypt(Path.Combine(folderpath, data.Item1.InternalFileName));

            if (data2.Item1.InternalFileName != "")
                ViewBag.FileData = Models.CheckFile.Encrypt(Path.Combine(folderpath, data2.Item1.InternalFileName));
            ViewBag.Grievance = data2.Item1;
            return View(data.Item1);
        }
        public async Task<IActionResult> ExportToExcel(string FilterType)
        {
            List<Grievance> list_Grievance = null;
            var GrievanceList = await _ppUnitOfWork.grievance.GetListForToUserID(ToUserID:Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
            if (FilterType == "" || FilterType == null || FilterType == "Drafts")
            {
                list_Grievance = GrievanceList.Item1.Where(x => x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined).ToList();
            }
            else
            {
                list_Grievance = GrievanceList.Item1.Where(x => x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.Submitted).ToList();
            }

            var columnMappings = new Dictionary<string, string>
            {
                { "GrievanceRefNumber", "Grievance ID" },
                { "GrievanceCatName", "Category" },
                { "GrievanceSubCatName", "Sub Category" },
                { "Status", "Status" },
                { "CreatedOn", "Submitted On" }


            };

            var content = ExcelExportHelper.ExportToExcel<Grievance>(list_Grievance, columnMappings);

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Grievances.xlsx");
        }

        public async Task<IActionResult> GrievanceDetail(string GrievRefNumber = "", string FileData = "")
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var data = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(GrievRefNumber);
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            string filePath1 = Path.Combine(folderpath, data.Item1.InternalFileName);
            ViewBag.FileData = Models.CheckFile.Encrypt(filePath1);
            return View(data.Item1);

        }

        public async Task<IActionResult> grievanceBasicDetails(string str_GrievanceRefNumber)
        {

            try
            {
                TempData["GrievanceRefNumber"] = str_GrievanceRefNumber;
                bool isChecked = Convert.ToBoolean(TempData["chkAppNumberGene"]);
                ModelState.Clear();
                var data = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(str_GrievanceRefNumber);
                await LoadDropDown(data.Item1);

                return View("AddGrievance", data.Item1);

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> Track(string GrievanceRefNumber)
        {

            try
            {
                var data = await _ppUnitOfWork.grievanceAction.GetTrack(GrievanceRefNumber);

                return View(data.Item1);

            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> Dashboard(string FilterType)
        {

            try
            {
                var GrievanceList = await _ppUnitOfWork.grievance.GetListForToUserID(ToUserID: Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
                ViewBag.Drafts = GrievanceList.Item1.Where(x => x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined).Count();
                ViewBag.Submitted = GrievanceList.Item1.Where(x => x.Status != Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined).Count();
                if (FilterType == "" || FilterType == null || FilterType == "Drafts")
                {
                    ViewBag.TypeValue = "Drafts";
                    ViewBag.GrievanceList = GrievanceList.Item1.Where(x => x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined);
                }
                else if (FilterType == "Submitted")
                {
                    ViewBag.TypeValue = "Submitted";
                    ViewBag.GrievanceList = GrievanceList.Item1.Where(x => x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.Submitted || x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.Closed || x.Status == Domain.Entities.Common.EnumComman.GrievanceStatus.Inprocess);
                }
                else if (FilterType == "Appealed")
                    ViewBag.TypeValue = "Appealed";
                // TempData["a"] = ViewBag.GrievanceList;
                return View("GrievanceDashboard");

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> grievanceUpdatedBasicDetails(string str_GrievanceRefNumber)
        {

            try
            {
                ModelState.Clear();
                TempData["GrievanceRefNumber"] = str_GrievanceRefNumber;
                var data = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(str_GrievanceRefNumber);
                await LoadCatDropDown(data.Item1);


                return View("UpdateGrievance", data.Item1);


            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> GetAppAndUserDetails(int applicationCode)
        {
            var appDetails = await _unitOfWork.ApplicationBasicDetails.PopulateApplicationBasicDetails(applicationCode);
            // int h = appDetails.Item1.states.StateCode;
            var data2 = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data2);


            if (appDetails.Item1 == null || SessionUser == null)
                return Json(new { success = false });
            TempData["UserName"] = SessionUser.FirstName + " " + SessionUser.LastName;

            //return RedirectToAction("grievanceBasicDetails", "PPGrievance",new { Areas="External"});
            return Json(new
            {
                success = true,
                application = new
                {
                    appDetails.Item1.states.StateCode,
                    appDetails.Item1.districts.DistrictCode,
                    appDetails.Item1.subDistrictBlocks.BlockCode
                },
                user = new
                {
                    UserName = SessionUser.FirstName + " " + SessionUser.LastName,
                    UserEmail = SessionUser.Email,
                    UserMobile = SessionUser.Mobile
                }
            });


        }
        #endregion

        #region Post Methods
        [HttpPost]
        public async Task<IActionResult> AddUpdateGrievance(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance, bool chkAppNumberGene, IFormCollection form)
        {

            try
            {


                TempData["chkAppNumberGene"] = chkAppNumberGene;

                obj_Grievance.CreatedBy = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var result = (obj_Grievance.GrievanceRefNumber != null && obj_Grievance.GrievanceRefNumber != "") ? await _ppUnitOfWork.grievance.Update(obj_Grievance, "UPDATE_BASIC_DATA") : await _ppUnitOfWork.grievance.Add(obj_Grievance);
                if (result.Item1 != 0)
                {
                    string strA_GrievanceRefNumber = "";
                    if (obj_Grievance.GrievanceRefNumber != "" && obj_Grievance.GrievanceRefNumber != null)
                        strA_GrievanceRefNumber = obj_Grievance.GrievanceRefNumber;
                    else
                        strA_GrievanceRefNumber = result.Item2;
                    string hiddenVal = Request.Form["saveAsDraftFlag"];
                    bool isFlagSet = string.Equals(hiddenVal, "true", StringComparison.OrdinalIgnoreCase);
                    string action = form["action"];
                    if (action == "Save")
                    {
                        return RedirectToAction("grievanceBasicDetails", "PPGrievance", new { Area = "External", str_GrievanceRefNumber = strA_GrievanceRefNumber });
                    }

                    else
                    {
                        return RedirectToAction("grievanceUpdatedBasicDetails", "PPGrievance", new { Area = "External", str_GrievanceRefNumber = strA_GrievanceRefNumber });
                    }
                }
                else
                    return View();

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while submitting the grievance." });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCatGrievance([Bind(include: new string[] { "GrievanceCatCode", "GrievanceSubCatCode", "GrievanceDetails" })] eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance, bool chkAppNumberGene, IFormCollection form)
        {

            try
            {

                if (ModelState.IsValid)
                {
                    TempData["chkAppNumberGene"] = chkAppNumberGene;
                    obj_Grievance.CreatedBy = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var result = await _ppUnitOfWork.grievance.Update(obj_Grievance, "UPDATE_CAT_DATA");
                    if (result.Item1 != 0)
                    {
                        //  string hiddenVal = Request.Form["saveAsDraftFlag"];
                        // bool isFlagSet = string.Equals(hiddenVal, "true", StringComparison.OrdinalIgnoreCase);
                        string action = form["action"];
                        if (action == "SaveAsDraft")
                        {
                            return RedirectToAction("grievanceUpdatedBasicDetails", "PPGrievance", new { Area = "External", str_GrievanceRefNumber = obj_Grievance.GrievanceRefNumber });
                        }
                        else
                        {
                            return RedirectToAction("grievanceUpdatedBasicDetails", "PPGrievance", new { Area = "External", str_GrievanceRefNumber = result.Item2 });
                        }
                    }
                    else
                        return View();
                }
                else
                    return View();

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

                obj_Grievance.CreatedBy = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var result = await _ppUnitOfWork.grievance.Submit(obj_Grievance);
                if (result.Item1 != 0)
                {
                    return Json(new { success = true, message = "Grievance has been submitted successfully." + "Grievance Reference Number is-" + obj_Grievance.GrievanceRefNumber, redirectUrl = Url.Action("Dashboard", "PPGrievance", new { area = "External" }, Request.Scheme) });
                }
                else
                    return Json(new { success = false, message = "Grievance has not benn submitted successfully." });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while submitting the grievance." });
            }
        }
        #endregion

        #region Attachment
        public async Task<IActionResult> GetUploadedFiles(string grievanceRefNumber)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var attachment = await _ppUnitOfWork.grievance.GetAttachmentByRef(grievanceRefNumber);
            if (attachment.Item1.InternalFileName == "") return NotFound();

            string path = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment", attachment.Item1.InternalFileName);
            string encryptedPath = Models.CheckFile.Encrypt(path);
            return Json(encryptedPath);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]

        public IActionResult AppAttachment(eNiwarn.Domain.Entities.Grievance.Grievance attachment)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            string filename;
            string filePath;
            string encryptedPath;
            if (Utility.IsPdfFile(attachment.ExternalFile) == true)
            {
                if (attachment.ExternalFile.FileName != "" && attachment.ExternalFile.FileName != null && attachment.ExternalFile.Length > 0)
                {

                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    filename = Regex.Replace(attachment.GrievanceRefNumber, "[^a-zA-Z0-9]", "");
                    attachment.InternalFileName = filename;
                    filePath = Path.Combine(folderpath, filename);
                    encryptedPath = Models.CheckFile.Encrypt(filePath);
                    if (System.IO.File.Exists(filePath))
                    {

                        System.IO.File.Delete(filePath);
                    }
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        attachment.ExternalFile.CopyTo(stream);
                    }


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
            if (System.IO.File.Exists(fileName))
            {
                return PhysicalFile(fileName, "application/pdf", externalFileName);
            }

            return NotFound();
        }
        #endregion

        #region Private


        private async Task LoadDropDown(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            var AppNoList = await _ppUnitOfWork.applicationBasicDetails.GetApplicationNumberListByUserID(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
            ViewBag.AllApplicationNumber = new SelectList(AppNoList.Item1, "ApplicationCode", "ApplicationNumber");
            await GetAllState();
            await GetAllDistrict(obj_Grievance.StateCode, "GWRE");
            await GetAllSubDistrictBlocks(obj_Grievance.StateCode, obj_Grievance.DistrictCode);
        }
        private async Task LoadCatDropDown(eNiwarn.Domain.Entities.Grievance.Grievance obj_Grievance)
        {

            await GetAllCat();
            await GetAllSubCat(obj_Grievance.GrievanceCatCode);
        }
        private async Task GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("Full");
            ViewBag.State = data;
            ViewBag.Districts = null;
            ViewBag.SubDistricts = null;

        }
        public async Task<IActionResult> GetAllDistrict(int? stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts(Convert.ToInt32(stateCode), Query);
            // var distList = data.Select(district => new { district.DistrictCode, district.DistrictName }).ToList();
            var distList = data.Select(district => new SelectListItem
            {
                Value = district.DistrictCode.ToString(),
                Text = district.DistrictName
            }).ToList();

            // Add the default "--Select--" option

            //distList.Insert(0, new SelectListItem { Value = "0", Text = "--Select--" });
            ViewBag.Districts = distList;
            ViewBag.SubDistricts = null;
            return Json(distList);
        }
        public async Task<IActionResult> GetAllCat()
        {
            var data = await _unitOfWork.CommonRepository.GetAllGrievanceCat("All");
            var grievanceCatList = data.Select(grievanceCat => new SelectListItem
            {
                Value = grievanceCat.GrievanceCatCode.ToString(),
                Text = grievanceCat.GrievanceCatDesc
            }).ToList();
            ViewBag.GrievanceCat = grievanceCatList;
            return Json(grievanceCatList);
        }
        public async Task<IActionResult> GetAllSubCat(int catCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllGrievanceSubCat(catCode);
            var grievanceCatList = data.Select(grievanceSubCat => new SelectListItem
            {
                Value = grievanceSubCat.GrievanceSubCatCode.ToString(),
                Text = grievanceSubCat.GrievanceSubCatDesc
            }).ToList();
            ViewBag.GrievanceSubCat = grievanceCatList;
            return Json(grievanceCatList);
        }
        public async Task<IActionResult> GetAllSubDistrictBlocks(int? stateCode, int? DistrictCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks(Convert.ToInt32(stateCode), Convert.ToInt32(DistrictCode));

            var subdistList = data.Select(district => new SelectListItem
            {
                Value = district.BlockCode.ToString(),
                Text = district.BlockName
            }).ToList();

            ViewBag.SubDistricts = subdistList;
            return Json(subdistList);
        }
        #endregion

    }
}
