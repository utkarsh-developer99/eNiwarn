using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class UserHelpController : InternalBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly ICommonReposotory _commonReposotory;

        public UserHelpController(IUnitOfWork unitOfWork, IConfiguration configuration, IPpUnitOfWork ppUnitOfWork, ICommonReposotory commonReposotory)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _commonReposotory = commonReposotory;
        }
        #region internal
        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> GetUserHelpInternal(string status)
        {
            List<UserHelpDesk> ListOfData = new List<UserHelpDesk>();
            try
            {
				ViewBag.PageView = status;
                var data = HttpContext.Session.GetString("SessionInternalUser");
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var inboxResult = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("INT_INBOX", UserId.ToString());
                var outResult = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("INT_OUTBOX", UserId.ToString());
                var resolvedResult = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("INT_Resolved", UserId.ToString());

                ViewData["INT_INBOXCount"] = inboxResult.Item1.Count();
                ViewData["INT_OUTBOXCount"] = outResult.Item1.Count();
                ViewData["INT_Resolved"] = resolvedResult.Item1.Count();
                if (status == "INT_INBOX")
                {
                    ListOfData = inboxResult.Item1;

                }
                else if (status == "INT_OUTBOX")
                {
                    ListOfData = outResult.Item1;
                }
                else if (status == "INT_Resolved")
                {
                    ListOfData = resolvedResult.Item1;
                }
                else
                {
                    ListOfData = inboxResult.Item1;
                }
                ListOfData.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ListOfData.Where(x => x.ApplicationCode != null).ToList().ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.ApplicationCode.ToString()));
                return View(ListOfData);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = $"Error: {ex.Message}";
                return View(new List<UserHelpDesk>());
            }
        }

        public async Task<IActionResult> InternalAddReply(int id, int UserId, int CategoryId)
        {
            try
            {
                //var userdetail = await _unitOfWork.userHelpDesk.GetFilePathsAndRemarks(id);
                var userdetail = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(id, UserId, "INT_INBOX", CategoryId);

                var data = await _unitOfWork.userHelpDesk.GetCommonAction("Internal_ACTION");
                ViewBag.Actioncommn = data.Item1;
                userdetail.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (userdetail.Item2 == 1)
                {
                    TempData["Return_Sucess"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
                else
                {
                    TempData["Return_Error"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = $"Error: {ex.Message}";
                return View(new List<UserHelpDesk>());
            }

        }

        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> ViewInternalIssuedetail(int Id, string Query, int CategoryId)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                //var decryptedCode = long.Parse(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                //var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsInternal(UserId, decryptedCode); 
                var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(Id, UserId, Query, CategoryId);
                result.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 != 0)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnSuccess"] = result.Item3;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["Return_Error"] = result.Item3;
                    return View(new List<UserHelpDesk>());

                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(new List<UserHelpDesk>());
            }
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> InsertInternalAction(int Id, string NICRemarks, int ActionId, IFormFile Attachment, long ApplicationCode)
        {
            string internalfilePath = null;
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (Attachment != null)
                {
                    //PDF 
                    var DataFU = await Models.CheckFile.UploadFileForHelpDesk(ApplicationCode.ToString(), Models.FilePrefixName.Help_Deak_DATA_PDF, Attachment, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        internalfilePath = DataFU.Item3;
                        await _unitOfWork.userHelpDesk.UpdateAttachment(Id, internalfilePath);
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                        return RedirectToAction("GetUserHelpInternal");
                    }
                }

                UserHelpDesk userHelpDesk = new UserHelpDesk
                {
                    Id = Id,
                    Remark = NICRemarks,
                    ResponseDate = DateTime.Now,
                    CreatedBy = UserId,
                    FilePath = internalfilePath,
                    ActionId = ActionId,
                    ApplicationCode = ApplicationCode
                };
                var result = await _unitOfWork.userHelpDesk.submitreplyToNIC(userHelpDesk, "SendByInternal");

                if (result.Item1 == 1)
                {
                    TempData["Return_Sucess"] = result.Item2;
                    return RedirectToAction("GetUserHelpInternal");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error occurred: " + ex.Message;
            }

            return RedirectToAction("GetUserHelpInternal");
        }



        [Microsoft.AspNetCore.Mvc.HttpGet]
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetAllFeedbacks(DateTime? FromDate, DateTime? ToDate)
        {
            try
            {
                var result = await _unitOfWork.userHelpDesk.GetAllFeedback(FromDate, ToDate);
                if (result.Item2 != 0)
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "No data found.";
                    return View(new List<UserFeedback>());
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
                TempData["ReturnMessage"] = $"Error: {ex.Message}";
                return View(new List<UserFeedback>());
            }
        }

        #endregion

        #region InternalNIC

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> InsertReplytoNIC(int Id, string Remark, int ActionId, IFormFile Attachment)
        {
            try
            {
                int UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string driveLocation = appSettings.Value.DriveLocation;
                string uploadPath = Path.Combine(driveLocation, "HelpDesk", Id.ToString(), DateTime.Now.Year.ToString());

                string filePath = null;


                if (Attachment != null)
                {
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(Attachment.FileName)}";
                    filePath = Path.Combine(uploadPath, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await Attachment.CopyToAsync(fileStream);
                    }
                }


                UserHelpDesk userHelpDesk = new UserHelpDesk
                {
                    Id = Id,
                    Remark = Remark,
                    ResponseDate = DateTime.Now,
                    CreatedBy = UserId,
                    FilePath = filePath,
                    ActionId = ActionId
                };
                var result = await _unitOfWork.userHelpDesk.submitreplyToNIC(userHelpDesk, "SendNicToPP");

                if (result.Item1 == 1)
                {
                    TempData["Return_Success"] = result.Item2;
                }
                else
                {
                    TempData["Return_Error"] = "Failed to submit reply.";
                }

                return RedirectToAction("GetUserHelpNic", "UserHelp");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message}";
                return RedirectToAction("GetUserHelpNic", "UserHelp");
            }
        }


        public async Task<IActionResult> ViewUserdetailNIC(int id)
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.GetFilePathsAndRemarks(id);
                userdetail.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (userdetail.Item2 == 1)
                {
                    TempData["Return_Sucess"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
                else
                {
                    TempData["Return_Error"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = $"Error: {ex.Message}";
                return View(new List<UserHelpDesk>());
            }

        }
        #endregion

        [Microsoft.AspNetCore.Mvc.HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDFJPEG(IFormFile fileName)
        {
            try
            {
                bool IsValidFile = Models.CheckFile.IsPdfFile(fileName.FileName, fileName) ||
                                   Models.CheckFile.IsJpegFile(fileName.FileName, fileName);

                if (IsValidFile)
                {
                    if (fileName.Length <= 1 * 1024 * 1024) // ✅ Corrected: check actual file size
                    {
                        return Json(new { result = "true", mesg = "File uploaded successfully" });
                    }
                    else
                    {
                        return Json(new { result = "false", mesg = "File size should be less than or equal to 1MB" });
                    }
                }
                else
                {
                    return Json(new { result = "false", mesg = "Only PDF, JPG, and JPEG files are allowed." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", mesg = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> InternalUserQueryCreate(long appCode)
        {
            HttpContext.Session.SetString("ProjectAppCode", appCode.ToString());
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            var datas = await _unitOfWork.userHelpDesk.GetIssueApplication("InternalApplicationList", UserId);
            var data = await _unitOfWork.CommonRepository.GetAllIssueCategoryForInternal();
            ViewBag.AllIssueCategoryType = data.ToList();
            ViewBag.IssueList = datas.Item1;

            if (appCode != 0)
            {
                var data1 = await _unitOfWork.userHelpDesk.GetHelpDetailsByApp(appCode, "HelpDeskBy_AppCode");
                ViewData["AppBasicDetails"] = data1;
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> InternalUserQueryCreate(UserHelpDesk userHelpDesk, int id, IFormFile Attachment, string ApplicationCode)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                userHelpDesk.CreatedBy = UserId;
                var result = await _unitOfWork.userHelpDesk.IssueCreate(userHelpDesk, ApplicationCode, "InternalInsert_Issue");

                if (result.Item2 == 1)
                {
                    id = result.Item4;
                    var userlist = result.Item1;
                    int detailid = result.Item5;
                    var touseremail = result.Item6;
                    var ticketid = result.Item7;

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    if (Attachment != null)
                    {
                        //PDF  
                        var DataFU = await Models.CheckFile.UploadFileForHelpDesk(userHelpDesk.ApplicationCode.ToString(), Models.FilePrefixName.Help_Deak_DATA_PDF, userHelpDesk.Attachment, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            userHelpDesk.FilePath = DataFU.Item3;
                            await _unitOfWork.userHelpDesk.UpdateAttachment(detailid, userHelpDesk.FilePath);
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                            return RedirectToAction("GetUserHelpInternal");
                        }
                    }
                    await SendMail(userlist, touseremail, ticketid);
                    TempData["Return_Success"] = result.Item3;
                    return RedirectToAction("GetUserHelpInternal", "UserHelp", new { status = "INT_OUTBOX" });

                }
                else
                {
                    TempData["Return_Warning"] = result.Item3;
                    return RedirectToAction("GetUserHelpInternal");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"An error occurred: {ex.Message} {(ex.InnerException != null ? ex.InnerException.Message : string.Empty)}";
                return View(new List<UserHelpDesk>());
            }
        }
        private async Task<bool> SendMail(IEnumerable<UserHelpDesk> userlist, string touseremail, string ticketid)
        {
            try
            {
                string hyperlink = "https://cgwa-bhuneer.mowr.gov.in/";

                MailLogs objLog = new MailLogs();


                if (userlist != null)
                {
                    var createdT = userlist.FirstOrDefault();

                    string body = $@"
										<p>Dear {createdT.EmailID},</p>
										<p>Your issue has been submitted successfully to {touseremail}. Your ticket number is <strong>{ticketid}</strong>.</p>
										<p>Please use this ticket number for any further communication regarding this issue.</p>
										<p>For details, please login {hyperlink} .</p>
										<p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
										<p>Regards,</p>
										<p>CGWA Team</p> 
									";

                    objLog.Subject = "Issue Generated";
                    objLog.ToUser = createdT.EmailID;
                    objLog.TemplateBody = body;
                    await _unitOfWork.mailLogRepository.SendEmail(objLog);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.Message;
                return false;
            }
        }


		[HttpGet]
		public async Task<IActionResult> AllIssuesTracker(string status = "TOTAL_TICKET", string ToUserId = null, string IssueName = null, string ComplaintType = null, string IssueTicketId = null)
		{
            try
            {
				ViewBag.ToUserId = ToUserId ?? "";
				ViewBag.IssueName = IssueName;
				ViewBag.ComplaintType = ComplaintType;
				ViewBag.TicketNo = IssueTicketId;

				var categoryList = await _unitOfWork.CommonRepository.SearchCategoryType();
				ViewBag.SearchCategoryType = categoryList.ToList();

				var userName = await _unitOfWork.CommonRepository.HelpDeskUser("HelpDeskUser");
				ViewBag.SearchUserName = userName.ToList();

				ViewBag.PageView = status;

				// FILTER 
				var filter = new UserHelpDesk
				{
					IssueName = IssueName,
					ToUserId = ToUserId,
					ComplaintType = ComplaintType,
					IssueTicketId = IssueTicketId
				};

				//all ticket
				var openTicket = await _commonReposotory.GetAllIssueTracker("OPEN_TICKET", filter);
				var closeTicket = await _commonReposotory.GetAllIssueTracker("CLOSE_TICKET", filter);
				var totalTicket = await _commonReposotory.GetAllIssueTracker("TOTAL_TICKET", filter);

				ViewData["openTicket"] = openTicket.Item1.Count;
				ViewData["closeTicket"] = closeTicket.Item1.Count;
				ViewData["totalTicket"] = totalTicket.Item1.Count;

				//RESULT to show based on tab clicked
				var userData = status switch
                {
					"OPEN_TICKET" => openTicket.Item1,
					"CLOSE_TICKET" => closeTicket.Item1,
					_ => totalTicket.Item1
				};
				foreach (var x in userData)
                {
					if (!string.IsNullOrEmpty(x.FilePath))
						x.FilePath = Models.CheckFile.Encrypt(x.FilePath);

					if (!string.IsNullOrEmpty((x.ApplicationCode).ToString()))
						x.DecodeId = _unitOfWork.customIDataProtection.Decode((x.ApplicationCode).ToString());
                }

                return View(userData);
            }
            catch (Exception ex)
            {
				TempData["ReturnMessage"] = "Error: " + ex.Message;
                return View(new List<UserHelpDesk>());
            }
        }

    }
}
