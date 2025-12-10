using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Helpers;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Models;
using eNiwarn.Models.Comman;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace eNiwarn.Controllers
{
    public class HelpController : BaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMailLogRepository _mailLogRepository;
        private readonly IUserRepository _userRepository;
        public HelpController(IUnitOfinternal @internal, IUnitOfWork unitOfWork, IConfiguration configuration, IUserRepository userRepository, IMailLogRepository mailLogRepository)
        {
            _internal = @internal;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _userRepository = userRepository;
            _mailLogRepository = mailLogRepository;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ClearTempData()
        {
            TempData["MaskedEmail"] = null;
            TempData["MaskedMobileNumber"] = null;
            TempData["Id_UpdateFrom"] = null;
            TempData.Clear();
            return Json(new { success = true }); // Or any appropriate response
        }
        public async Task<IActionResult> RequestForEmailMobileUpdate(int Id_UpdateFrom, string RefEmail, string RefMobile)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);

                if (Id_UpdateFrom != 0 && (RefEmail != null || RefMobile != null))
                {
                    string emailData = SessionUser.Email.Trim();
                    string MobileData = SessionUser.Mobile.Trim();
                    bool boolEmail = RefEmail == emailData;
                    bool boolMobile = RefMobile == MobileData;
                    bool boolMsg = false;
                    string strFlag = "External";

                    if (RefEmail != null)
                    {
                        if (RefEmail.ToLower() == emailData && Id_UpdateFrom == 1)
                        {
                            string DecodeId = _internal.customIDataProtection.Decode(SessionUser.UserID.ToString());

                            var EmailSendData = await SenderForUserByEMAIL(DecodeId, strFlag);
                            if (EmailSendData.Item2 != 0)
                            {
                                TempData["Id_UpdateFrom"] = Id_UpdateFrom;
                                TempData["UserID"] = SessionUser.UserID.ToString();
                                TempData["Flag"] = "Email";
                                TempData["UserID"] = DecodeId;
                                TempData["email"] = emailData;
                                TempData["maskEmail"] = CommonStaticMethod.MaskEmail(RefEmail.Trim());
                                TempData["Return_Success"] = "Your record has been found successfully. An OTP has been sent to your email address for verification. Please use the OTP to proceed.";
                                return View();
                            }
                        }
                        else
                        {
                            boolMsg = true;
                            TempData["Return_Error"] = "Incorrect email address. Please try again.";
                            return View();
                        }
                    }
                    else if (RefMobile != null)
                    {
                        if (RefMobile == MobileData && Id_UpdateFrom == 2)
                        {
                            string DecodeId = _internal.customIDataProtection.Decode(SessionUser.UserID.ToString());
                            var SMSSendData = await SenderForUserBySMS(DecodeId, strFlag);
                            if (SMSSendData.Item2 != 0)
                            {
                                TempData["Id_UpdateFrom"] = Id_UpdateFrom;
                                TempData["UserID"] = SessionUser.UserID.ToString();
                                TempData["Flag"] = "Mobile";
                                TempData["UserID"] = DecodeId;
                                TempData["mobile"] = MobileData;
                                TempData["maskMobile"] = CommonStaticMethod.MaskMobileNumber(RefMobile.Trim());
                                TempData["Return_Success"] = "Record found successfully. An OTP has been sent to your mobile for verification.";
                                return View();
                            }
                        }
                        else
                        {
                            boolMsg = true;
                            TempData["Return_Error"] = "Incorrect mobile number. Please try again.";
                            return View();
                        }
                    }
                    else if (boolMsg)
                    {
                        TempData.Peek("MaskedEmail").ToString();
                        TempData.Peek("MaskedMobileNumber").ToString();
                        TempData.Peek("Id_UpdateFrom").ToString();
                        TempData.Keep("Id_UpdateFrom");
                        TempData.Keep("MaskedEmail");
                        TempData.Keep("MaskedMobileNumber");

                        string returmMsg = "";
                        returmMsg = boolEmail ? "" : "Email Id Record  do not match - " + RefEmail + ",";
                        returmMsg += boolMobile ? "" : " Mobile Number Record do not match - " + RefMobile;
                        TempData["Return_Warning"] = returmMsg;

                        return View();
                    }
                    return View();
                }
                else
                {
                    ClearTempData();
                    var maskedEmail = CommonStaticMethod.MaskEmail(SessionUser.Email.Trim());
                    var maskedMobileNumber = CommonStaticMethod.MaskMobileNumber(SessionUser.Mobile.Trim());
                    TempData["MaskedEmail"] = maskedEmail;
                    TempData.Keep("MaskedEmail");
                    TempData["MaskedMobileNumber"] = maskedMobileNumber;
                    TempData.Keep("MaskedMobileNumber");
                    return View();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public IActionResult RequestForEmailMobileUpdate(RequestForEmailMobileUpdate requestForEmailMobileUpdate)
        {

            // var ip =HttpClient.Connection
            // _unitOfWork.commonHelp
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OTP_Verify_External(string strDecodeID, string Email, string Mobile, string Otp_Email, string Otp_Mobile)
        {
            try
            {
                if (!string.IsNullOrEmpty(strDecodeID))
                {
                    long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(strDecodeID));
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);

                    if (long_User_ID == SessionUser.UserID)
                    {
                        Boolean otpM = false;
                        string SMS_msg = "";
                        char flag;
                        if (Email != null)
                        {
                            flag = 'E';
                            var verifyData = await _userRepository.GetUsersById(Email, SessionUser.Mobile, SessionUser.PANCardNo, flag);
                            if (verifyData.Item1.EmailOTP == Otp_Email)
                            {
                                otpM = true;
                                SMS_msg = "Email OTP Match Successfully..";
                                TempData["Return_Success1"] = "Email OTP Match Successfully..";
                            }
                            else
                            {
                                SMS_msg = "Incorrect OTP. Please try again.";
                            }
                            return Json(new { success = otpM, msg = SMS_msg, flagMsg = flag }); // Or any appropriate response
                        }
                        else if (Mobile != null)
                        {
                            flag = 'M';
                            var verifyData = await _userRepository.GetUsersById(SessionUser.Email, Mobile, SessionUser.PANCardNo, flag);
                            if (verifyData.Item1.SMSOTP == Otp_Mobile)
                            {
                                otpM = true;
                                SMS_msg = "Mobile OTP Match Successfully..";
                            }
                            else
                            {
                                SMS_msg = "Invaild Mobile Number OTP..";
                            }
                            return Json(new { success = otpM, msg = SMS_msg, flagMsg = flag }); // Or any appropriate response
                        }
                        else
                        {
                            return Json(new { success = otpM, msg = "Invaid Email/Mobile Please Reset button..", flagMsg = 'P' }); // Or any appropriate response
                        }

                    }
                    else
                    {
                        return Json(new { success = false, msg = "Invaid User ID Not Match Please Reset button.." }); // Or any appropriate response
                    }
                }
                else
                {
                    return Json(new { success = false, msg = "Invaid User ID Data Please Reset button.." }); // Or any appropriate response
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message }); // Or any appropriate response
            }
        }

        [HttpPost]
        public async Task<IActionResult> Check_Verify_External_EmailAndMobile(string strDecodeID, string Email, string Mobile)
        {
            try
            {
                if (string.IsNullOrEmpty(strDecodeID))
                    return Json(new { success = false, msg = "Invalid Request" });

                    long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(strDecodeID));
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                string OTP = new Random().Next(100000, 999999).ToString();

                if (long_User_ID != SessionUser.UserID)
                    return Json(new { success = false, msg = "Invalid User" });

                bool verifyEmailAndMobile = false;
                string message = "";
                        char flag;

                if (!string.IsNullOrEmpty(Email))
                        {
                            flag = 'E';
                    var verifyData = await _userRepository.UpdateEmailAndMobileByUser(Email, SessionUser.Email, Mobile, SessionUser.Mobile, SystemIP, flag, OTP);
                            if (verifyData.Item1 == 1)
                            {
                                verifyEmailAndMobile = true;
                        message = "OTP sent to your new Email address.";
                        TempData["NewEmailOTP"] = OTP;

                        // ✅ Send OTP to new Email (pass correct user ID and newEmail)
                        await SenderForUserByEMAIL(strDecodeID, OTP, Email);
                            }
                            else
                            {
                        message = "Email already exists.";
                            }
                        }
                else if (!string.IsNullOrEmpty(Mobile))
                        {
                            flag = 'M';
                    var verifyData = await _userRepository.UpdateEmailAndMobileByUser(Email, SessionUser.Email, Mobile, SessionUser.Mobile, SystemIP, flag, OTP);
                            if (verifyData.Item1 == 1)
                            {
                                verifyEmailAndMobile = true;
                        message = "OTP sent to your new Mobile number.";
                        TempData["NewMobileOTP"] = OTP;

                        // ✅ Send OTP to New Mobile
                        await SendOTPSMSAsync(Mobile, OTP);
                        }
                        else
                        {
                        message = "Mobile number already registered.";
                        }
                    }
                    else
                    {
                    return Json(new { success = false, msg = "No Email or Mobile provided", flagMsg = 'P' });
                }

                return Json(new { success = verifyEmailAndMobile, msg = message, flagMsg = flag });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public async Task<(string, int)> SenderForUserBySMS(string user_ID, string flags)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_ID));

                if (flags != null)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);

                    string SMSOTP = new Random().Next(100000, 999999).ToString();

                    Users users = new Users();
                    users.UserID = long_User_ID;
                    users.Mobile = SessionUser.Mobile;
                    users.Email = SessionUser.Email;
                    users.PANCardNo = SessionUser.PANCardNo;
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

                    return ("Send OTP SMS ", 1);
                }
                return ("Flag is null", 0);
            }
            catch (Exception ex)
            {
                return (ex.Message, 0);
            }
        }

        public async Task<(string, int)> SenderForUserByEMAIL(string user_ID, string flags)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_ID));
                if (flags != null)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);

                    string EMAILOTP = new Random().Next(100000, 999999).ToString();

                    Users users = new Users();
                    users.UserID = long_User_ID;
                    users.Mobile = SessionUser.Mobile;
                    users.Email = SessionUser.Email;
                    users.PANCardNo = SessionUser.PANCardNo;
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
                var data = await _mailLogRepository.CreateEmailFormatBy(emailAndSMSBodyContant,null);
                return data;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = $"Error sending email: {ex.Message}";
                return (emailAndSMSBodyContant, 0, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Check_Verify_External_EmailAndMobile_OTP(string strDecodeID, string Email, string Mobile, string Otp_Email, string Otp_Mobile)
        {
            string NewMobileOTP = Convert.ToString(TempData["NewMobileOTP"]);
            string NewEmailOTP = Convert.ToString(TempData["NewEmailOTP"]);

            try
            {
                if (!string.IsNullOrEmpty(strDecodeID))
                {
                    long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(strDecodeID));
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);

                    if (long_User_ID == SessionUser.UserID)
                    {
                        Boolean otpM = false;
                        string SMS_msg = "";
                        char flag;
                        if (Email != null)
                        {
                            flag = 'E';
                            //var verifyData = await _userRepository.GetUsersById(SessionUser.Email, SessionUser.Mobile, SessionUser.PANCardNo, flag);
                            if (NewEmailOTP == Otp_Email)
                            {
                                var verifyData1 = await _userRepository.UpdateEmailAndMobileByUser1(Email, SessionUser.Email, Mobile, SessionUser.Mobile, SystemIP, flag, SessionUser.UserID);
                                if (verifyData1.Item1 == 1)
                                {
                                    otpM = true;
                                    SMS_msg = "Your email has been changed successfully. You will be redirected to the login page.";
                                }
                                else
                                {
                                    SMS_msg = "Error in User Find For Email.";
                                }
                            }
                            else
                            {
                                SMS_msg = "Invaild Email ID OTP Number..";
                            }
                            return Json(new { success = otpM, msg = SMS_msg, flagMsg = flag }); // Or any appropriate response
                        }
                        else if (Mobile != null)
                        {
                            flag = 'M';
                            //var verifyData = await _userRepository.GetUsersById(SessionUser.Email, Mobile, SessionUser.PANCardNo, flag);
                            if (NewMobileOTP == Otp_Mobile)
                            {
                                var verifyData1 = await _userRepository.UpdateEmailAndMobileByUser1(Email, SessionUser.Email, Mobile, SessionUser.Mobile, SystemIP, flag, SessionUser.UserID);
                                if (verifyData1.Item1 == 1)
                                {
                                    otpM = true;
                                    SMS_msg = "Your mobile number has been changed successfully. You will be redirected to the login page.";
                                }
                                else
                                {
                                    SMS_msg = "Error in User Find For Mobile Number.";
                                }
                            }
                            else
                            {
                                SMS_msg = "Invaild Mobile Number OTP..";
                            }
                            return Json(new { success = otpM, msg = SMS_msg, flagMsg = flag }); // Or any appropriate response
                        }
                        else
                        {
                            return Json(new { success = otpM, msg = "Invaid Email/Mobile Please Reset button..", flagMsg = 'P' }); // Or any appropriate response
                        }

                    }
                    else
                    {
                        return Json(new { success = false, msg = "Invaid User ID Not Match Please Reset button.." }); // Or any appropriate response
                    }
                }
                else
                {
                    return Json(new { success = false, msg = "Invaid User ID Data Please Reset button.." }); // Or any appropriate response
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message }); // Or any appropriate response
            }
        }

        private async System.Threading.Tasks.Task SendOTPSMSAsync(string mobileNumber, string otp)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            if (!IsSMSFired) return;

            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant
            {
                MobileNo = mobileNumber,
                SMSOTP = otp,
                QueryEvent = enumQueryEvent.OTPlogin
            };

            await SMSSenderMethod(objEmailBodyContant);
        }

        public async Task<(string, int)> SenderForUserByEMAIL(string user_ID, string otp, string newEmail = null)
        {
            bool IsEmailFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsMailFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                long long_User_ID = Convert.ToInt64(_internal.customIDataProtection.Encode(user_ID));

                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);

                Users users = new Users
                {
                    UserID = long_User_ID,
                    Mobile = SessionUser.Mobile,
                    Email = string.IsNullOrEmpty(newEmail) ? SessionUser.Email : newEmail, // ✅ Use new email if provided
                    PANCardNo = SessionUser.PANCardNo,
                    EmailOTP = otp // ✅ Use the OTP passed from main method
                };

                var updateEmailOTP = await _userRepository.UpdateByOTPEmail(users);
                if (updateEmailOTP.Item1 == 1 && IsEmailFired)
                {
                    objEmailBodyContant.MobileNo = users.Mobile;
                    objEmailBodyContant.UserID = users.UserID;
                    objEmailBodyContant.UserEmail = users.Email;
                    objEmailBodyContant.EmailOTP = users.EmailOTP;
                    objEmailBodyContant.QueryEvent = enumQueryEvent.NewUserRegistrationOTP;

                    // ✅ Send email using email sending service
                    var EmailResponse = await EmailSenderMethod(objEmailBodyContant);
                    return (EmailResponse.Item3, EmailResponse.Item2);
                }

                return ("OTP updated but email not sent", 1);
            }
            catch (Exception ex)
            {
                return (ex.Message, 0);
            }
        }

    }
}
