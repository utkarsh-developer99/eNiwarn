using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Domain.ViewModel;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Exchange.WebServices.Data;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Domain.Entities.Common;
using static QRCoder.PayloadGenerator;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Models.Comman;
using eNiwarn.Domain.Helpers;
using Newtonsoft.Json.Converters;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;

namespace eNiwarn.Controllers
{
    [Authorize]
    public class ProfileDashboardController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfinternal _internal;
        private readonly ICompanyProfileRepository _companyProfileRepository;
        private readonly IMailLogRepository _mailLogRepository;
        private string RoleName { get; set; }
        const string SessionUserID = "_UserID";

        public ProfileDashboardController(IUnitOfWork unitOfWork, IUserRepository userRepository, IPpUnitOfWork ppUnitOfWork, IUnitOfinternal internals, ICompanyProfileRepository companyProfileRepository, IMailLogRepository mailLogRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _internal = internals;
            _companyProfileRepository = companyProfileRepository;
            _mailLogRepository = mailLogRepository;
            _configuration = configuration;
        }

        public async Task<IActionResult> PendingActionDashboard()
        {
            try
            {
                eNiwarn.Domain.Entities.PP.PendingActionCount objD = new PendingActionCount();
                objD = await GetPeindingCount();
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var resultD1 = await _unitOfWork.ApplicationBasicDetails.Get_External_Application_Count(Convert.ToInt32(userID));
                ViewData["PendingActionCount"] = objD;
                ViewBag.ExternalApplication_Count = resultD1.Item1;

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

        public async Task<IActionResult> EACSummary(string applicationCode)
        {
            try
            {
				long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(applicationCode));
                var userId = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var eacSummaryResult = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(lng_AppCode, userId, 8);
                ViewData["EACDatasummaryList"] = eacSummaryResult.Item1;

                var scheduleData = await _internal.EACNew.sp_IN_EAC_ScheduleDetail(lng_AppCode, userId, 0, 0, "ScheduledViewATPP");
                if (scheduleData.Item2 == 1)
                {
                    var meetingList = scheduleData.Item1.Select(item =>
                    {
                        item.EAC_Schedule.EAC_MeetingModeTypeName = Enum.GetName(typeof(enumMeetingTypeCode), item.EAC_Schedule.EAC_MeetingModeTypeCode);
                        return item;
                    }).ToList();
                    return View(meetingList);
                }
                return View(new List<ApplicationBasicDetails>());
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = $"{ex.Message} {(ex.InnerException != null ? $" - Inner Exception: {ex.InnerException.Message}" : "")}";
                return View(new List<ApplicationBasicDetails>());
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


        private async Task<eNiwarn.Domain.Entities.PP.PendingActionCount> GetPeindingCount()
        {
            eNiwarn.Domain.Entities.PP.PendingActionCount objD = new PendingActionCount();
            try
            {
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var Raised = await _ppUnitOfWork.RaiseQueryDetail.SP_IN_RaisedQueryResponse(Convert.ToInt64(userID));
                var ScheduleCount = await _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "Schedule_EAC_For_PP", System.DateTime.Now, 0);
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "RevisedReportEACForPP", System.DateTime.Now, 0);
                var DataRAD = await _internal.EACNew.sp_IN_EAC_ListForm(0, Convert.ToInt32(userID), 0, 0, "RADEACForPP", System.DateTime.Now, 0);
                var resultD = await _unitOfWork.ApplicationBasicDetails.GetAllPendingpaymentList(Convert.ToInt32(userID));
                objD.PaymentDetailsCount = resultD.Item1.ToList().Count;
                objD.RaisedCount = Raised.Item1.Count();
                objD.ScheduleCount = ScheduleCount.Count();
                objD.RADCount = DataRAD.Count();
                objD.RevisedCount = Data.Count();
                return objD;
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return objD;
            }
        }

        public async Task<IActionResult> Index(string FilterType, int AppTypeCode)
        {
            try
            {
                ShowMinistryDetails();
                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var data = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
                var resultD = await _unitOfWork.ApplicationBasicDetails.GetAllListByUserID(Convert.ToInt32(userID));
                var resultD1 = await _unitOfWork.ApplicationBasicDetails.Get_External_Application_Count(Convert.ToInt32(userID));
                ViewData["PendingActionCount"] = await GetPeindingCount();
                ViewBag.ExternalApplication_Count = resultD1.Item1;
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
                    ListOfData = resultD.Item1.Where(x => x.Submitted == null || x.Submitted == 0).ToList();
                    var AP = (eNiwarn.Domain.Entities.Common.ApplicationCount)resultD1.Item1;
                    AP.AllApplication = ListOfData.Count();
                    AP.BulkWaterSupply = ListOfData.Where(x => x.applicationType.AppTypeCode == 1).Count();
                    AP.Industry = ListOfData.Where(x => x.applicationType.AppTypeCode == 2).Count();
                    AP.Infrastructure = ListOfData.Where(x => x.applicationType.AppTypeCode == 3).Count();
                    AP.Mining = ListOfData.Where(x => x.applicationType.AppTypeCode == 4).Count();
                    AP.IndividualDomesticConsumer = ListOfData.Where(x => x.applicationType.AppTypeCode == 5).Count();
                    AP.AgricultureActivities = ListOfData.Where(x => x.applicationType.AppTypeCode == 6).Count();
                    AP.TypeValue = "Drafts";
                    ViewBag.ExternalApplication_Count = AP;
                    if (FilterType == null || FilterType == "Drafts")
                    {
                        ListOfData = resultD.Item1.Where(x => x.Submitted == null || x.Submitted == 0 || (x.Submitted == 1 && x.ApplicationStage == null)).ToList();
                        AP.AllApplication = ListOfData.Count();
                        AP.BulkWaterSupply = ListOfData.Where(x => x.applicationType.AppTypeCode == 1).Count();
                        AP.Industry = ListOfData.Where(x => x.applicationType.AppTypeCode == 2).Count();
                        AP.Infrastructure = ListOfData.Where(x => x.applicationType.AppTypeCode == 3).Count();
                        AP.Mining = ListOfData.Where(x => x.applicationType.AppTypeCode == 4).Count();
                        AP.IndividualDomesticConsumer = ListOfData.Where(x => x.applicationType.AppTypeCode == 5).Count();
                        AP.AgricultureActivities = ListOfData.Where(x => x.applicationType.AppTypeCode == 6).Count();
                        AP.TypeValue = "Drafts";
                        ViewBag.ExternalApplication_Count = AP;
                        if (AppTypeCode != 0)
                        {
                            ListOfData = ListOfData.Where(x => x.applicationType.AppTypeCode == AppTypeCode).ToList();
                        }
                    }
                    if (FilterType == "Submitted")
                    {
                        ListOfData = resultD.Item1.Where(x => x.Submitted == 1 && x.ApplicationStage != null).ToList();
                        ListOfData = ListOfData.Where(x => !(Convert.ToInt32(x.ApplicationStatus) == 4 || Convert.ToInt32(x.ApplicationStatus) == 7 || Convert.ToInt32(x.ApplicationStatus) == 8)).ToList();
                        AP.AllApplication = ListOfData.Count();
                        AP.BulkWaterSupply = ListOfData.Where(x => x.applicationType.AppTypeCode == 1).Count();
                        AP.Industry = ListOfData.Where(x => x.applicationType.AppTypeCode == 2).Count();
                        AP.Infrastructure = ListOfData.Where(x => x.applicationType.AppTypeCode == 3).Count();
                        AP.Mining = ListOfData.Where(x => x.applicationType.AppTypeCode == 4).Count();
                        AP.IndividualDomesticConsumer = ListOfData.Where(x => x.applicationType.AppTypeCode == 5).Count();
                        AP.AgricultureActivities = ListOfData.Where(x => x.applicationType.AppTypeCode == 6).Count();
                        AP.TypeValue = "Submitted";
                        ViewBag.ExternalApplication_Count = AP;
                        if (AppTypeCode != 0)
                        {
                            ListOfData = ListOfData.Where(x => x.applicationType.AppTypeCode == AppTypeCode).ToList();
                        }
                    }
                    if (FilterType == "Completed")
                    {
                        ListOfData = resultD.Item1.Where(x => (x.ActionStageId == 4 && (x.ActionId == 3 || x.ActionId == 4)) || (Convert.ToInt32(x.ApplicationStatus) == 4)).ToList();
                        AP.AllApplication = ListOfData.Count();
                        AP.BulkWaterSupply = ListOfData.Where(x => x.applicationType.AppTypeCode == 1).Count();
                        AP.Industry = ListOfData.Where(x => x.applicationType.AppTypeCode == 2).Count();
                        AP.Infrastructure = ListOfData.Where(x => x.applicationType.AppTypeCode == 3).Count();
                        AP.Mining = ListOfData.Where(x => x.applicationType.AppTypeCode == 4).Count();
                        AP.IndividualDomesticConsumer = ListOfData.Where(x => x.applicationType.AppTypeCode == 5).Count();
                        AP.AgricultureActivities = ListOfData.Where(x => x.applicationType.AppTypeCode == 6).Count();
                        AP.TypeValue = "Completed";
                        ViewBag.ExternalApplication_Count = AP;
                        if (AppTypeCode != 0)
                        {
                            ListOfData = ListOfData.Where(x => x.applicationType.AppTypeCode == AppTypeCode).ToList();
                        }
                    }

                    ViewBag.CompanyProfile = data;
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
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
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> NSWSUser()
        {
            string encodedPath;
            var queryString = HttpContext.Request.QueryString.ToString();
            int questionMarkIndex = queryString.IndexOf('?');

            // Extract the substring after the '?' character
            string decryptedQueryString = Models.CheckFile.Decrypt(queryString.Substring(questionMarkIndex + 1));

            // Split the decrypted query string into key-value pairs
            var keyValuePairs = decryptedQueryString.Split('&')
                .Select(part => part.Split('='))
                .ToDictionary(split => split[0], split => split[1]);

            // Retrieve the values for each key
            var InvestorSWSId = keyValuePairs["InvestorSwsId"];
            var InvestorRequestId = keyValuePairs["InvestorReqId"];
            var ApprovalId = keyValuePairs["ApprovalId"];
            var ProjectId = keyValuePairs["ProjectId"];

            var Data = await _unitOfWork.UserNWS.GetUserNsws(InvestorSWSId, InvestorRequestId, ApprovalId, ProjectId);
            if (Data.Item2 == 1)
            {
                var UserId = Data.Item1.objUserNswsM.Id;
                var UserEmail = Data.Item1.objUserNswsM.CompanyEmailId;
                string data = VaildUserName(UserEmail);

                if (data != null)
                {
                    var dataR = await _userRepository.checkLogin(UserEmail, "b5e9911c0f1167b216833158a2f1769e47a56335d6a3cca987583e579023c28d", Convert.ToChar(data));
                    Users modelUsers = dataR.Item1;

                    switch (modelUsers.RoleID)
                    {
                        case 1:
                            RoleName = Convert.ToString(Comman.RoleID.SuperAdmin);
                            break;
                        case 2:
                            RoleName = Convert.ToString(Comman.RoleID.Admin);
                            break;
                        case 3:
                            RoleName = Convert.ToString(Comman.RoleID.PPUser);
                            break;
                        default:
                            RoleName = Convert.ToString(Comman.RoleID.PPUser);
                            break;
                    }

                    List<Claim> claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier, modelUsers.Email),
                        new Claim("Mobile", modelUsers.Mobile),
                        new Claim("PANCardNo", modelUsers.PANCardNo),
                        new Claim("UserID", Convert.ToString(_internal.customIDataProtection.Decode(modelUsers.UserID.ToString()))),
                        new Claim(ClaimTypes.Role, RoleName)
                    };

                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    AuthenticationProperties authenticationProperties = new AuthenticationProperties()
                    {
                        AllowRefresh = true,
                        IsPersistent = modelUsers.KeepLoggedIn
                    };
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity), authenticationProperties);

                    var addSessionSetValues = new Users
                    {
                        UserID = modelUsers.UserID,
                        CompanyName = modelUsers.CompanyName,
                        Email = modelUsers.Email,
                        Mobile = modelUsers.Mobile,
                        PANCardNo = modelUsers.PANCardNo,
                        FirstName = modelUsers.FirstName,
                        LastName = modelUsers.LastName,
                        LastLogin = modelUsers.LastLogin,
                        RoleID = modelUsers.RoleID,
                        StateCode = modelUsers.StateCode,
                        isActive = modelUsers.isActive,
                        DecodeId = _internal.customIDataProtection.Decode(modelUsers.UserID.ToString())

                    };

                    HttpContext.Session.SetString("SessionUser", JsonConvert.SerializeObject(addSessionSetValues));
                    HttpContext.Session.SetString("_UserID", modelUsers.DecodeId);


                    var dataCompanyProfile = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(Data.Item1.objUserNswsM.Id));
                    var GetAllPPdata = await _unitOfWork.ApplicationBasicDetails.GetAllListByUserID(Convert.ToInt32(Data.Item1.objUserNswsM.Id));
                    var GetAlldata = await _unitOfWork.UserNWS.GetAllUserNswsData(InvestorSWSId, InvestorRequestId, ApprovalId, ProjectId);

                    ViewBag.CompanyProfile = dataCompanyProfile;
                    ViewBag.PPUserData = GetAllPPdata;
                    ViewBag.ApiUserDetail = GetAlldata;
                }
            }



            return View();
        }

        #region User Profile Code

        [AllowAnonymous]
        public async Task<IActionResult> UserProfileCreate(string user_id)
        {
            try
            {
                ShowMinistryDetails();
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_id));
                if (long_User_ID != 0)
                {
                    var dataR = await _unitOfWork.UserRepository.GetUsersById(long_User_ID);
                    if (dataR.Item2 == 1)
                    {
                        TempData["email"] = dataR.Item1.Email;
                        TempData["mobile"] = dataR.Item1.Mobile;
                        TempData["panCardNo"] = dataR.Item1.PANCardNo;
                        TempData["DecodeId"] = user_id;
                    }
                    return View();
                }
                else
                {
                    TempData["Return_Error"] = "Users Data Not Found !!";
                    return RedirectToAction("Website", "Home", new { Areas = "" });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("Website", "Home", new { Areas = "" });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FullDetails(Users users)
        {
            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(users.DecodeId));
                users.UserID = long_User_ID;
                if (users.UserID != 0 && users.Email != null && users.Mobile != null)
                {
                    var AppCode = await _unitOfWork.UserRepository.FullDetalsUpdateUsers(users);
                    if (AppCode.Item1 == 0)
                    {
                        return RedirectToAction("UserProfileCreate", users);
                    }
                    else
                    {
                        TempData["Return_Success"] = "User profile Created Successfully";
                        return RedirectToAction("CompanyProfile", "ProfileDashboard");
                    }
                }
                TempData["Return_Error"] = "Email and mobile is not null!!";
                return RedirectToAction("Website", "Home", new { Areas = "" });
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("Website", "Home", new { Areas = "" });
            }
        }

        [HttpPost]
        public ActionResult ClearTempDataMsg(string ds)
        {
            HttpContext.Session.Clear();
            if (ds != null || ds != "")
            {
                TempData["msg_"] = "";
                var NewUrl = "";
                NewUrl = @Url.Action(ds, "Login", new { id = TempData["id"] });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return View();

        }

        public async Task<IActionResult> UserProfile()
        {
            var vMUsers = new Users();
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var dataR = await _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(userID));
            vMUsers = dataR.Item1;
            return View(vMUsers);
        }

        #endregion

        #region All Company details 

        [HttpPost]
        public async Task<IActionResult> GetAllCompanyProfileList()
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var data = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
            return Json(data);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CompanyProfile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CompanyEdit(int CompanyID)
        {
            var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            var data = await _unitOfWork.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
            if (data.CompanyID == CompanyID)
            {
                var CompanyDetails = data;
                return Json(CompanyDetails);
            }
            return Json(data);
        }

        [HttpPost]
        public IActionResult AddCompanyProfile(CompanyProfile companyData)
        {
            try
            {
                _unitOfWork.CompanyRepository.CreateCompany(companyData);
                return Json(companyData.ErrorMessage);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult UpdateCompanyProfile(CompanyProfile companyData)
        {
            try
            {
                _unitOfWork.CompanyRepository.UpdateCompany(companyData);
                return Json(companyData.ErrorMessage);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return Json(ex.Message);
            }
        }
        #endregion

        public static string VaildUserName(string userName)
        {
            string data = "";
            if (userName != null)
            {
                Boolean mobile = false;
                Boolean checkEmail = false;
                long values = 0;
                mobile = long.TryParse(userName, out values);
                if (mobile)
                {
                    data = "M";
                }
                else
                {
                    string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                                        @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                                          @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
                    Regex re = new Regex(strRegex);
                    if (re.IsMatch(userName))
                    {
                        data = "E";
                    }
                    else
                    {
                        string checkPanNo = @"^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$";
                        bool isPANValid = Regex.IsMatch(userName.Trim(), checkPanNo);
                        if (isPANValid == true)
                        {
                            data = "P";
                        }
                    }
                }
            }
            return data;
        }

        public async Task<IActionResult> DeleteApplicationByCode(string str_ApplicationCode)
        {
            try
            {
                long ApplicationCode = 0;
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var resultD = await _unitOfWork.ApplicationBasicDetails.DeleteApplicationByApplicationCode(Convert.ToInt32(userID), ApplicationCode);
                if (resultD.Item1 == 1)
                {
                    return Json(resultD.Item2);
                }
                else
                {
                    return Json(resultD.Item2);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return Json(ex.Message);
            }
        }

        public async void ShowMinistryDetails()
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

        public async Task<IActionResult> ChangePassword(int id)
        {
            try
            {
                var data = _companyProfileRepository.GetMinistryDetails();
                ViewData["Ministry"] = data.Result.Item1.FirstOrDefault();
                ShowMinistryDetails();
                ViewBag.Id = id;
                return View();
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string EmailorMobile, int linkByFP)
        {
            try
            {
                var data = _companyProfileRepository.GetMinistryDetails();
                ViewData["Ministry"] = data.Result.Item1.FirstOrDefault();
                string strFlag = string.Empty;
                if (!string.IsNullOrEmpty(EmailorMobile))
                {
                    if (linkByFP == 0)
                    {
                        Users users = new Users();
                        string x = VaildUserName(EmailorMobile);
                        var NewDataUser = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));
                        Users userByEmailAndMOb = NewDataUser.Item1;
                        userByEmailAndMOb.DecodeId = _internal.customIDataProtection.Decode(userByEmailAndMOb.UserID.ToString());

                        if (userByEmailAndMOb.Email != null && userByEmailAndMOb.Mobile != null && userByEmailAndMOb.PANCardNo != null)
                        {
                            strFlag = "External";
                            var SMSSendData = await SenderForUserBySMS(userByEmailAndMOb.DecodeId, userByEmailAndMOb.Mobile, userByEmailAndMOb.Email, userByEmailAndMOb.PANCardNo, userByEmailAndMOb.CreatedBy.ToString(), strFlag);
                            var EmailSendData = await SenderForUserByEMAIL(userByEmailAndMOb.DecodeId, userByEmailAndMOb.Mobile, userByEmailAndMOb.Email, userByEmailAndMOb.PANCardNo, userByEmailAndMOb.CreatedBy.ToString(), strFlag);

                            if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                            {
                                TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                                return RedirectToAction("OTP_Verify_External", new { User_ID = _internal.customIDataProtection.Decode(userByEmailAndMOb.UserID.ToString()), flag = strFlag });
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                        }
                    }
                    else
                    {
                        string x = VaildUserName(EmailorMobile);

                        var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));
                        GetDataByEmailAndMob.Item1.DecodeId = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString());

                        if (GetDataByEmailAndMob.Item1.Email != null && GetDataByEmailAndMob.Item1.Mobile != null)
                        {
                            strFlag = "Internal";

                            var SMSSendData = await SenderForUserBySMS(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);
                            var EmailSendData = await SenderForUserByEMAIL(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);

                            if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                            {
                                TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                                return RedirectToAction("OTP_Verify_External", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                        }
                    }
                    return RedirectToAction("ChangePassword", new { id = linkByFP });
                }
                else
                {
                    TempData["Return_Error"] = "Email or Mobile not Invailed";
                    return RedirectToAction("ChangePassword", new { id = linkByFP });
                }
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<(string, int)> SenderForUserBySMS(string user_ID, string mobile, string email, string panCardNo, string modifyBy, string flags)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_ID));
                if (flags != null)
                {
                    string SMSOTP = new Random().Next(100000, 999999).ToString();
                    if (flags == "External")
                    {
                        Users users = new Users();
                        users.UserID = long_User_ID;
                        users.Mobile = mobile;
                        users.Email = email;
                        users.PANCardNo = panCardNo;
                        users.SMSOTP = SMSOTP;

                        var UpdateSMS_OTP = await _userRepository.UpdateByOTPSMS(users);
                        if (UpdateSMS_OTP.Item1 == 1)
                        {
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.MobileNo = users.Mobile;
                                objEmailBodyContant.UserID = users.UserID;
                                objEmailBodyContant.UserEmail = users.Email;
                                objEmailBodyContant.SMSOTP = users.SMSOTP;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.OTPlogin;
                                var SMSResponse = await SMSSenderMethod(objEmailBodyContant);
                                return (SMSResponse.Item3, SMSResponse.Item2);
                            }
                        }
                    }
                    else
                    {
                        Users_Internal objUsers_Internal = new Users_Internal();
                        objUsers_Internal.UserID = long_User_ID;
                        objUsers_Internal.Mobile = mobile;
                        objUsers_Internal.Email = email;
                        objUsers_Internal.SMSOTP = SMSOTP;

                        var UpdateSMS_OTP = await _internal.user_internal.UpdateForUserBySMS(objUsers_Internal);
                        if (UpdateSMS_OTP.Item1 == 1)
                        {
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.MobileNo = objUsers_Internal.Mobile;
                                objEmailBodyContant.UserID = objUsers_Internal.UserID;
                                objEmailBodyContant.UserEmail = objUsers_Internal.Email;
                                objEmailBodyContant.SMSOTP = objUsers_Internal.SMSOTP;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.OTPlogin;
                                var SMSResponse = await SMSSenderMethod(objEmailBodyContant);
                                return (SMSResponse.Item3, SMSResponse.Item2);
                            }
                        }
                    }
                    return ("Send OTP SMS ", 1);
                }
                return ("Flag is null", 0);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return ("Flag is null", 0);
            }
        }

        private async Task<(EmailAndSMSBodyContant, int, string)> SMSSenderMethod(EmailAndSMSBodyContant emailAndSMSBodyContant)
        {
            try
            {
                var data = await _mailLogRepository.SendSms(emailAndSMSBodyContant);
                return data;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return (emailAndSMSBodyContant, 0, ex.Message);
            }

        }

        public async Task<(string, int)> SenderForUserByEMAIL(string user_ID, string mobile, string email, string panCardNo, string modifyBy, string flags)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_ID));
                if (flags != null)
                {
                    string EMAILOTP = new Random().Next(100000, 999999).ToString();
                    if (flags == "External")
                    {
                        Users users = new Users();

                        users.UserID = long_User_ID;
                        users.Mobile = mobile;
                        users.Email = email;
                        users.PANCardNo = panCardNo;
                        users.EmailOTP = EMAILOTP;

                        var UpdateSMS_OTP = await _userRepository.UpdateByOTPEmail(users);
                        if (UpdateSMS_OTP.Item1 == 1)
                        {
                            if (IsSMSFired)
                            {

                                objEmailBodyContant.MobileNo = users.Mobile;
                                objEmailBodyContant.UserID = users.UserID;
                                objEmailBodyContant.UserEmail = users.Email;
                                objEmailBodyContant.EmailOTP = users.EmailOTP;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.NewUserRegistrationOTP;
                                var SMSResponse = await EmailSenderMethod(objEmailBodyContant);
                                return (SMSResponse.Item3, SMSResponse.Item2);
                            }
                        }
                    }
                    else
                    {
                        Users_Internal objUsers_Internal = new Users_Internal();
                        objUsers_Internal.UserID = long_User_ID;
                        objUsers_Internal.Mobile = mobile;
                        objUsers_Internal.Email = email;
                        objUsers_Internal.EmailOTP = EMAILOTP;

                        var UpdateSMS_OTP = await _internal.user_internal.UpdateForUserByEmail(objUsers_Internal);
                        if (UpdateSMS_OTP.Item1 == 1)
                        {
                            if (IsSMSFired)
                            {
                                objEmailBodyContant.MobileNo = objUsers_Internal.Mobile;
                                objEmailBodyContant.UserID = objUsers_Internal.UserID;
                                objEmailBodyContant.UserEmail = objUsers_Internal.Email;
                                objEmailBodyContant.EmailOTP = objUsers_Internal.EmailOTP;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.NewUserRegistrationOTP;
                                var SMSResponse = await SMSSenderMethod(objEmailBodyContant);
                                return (SMSResponse.Item3, SMSResponse.Item2);
                            }
                        }
                    }
                    return ("Send OTP EMAIL ", 1);
                }
                return ("Flag is Null ", 0);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return (ex.Message, 0);
            }
        }

        private async Task<(EmailAndSMSBodyContant, int, string)> EmailSenderMethod(EmailAndSMSBodyContant emailAndSMSBodyContant)
        {
            try
            {
                var data = await _mailLogRepository.CreateEmailFormatBy(emailAndSMSBodyContant, null);
                return data;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return (emailAndSMSBodyContant, 0, ex.Message);
            }
        }

        public async Task<IActionResult> OTP_Verify_External(string User_ID, string flag)
        {
            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(User_ID));
                if (flag == "External")
                {
                    var data = await _userRepository.GetUsersById(long_User_ID);
                    TempData["Flag"] = flag;
                    TempData["UserID"] = User_ID;
                    TempData["email"] = data.Item1.Email.ToString();
                    TempData["mobile"] = data.Item1.Mobile.ToString();
                    TempData["panCardNo"] = data.Item1.PANCardNo.ToString();
                    TempData["maskEmail"] = CommonStaticMethod.MaskEmail(data.Item1.Email.Trim());
                    TempData["maskMobile"] = CommonStaticMethod.MaskMobileNumber(data.Item1.Mobile.Trim());
                    TempData["maskPanCardNo"] = CommonStaticMethod.MaskMobileNumber(data.Item1.PANCardNo.Trim());
                }
                else
                {
                    var data = await _internal.user_internal.FindAsync(long_User_ID);
                    TempData["Flag"] = flag;
                    TempData["UserID"] = User_ID;
                    TempData["email"] = data.Email.ToString();
                    TempData["mobile"] = data.Mobile.ToString();
                    TempData["maskEmail"] = CommonStaticMethod.MaskEmail(data.Email.Trim());
                    TempData["maskMobile"] = CommonStaticMethod.MaskMobileNumber(data.Mobile.Trim());
                }
                ShowMinistryDetails();
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> OTP_Verify_External(Users users)
        {
            try
            {
                if (users != null)
                {
                    Boolean otpM = false;
                    Boolean otpE = false;
                    string SMS_msg = "";
                    string Email_msg = "";
                    char flag = 'E';
                    var verifyData = await _userRepository.GetUsersById(users.Email, users.Mobile, users.PANCardNo, flag);
                    verifyData.Item1.DecodeId = _internal.customIDataProtection.Decode(verifyData.Item1.UserID.ToString());

                    if (verifyData.Item1.SMSOTP == users.SMSOTP)
                    {
                        otpM = true;
                        SMS_msg = "1";
                    }
                    else
                    {
                        SMS_msg = "0";
                    }

                    if (verifyData.Item1.EmailOTP == users.EmailOTP || verifyData.Item1.SMSOTP == users.EmailOTP)
                    {
                        otpE = true;
                        Email_msg = "1";
                    }
                    else
                    {
                        Email_msg = "0";
                    }

                    TempData["email"] = users.Email;
                    TempData["mobile"] = users.Mobile;
                    TempData["panCardNo"] = verifyData.Item1.PANCardNo.ToString();
                    TempData["Flag"] = "External";
                    TempData["UserID"] = verifyData.Item1.DecodeId;

                    TempData["SMS_OTP_msg_"] = SMS_msg;
                    TempData["Email_OTP_msg_"] = Email_msg;

                    if (otpM && otpE)
                    {
                        TempData["Return_Success"] = "OTP Verify Successfully";
                        users.EmailValid = true;
                        await _userRepository.UpdateByOTPEmail(users);
                        return RedirectToAction("UpdatePassword", "ProfileDashboard", new { user_Id = verifyData.Item1.DecodeId, flag = "External" });
                    }
                    return RedirectToAction("OTP_Verify_External", new { user_Id = users.DecodeId, flag = users.flag });
                }
                return RedirectToAction("OTP_Verify_External", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return RedirectToAction("OTP_Verify_External", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }

        public IActionResult UpdatePassword(string user_Id, string flag)
        {
            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_Id));
                if (flag == "Internal")
                {
                    if (long_User_ID > 0)
                    {
                        Users users = new Users();
                        users.UserID = long_User_ID;
                        users.flag = flag;
                        users.DecodeId = user_Id;
                        TempData["id"] = user_Id;
                        TempData["Flag"] = flag;
                        ShowMinistryDetails();
                        return View(users);
                    }
                    return View("ChangePassword");
                }
                else
                {
                    if (long_User_ID > 0)
                    {
                        Users users = new Users();
                        users.UserID = long_User_ID;
                        users.flag = flag;
                        users.DecodeId = user_Id;
                        TempData["id"] = user_Id;
                        TempData["Flag"] = flag;
                        ShowMinistryDetails();
                        return View(users);
                    }
                    return View("ChangePassword");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(Users users)
        {
            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(users.DecodeId));

                if (long_User_ID != 0)
                {
                    bool PassLength = true;
                    bool PassIsUpper = true;
                    bool PassIsLower = true;
                    bool PassContains = true;
                    bool PassSpecialCh = false;
                    bool PassMatch = true;

                    if (users.Password != null)
                    {
                        List<KeyValuePair<string, bool>> obj_list = new List<KeyValuePair<string, bool>>();

                        if (users.Password.Length < 8 || users.Password.Length > 14)
                        {

                            obj_list.Add(new KeyValuePair<string, bool>("PassLength", false));

                        }

                        if (!users.Password.Any(char.IsUpper))
                        {

                            obj_list.Add(new KeyValuePair<string, bool>("PassIsUpper", false));
                        }

                        if (!users.Password.Any(char.IsLower))
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassIsLower", false));
                        }

                        if (users.Password.Contains(" "))
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassContainsSpace", false));
                        }

                        string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
                        char[] specialCh2 = specialCh.ToCharArray();

                        foreach (char ch in specialCh2)
                        {
                            if (users.Password.Contains(ch))
                            {
                                PassSpecialCh = true;
                            }

                        }
                        obj_list.Add(new KeyValuePair<string, bool>("PassSpecialCh", PassSpecialCh));
                        if (users.Password == users.ConfirmPassword)
                        {
                            if (PassLength != false && PassIsUpper != false && PassIsLower != false && PassContains != false && PassSpecialCh != false && PassMatch != false)
                            {
                                if (users.flag == "Internal")
                                {

                                    var GetDataByEmailAndMob = await _internal.user_internal.FindAsync(long_User_ID);
                                    if (GetDataByEmailAndMob != null)
                                    {
                                        GetDataByEmailAndMob.PasswordHash = PasswordEncode.Encoder(users.Password);
                                        GetDataByEmailAndMob.OldPassword = PasswordEncode.Encoder(users.OldPassword);
                                    }
                                    var UpdateOTP = await _internal.user_internal.UpdateInternalUserPassword(GetDataByEmailAndMob);
                                    if (UpdateOTP.Item1 == 0)
                                    {
                                        TempData["Return_Error"] = "You Have Entered Wrong Old Password";
                                    }
                                    TempData["Return_Success"] = "Password Updated Successfully";
                                    return RedirectToAction("Logout");
                                }
                                else
                                {
                                    var data = await _userRepository.GetUsersById(long_User_ID);
                                    if (data.Item1 != null)
                                    {
                                        data.Item1.PasswordHash = PasswordEncode.Encoder(users.Password);
                                        data.Item1.OldPassword = PasswordEncode.Encoder(users.OldPassword);

                                    }
                                    var data2 = _userRepository.UpdateExternalUserPassword(data.Item1);
                                    if (data2.Result.Item1 == 0)
                                    {
                                        TempData["Return_Error"] = "You Have Entered Wrong Old Password";
                                    }
                                    else
                                    {
                                        TempData["Return_Success"] = "Password Updated Successfully";
                                        HttpContext.Session.Clear();
                                        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                                        return RedirectToAction("Website", "Home", new { Areas = "" });
                                    }
                                }
                            }
                        }
                        else
                        {
                            PassMatch = false;
                            obj_list.Add(new KeyValuePair<string, bool>("PassMatch", PassMatch));
                        }
                        string serializedData = JsonConvert.SerializeObject(obj_list, new KeyValuePairConverter());
                        TempData["SaveMsgAsSe"] = serializedData;
                    }
                    else
                    {
                        TempData["Return_Error"] = "Password is not null";
                    }
                }
                else
                {
                    TempData["Return_Error"] = "User id Does not valid";
                }
                return RedirectToAction("UpdatePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return RedirectToAction("UpdatePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }


        public IActionResult ViewFile(string fileName)
        {
            try
            {
                string decryptedFileName = Models.CheckFile.Decrypt(fileName);
                if (System.IO.File.Exists(decryptedFileName))
                {
                    string contentType;
                    string extension = Path.GetExtension(decryptedFileName).ToLower();

                    switch (extension)
                    {
                        case ".pdf":
                            contentType = "application/pdf";
                            break;
                        case ".jpg":
                        case ".jpeg":
                            contentType = "image/jpeg";
                            break;
                        case ".png":
                            contentType = "image/png";
                            break;
                        case ".gif":
                            contentType = "image/gif";
                            break;
                        case ".xls":
                            contentType = "application/vnd.ms-excel";
                            break;
                        case ".xlsx":
                            contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            break;
                        case ".csv":
                            contentType = "text/csv";
                            break;
                        default:
                            // If the extension is not recognized, return UnsupportedMediaType
                            return new UnsupportedMediaTypeResult();
                    }

                    return PhysicalFile(decryptedFileName, contentType);
                }
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }


            return NotFound();
        }
        public async Task<IActionResult> SendExternalOTP(string EmailorMobile, long linkByFP)
        {
            try
            {
                var data = await _companyProfileRepository.GetMinistryDetails();
                ViewData["Ministry"] = data.Item1.FirstOrDefault();

                string strFlag = string.Empty;

                if (!string.IsNullOrEmpty(EmailorMobile))
                {
                    string x = VaildUserName(EmailorMobile);
                    var NewDataUser = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));
                    Users userByEmailAndMob = NewDataUser.Item1;

                    if (userByEmailAndMob != null)
                    {
                        userByEmailAndMob.DecodeId = _internal.customIDataProtection.Decode(userByEmailAndMob.UserID.ToString());
                        var GetDataByEmailAndMob = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));

                        if (userByEmailAndMob.Email != null && userByEmailAndMob.Mobile != null && userByEmailAndMob.PANCardNo != null)
                        {
                            strFlag = "External";

                            var SMSSendData = await SenderForUserBySMS(
                                userByEmailAndMob.DecodeId,
                                userByEmailAndMob.Mobile,
                                userByEmailAndMob.Email,
                                userByEmailAndMob.PANCardNo,
                                userByEmailAndMob.CreatedBy.ToString(),
                                strFlag
                            );

                            var EmailSendData = await SenderForUserByEMAIL(
                                userByEmailAndMob.DecodeId,
                                userByEmailAndMob.Mobile,
                                userByEmailAndMob.Email,
                                userByEmailAndMob.PANCardNo,
                                userByEmailAndMob.CreatedBy.ToString(),
                                strFlag
                            );

                            if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                            {
                                TempData["Return_Success"] = "Record Added Successfully! OTP sent to your Email and Mobile.";
                                return RedirectToAction("OTP_Verify_External", new
                                {
                                    User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()),
                                    flag = strFlag
                                });
                            }
                            else
                            {
                                TempData["Return_Error"] = "Failed to send OTP via Email or SMS.";
                                return View();
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Email, Mobile or PAN not found.";
                            return View();
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = "User not found.";
                        return View();
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Email or Mobile is invalid.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Unexpected error: {ex.Message}";
                return View();
            }
        }

    }
}
