using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Domain.Shared;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using eNiwarn.Domain.Helpers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Drawing.Imaging;
using Microsoft.CodeAnalysis.FlowAnalysis;
using eNiwarn.Domain.Base;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // 👈 new codeW
using Microsoft.AspNetCore.Authentication.Cookies; // 👈 new code
using eNiwarn.Domain.ViewModel;
using Newtonsoft.Json;
using Azure;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Domain.Entities.Company;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Web.Razor.Parser.SyntaxTree;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.Company;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Models;
using Microsoft.Extensions.Options;
using System.Text;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;
using eNiwarn.Models.Comman;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using AspNetCore.ReportingServices.ReportProcessing.ReportObjectModel;

namespace eNiwarn.Controllers
{
    [Route("/[controller]/{action}")]
    public class LoginController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly CheckSms _checkSms;
        private readonly IMailLogRepository _mailLogRepository;
        private readonly EmailSettings _emailSettings;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfinternal _internal;
        private readonly ICompanyProfileRepository _companyProfileRepository;
        private string RoleName { get; set; }

        public LoginController(IUserRepository userRepository, IUnitOfinternal iunternal, ICompanyProfileRepository companyProfileRepository, CheckSms checkSms, IMailLogRepository mailLogRepository, IOptions<EmailSettings> emailSettings, IConfiguration configuration)
        {
            _internal = iunternal;
            _userRepository = userRepository;
            _companyProfileRepository = companyProfileRepository;
            _checkSms = checkSms;
            _mailLogRepository = mailLogRepository;
            _emailSettings = emailSettings.Value;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            ShowMinistryDetails();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Users model)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                ShowMinistryDetails();
                if (model.Email != null && model.Mobile != null && model.PANCardNo != null)
                {
                    if (!IsValidFirmPan(model.PANCardNo))
                    {
                        TempData["Return_Warning"] = "Invalid PAN format for firm/company - " + model.PANCardNo;
                        return View();
                    }
                    Random random = new Random();
                    string PhoneNum = CreateRandomKey();
                    string EmailOpt = CreateRandomKey();
                    var dataResult = await _userRepository.GetUsersByBothEMP(model);
                    Users user = new Users
                    {
                        Email = model.Email,
                        Mobile = model.Mobile,
                        PANCardNo = model.PANCardNo,
                        EmailOTP = EmailOpt,
                        SMSOTP = PhoneNum
                    };

                    if (dataResult.Item1 != null)
                    {
                        if (dataResult.Item1.PasswordHash != "" && dataResult.Item1.PasswordHash != null)
                        {
                            TempData["Return_Warning"] = "Email, Mobile and Pan Card No Already Exists";
                            return View();//Add By Narendra
                        }
                        user.UserID = dataResult.Item1.UserID;
                        _userRepository.UpdateUsers(user);
                    }
                    else
                    {
                        user.RoleID = Convert.ToInt32(Comman.RoleID.PPUser);
                        var ID = await _userRepository.InsertUsers(user);
                        if (ID.Item1 > 0)
                        {
                            user.UserID = Convert.ToInt32(ID.Item1);
                        }
                        else
                        {
                            TempData["Return_Error"] = ID.Item2;
                            return View();//Add By Narendra
                        }
                    }

                    if (IsSMSFired)
                    {
                        objEmailBodyContant.MobileNo = user.Mobile;
                        objEmailBodyContant.UserID = user.UserID;
                        objEmailBodyContant.UserEmail = user.Email;
                        objEmailBodyContant.EmailOTP = user.EmailOTP;
                        objEmailBodyContant.SMSOTP = user.SMSOTP;
                        objEmailBodyContant.QueryEvent = enumQueryEvent.NewUserRegistrationOTP;

                        var emailResponse = EmailSenderMethod(objEmailBodyContant);
                        var SMSResponse = SMSSenderMethod(objEmailBodyContant);
                    }

                    TempData["email"] = user.Email;
                    TempData["mobile"] = user.Mobile;
                    TempData["PanCardNo"] = user.PANCardNo;

                    if (user.UserID != 0)
                    {
                        TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                        return RedirectToAction("OTP_Verify", "Login", new { User_ID = _internal.customIDataProtection.Decode(user.UserID.ToString()), flag = "External" });
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Register form datas is not valid";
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

        public static bool IsValidFirmPan(string panNumber)
        {
            Regex regex = new Regex(@"^[A-Z]{3}[CPHFATBLJG]{1}[A-Z]\d{4}[A-Z]$");
            if (string.IsNullOrWhiteSpace(panNumber))
                return false;

            // Check if the PAN number matches the firm (company) format
            if (regex.IsMatch(panNumber))
            {
                // Extract the third character to determine entity type
                char thirdCharacter = panNumber[3];

                // Verify if the third character indicates a firm (company)
                if (thirdCharacter == 'F' || thirdCharacter == 'C' || thirdCharacter == 'P' || thirdCharacter == 'H' || thirdCharacter == 'T' || thirdCharacter == 'A' || thirdCharacter == 'G' || thirdCharacter == 'L' || thirdCharacter == 'J' || thirdCharacter == 'B' || thirdCharacter == 'E')
                {
                    return true;
                }
            }
            return false;
        }

        public IActionResult ForgetPassword(int id)
        {
            var data = _companyProfileRepository.GetMinistryDetails();
            ViewData["Ministry"] = data.Result.Item1.FirstOrDefault();
            ShowMinistryDetails();
            ViewBag.Id = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(string EmailorMobile, int linkByFP)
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

                        if (x == "")
                        {
                            TempData["Return_Error"] = "Email or Mobile is not valid";
                            return RedirectToAction("ForgetPassword", new { id = linkByFP });
                        }

                        var NewDataUser = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));
                        Users userByEmailAndMOb = NewDataUser.Item1;

                        if (userByEmailAndMOb != null)
                        {
                            if (userByEmailAndMOb.Email != null && userByEmailAndMOb.Mobile != null && userByEmailAndMOb.PANCardNo != null)
                            {
                                userByEmailAndMOb.DecodeId = _internal.customIDataProtection.Decode(userByEmailAndMOb.UserID.ToString());
                                strFlag = "External";
                                var SMSSendData = await SenderForUserBySMS(userByEmailAndMOb.DecodeId, userByEmailAndMOb.Mobile, userByEmailAndMOb.Email, userByEmailAndMOb.PANCardNo, userByEmailAndMOb.CreatedBy.ToString(), strFlag);
                                var EmailSendData = await SenderForUserByEMAIL(userByEmailAndMOb.DecodeId, userByEmailAndMOb.Mobile, userByEmailAndMOb.Email, userByEmailAndMOb.PANCardNo, userByEmailAndMOb.CreatedBy.ToString(), strFlag);

                                if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                                {
                                    TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                                    return RedirectToAction("OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(userByEmailAndMOb.UserID.ToString()), flag = strFlag });
                                }
                            }
                        }
                        else
                        {
                            TempData["ForgateMsg"] = "Not Found Email ID and Mobile Number ";
                            TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                        }
                    }
                    else
                    {
                        string x = VaildUserName(EmailorMobile);

                        if (x == "")
                        {
                            TempData["Return_Error"] = "Email or Mobile is not valid";
                            return RedirectToAction("ForgetPassword", new { id = linkByFP });
                        }

                        var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));
                        if (GetDataByEmailAndMob.Item2 == 1)
                        {
                            GetDataByEmailAndMob.Item1.DecodeId = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString());

                            if (GetDataByEmailAndMob.Item1.Email != null && GetDataByEmailAndMob.Item1.Mobile != null)
                            {
                                strFlag = "Internal";
                                var SMSSendData = await SenderForUserBySMS(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);
                                var EmailSendData = await SenderForUserByEMAIL(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);

                                if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                                {
                                    TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                                    return RedirectToAction("OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });
                                }
                            }
                            else
                            {
                                TempData["ForgateMsg"] = "Not Found Email ID and Mobile Number ";
                                TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                            }
                        }
                        else
                        {
                            TempData["ForgateMsg"] = GetDataByEmailAndMob.Item3;
                        }
                    }
                    return RedirectToAction("ForgetPassword", new { id = linkByFP });
                }
                else
                {
                    TempData["Return_Error"] = "Email or Mobile not Invailed";
                    return RedirectToAction("ForgetPassword", new { id = linkByFP });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> OTP_Verify(string User_ID, string flag)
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
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> OTP_Verify(Users users)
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
                        return RedirectToAction("CreatePassword", "Login", new { user_Id = verifyData.Item1.DecodeId, flag = "External" });
                    }
                    //return RedirectToAction("OTP_Verify", new { user_Id = users.DecodeId, flag = users.flag });
                }
                return RedirectToAction("OTP_Verify", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("OTP_Verify", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }

        public async Task<IActionResult> Internal_OTP_Verify(string User_ID, string flag)
        {
            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(User_ID));
                if (flag == "External")
                {
                    var data = await _userRepository.GetUsersById(long_User_ID);
					//SendOTP(data.Item1.Mobile.ToString(), long_User_ID);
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
					//SendOTP(data.Email.ToString(), long_User_ID);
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
				TempData["Return_Error"] = ex.Message;
				return View();
			}

		}

		[HttpPost]
		public async Task<IActionResult> Internal_OTP_Verify(Users_Internal users_Internal)
		{
			try
			{
				if (users_Internal != null)
				{
					Boolean otpM = false;
					Boolean otpE = false;
					string SMS_msg = "";
					string Email_msg = "";
					char flag = 'E';
					var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(users_Internal.Email, users_Internal.Mobile, flag);
					GetDataByEmailAndMob.Item1.DecodeId = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString());

					if (GetDataByEmailAndMob.Item1.SMSOTP.Trim() == users_Internal.SMSOTP.Trim())
					{
						otpM = true;
						SMS_msg = "1";
					}
					else
					{
						SMS_msg = "0";
					}

					if (GetDataByEmailAndMob.Item1.EmailOTP.Trim() == users_Internal.EmailOTP.Trim() || GetDataByEmailAndMob.Item1.SMSOTP.Trim() == users_Internal.EmailOTP.Trim())
					{
						otpE = true;
						Email_msg = "1";
					}
					else
					{
						Email_msg = "0";
					}

					TempData["email"] = users_Internal.Email;
					TempData["mobile"] = users_Internal.Mobile;
					TempData["Flag"] = "internal";

					TempData["SMS_OTP_msg_"] = SMS_msg;
					TempData["Email_OTP_msg_"] = Email_msg;

					if (otpM && otpE)
					{
						TempData["Return_Success"] = "OTP Verify Successfully";						
						return RedirectToAction("CreatePassword", "Login", new { user_Id = GetDataByEmailAndMob.Item1.DecodeId, flag = "Internal" });
					}
					return RedirectToAction("Internal_OTP_Verify", new { user_Id = GetDataByEmailAndMob.Item1.DecodeId, flag = users_Internal.flag });
				}
				return RedirectToAction("Internal_OTP_Verify", new { user_Id = users_Internal.DecodeId, flag = users_Internal.flag });
			}
			catch (Exception ex)
			{
				TempData["Return_Error"] = ex.Message;
				return RedirectToAction("Internal_OTP_Verify", new { user_Id = users_Internal.DecodeId, flag = users_Internal.flag });
			}
		}
		public async Task<IActionResult> Internal_PasswordChange_OTP_Verify(string User_ID, string flag)
		{
			try
			{
				long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(User_ID));
				if (flag == "External")
				{
					var data = await _userRepository.GetUsersById(long_User_ID);
					//SendOTP(data.Item1.Mobile.ToString(), long_User_ID);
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
					//SendOTP(data.Email.ToString(), long_User_ID);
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
                TempData["Return_Error"] = ex.Message;
                return View();
            }

        }

        [HttpPost]
		public async Task<IActionResult> Internal_PasswordChange_OTP_Verify(Users_Internal users_Internal)
        {
            try
            {
                if (users_Internal != null)
                {
                    Boolean otpM = false;
                    Boolean otpE = false;
                    string SMS_msg = "";
                    string Email_msg = "";
                    char flag = 'E';
                    var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(users_Internal.Email, users_Internal.Mobile, flag);
                    GetDataByEmailAndMob.Item1.DecodeId = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString());

                    if (GetDataByEmailAndMob.Item1.SMSOTP.Trim() == users_Internal.SMSOTP.Trim())
                    {
                        otpM = true;
                        SMS_msg = "1";
                    }
                    else
                    {
                        SMS_msg = "0";
                    }

                    if (GetDataByEmailAndMob.Item1.EmailOTP.Trim() == users_Internal.EmailOTP.Trim() || GetDataByEmailAndMob.Item1.SMSOTP.Trim() == users_Internal.EmailOTP.Trim())
                    {
                        otpE = true;
                        Email_msg = "1";
                    }
                    else
                    {
                        Email_msg = "0";
                    }

                    TempData["email"] = users_Internal.Email;
                    TempData["mobile"] = users_Internal.Mobile;
                    TempData["Flag"] = "internal";

                    TempData["SMS_OTP_msg_"] = SMS_msg;
                    TempData["Email_OTP_msg_"] = Email_msg;

                    if (otpM && otpE)
                    {
                        TempData["Return_Success"] = "OTP Verify Successfully";
						return RedirectToAction("ResetInternalPassword", "Login", new { user_Id = GetDataByEmailAndMob.Item1.DecodeId, flag = "Internal" });
                    }
                    return RedirectToAction("Internal_OTP_Verify", new { user_Id = GetDataByEmailAndMob.Item1.DecodeId, flag = users_Internal.flag });
                }
                return RedirectToAction("Internal_OTP_Verify", new { user_Id = users_Internal.DecodeId, flag = users_Internal.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("Internal_OTP_Verify", new { user_Id = users_Internal.DecodeId, flag = users_Internal.flag });
            }
        }

        public IActionResult CreatePassword(string user_Id, string flag)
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
                    return View("ForgetPassword");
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
                    return View("ForgetPassword");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePassword(Users users)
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
                                        GetDataByEmailAndMob.PasswordHash = PasswordEncode.Encoder(users.ConfirmPassword);
                                        var UpdateOTP = await _internal.user_internal.UpdateForUserPassword(GetDataByEmailAndMob);
                                    }
                                    if (GetDataByEmailAndMob.isActive == true)
                                    {
                                        TempData["Return_Success"] = "Password Create Successfully";
                                        return RedirectToAction("Website", "Home", new { Areas = "" });
                                    }
                                    TempData["Return_Success"] = "Password Create Successfully";
                                    return RedirectToAction("Website", "Home", new { Areas = "" });
                                }
                                else
                                {
                                    var data = await _userRepository.GetUsersById(long_User_ID);
                                    if (data.Item1 != null)
                                    {
                                        data.Item1.PasswordHash = PasswordEncode.Encoder(users.ConfirmPassword);
                                        await _userRepository.UpdateBycreatePassword(data.Item1);
                                    }
                                    if (data.Item1.isActive == true)
                                    {
                                        TempData["Return_Success"] = "Password Create Successfully";
                                        return RedirectToAction("Website", "Home", new { Areas = "" });
                                    }
                                    else
                                    {
                                        TempData["Return_Success"] = "Password Create Successfully";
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
                return RedirectToAction("CreatePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("CreatePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }

        public IActionResult SignIn()
        {
            try
            {
                ClaimsPrincipal _claims = HttpContext.User;
                if (_claims.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Logout");
                }
                else
                {
                    ShowMinistryDetails();
                    return View();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult RandomNoGenrate()
        {
            string strCaptcha = "";
            Random random = new Random();
            string tempData = random.Next(100000, 999999).ToString(); //generate();
            TempData["InternalCapture"] = tempData;
            TempData.Keep();
            return RedirectToAction("Login_InternalUser");
        }

        [HttpPost]
        public async Task<ActionResult> SignIn(string Email, string password, string capture)
        {
            try
            {
                var cp = "";
                if (ModelState.IsValid)
                {
                    if (TempData.ContainsKey("Capture"))
                    {
                        cp = TempData["Capture"] as string;
                    }

                    if (cp != null)
                    {
                        if (cp == capture)
                        {
                            string data = VaildUserName(Email);
                            if (data != null)
                            {
                                if (data == "")
                                {
                                    TempData["Return_Error"] = "Invalid UserName";
                                    return RedirectToAction("Website", "Home", new { Areas = "" });
                                }
                                else
                                {
                                    password = PasswordEncode.Encoder(password);
                                    var dataR = await _userRepository.checkLogin(Email, password, Convert.ToChar(data));
                                    Users modelUsers = dataR.Item1 as Users;
                                    if (modelUsers == null)
                                    {
                                        TempData["Return_Error"] = "Incorrect Password or Email / Mobile .";
                                        return RedirectToAction("Website", "Home", new { Areas = "" });
                                    }
                                    if (!modelUsers.EmailValid)
                                    {
                                        TempData["Return_Error"] = "Account is not valid ,please Create new AC it";
                                        return RedirectToAction("Register", "Login");
                                    }
                                    else
                                    {
                                        TempData["UserID"] = Convert.ToInt32(modelUsers.UserID);
                                        switch (modelUsers.Role)
                                        {
                                            case Comman.RoleID.SuperAdmin:
                                                RoleName = Convert.ToString(Comman.RoleID.SuperAdmin);
                                                break;
                                            case Comman.RoleID.Admin:
                                                RoleName = Convert.ToString(Comman.RoleID.Admin);
                                                break;
                                            case Comman.RoleID.PPUser:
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
                             new Claim(ClaimTypes.Role,  RoleName)
                         };

                                        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                                        AuthenticationProperties authenticationProperties = new AuthenticationProperties()
                                        {
                                            AllowRefresh = true,
                                            IsPersistent = modelUsers.KeepLoggedIn
                                        };
                                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                                            new ClaimsPrincipal(claimsIdentity), authenticationProperties);

                                        var companyData = await _companyProfileRepository.GetUserByIDCompanyList(modelUsers.UserID);
                                        if (companyData != null)
                                        {
                                            modelUsers.CompanyName = companyData.CompanyName;
                                        }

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
                                            DecodeId = _internal.customIDataProtection.Decode(modelUsers.UserID.ToString()),


                                        };
                                        TempData["Return_Error"] = null;

                                        HttpContext.Session.SetString("SessionUser", JsonConvert.SerializeObject(addSessionSetValues));
                                        HttpContext.Session.SetString("_UserID", _internal.customIDataProtection.Decode(modelUsers.UserID.ToString()));
                                        if (RoleName == Comman.RoleID.SuperAdmin.ToString())
                                        {
                                            return RedirectToAction("Index", "Form", new { area = "Admin" });
                                        }
                                        else if (RoleName == Comman.RoleID.Admin.ToString())
                                        {
                                            return RedirectToAction("Index", "Form", new { area = "Admin" });
                                        }
                                        else if (RoleName == Comman.RoleID.Admin.ToString())
                                        {
                                            return RedirectToAction("Index", "ProfileDashboard");
                                        }
                                        else
                                        {
                                            if (addSessionSetValues.isActive == true)
                                            {
                                                if (addSessionSetValues.CompanyName != null)
                                                {
                                                    return RedirectToAction("Index", "ProfileDashboard");
                                                }
                                                else
                                                {
                                                    TempData["Return_Success"] = "Please Create Company Profile !!";
                                                    return RedirectToAction("CompanyProfile", "ProfileDashboard");
                                                }
                                            }
                                            else
                                            {
                                                TempData["Return_Success"] = "Please Create Your Profile !!";
                                                return RedirectToAction("UserProfileCreate", "ProfileDashboard", new { user_id = addSessionSetValues.DecodeId });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Invalid Captcha";
                            return RedirectToAction("Website", "Home", new { Areas = "" });
                        }
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Login form data is not valid";
                    return RedirectToAction("Website", "Home", new { Areas = "" });
                }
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
            if (ds != null || ds != "")
            {
                TempData["msg_"] = "";
                var NewUrl = "";
                NewUrl = @Url.Action(ds, "Login", new { user_Id = TempData["id"], flag = TempData["Flag"] });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            return View();

        }

        public ActionResult ClearTempData()
        {
            string value = "";

            TempData["msg_"] = null;
            var NewUrl = "";
            if (value == "Internal")
            {
                NewUrl = @Url.Action("Login_InternalUser", "Login", new { Area = "" });
                return Json(new { result = "Redirect", url = NewUrl });
            }
            else
            {
                NewUrl = @Url.Action("Website", "Home", new { Area = "" });
                return Json(new { result = "Redirect", url = NewUrl });
            }
        }

        //public async Task<IActionResult> Logout()
        //{
        //    HttpContext.Session.Clear();
        //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        //    return RedirectToAction("Website", "Home", new { Areas = "" });
        //}
        public async Task<IActionResult> Logout()
        {
            var sessionUserJson = HttpContext.Session.GetString("SessionUser");
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (sessionUserJson != null)
                return RedirectToAction("Website", "Home", new { Areas = "" });
            else
                return RedirectToAction("Login_InternalUser", "login", new { Areas = "" });
        }
        public void TempDataMessage(string key, string alert, string value)
        {
            try
            {
                TempData.Remove(key);
                TempData.Add(key, value);
                TempData.Add("alertType", alert);
            }
            catch
            {
                Debug.WriteLine("TempDataMessage Error");
            }

        }

        public string generate()
        {
            string numbers = "1234567890";
            string characters = numbers;
            characters += numbers;

            int length = 6;
            string opt = string.Empty;
            for (int i = 0; i < length; i++)
            {
                string character = string.Empty;
                do
                {
                    int index = new Random().Next(0, characters.Length);
                    character = characters.ToCharArray()[index].ToString();
                } while (opt.IndexOf(character) != -1);
                opt += character;
            }
            return opt;

        }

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
                    //string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                    //                    @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                    //                      @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
                    string strRegex = @"^([a-zA-Z0-9_\.\-\+])+\@([a-zA-Z0-9\-]+\.)+[a-zA-Z0-9]{2,}$";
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

        #region Internal Login Funcation

        public IActionResult Login_InternalUser()
        {
            ClaimsPrincipal _claims = HttpContext.User;
            if (_claims.Identity.IsAuthenticated)
            {
                return RedirectToAction("Logout");
            }
            else
            {
                RandomNoGenrate();
                ShowMinistryDetails();
                return View();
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

        [HttpPost]
        public async Task<ActionResult> Login_InternalUser(string Email, string password, string capture)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var cp = "";

                    if (TempData.ContainsKey("InternalCapture"))
                    {
                        cp = TempData["InternalCapture"] as string;
                    }
                    if (cp != null)
                    {
                        if (cp == capture)
                        {
                            string data = VaildUserName(Email);
                            if (data != null)
                            {
                                if (data == "")
                                {
                                    TempData["Return_Error"] = "Invalid UserName";
                                    return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
                                }
                                else
                                {
                                    var SystemIP = this.HttpContext.Connection.RemoteIpAddress;
                                    password = PasswordEncode.Encoder(password);
                                    Users_Internal ObjUser = new Users_Internal();
                                    var objData = await _userRepository.checkInternalUserLogin(Email, password, Convert.ToChar(data), Convert.ToString(SystemIP));
                                    ObjUser = objData.Item1;

                                    TempData["EXCEPTION"] = objData.Item2;
                                    if (ObjUser.OutputID == 0)
                                    {
                                        TempData["Return_Error"] = ObjUser.ErrorMessage;
                                        return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
                                    }
                                    else
                                    {
                                        var addSessionSetValues = new Users_Internal
                                        {
                                            UserID = ObjUser.UserID,
                                            OfficeID = ObjUser.OfficeID,
                                            UserName = ObjUser.UserName,
                                            Designation = ObjUser.Designation,
                                            Email = ObjUser.Email,
                                            Mobile = ObjUser.Mobile,
                                            SystemIP = ObjUser.SystemIP,
                                            LastLogin = ObjUser.LastLogin,
                                            isActive = ObjUser.isActive,
                                            RoleID = ObjUser.RoleID,
                                            Roles = ObjUser.Roles,
                                            OfficeName = ObjUser.OfficeName,
                                            OfficeTypeID = ObjUser.OfficeTypeID,
                                        };
                                        HttpContext.Session.SetString("SessionInternalUser", JsonConvert.SerializeObject(addSessionSetValues));
                                        HttpContext.Session.SetString("InternalUserId", addSessionSetValues.UserID.ToString());
                                        HttpContext.Session.SetString("InternalUserName", addSessionSetValues.UserName.ToString());
                                        HttpContext.Session.SetString("InternalUserDesignation", addSessionSetValues.Designation.ToString());
                                        HttpContext.Session.SetString("InternalUserOfficeId", addSessionSetValues.OfficeID.ToString());
                                        HttpContext.Session.SetString("InternalUserOfficeTypeID", addSessionSetValues.OfficeTypeID.ToString());

                                        if (addSessionSetValues.RoleID.Count != 0)
                                        {
                                            List<int> objRoles = addSessionSetValues.RoleID;
                                            var jSonUserRole = JsonConvert.SerializeObject(objRoles);
                                            jSonUserRole = jSonUserRole.Replace("[", "").Replace("]", "");
                                            HttpContext.Session.SetString("InternalUserRoles", jSonUserRole);
                                            TempData["Return_Error"] = null;
                                            return RedirectToAction("InternalDashboard", "DashBoard", new { area = "Internal" });
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Invalid Captcha";
                            return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
                        }
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Login form data is not valid";
                    return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }

        //public IActionResult InternalChangePassword(int id)
        //{
        //    if (id > 0)
        //    {
        //        Users_Internal users = new Users_Internal();
        //        users.UserID = id;
        //        return View(users);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Website", "Home", new { Areas = "" });
        //    }
        //    return View();
        //}

        public IActionResult InternalChangePassword(string user_Id, string flag)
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
                    return View("ChangePasswordInternal");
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
                    return View("ChangePasswordInternal");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        //[HttpPost]
        //      [ValidateAntiForgeryToken]
        //      public IActionResult InternalChangePassword(Users_Internal users)
        //      {
        //          if (users.UserID != 0)
        //          {
        //              bool PassLength = true;
        //              bool PassIsUpper = true;
        //              bool PassIsLower = true;
        //              bool PassContains = true;
        //              bool PassSpecialCh = false;
        //              bool PassMatch = true;

        //              IDictionary<string, Boolean> vaildData = new Dictionary<string, Boolean>();

        //              bool RetValue = PassWordValidate(users.PasswordHash, users.ConfirmPassword);
        //              try
        //              {
        //                  if (RetValue == true)
        //                  {
        //                      users.isActive = true;
        //                      users.isDeleted = false;
        //                      users.CreatedBy = Convert.ToInt32(users.UserID);
        //                      users.SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
        //                      users.PasswordHash = PasswordEncode.Encoder(users.PasswordHash);
        //                      _internal.user_internal.UpdateAsync(users);
        //                      TempData["msg"] = users.ErrorMessage;
        //                      if (users.OutputID == 1)
        //                      {
        //                          HttpContext.Session.Clear();
        //                          HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        //                          return RedirectToAction("Website", "Home", new { Areas = "" });
        //                      }
        //                      else
        //                      {
        //                          return View(users);
        //                      }
        //                  }
        //                  else
        //                  {
        //                      TempData["msg"] = "Please Enter Strongly Password !";
        //                      return View(users);
        //                  }
        //              }
        //              catch (Exception)
        //              {
        //                  throw;
        //              }
        //              TempData["SaveMsg"] = vaildData;
        //          }
        //          else
        //          {
        //              TempData["msg_"] = "Please Login";
        //              return RedirectToAction("Website", "Home", new { Areas = "" });
        //          }
        //          return View(users);
        //      }


        [HttpPost]
        public async Task<IActionResult> InternalChangePassword(Users users)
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

                    if (users.PasswordHash != null)
                    {
                        List<KeyValuePair<string, bool>> obj_list = new List<KeyValuePair<string, bool>>();

                        if (users.PasswordHash.Length < 8 || users.PasswordHash.Length > 14)
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassLength", false));
                        }

                        if (!users.PasswordHash.Any(char.IsUpper))
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassIsUpper", false));
                        }

                        if (!users.PasswordHash.Any(char.IsLower))
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassIsLower", false));
                        }

                        if (users.PasswordHash.Contains(" "))
                        {
                            obj_list.Add(new KeyValuePair<string, bool>("PassContainsSpace", false));
                        }

                        string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
                        char[] specialCh2 = specialCh.ToCharArray();

                        // Check if the password contains any special characters using LINQ
                        PassSpecialCh = specialCh2.Any(ch => users.PasswordHash.Contains(ch));

                        obj_list.Add(new KeyValuePair<string, bool>("PassSpecialCh", PassSpecialCh));
                        if (users.PasswordHash == users.ConfirmPassword)
                        {
                            if (PassLength != false && PassIsUpper != false && PassIsLower != false && PassContains != false && PassSpecialCh != false && PassMatch != false)
                            {
                                if (users.flag == "Internal")
                                {
                                    var GetDataByEmailAndMob = await _internal.user_internal.FindAsync(long_User_ID);
                                    if (GetDataByEmailAndMob != null)
                                    {
                                        GetDataByEmailAndMob.PasswordHash = PasswordEncode.Encoder(users.ConfirmPassword);
                                        GetDataByEmailAndMob.OldPassword = PasswordEncode.Encoder(users.OldPassword);
                                    }
                                    var UpdateOTP = await _internal.user_internal.UpdateInternalUserPassword(GetDataByEmailAndMob);

                                    if (UpdateOTP.Item1 == 0)
                                    {
                                        TempData["Return_Error"] = "You Have Entered Wrong Old Password";
                                    }
                                    else
                                    {
                                        TempData["Return_Success"] = "Password Updated Successfully";
                                        return RedirectToAction("Logout");
                                    }
                                }
                                else
                                {
                                    var data = await _userRepository.GetUsersById(long_User_ID);
                                    if (data.Item1 != null)
                                    {
                                        data.Item1.PasswordHash = PasswordEncode.Encoder(users.PasswordHash);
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
                                        return RedirectToAction("Logout");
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
                return RedirectToAction("InternalChangePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("InternalChangePassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }


















        public bool PassWordValidate(string Password, string ConfirmPassword)
        {
            bool PassLength = true;
            bool PassIsUpper = true;
            bool PassIsLower = true;
            bool PassContains = true;
            bool PassSpecialCh = false;
            bool PassMatch = true;

            IDictionary<string, Boolean> vaildData = new Dictionary<string, Boolean>();
            if (Password.Length < 8 || Password.Length > 14)
            {
                PassLength = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassLength", PassLength));
            }

            if (!Password.Any(char.IsUpper))
            {
                PassIsUpper = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassIsUpper", PassIsUpper));
            }

            if (!Password.Any(char.IsLower))
            {
                PassIsLower = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassIsLower", PassIsLower));
            }

            if (Password.Contains(" "))
            {
                PassContains = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassContainsSpace", PassContains));
            }

            string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
            char[] specialCh2 = specialCh.ToCharArray();

            foreach (char ch in specialCh2)
            {
                if (Password.Contains(ch))
                {
                    PassSpecialCh = true;
                }
            }

            vaildData.Add(new KeyValuePair<string, Boolean>("PassSpecialCh", PassSpecialCh));
            if (Password == ConfirmPassword)
            {
                if (PassLength != false && PassIsUpper != false && PassIsLower != false && PassContains != false && PassSpecialCh != false && PassMatch != false)
                {
                    return true;
                }
            }
            else
            {
                PassMatch = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassMatch", PassMatch));
            }
            return false;
        }

        #endregion

        public static string CreateRandomKey()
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
                return (ex.Message, 0);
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
                return (ex.Message, 0);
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
                TempData["Return_Error"] = $"Error sending SMS: {ex.Message}";
                return (emailAndSMSBodyContant, 0, ex.Message);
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
                TempData["Return_Error"] = $"Error sending email: {ex.Message}";
                return (emailAndSMSBodyContant, 0, ex.Message);
            }
        }

        public async Task<IActionResult> ChangePasswordInternal(int id)
        {
            var data = _companyProfileRepository.GetMinistryDetails();
            ViewData["Ministry"] = data.Result.Item1.FirstOrDefault();
            ShowMinistryDetails();
            ViewBag.Id = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePasswordInternal(string EmailorMobile, int linkByFP)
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
                                return RedirectToAction("Internal_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(userByEmailAndMOb.UserID.ToString()), flag = strFlag });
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
                        var Intdata = HttpContext.Session.GetString("SessionInternalUser");
                        if (Intdata != "" && Intdata != null)
                        {
                            Users_Internal ObjUser = JsonConvert.DeserializeObject<Users_Internal>(Intdata);
                            string CheckTypeData = (x == "M") ? ObjUser.Mobile : ObjUser.Email;
                            if (EmailorMobile.ToUpper() == CheckTypeData.ToUpper())
                            {

                                var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));
                                if (GetDataByEmailAndMob.Item2 == 1)
                                {
                                    GetDataByEmailAndMob.Item1.DecodeId = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString());

                                    if (GetDataByEmailAndMob.Item1.Email != null && GetDataByEmailAndMob.Item1.Mobile != null)
                                    {
                                        strFlag = "Internal";

                                        var SMSSendData = await SenderForUserBySMS(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);
                                        var EmailSendData = await SenderForUserByEMAIL(GetDataByEmailAndMob.Item1.DecodeId, GetDataByEmailAndMob.Item1.Mobile, GetDataByEmailAndMob.Item1.Email, null, GetDataByEmailAndMob.Item1.CreatedBy.ToString(), strFlag);

                                        if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                                        {
                                            TempData["Return_Success"] = "Record Add Successfully!! and OTP Send you are Email And Mobile";
                                            return RedirectToAction("Internal_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });
                                        }
                                    }
                                    else
                                    {
                                        TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                                    }
                                }
                                else
                                {
                                    TempData["Return_Error"] = GetDataByEmailAndMob.Item3;
                                }
                            }
                            else
                            {
                                TempData["Return_Error"] = "Mobile Or Email Not Matched ";
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "Not Found Email ID and Mobile Number ";
                            return RedirectToAction("ChangePasswordInternal", new { id = linkByFP });
                        }
                    }
                    return RedirectToAction("ChangePasswordInternal", new { id = linkByFP });
                }
                else
                {
                    TempData["Return_Error"] = "Email or Mobile not Invailed";
                    return RedirectToAction("ChangePasswordInternal", new { id = linkByFP });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return View();
            }
        }

        public IActionResult UpdateInternalPassword(string user_Id, string flag)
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
                    return View("ChangePasswordInternal");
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
                    return View("ChangePasswordInternal");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateInternalPassword(Users users)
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

                        // Check if the password contains any special characters using LINQ
                        PassSpecialCh = specialCh2.Any(ch => users.Password.Contains(ch));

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
                                    else
                                    {
                                        TempData["Return_Success"] = "Password Updated Successfully";
                                        return RedirectToAction("Logout");
                                    }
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
                                        return RedirectToAction("Logout");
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
                return RedirectToAction("UpdateInternalPassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("UpdateInternalPassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }

        public IActionResult FeedBackCreate()
        {
            ShowMinistryDetails();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> FeedBackCreate(UserFeedback userFeedback, string UserMessage, string capture)
        {

            try
            {
                var cp = "";
                if (TempData.ContainsKey("Capture"))
                {
                    cp = TempData["Capture"] as string;
                }
                if (cp != null)
                {
                    if (cp == capture)
                    {
                        var result = await _userRepository.FeedBackCreate(userFeedback, UserMessage, capture);
                        if (result.Item1 != 0)
                        {
                            TempData["SuccessMessage"] = result.Item2;
                            return RedirectToAction("Website", "Home", new { Areas = "" });
                        }
                        else
                        {
                            TempData["WarningMessage"] = result.Item2;
                            return RedirectToAction("Website", "Home", new { Areas = "" });
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = "Invalid Captcha";
                        return RedirectToAction("Website", "Home", new { Areas = "" });
                    }
                }
                return RedirectToAction("Website", "Home", new { Areas = "" });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
                return RedirectToAction("Website", "Home", new { Areas = "" });
            }

        }
		public async Task<IActionResult> SendInternalOTP(string EmailorMobile, long linkByFP)
        {
            try
            {
				var data = await _companyProfileRepository.GetMinistryDetails();
				ViewData["Ministry"] = data.Item1.FirstOrDefault();

                string strFlag = string.Empty;

                if (!string.IsNullOrEmpty(EmailorMobile))
                {
                    if (linkByFP == 0)
                    {
                        string x = VaildUserName(EmailorMobile);
                        var NewDataUser = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));
						Users userByEmailAndMob = NewDataUser.Item1;

						if (userByEmailAndMob != null)
						{
							userByEmailAndMob.DecodeId = _internal.customIDataProtection.Decode(userByEmailAndMob.UserID.ToString());
							var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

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
									return RedirectToAction("Internal_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });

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
                        string x = VaildUserName(EmailorMobile);
						var sessionData = HttpContext.Session.GetString("SessionInternalUser");
						var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

						if (!string.IsNullOrEmpty(sessionData))
                        {
							Users_Internal internalUser = JsonConvert.DeserializeObject<Users_Internal>(sessionData);
							string expectedValue = (x == "M") ? internalUser.Mobile : internalUser.Email;

							if (EmailorMobile.ToUpper() == expectedValue.ToUpper())
							{
								var internalUserData = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

								if (internalUserData.Item2 == 1)
								{
									internalUserData.Item1.DecodeId = _internal.customIDataProtection.Decode(internalUserData.Item1.UserID.ToString());

									if (internalUserData.Item1.Email != null && internalUserData.Item1.Mobile != null)
									{
										strFlag = "Internal";

										var SMSSendData = await SenderForUserBySMS(
											internalUserData.Item1.DecodeId,
											internalUserData.Item1.Mobile,
											internalUserData.Item1.Email,
											null,
											internalUserData.Item1.CreatedBy.ToString(),
											strFlag
										);

										var EmailSendData = await SenderForUserByEMAIL(
											internalUserData.Item1.DecodeId,
											internalUserData.Item1.Mobile,
											internalUserData.Item1.Email,
											null,
											internalUserData.Item1.CreatedBy.ToString(),
											strFlag
										);

										if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
										{
											TempData["Return_Success"] = "Record Added Successfully! OTP sent to your Email and Mobile.";

											return RedirectToAction("Internal_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });

										}
										else
										{
											TempData["Return_Error"] = "Failed to send OTP via Email or SMS.";
											return View();
										}
									}
									else
									{
										TempData["Return_Error"] = "Email or Mobile not found.";
										return View();
									}
								}
								else
								{
									TempData["Return_Error"] = internalUserData.Item3;
									return View();
								}
							}
							else
							{
								TempData["Return_Error"] = "Provided Email or Mobile does not match session data.";
								return View();
							}
						}
						else
						{
							TempData["Return_Error"] = "Session expired or user data not found.";
							return View();
						}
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
		public async Task<IActionResult> SendInternalPasswordChangeOTP(string EmailorMobile, long linkByFP)
		{
			try
			{
				var data = await _companyProfileRepository.GetMinistryDetails();
				ViewData["Ministry"] = data.Item1.FirstOrDefault();

				string strFlag = string.Empty;

				if (!string.IsNullOrEmpty(EmailorMobile))
				{
					if (linkByFP == 0)
					{
						string x = VaildUserName(EmailorMobile);
						var NewDataUser = await _userRepository.GetUsersById(EmailorMobile, EmailorMobile, EmailorMobile, Convert.ToChar(x));
						Users userByEmailAndMob = NewDataUser.Item1;

						if (userByEmailAndMob != null)
						{
							userByEmailAndMob.DecodeId = _internal.customIDataProtection.Decode(userByEmailAndMob.UserID.ToString());
							var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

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
									return RedirectToAction("Internal_PasswordChange_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });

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
						string x = VaildUserName(EmailorMobile);
						var sessionData = HttpContext.Session.GetString("SessionInternalUser");
                                var GetDataByEmailAndMob = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

						if (!string.IsNullOrEmpty(sessionData))
						{
							Users_Internal internalUser = JsonConvert.DeserializeObject<Users_Internal>(sessionData);
							string expectedValue = (x == "M") ? internalUser.Mobile : internalUser.Email;

							if (EmailorMobile.ToUpper() == expectedValue.ToUpper())
							{
								var internalUserData = await _internal.user_internal.GetInternalUsersById(EmailorMobile, EmailorMobile, Convert.ToChar(x));

								if (internalUserData.Item2 == 1)
                                {
									internalUserData.Item1.DecodeId = _internal.customIDataProtection.Decode(internalUserData.Item1.UserID.ToString());

									if (internalUserData.Item1.Email != null && internalUserData.Item1.Mobile != null)
                                    {
                                        strFlag = "Internal";

										var SMSSendData = await SenderForUserBySMS(
											internalUserData.Item1.DecodeId,
											internalUserData.Item1.Mobile,
											internalUserData.Item1.Email,
											null,
											internalUserData.Item1.CreatedBy.ToString(),
											strFlag
										);

										var EmailSendData = await SenderForUserByEMAIL(
											internalUserData.Item1.DecodeId,
											internalUserData.Item1.Mobile,
											internalUserData.Item1.Email,
											null,
											internalUserData.Item1.CreatedBy.ToString(),
											strFlag
										);

                                        if (SMSSendData.Item2 != 0 && EmailSendData.Item2 != 0)
                                        {
											TempData["Return_Success"] = "Record Added Successfully! OTP sent to your Email and Mobile.";

											return RedirectToAction("Internal_PasswordChange_OTP_Verify", new { User_ID = _internal.customIDataProtection.Decode(GetDataByEmailAndMob.Item1.UserID.ToString()), flag = strFlag });

                                    }
                                    else
                                    {
											TempData["Return_Error"] = "Failed to send OTP via Email or SMS.";
											return View();
										}
									}
									else
									{
										TempData["Return_Error"] = "Email or Mobile not found.";
										return View();
                                    }
                                }
                                else
                                {
									TempData["Return_Error"] = internalUserData.Item3;
									return View();
								}
							}
							else
							{
								TempData["Return_Error"] = "Provided Email or Mobile does not match session data.";
								return View();
                                }
                            }
                            else
                            {
							TempData["Return_Error"] = "Session expired or user data not found.";
							return View();
						}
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

		//public IActionResult InternalCreatePassword(string user_Id, string flag)
		//{
		//	try
		//	{
		//		if (string.IsNullOrEmpty(user_Id))
		//		{
		//			TempData["Return_Error"] = "User ID is required";
		//			return View("ForgetPassword");
		//		}

		//		long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_Id));

		//		if (flag == "Internal")
		//		{
		//			if (long_User_ID > 0)
		//			{
		//				Users_Internal users = new Users_Internal
		//				{
		//					UserID = long_User_ID,
		//					flag = flag,
		//					DecodeId = user_Id
		//				};
		//				TempData["id"] = user_Id;
		//				TempData["Flag"] = flag;
		//				ShowMinistryDetails();
		//				return View(users);
		//			}
		//			return View("ForgetPassword");
		//		}
		//		else
		//		{
		//			if (long_User_ID > 0)
		//			{
		//				Users_Internal users = new Users_Internal
		//				{
		//					UserID = long_User_ID,
		//					flag = flag,
		//					DecodeId = user_Id
		//				};
		//				TempData["id"] = user_Id;
		//				TempData["Flag"] = flag;
		//				ShowMinistryDetails();
		//				return View(users);
		//			}
		//			return View("ForgetPassword");
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		TempData["Return_Error"] = ex.Message;
		//		return View("ForgetPassword");
		//	}
		//}
		//[HttpPost]
		//public async Task<IActionResult> InternalCreatePassword(Users_Internal users)
		//{
		//	try
		//	{

		//		if (string.IsNullOrEmpty(users.DecodeId))
		//		{
		//			TempData["Return_Error"] = "User ID is required";
		//			return RedirectToAction("InternalCreatePassword", new { user_Id = users.DecodeId, flag = users.flag });
		//		}


		//		long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(users.DecodeId));

		//		if (long_User_ID != 0)
		//		{
		//			List<KeyValuePair<string, bool>> obj_list = new List<KeyValuePair<string, bool>>();

		//			if (!string.IsNullOrEmpty(users.Password))
		//			{

		//				if (users.Password.Length < 8 || users.Password.Length > 14)
		//				{
		//					obj_list.Add(new KeyValuePair<string, bool>("PassLength", false));
		//				}
		//				if (!users.Password.Any(char.IsUpper))
		//				{
		//					obj_list.Add(new KeyValuePair<string, bool>("PassIsUpper", false));
		//				}
		//				if (!users.Password.Any(char.IsLower))
		//				{
		//					obj_list.Add(new KeyValuePair<string, bool>("PassIsLower", false));
		//				}
		//				if (users.Password.Contains(" "))
		//				{
		//					obj_list.Add(new KeyValuePair<string, bool>("PassContainsSpace", false));
		//				}

		//				string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
		//				bool PassSpecialCh = users.Password.Any(ch => specialCh.Contains(ch));
		//				obj_list.Add(new KeyValuePair<string, bool>("PassSpecialCh", PassSpecialCh));

		//				bool PassMatch = users.Password == users.ConfirmPassword;
		//				if (!PassMatch)
		//				{
		//					obj_list.Add(new KeyValuePair<string, bool>("PassMatch", false));
		//				}


		//				bool isValid = !obj_list.Any(kvp => kvp.Value == false);

		//				if (isValid)
		//				{
		//					if (users.flag == "Internal")
		//					{
		//						var GetDataByEmailAndMob = await _internal.user_internal.FindAsync(long_User_ID);
		//						if (GetDataByEmailAndMob != null)
		//						{
		//							GetDataByEmailAndMob.PasswordHash = PasswordEncode.Encoder(users.ConfirmPassword);
		//							await _internal.user_internal.UpdateForUserPassword(GetDataByEmailAndMob);
		//						}
		//						var UpdateOTP = await _internal.user_internal.UpdateForUserPassword(GetDataByEmailAndMob);
		//						if (UpdateOTP.Item1 == 0)
		//						{
		//							TempData["Return_Error"] = "You Have Entered Wrong Old Password";
		//						}
		//						TempData["Return_Success"] = "Password Created Successfully";
		//						return RedirectToAction("Logout");

		//						//if (GetDataByEmailAndMob.isActive == true)
		//						//{
		//						//	TempData["Return_Success"] = "Password Created Successfully";
		//						//	return RedirectToAction("Website", "Home", new { Areas = "" });

		//						//}
		//						//TempData["Return_Success"] = "Password Create Successfully";
		//						//return RedirectToAction("Website", "Home", new { Areas = "" });
		//					}
		//					else
		//					{
		//						var data = await _userRepository.GetUsersById(long_User_ID);
		//						if (data.Item1 != null)
		//						{
		//							data.Item1.PasswordHash = PasswordEncode.Encoder(users.ConfirmPassword);
		//							await _userRepository.UpdateBycreatePassword(data.Item1);
		//						}
		//						var data2 = _userRepository.UpdateBycreatePassword(data.Item1);
		//						if (data2.Result.Item1 == 0)
		//						{
		//							TempData["Return_Error"] = "You Have Entered Wrong Old Password";
		//						}
		//						else
		//						{
		//							TempData["Return_Success"] = "Password Updated Successfully";
		//							HttpContext.Session.Clear();
		//							await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
		//							return RedirectToAction("Website", "Home", new { Areas = "" });
		//						}


		//						//if (data.Item1.isActive == true)
		//						//{
		//						//	TempData["Return_Success"] = "Password Created Successfully";
		//						//	return RedirectToAction("Website", "Home", new { Areas = "" });
		//						//}
		//						//else
		//						//{
		//						//	TempData["Return_Success"] = "Password Create Successfully";
		//						//	return RedirectToAction("Website", "Home", new { Areas = "" });
		//						//}
		//					}


		//				}
		//				else
		//				{

		//					string serializedData = JsonConvert.SerializeObject(obj_list, new KeyValuePairConverter());
		//					TempData["SaveMsgAsSe"] = serializedData;
		//				}
		//			}

		//		}
		//		else
		//		{
		//			TempData["Return_Error"] = "User ID is not valid.";
		//		}


		//		return RedirectToAction("InternalCreatePassword", new { user_Id = users.DecodeId, flag = users.flag });
		//	}
		//	catch (Exception ex)
		//	{
		//		TempData["Return_Error"] = ex.Message;
		//		return RedirectToAction("InternalCreatePassword", new { user_Id = users.DecodeId, flag = users.flag });
		//	}
		//}

		public IActionResult ResetInternalPassword(string user_Id, string flag)
		{
			try
			{
				long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_Id));
				if (flag == "Internal")
				{
					if (long_User_ID > 0)
					{
						Users_Internal users = new Users_Internal();
						users.UserID = long_User_ID;
						users.flag = flag;
						users.DecodeId = user_Id;
						TempData["id"] = user_Id;
						TempData["Flag"] = flag;
						ShowMinistryDetails();
						return View(users);
					}
					return View("ResetInternalPassword");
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
					return View("ResetInternalPassword");
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}	

		[HttpPost]
		public async Task<IActionResult> ResetInternalPassword(Users_Internal users)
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

						// Check if the password contains any special characters using LINQ
						PassSpecialCh = specialCh2.Any(ch => users.Password.Contains(ch));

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
									else
									{
										TempData["Return_Success"] = "Password Updated Successfully";
										return RedirectToAction("Logout");
									}
								}
								//else
								//{
								//	var data = await _userRepository.GetUsersById(long_User_ID);
								//	if (data.Item1 != null)
								//	{
								//		data.Item1.PasswordHash = PasswordEncode.Encoder(users.PasswordHash);
								//		data.Item1.OldPassword = PasswordEncode.Encoder(users.OldPassword);
								//	}
								//	var data2 = _userRepository.UpdateExternalUserPassword(data.Item1);
								//	if (data2.Result.Item1 == 0)
								//	{
								//		TempData["Return_Error"] = "You Have Entered Wrong Old Password";
								//	}
								//	else
								//	{
								//		TempData["Return_Success"] = "Password Updated Successfully";
								//		return RedirectToAction("Logout");
								//	}
								//}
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
				return RedirectToAction("InternalResetPassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message;
				return RedirectToAction("InternalResetPassword", new { user_Id = users.DecodeId, flag = users.flag });
            }
        }


    }
}