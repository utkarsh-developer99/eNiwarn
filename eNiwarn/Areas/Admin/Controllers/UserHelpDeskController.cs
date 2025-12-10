using System.Drawing.Drawing2D;
using System.Web.Mvc;
using System.Web.WebPages;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using HttpGetAttribute = System.Web.Mvc.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;


namespace eNiwarn.Areas.Admin.Controllers
{
    public class UserHelpDeskController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonReposotory _commonReposotory;
        private readonly IWebHostEnvironment _env;

        public UserHelpDeskController(IUnitOfWork unitOfWork, IConfiguration configuration, ICommonReposotory commonReposotory,IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _commonReposotory = commonReposotory;
            _env = env;
        }
        public async Task<IActionResult> GetUserHelpNic(string status)
        {
            List<UserHelpDesk> userData = new List<UserHelpDesk>();
            ViewBag.PageView = status;
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);//NIC_Resolved

                var inboxdata = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("NIC_INBOX", SessionUser.UserID.ToString());
                var outboxdata = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("NIC_OUTBOX", SessionUser.UserID.ToString());
                var resolvedata = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("NIC_Resolved", SessionUser.UserID.ToString());

                if (inboxdata.Item2 != 1 && outboxdata.Item2 != 1)
                {
                    TempData["Return_Warning"] = inboxdata.Item3 ?? outboxdata.Item3;
                    return View(new List<UserHelpDesk>());
                }

                ViewData["IssuePending"] = inboxdata.Item1.Count();
                ViewData["IssueResolved"] = outboxdata.Item1.Count();
                ViewData["NIC_Resolved"] = resolvedata.Item1.Count();

                if (status == "NIC_INBOX")
                {
                    userData = inboxdata.Item1;
                }
                else if (status == "NIC_OUTBOX")
                {
                    userData = outboxdata.Item1;
                }
                else if (status == "NIC_Resolved")
                {
                    userData = resolvedata.Item1;
                }
                else
                {
                    userData = inboxdata.Item1;
                }

                userData.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));

                userData.Where(x => x.ApplicationCode != null).ToList().ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.ApplicationCode.ToString()));
                return View(userData);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = $"Error: {ex.Message}";
                return View(new List<UserHelpDesk>());
            }
        }


        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> ViewUserdetailNIC(int Id, string Query, int CategoryId)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                //var decryptedCode = long.Parse(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(Id, (int)SessionUser.UserID, Query, CategoryId);
                result.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 != 0)
                {
                    TempData["ReturnValue"] = result.Item2;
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

        public async Task<IActionResult> ProcessByNIc(int id, int UserId, int FromUserType, int actionId, int CategoryId)
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(id, UserId, "INT_INBOX", CategoryId);
                if ((FromUserType == 2 && actionId == 2))
                {
                    var data = await _unitOfWork.userHelpDesk.GetCommonAction("NICInternal_ACTION");
                    ViewBag.Actioncommn = data.Item1;
                }
                else
                {
                    var data = await _unitOfWork.userHelpDesk.GetCommonAction("NIC_ACTION");
                    ViewBag.Actioncommn = data.Item1;
                }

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


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> InsertReplytoNIC(int Id, string NICRemarks, int ActionId, IFormFile Attachment, long ApplicationCode)
        {
            string nicfilePath = null;
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (Attachment != null)
                {
                    //PDF 
                    var DataFU = await Models.CheckFile.UploadFileForHelpDesk(ApplicationCode.ToString(), Models.FilePrefixName.Help_Deak_DATA_PDF, Attachment, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        nicfilePath = DataFU.Item3;
                        await _unitOfWork.userHelpDesk.UpdateAttachment(Id, nicfilePath);
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                        return RedirectToAction("GetUserHelpNic", "UserHelpDesk");
                    }
                }

                UserHelpDesk userHelpDesk = new UserHelpDesk
                {
                    Id = Id,
                    Remark = NICRemarks,
                    ResponseDate = DateTime.Now,
                    CreatedBy = Convert.ToInt32(SessionUser.UserID),
                    FilePath = nicfilePath,
                    ActionId = ActionId,
                    ApplicationCode = ApplicationCode
                };

                var result = await _unitOfWork.userHelpDesk.submitreplyToNIC(userHelpDesk, "SendByNIC");

                if (result.Item1 == 1)
                {
                    TempData["ReturnSucess"] = result.Item2;
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                }

                return RedirectToAction("GetUserHelpNic", "UserHelpDesk");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message}";
                return RedirectToAction("GetUserHelpNic", "UserHelpDesk");
            }
        }

        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> GetAction()
        {
            var data = await _unitOfWork.userHelpDesk.GetCommonAction("NIC_ACTION");
            ViewBag.Actioncommn = data.Item1;
            return Json(data);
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
                    if (fileName.Length <= 1 * 1024 * 1024)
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
        public async Task<IActionResult> AdminAllIssuesTracker(string status = "TOTAL_TICKET", string ToUserId = null, string IssueName = null, string ComplaintType = null, string IssueTicketId =null)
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
                    IssueTicketId= IssueTicketId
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


        public IActionResult WebFormsPage()
        {
            return View();
        }

        public IActionResult Rpt_QuarterWiseApplicationSummary()
        {
            string RootPath = _env.ContentRootPath;
            string FullPath = Path.Combine(RootPath, "AppReport/Pages/Rpt_QuarterWiseApplicationSummary.aspx"); 
            return Redirect(FullPath);
        }
        public IActionResult Rpt_ImportNOC()
        {
            string RootPath = _env.ContentRootPath;
            string FullPath = Path.Combine(RootPath, "AppReport/Pages/Rpt_ImportNOC.aspx");
            return Redirect(FullPath);
        }
    }
}
