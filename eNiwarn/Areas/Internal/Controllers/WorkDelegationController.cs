using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.Internal.WorkDelegation;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Helpers;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlTypes;
using System.Xml.Linq;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class WorkDelegationController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;

        public WorkDelegationController(IUnitOfinternal unitOfinternal, IUnitOfWork unitOfWork)
        {
            _internal = unitOfinternal;
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> WorkDelegation()
        {
            WorkDelegation objData = new WorkDelegation();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var rData = await _internal.WorkDelegation.GetWorkDelegationByUserId(UserId);
                if (rData.Item2 == 1)
                {
                    ViewBag.WorkDelegationList = rData.Item1;
                    await GetOfficeUserForApproval(UserId);
                }
                else
                {
                    TempData["Return_Error"] = rData.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View(objData);
        }
        public async Task GetOfficeUserForApproval(long IUserId)
        {
            List<Users_Internal> ListOfData = new List<Users_Internal>();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var users = await _internal.user_internal.GetAllAsync(0);
                ListOfData = users.Item1.ToList();

                Users_Internal objU = new Users_Internal();
                objU = ListOfData.Find(x => x.UserID == UserId);

                ListOfData = ListOfData.Where(x => x.RoleShortName != null && x.RoleShortName.ToUpper().Contains("AWD")).ToList();// Get Work Delegation Users
                ListOfData = ListOfData.Where(x => x.OfficeID == objU.OfficeID && x.UserID != objU.UserID && x.UserID != IUserId).ToList();
                ViewBag.ApprovalUserList = ListOfData;

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpsertWorkDelegation(WorkDelegation objData)
        {
            try
            {
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                objData.UserId = UserId;
                objData.CreateBy = UserId;
                var rData = await _internal.WorkDelegation.UpsertWorkDelegation(objData);
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("WorkDelegation", "WorkDelegation", new { Area = "Internal" });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("WorkDelegation", "WorkDelegation", new { Area = "Internal" });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WorkDelegation", "WorkDelegation", new { Area = "Internal" });
            }
        }

        public async Task<IActionResult> DelegationRequestsForApproval()
        {
            WorkDelegation objData = new WorkDelegation();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var rData = await _internal.WorkDelegation.GetWorkDelegation(UserId);
                if (rData.Item2 == 1)
                {
                    ViewBag.WorkDelegationList = rData.Item1;
                }
                else
                {
                    TempData["Return_Error"] = rData.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View(objData);
        }

        public async Task<IActionResult> ApproveDelegation(long DelegationId)
        {
            WorkDelegation objData = new WorkDelegation();
            try
            {

                await GetActionData();
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var rData = await _internal.WorkDelegation.GetWorkDelegationById(DelegationId);
                if (rData.Item2 == 1)
                {
                    await GetOfficeUser(rData.Item1.UserId);
                    objData = rData.Item1;
                }
                else
                {
                    TempData["Return_Error"] = rData.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View(objData);
        }
        public async Task GetOfficeUser(long IUserId)
        {
            List<Users_Internal> ListOfData = new List<Users_Internal>();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var users = await _internal.user_internal.GetAllAsync(0);
                ListOfData = users.Item1.ToList();
                Users_Internal objU = new Users_Internal();
                objU = ListOfData.Find(x => x.UserID == UserId);
                ListOfData = ListOfData.Where(x => x.OfficeID == objU.OfficeID && x.UserID != objU.UserID && x.UserID != IUserId && x.isActive == true).ToList();
                ViewBag.UserList = ListOfData;

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveDelegation(WorkDelegation objData)
        {
            try
            {
                string rawPassword = "";
                if (objData.IsApproved == true)
                {

                    //const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                    //const string lower = "abcdefghijklmnopqrstuvwxyz";
                    //const string digitsa = "0123456789";
                    //const string symbols = "!@#$%^&*()-_=+[]{}<>?"; 
                    //string allChars = upper + lower + digitsa + symbols; 
                    //Random rng = new Random();
                    ////int number = rng.Next(1, 1000000000);
                    //digits = allChars;
                    //objData.DelegationPassword = PasswordEncode.Encoder(allChars);

                    rawPassword = GenerateSecureMixedPassword(12);   // e.g. "aD9!Fk28$QsL"
                    objData.DelegationPassword = PasswordEncode.Encoder(rawPassword);

                }
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                objData.ApprovedBy = UserId;
                var rData = await _internal.WorkDelegation.UpsertWorkDelegation(objData);
                if (rData.Item1 == 1)
                {
                    if (rawPassword != "" && objData.IsApproved == true)
                    {
                        await SendMailAndSMS(objData.Id, rawPassword);
                    }
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("DelegationRequestsForApproval", "WorkDelegation", new { Area = "Internal" });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("DelegationRequestsForApproval", "WorkDelegation", new { Area = "Internal" });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("DelegationRequestsForApproval", "WorkDelegation", new { Area = "Internal" });
            }
        }

        public string GenerateSecureMixedPassword(int length)
        {
            if (length < 4)
                throw new ArgumentException("Length must be at least 4.");

            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string symbols = "@#$";

            Random rng = new Random();

            // Ensure at least one from each category
            char[] password = new char[length];
            password[0] = upper[rng.Next(upper.Length)];
            password[1] = lower[rng.Next(lower.Length)];
            password[2] = digits[rng.Next(digits.Length)];
            password[3] = symbols[rng.Next(symbols.Length)];

            string allChars = upper + lower + digits + symbols;

            for (int i = 4; i < length; i++)
                password[i] = allChars[rng.Next(allChars.Length)];

            // Shuffle the characters
            return new string(password.OrderBy(_ => rng.Next()).ToArray());
        }

        private async Task GetActionData()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "Approve", B_Value =true},
                    new Domain.Entities.Common.CommonChar { Name = "Reject", B_Value = false}
                };
            ViewBag.WetApprovalData = CommonChar;
        }

        private async Task SendMailAndSMS(long Id, string Password)
        {
            try
            {
                string HyperLink = "https://cgwa-bhuneer.mowr.gov.in/";
                WorkDelegation objData = new WorkDelegation();
                MailLogs objLog = new MailLogs();
                var rData = await _internal.WorkDelegation.GetWorkDelegationById(Id);
                if (rData.Item2 == 1)
                {
                    objData = rData.Item1 as WorkDelegation;
                    string Body = "";
                    Body = $@"  <p>Dear {objData.AssignUserName},</p> <p>You have Assigned Work For User {objData.UserName} between {objData.FromDate.ToString("dd/MM/yyyy")} - {objData.ToDate.ToString("dd/MM/yyyy")}.</p> 
                                <p>This is the Credential for Login  Username <strong>{objData.Email}</strong>  Password <strong>{Password}</strong></p>
                                <p>For details, please login {HyperLink}</p>
                                <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                <p>Regards,</p>
                                <p>CGWA Team</p>                                       
                              ";

                    objLog.Subject = "Work Delegated To You.";
                    objLog.ToUser = objData.AssignUserEmail;
                    objLog.TemplateBody = Body;
                    await _unitOfWork.mailLogRepository.SendEmail(objLog);

                    EmailAndSMSBodyContant sMSBodyContant = new EmailAndSMSBodyContant();

                    sMSBodyContant.UserName = objData.UserName;
                    sMSBodyContant.Name = objData.AssignUserName;
                    sMSBodyContant.FromDate = objData.FromDate;
                    sMSBodyContant.ToDate = objData.ToDate;
                    sMSBodyContant.UserEmail = objData.Email;
                    sMSBodyContant.Password = Password;
                    await _unitOfWork.mailLogRepository.SendSms(sMSBodyContant);
                }


            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        }



    }
}
