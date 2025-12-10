using eNiwarn.Controllers;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;

using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace eNiwarn.Areas.External.Controllers
{
    [Authorize]
    public class ReportsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        // const string SessionUserID = "_UserID";

        public ReportsController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public async Task<ActionResult> PassbookByApplicationCode(long ApplicationCode)
        {
            List<eNiwarn.Domain.Entities.PP.InvoiceJournal> listPassbook = new List<eNiwarn.Domain.Entities.PP.InvoiceJournal>();
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            try
            {
                await GetAppCodeForInvoiceJournel();
                //var Data = await _ppUnitOfWork.invoiceJournal.GetApplicationInvoiceJournal();
                var Data = await _ppUnitOfWork.invoiceJournal.GetInvoiceJournalByAppCode(ApplicationCode);
                var getDataByAppCode = await _ppUnitOfWork.invoiceJournal.GetApplicationBasicDetails(ApplicationCode);
                ViewData["AppBasicDetails"] = getDataByAppCode.Item1;
                if (Data.Item2 == 1)
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                    return View(Data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                    return View(listPassbook);
                }

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(listPassbook);
            }

        }

        public async Task<ActionResult> GetAppCodeForInvoiceJournel()
        {
            var UserID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            try
            {
                var data = await _ppUnitOfWork.invoiceJournal.Get_PP_ApplicationCode(UserID);
                ViewBag.PPUserByAppCode = data.Item1;
                return Json(data);
            }
            catch (Exception ex)
            {

            }
            return View();
        }

        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> GetUserHelp(int Id, string Query, int CategoryId)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                //var decryptedCode = long.Parse(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                //var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsPP((int)SessionUser.UserID, decryptedCode);
                var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(Id, (int)SessionUser.UserID, Query, CategoryId);

                if (result.Item1 != null && !string.IsNullOrEmpty(result.Item1.FilePath))
                {
                    result.Item1.FilePath = Models.CheckFile.Encrypt(result.Item1.FilePath);
                }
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

        [HttpGet]
        public async Task<IActionResult> UserQueryCreate(long appCode)
        {
            HttpContext.Session.SetString("ProjectAppCode", appCode.ToString());
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var datas = await _unitOfWork.userHelpDesk.GetIssueApplication("DropDownIssueList", userID);
            var data = await _unitOfWork.CommonRepository.GetAllIssueCategory();
            ViewBag.AllIssueCategoryType = data.ToList();
            ViewBag.IssueList = datas.Item1;

            if (appCode != 0)
            {
                var dataFind = await _unitOfWork.userHelpDesk.GetHelpDetailsByApp(appCode, "HelpDeskBy_AppCode");
                ViewData["AppBasicDetails"] = dataFind;
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UserQueryCreate(UserHelpDesk userHelpDesk, int id, IFormFile Attachment, string ApplicationCode)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);


                userHelpDesk.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                var result = await _unitOfWork.userHelpDesk.IssueCreate(userHelpDesk, ApplicationCode, "PPInsert_Issue");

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
                            return RedirectToAction("UserQueryCreate");
                        }
                    }
                    await SendMail(userlist, touseremail, ticketid);
                    TempData["Return_Success"] = result.Item3;
                    return RedirectToAction("GetAllApplication", "Reports", new { Query = "PP_OUTBOX" });

                }
                else
                {
                    TempData["Return_Warning"] = result.Item3;
                    return RedirectToAction("UserQueryCreate");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"An error occurred: {ex.Message} {(ex.InnerException != null ? ex.InnerException.Message : string.Empty)}";
                return View(new List<UserHelpDesk>());
            }
        }

        public async Task<IActionResult> GetAllApplication(string Query)
        {
            List<UserHelpDesk> ListOfData = new List<UserHelpDesk>();
            ViewBag.PageView = Query;
			try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                var ppinbox = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("PP_INBOX", userID.ToString());
                var ppOutbox = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("PP_OUTBOX", userID.ToString());
                var ppResolved = await _unitOfWork.userHelpDesk.GetAllIssueDetailInternal("PP_Resolved", userID.ToString());

                ViewData["PPInbox"] = ppinbox.Item1.Count();
                ViewData["PPOutbox"] = ppOutbox.Item1.Count();
                ViewData["PP_Resolved"] = ppResolved.Item1.Count();
                if (Query == "PP_INBOX")
                {
                    ListOfData = ppinbox.Item1;
                }
                else if (Query == "PP_OUTBOX")
                {
                    ListOfData = ppOutbox.Item1;
                }
                else if (Query == "PP_Resolved")
                {
                    ListOfData = ppResolved.Item1;
                }
                else
                {
                    ListOfData = ppinbox.Item1;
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

        public async Task<IActionResult> ViewUserdetailPP(int Id, string Query,int CategoryId)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var result = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(Id, userID, Query, CategoryId);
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

        public async Task<IActionResult> ReplyByPP(int id, int UserId,int CategoryId)
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.ViewIssueDetailsNIC(id, UserId, "PP_INBOX", CategoryId);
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
        public async Task<IActionResult> InsertReplyByPP(int Id, string NICRemarks, int ActionId, IFormFile Attachment, long ApplicationCode, int FromUserType)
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
                        return RedirectToAction("UserQueryCreate");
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
                    ApplicationCode = ApplicationCode,
                    UserTypeId = FromUserType
                };

                var result = await _unitOfWork.userHelpDesk.submitreplyToNIC(userHelpDesk, "SendByPP");

                if (result.Item1 == 1)
                {
                    TempData["ReturnSucess"] = result.Item2;
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("GetAllApplication", "Reports", new { Query = "PP_INBOX" });
                }

                return RedirectToAction("GetAllApplication", "Reports", new { Query = "PP_OUTBOX" });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error: {ex.Message}";
                return RedirectToAction("GetAllApplication", "Reports");
            }
        }

        public async Task<IActionResult> AddReplyEx(int id)    //  Reply
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.GetFilePathsAndRemarks(id);
                userdetail.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (userdetail.Item2 == 1)
                {
                    TempData["SuccessMessage"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
                else
                {
                    TempData["ErrorMessage"] = userdetail.Item2;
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
        public async Task<IActionResult> ReplyintnewRemarkAtt(int Id, string Remark, int ActionId, IFormFile Attachment)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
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

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(Attachment.FileName);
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
                    CreatedBy = Convert.ToInt32(SessionUser.UserID),
                    FilePath = filePath,


                };

                var result = await _unitOfWork.userHelpDesk.submitreplyToNIC(userHelpDesk, "SendReplyPPToInt");

                if (result.Item1 == 1)
                {
                    TempData["SuccessMessage"] = result.Item2;
                    return Json(new { redirectTo = Url.Action("GetUserHelp") });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error occurred: " + ex.Message;
            }

            return Json(new { redirectTo = Url.Action("GetUserHelp") });
        }

        public async Task<IActionResult> issueWisedetail(int id)    //  Reply
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.GetFilePathsAndRemarks(id);
                userdetail.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (userdetail.Item2 == 1)
                {
                    TempData["SuccessMessage"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
                else
                {
                    TempData["ErrorMessage"] = userdetail.Item2;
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

        public async Task<IActionResult> getuserdetail(int id)
        {
            try
            {
                var userdetail = await _unitOfWork.userHelpDesk.GetFilePathsAndRemarks(id);
                userdetail.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (userdetail.Item2 == 1)
                {
                    TempData["SuccessMessage"] = userdetail.Item2;
                    return View(userdetail.Item1);
                }
                else
                {
                    TempData["ErrorMessage"] = userdetail.Item2;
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
        //[Microsoft.AspNetCore.Mvc.HttpPost]
        //public async Task<IActionResult> InsertnewRemark(int Id, string Remark)
        //{
        //	try
        //	{
        //		if (string.IsNullOrWhiteSpace(Remark))
        //		{
        //			return Json(new { success = false, message = "Remark cannot be empty." });
        //		}

        //		UserHelpDesk userHelpDesk = new UserHelpDesk
        //		{
        //			Id = Id,
        //			Remark = Remark,
        //			ResponseDate = DateTime.Now
        //		};

        //		var result = await _unitOfWork.userHelpDesk.submitreply(userHelpDesk);

        //		if (result.Item1 == 1)
        //		{
        //			return Json(new { success = true, message = result.Item2 });
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json(new { success = false, message = "Error occurred: " + ex.Message });
        //	}

        //	return Json(new { success = false, message = "Something went wrong." });
        //}

        public async Task<IActionResult> GetReportsListByUser()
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

    }
}
