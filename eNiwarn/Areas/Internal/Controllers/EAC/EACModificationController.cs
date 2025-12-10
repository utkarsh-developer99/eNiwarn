using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace eNiwarn.Areas.Internal.Controllers.EAC
{
    public class EACModificationController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IAdminUnitOfWork _AdunitOfWork;

        public EACModificationController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IMovementHistroyReport movementHistroyReport, IConfiguration configuration, IAdminUnitOfWork adunitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _configuration = configuration;
            _AdunitOfWork = adunitOfWork;
        }

        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            return Json(data);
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


        #region MODIFY EAC BY EVALUATION OFFICER (ANKUR 18-07-2025)
        public async Task<IActionResult> Index()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
               // ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Form(UserId, 0, "POST_EAC");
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
        public async Task<IActionResult> Modify_EAC_Details(int ApplicationCode, int Geology_EO)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Form(UserId, 0, "POST_EAC");
                var Data1 = await _internal.EACNew.sp_IN_Modify_EAC_DetailsForm(ApplicationCode, "POST_EAC_DETAILS");

                if (Data1.Item1.FilePath != "")
                {
                    Data1.Item1.FilePath = Models.CheckFile.Encrypt(Data1.Item1.FilePath);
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

                ViewBag.ForcedEACDetails = Data1.Item1;

                if (Geology_EO != 0)
                {
                    ViewBag.ShowModal = true;
                }
                else
                {
                    TempData["Return_Info"] = "Please set Geology from Inbox";
                }

                return View("Index", Data); // Replace "MainView" with your actual view name
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Modify_EAC(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                applicationBasicDetails.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                Attachments attachment = new Attachments();
                foreach (var file in Request.Form.Files)
                {
                    if (file.Length > 0)
                    {
                        var workingDirectory = Environment.CurrentDirectory;
                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, applicationBasicDetails.StateCode.ToString(), DateTime.Now.Year.ToString(), applicationBasicDetails.ApplicationCode.ToString(), "attachment");
                        string filename;
                        string newPath1;
                        string newPath;
                        string filePath1;
                        string encryptedPath;
                        string FileExtensionName1;

                        // Optionally map files by name
                        switch (file.Name)
                        {
                            case "FileName":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = applicationBasicDetails.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "EACModifyAttachment" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + applicationBasicDetails.StateCode + "/" + DateTime.Now.Year + "/" + applicationBasicDetails.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;


                                attachment.ApplicationCode = applicationBasicDetails.ApplicationCode;
                                attachment.uploadFile.FileType = "EAC_MODIFY_ATTACHMENT";
                                attachment.isActive = true;
                                attachment.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                applicationBasicDetails.FilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;
                        }
                    }
                }

                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Update(applicationBasicDetails, "FORCED_EAC_UPDATE");
                //var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Data.Item2;
                //if (ReturnValue != 0)
                //{
                //    ViewData["ReturnValue"] = ReturnValue;
                //    ViewData["ReturnMessage"] = ReturnMessage;
                //    HttpContext.Session.SetInt32("ReturnValue", 0);
                //    HttpContext.Session.SetString("ReturnMessage", "");
                //}

                if (ReturnValue == 0)
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                else
                {
                    TempData["Return_Success"] = Data.Item3;
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        #endregion

        #region MODIFY EAC BY HOD OFFICER (ANKUR 21-07-2025)
        public async Task<IActionResult> EAC_Modification()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Modification_ListForm(0, UserId, "EAC_MODIFICATION_APPROVAL_LIST");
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
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Modification_ListForm(0, UserId, "EAC_MODIFICATION_APPROVAL_LIST");
                var Data1 = await _internal.EACNew.sp_IN_EAC_Modification_DetailsForm(ApplicationCode, UserId, "EAC_MODIFICATION_DETAILS");

                if (Data1.Item1.FilePath != "")
                {
                    Data1.Item1.FilePath = Models.CheckFile.Encrypt(Data1.Item1.FilePath);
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

                ViewBag.ForcedEACDetails = Data1.Item1;

                if (Data1.Item2 == 1)
                {
                    ViewBag.ShowModal = true;
                }

                return View("EAC_Modification", Data); // Replace "MainView" with your actual view name
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public IActionResult ViewFile(string fileName)
        {
            fileName = Models.CheckFile.Decrypt(fileName);

            if (System.IO.File.Exists(fileName))
            {
                // Use content type for PDF
                return PhysicalFile(fileName, "application/pdf");
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> EAC_Modification_Details(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                applicationBasicDetails.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                var Data = await _internal.EACNew.sp_IN_EAC_Modification_Update(applicationBasicDetails, "FORCED_EAC_MODIFICATION_UPDATE");
                Int32 ReturnValue = Data.Item2;
                if (ReturnValue == 0)
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                else
                {
                    TempData["Return_Success"] = Data.Item3;
                }

                return RedirectToAction("EAC_Modification");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        #endregion

        #region MODIFY EAC BY EAC OFFICER
        public async Task<IActionResult> IndexForEAC()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Form(UserId, 0, "GET_MODIFY_EAC_LIST");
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
        #endregion

        #region EAC COUNT BY EVALUATION OFFICER (ANKUR 22-07-2025)

        public async Task<IActionResult> EAC_Count()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Count_Form(0, UserId, "EAC_COUNT_LIST");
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
        public async Task<IActionResult> Modify_EAC_Count_Details(int ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Count_Form(0, UserId, "EAC_COUNT_LIST");
                var Data1 = await _internal.EACNew.sp_IN_EAC_Count_DetailsForm(ApplicationCode, "EAC_COUNT_DETAIL");

                if (Data1.Item1.FilePath != "" || Data1.Item1.FilePath != null)
                {
                    Data1.Item1.FilePath = Models.CheckFile.Encrypt(Data1.Item1.FilePath);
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

                ViewBag.EAC_CountDetails = Data1.Item1;

                ViewBag.ShowModal = true;

                return View("EAC_Count", Data); // Replace "MainView" with your actual view name
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Modify_EAC_Count(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                applicationBasicDetails.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                Attachments attachment = new Attachments();
                foreach (var file in Request.Form.Files)
                {
                    if (file.Length > 0)
                    {
                        var workingDirectory = Environment.CurrentDirectory;
                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, applicationBasicDetails.StateCode.ToString(), DateTime.Now.Year.ToString(), applicationBasicDetails.ApplicationCode.ToString(), "attachment");
                        string filename;
                        string newPath1;
                        string newPath;
                        string filePath1;
                        string encryptedPath;
                        string FileExtensionName1;

                        // Optionally map files by name
                        switch (file.Name)
                        {
                            case "FileName":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = applicationBasicDetails.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "EACModifyAttachment" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + applicationBasicDetails.StateCode + "/" + DateTime.Now.Year + "/" + applicationBasicDetails.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;


                                attachment.ApplicationCode = applicationBasicDetails.ApplicationCode;
                                attachment.uploadFile.FileType = "EAC_COUNT_ATTACHMENT";
                                attachment.isActive = true;
                                attachment.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                applicationBasicDetails.FilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;
                        }
                    }
                }

                var Data = await _internal.EACNew.sp_IN_Modify_EAC_Count_Update(applicationBasicDetails, "EAC_COUNT_UPDATE");
                //var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Data.Item2;
                //if (ReturnValue != 0)
                //{
                //    ViewData["ReturnValue"] = ReturnValue;
                //    ViewData["ReturnMessage"] = ReturnMessage;
                //    HttpContext.Session.SetInt32("ReturnValue", 0);
                //    HttpContext.Session.SetString("ReturnMessage", "");
                //}

                if (ReturnValue == 0)
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                else
                {
                    TempData["Return_Success"] = Data.Item3;
                }

                return RedirectToAction("EAC_Count");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        #endregion

        #region MODIFY EAC COUNT BY HOD OFFICER (ANKUR 22-07-2025)

        public async Task<IActionResult> EAC_Count_Modification()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Count_Form(0, UserId, "EAC_COUNT_APPROVAL_LIST");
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
        public async Task<IActionResult> EAC_Count_Modification_Details(int ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Data = await _internal.EACNew.sp_IN_EAC_Count_Form(0, UserId, "EAC_COUNT_LIST");
                var Data1 = await _internal.EACNew.sp_IN_EAC_Count_DetailsForm(ApplicationCode, "EAC_COUNT_DETAIL");

                if (Data1.Item1.FilePath != "" || Data1.Item1.FilePath != null)
                {
                    Data1.Item1.FilePath = Models.CheckFile.Encrypt(Data1.Item1.FilePath);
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

                ViewBag.EAC_CountDetails = Data1.Item1;

                ViewBag.ShowModal = true;

                return View("EAC_Count_Modification", Data); // Replace "MainView" with your actual view name
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> EAC_Count_Modification_Details(ApplicationBasicDetails applicationBasicDetails)
        {
            try
            {
                await GetAllAppTypeName();
                //ValidateUser();
                applicationBasicDetails.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                var Data = await _internal.EACNew.sp_IN_EAC_Modification_Update(applicationBasicDetails, "EAC_COUNT_MODIFICATION_UPDATE");
                Int32 ReturnValue = Data.Item2;
                if (ReturnValue == 0)
                {
                    TempData["Return_Error"] = Data.Item3;
                }
                else
                {
                    TempData["Return_Success"] = Data.Item3;
                }

                return RedirectToAction("EAC_Count_Modification");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }



















        #endregion

    }
}



