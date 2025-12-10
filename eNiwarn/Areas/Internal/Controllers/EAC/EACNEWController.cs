using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Data.DataAccess.Report;
using eNiwarn.Areas.Internal.Controllers;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Microsoft.DotNet.MSIdentity.Shared;
using eNiwarn.Models;
using System.Xml.Linq;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Controllers;
using QRCoder;
using System.Drawing;
using System.Data;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;
using Org.BouncyCastle.Asn1.Pkcs;

namespace eNiwarn.Areas.Internal.Controllers.EAC
{
    public class EACNEWController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly ICommonReposotory _ICommonReposotory;
        private readonly IMailLogRepository _IMailLogRepository;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        public EACNEWController(IConfiguration configuration, IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, ICommonReposotory iCommonReposotory, IMailLogRepository mailLogRepository, IMovementHistroyReport
            movementHistroyReport, IAdminUnitOfWork adminUnitOfWork)
        {
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _ICommonReposotory = iCommonReposotory;
            _IMailLogRepository = mailLogRepository;
            _movementHistroyReport = movementHistroyReport;
            _AdunitOfWork = adminUnitOfWork;
        }

        //public ActionResult ValidateUser()
        //{
        //    try
        //    {
        //        var data = HttpContext.Session.GetString("SessionInternalUser");
        //        if (!string.IsNullOrEmpty(data))
        //        {
        //            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
        //            if (UserId == null)
        //            {
        //                return RedirectToAction("Login_InternalUser", "Login");
        //            }
        //            SP_IN_Get_Count_Application_EACHistory();
        //            return View();
        //        }
        //        else
        //        {
        //            return RedirectToAction("Login_InternalUser", "Login");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
        //        return View();
        //    }
        //}

        public IActionResult NewEAC_Grid(string EAC_TypeCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "NEW_EAC", System.DateTime.Now, 0);
                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                dataList = Data.Result.ToList();
                ViewBag.EAC_TypeCode = "";
                if (EAC_TypeCode != null && EAC_TypeCode != "")
                {
                    ViewBag.EAC_TypeCode = EAC_TypeCode;
                    dataList = dataList.Where(x => x.EAC_Types.EAC_Type == EAC_TypeCode).ToList();
                }
                return View(dataList.AsEnumerable());
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public IActionResult ScheduleEAC_Grid()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "Schedule_EAC", System.DateTime.Now, 0);
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    TempData["Return_Success"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                else
                {
                    TempData["Return_Error"] = ReturnMessage;
                }
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ScheduleEAC_View(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "NEW_EAC_View");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ReScheduleEAC_View(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ReScheduleEAC_View");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> APCEAC_View(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "NEW_EAC_View");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ScheduleEAC(Int64 ApplicationCode)
        {
            try
            {
                var ResRestriction = await _internal.evaluationStageDetails.CheckRestrictionEO_ForceEACProcess(ApplicationCode);
                if (ResRestriction.Item1 == 0)
                {
                    TempData["Return_Warning"] = ResRestriction.Item2;
                    return RedirectToAction("NewEAC_Grid", "EACNEW");
                }
                else
                {
                EACNo_Prefix();
                var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                ViewData["Holidays"] = rData.Item1;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(ApplicationCode);
                ViewBag.EACMeetingModeType = MeetingMode.Item1;
                var avg = ViewData["abc"] as List<EAC_Schedule>;
                ViewData["abc"] = avg;
                return View(Data.Result);
            }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ScheduleEAC(ApplicationBasicDetails AppDetail, string ModeType)

        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
            MailLogs ObjData = new MailLogs();

            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var DataR = _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                List<ApplicationBasicDetails> ListofData = new List<ApplicationBasicDetails>();
                ListofData.Add(DataR.Result);
                List<EAC_Schedule> objTimeSlot = new List<EAC_Schedule>();
                var result = await _internal.EACNew.sp_IN_MailBodyContent("SCHEDULE");
                MailBodyContent objMDData = result.Item1.FirstOrDefault() as MailBodyContent;
                if (result.Item2 == 1)
                {
                    var TimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                    objTimeSlot = TimeSlot.ToList();
                    string EACTime = objTimeSlot.Where(x => x.TimeSlotID == AppDetail.EAC_Schedule.EAC_TimeSlotID).FirstOrDefault().TimeSlot.Split("-")[0];

                    if (AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                    {
                        string scheduleContent_Online = "<table> <thead> <tr> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC DATE</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC TIME</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> ONLINE METTING LINK</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC MEETING NO</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC MEETING PASSWORD</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Meeting Mode</th> </tr> </thead> <tbody> <tr> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy") + "</td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + EACTime + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> <a href=" + AppDetail.EAC_Schedule.WebexLink + " target='_blank'>" + AppDetail.EAC_Schedule.WebexLink + "</a></td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_MeetingNo + "</td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_MeetingPassword + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Online</td> </tr> </tbody></table>";
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", AppDetail.EAC_Schedule.EAC_No + AppDetail.EAC_Schedule.EAC_No_Prefix);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_OFFICE_ADDRESS", AppDetail.OfficeName);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_NUMBER", AppDetail.EAC_Schedule.EAC_MeetingNo);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_TYPE_MODE_NAME", "Online");
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_PASSWORD", AppDetail.EAC_Schedule.EAC_MeetingPassword);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_LINK", AppDetail.EAC_Schedule.WebexLink);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DATE", AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy"));
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DTBERE", AppDetail.EAC_Schedule.EAC_Date.AddDays(-1).ToString("dd-MM-yyyy"));
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TIME", EACTime);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_SCHEDULE_TABLE_CONTENT", scheduleContent_Online);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_Type", AppDetail.EAC_Types.EAC_Type);
                    }
                    //else if (AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.offline)
                    //{
                    //    string scheduleContent_Offline = "<table> <thead> <tr> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC DATE</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC TIME</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Meeting Mode</th> </tr> </thead> <tbody> <tr> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy") + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>" + EACTime + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Offline</td> </tr> </tbody></table>";
                    //    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", AppDetail.EAC_Schedule.EAC_No);
                    //    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_TYPE_MODE_NAME", "Offline");
                    //    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DATE", AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy"));
                    //    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TIME", EACTime);
                    //    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_SCHEDULE_TABLE_CONTENT", scheduleContent_Offline);
                    //}

                    string myString = IterateListDataForPreview(ListofData);
                    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TABLE_DATA", myString);
                }

                if (ModeType == "Preview")
                {
                    ViewData["TemplateBody"] = objMDData.TemplateBody;
                    ViewData["JavaScriptFunction"] = "ShowSuccessMsg();";
                    var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                    ViewData["Holidays"] = rData.Item1;
                    ViewBag.SET_EAC_Date = AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy");
                    ViewBag.SET_EAC_SLOT = AppDetail.EAC_Schedule.EAC_TimeSlotID;
                    var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(AppDetail.ApplicationCode);
                    ViewBag.EACMeetingModeType = MeetingMode.Item1;
                    EACNo_Prefix();
                    return View(DataR.Result);
                }
                else
                {
                    var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                    ViewData["Holidays"] = rData.Item1;
                    AppDetail.EAC_Schedule.CreatedBy = UserId;
                    AppDetail.EAC_Schedule.isActive = true;
                    AppDetail.EAC_Schedule.EAC_No = AppDetail.EAC_Schedule.EAC_No + AppDetail.EAC_Schedule.EAC_No_Prefix;
                    AppDetail.EAC_Schedule.Query = "EAC_Schedule_Generate";
                    var Data = await _internal.EACNew.SP_IN_EAC_Schedule(AppDetail);
                    if (AppDetail.OutputID == 1)
                    {
                        if (objMDData.TemplateBody != "" && ListofData.FirstOrDefault().PPUserEmail != null && ListofData.FirstOrDefault().PPUserEmail != "")
                        {
                            var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                            // var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                            objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                            objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                            objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                            //objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                            objEmailBodyContant.MailBCC = AppDetail.EAC_Schedule.EmailBCC;
                            objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                            objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                            objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                            objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                            objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                            objEmailBodyContant.EACNo = AppDetail.EAC_Schedule.EAC_No;
                            objEmailBodyContant.Date = AppDetail.EAC_Schedule.EAC_Date.ToString("dd/MM/yyyy");
                            objEmailBodyContant.Time = objTimeSlot.Where(p => p.TimeSlotID == AppDetail.EAC_Schedule.EAC_TimeSlotID).FirstOrDefault().TimeSlot;
                            objEmailBodyContant.Online_OffLine = AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == 2 ? "Offline" : "Online";

                            if (IsSMSFired && AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                            {
                                ObjData.Id = 0;
                                ObjData.ToUser = ListofData.FirstOrDefault().PPUserEmail;
                                ObjData.Subject = "EAC Schedule_PP Meeting Details";
                                ObjData.MailType = "EAC_SCHEDULE_PP";
                                ObjData.ApplicationCode = AppDetail.ApplicationCode;
                                ObjData.TemplateBody = objMDData.TemplateBody;
                                ObjData.CreatedBy = UserId;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.EACScheduled;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                objEmailBodyContant.EACTemplateBody = objMDData.TemplateBody;
                                var Mail_result = await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);

                                if (Mail_result.Item2 == 0)
                                {
                                    AppDetail.ErrorMessage = AppDetail.ErrorMessage + "Mail Error:" + Mail_result.Item2;
                                }
                                else
                                {
                                    AppDetail.ErrorMessage = AppDetail.ErrorMessage + "Mail Success:" + Mail_result.Item2;
                                }
                            }
                        }
                        else
                        {
                            AppDetail.ErrorMessage = AppDetail.ErrorMessage + "Mail Error:Mail Template Or Email not found.";
                        }
                    }
                    ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();

                    ViewData["ReturnValue"] = AppDetail.OutputID;
                    TempData["Return_Success"] = AppDetail.ErrorMessage;//vinita
                    ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                    SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                    if (AppDetail.OutputID != 0)
                    {
                        return RedirectToAction("ScheduleEAC_Grid", "EACNEW");
                    }
                    else
                    {
                        TempData["Return_Error"] = AppDetail.ErrorMessage;
                    }
                    var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                    EACNo_Prefix();
                    return View(Data1);
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public IActionResult ReScheduleEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "ReSchedule_EAC", System.DateTime.Now, 0);
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ReScheduleEAC(Int64 ApplicationCode, int CountInc)
        {
            try
            {
                //ValidateUser();
                EACNo_Prefix();
                ByPassRescheduleValue();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                int EAC_Count = Data.EAC_Details.EAC_Count;
                Data.EAC_Schedule.ByPassRescheduleCount = CountInc == 1 ? true : false;
                if (EAC_Count == 0)
                {
                    if (CountInc > 0)
                    {
                        TempData["Return_Error"] = "EAC Chances Exhausted. Please Contact Administrator to increase the EAC Chances";
                        return RedirectToAction("CancelEACIndex", "EACNEW");
                    }
                    else
                    {
                        TempData["Return_Error"] = "EAC Chances Exhausted. Please Contact Administrator to increase the EAC Chances";
                        return RedirectToAction("DecisionEACIndex", "EACNEW");
                    }

                }
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(ApplicationCode);
                ViewBag.EACMeetingModeType = MeetingMode.Item1;
                Data.EAC_Schedule.EAC_MeetingModeTypeCode = 0;
                ViewData["Holidays"] = rData.Item1;
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                var avg = ViewData["abc"] as List<EAC_Schedule>;
                ViewData["abc"] = avg;
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }
        public void ByPassRescheduleValue()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", B_Value = true},
                    new Domain.Entities.Common.CommonChar { Name = "NO", B_Value = false}
                };
            ViewBag.ByPassRescheduleValue = CommonChar;
        }
        [HttpPost]
        public async Task<IActionResult> ReScheduleEAC(ApplicationBasicDetails AppDetail, string ModeType)
        {
            try
            {


                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                ByPassRescheduleValue();
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var TimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                List<EAC_Schedule> objTimeSlot = new List<EAC_Schedule>();
                objTimeSlot = TimeSlot.ToList();
                EACNo_Prefix();

                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                List<ApplicationBasicDetails> ListofData = new List<ApplicationBasicDetails>();
                ListofData.Add(Data.Result);
                var result = await _internal.EACNew.sp_IN_MailBodyContent("RESCHEDULE");
                MailBodyContent objMDData = result.Item1.FirstOrDefault() as MailBodyContent;
                if (result.Item2 == 1)
                {
                    bool IsMailFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsMailFire").Value);
                    string EACTime = objTimeSlot.Where(x => x.TimeSlotID == AppDetail.EAC_Schedule.EAC_TimeSlotID).FirstOrDefault().TimeSlot.Split("-")[0];
                    if (AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                    {
                        string scheduleContent_Online = "<table> <thead> <tr> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC DATE</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC TIME</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> ONLINE METTING LINK</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC MEETING NO</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> EAC MEETING PASSWORD</th> <th style='color: #000; font-weight: 600; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Meeting Mode</th> </tr> </thead> <tbody> <tr> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy") + "</td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + EACTime + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> <a href=" + AppDetail.EAC_Schedule.WebexLink + " target='_blank'>" + AppDetail.EAC_Schedule.WebexLink + "</a></td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_MeetingNo + "</td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'> " + AppDetail.EAC_Schedule.EAC_MeetingPassword + " </td> <td style='color: #000; border: 1px solid #d3d3d3; border-collapse: collapse; padding: 5px 10px;'>Online</td> </tr> </tbody></table>";
                        //objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", AppDetail.EAC_Schedule.EAC_No);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", AppDetail.EAC_Schedule.EAC_No + AppDetail.EAC_Schedule.EAC_No_Prefix);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_NUMBER", AppDetail.EAC_Schedule.EAC_MeetingNo);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_TYPE_MODE_NAME", "Online");
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_PASSWORD", AppDetail.EAC_Schedule.EAC_MeetingPassword);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_LINK", AppDetail.EAC_Schedule.WebexLink);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DTBERE", AppDetail.EAC_Schedule.EAC_Date.AddDays(-1).ToString("dd-MM-yyyy"));
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DATE", AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy"));
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TIME", EACTime);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_SCHEDULE_TABLE_CONTENT", scheduleContent_Online);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_OFFICE_ADDRESS", AppDetail.OfficeName);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_Type", AppDetail.EAC_Types.EAC_Type);
                    }


                    string myString = IterateListDataForPreview(ListofData);
                    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TABLE_DATA", myString);

                }

                if (ModeType == "Preview")
                {
                    var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(AppDetail.ApplicationCode);
                    ViewBag.EACMeetingModeType = MeetingMode.Item1;
                    ViewData["TemplateBody"] = objMDData.TemplateBody;
                    ViewData["JavaScriptFunction"] = "ShowSuccessMsg();";
                    var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                    ViewData["Holidays"] = rData.Item1;
                    ViewBag.SET_EAC_Date = AppDetail.EAC_Schedule.EAC_Date.ToString("dd-MM-yyyy");
                    ViewBag.SET_EAC_SLOT = AppDetail.EAC_Schedule.EAC_TimeSlotID;
                    return View(Data.Result);
                }
                else
                {

                    // AppDetail.EAC_Schedule.ByPassRescheduleCount = false;
                    AppDetail.EAC_Schedule.CreatedBy = UserId;
                    AppDetail.EAC_Schedule.isActive = true;
                    AppDetail.EAC_Schedule.Query = "EAC_ReSchedule_Generate";
                    AppDetail.EAC_Schedule.EAC_No = AppDetail.EAC_Schedule.EAC_No + AppDetail.EAC_Schedule.EAC_No_Prefix;

                    var Datar = await _internal.EACNew.SP_IN_EAC_Schedule(AppDetail);
                    var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                    //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);
                    if (IsSMSFired && AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                    {
                        objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                        objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                        objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                        objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                        objEmailBodyContant.MailBCC = AppDetail.EAC_Schedule.EmailBCC;

                        objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                        objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                        objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                        objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                        objEmailBodyContant.EACNo = AppDetail.EAC_Schedule.EAC_No;
                        objEmailBodyContant.Date = AppDetail.EAC_Schedule.EAC_Date.ToString("dd/MM/yyyy");
                        objEmailBodyContant.Time = objTimeSlot.Where(p => p.TimeSlotID == AppDetail.EAC_Schedule.EAC_TimeSlotID).FirstOrDefault().TimeSlot;
                        objEmailBodyContant.Online_OffLine = AppDetail.EAC_Schedule.WebexLink == null ? "Offline" : "Online";
                    }
                    ViewBag.EACTimeSlot = objTimeSlot;
                    ViewData["ReturnValue"] = AppDetail.OutputID;
                    TempData["Return_Success"] = AppDetail.ErrorMessage;
                    ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                    SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                    if (AppDetail.OutputID != 0)
                    {
                        if (IsSMSFired && AppDetail.EAC_Schedule.EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.EACReschdules;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            objEmailBodyContant.EACTemplateBody = objMDData.TemplateBody;
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                        if (AppDetail.EAC_Schedule.ByPassRescheduleCount == true)
                        {
                            return RedirectToAction("CancelEACIndex", "EACNEW");
                        }
                        else
                        {
                            return RedirectToAction("ReScheduleEACIndex", "EACNEW");
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                    }
                    var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                    return View(Data1);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> RevisedReportEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ObjList = new List<ApplicationBasicDetails>();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "RevisedReportEAC", System.DateTime.Now, 0);
                Data.Where(x => x.EAC_Details.RR_PP_RevisedReportFilePath != null).ToList().ForEach(x => x.EAC_Details.RR_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(x.EAC_Details.RR_PP_RevisedReportFilePath));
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

        public int SP_IN_GetUserAssignDetailFromEO(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                int StageId = 0;
                Users_Internal Obj;
                List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
                var Data = _internal.EACNew.SP_IN_GetUserAssignDetailFrom_EAC(ApplicationCode, "EAC", 0, 0);
                foreach (Users_Internal action in Data.Result.Item1)
                {
                    Obj = new Users_Internal();
                    Obj.UserID = action.UserID;
                    Obj.UserName = action.UserName;
                    ListUsers_Internaln.Add(Obj);
                }
                ViewBag.GetListUsers = ListUsers_Internaln;
                return StageId;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return 0;
            }
        }

        public async Task<IActionResult> ReScheduleEACByInnternal(Int64 ApplicationCode)
        {
            try
            {

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReScheduleEACByInnternal(ApplicationBasicDetails AppDetail)
        {
            try
            {

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_ActionHistory.EAC_ActionID = 3;
                AppDetail.EAC_Schedule.Query = "ReScheduleByPP";
                var Data = await _internal.EACNew.SP_IN_EAC_Schedule(AppDetail);
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                if (AppDetail.OutputID != 0)
                {
                    return RedirectToAction("ReScheduleEACIndex", "EACNEW");
                }
                var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                ViewData["ReturnValue"] = AppDetail.OutputID;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                if (AppDetail.OutputID != 0)
                {
                    TempData["Return_Success"] = AppDetail.ErrorMessage;
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                }
                return View(Data1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Ondatechange(long ApplicationCode, DateTime datePikById)
        {
            try
            {
                if (ApplicationCode != 0)
                {
                    EACNo_Prefix();
                    //ValidateUser();
                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                    List<EAC_Schedule> DateSchedules = new List<EAC_Schedule>();
                    var Datedb = await _internal.EACNew.EACDateChange(ApplicationCode);
                    DateSchedules = Datedb.ToList().Where(a => a.EAC_Date.ToString("dd/MM/yyyy") == datePikById.ToString("dd/MM/yyyy")).ToList();
                    if (DateSchedules.Count > 0)
                    {
                        List<EAC_Schedule> TimelistDB = new List<EAC_Schedule>();
                        var Timeslotdb = await _internal.EACNew.I_sp_EACTimeSlot();
                        TimelistDB = Timeslotdb.ToList();
                        foreach (var itemSchedule in DateSchedules)
                        {
                            if (itemSchedule.EAC_Date == datePikById)
                            {
                                foreach (var item in TimelistDB)
                                {
                                    if (itemSchedule.EAC_TimeSlotID == item.TimeSlotID)
                                    {
                                        item.TimeSlotID = 0;
                                    }
                                }
                                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                                ViewData["abc"] = TimelistDB;
                            }
                            else
                            {
                                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                                ViewData["abc"] = await _internal.EACNew.I_sp_EACTimeSlot();
                            }
                        }
                    }
                    else
                    {
                        var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                        ViewData["abc"] = await _internal.EACNew.I_sp_EACTimeSlot();
                    }
                    return View("ScheduleEAC");
                }
                return BadRequest("App Code Not Found..");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> _EACsummary(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var EACDatasummary = await _internal.EACNew.sp_IN_EACSummary(ApplicationCode);
                return View(EACDatasummary);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> DecisionEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "Decision_EAC", System.DateTime.Now, 0);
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

        public async Task<IActionResult> RADEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "RAD_EAC", System.DateTime.Now, 0);
                Data.Where(x => x.EAC_Details.RR_PP_RevisedReportFilePath != null).ToList().ForEach(x => x.EAC_Details.RR_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(x.EAC_Details.RR_PP_RevisedReportFilePath));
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

        public async Task<IActionResult> DecisionEAC(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("Approved", ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "SaveDecision_EAC");
                if (Data != null)
                {
                    if (Data.FullPath != null)
                    {
                        var encryptedpath = Encrypt(Data.FullPath);
                        Data.FullPath = encryptedpath;
                    }
                    SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                    return View(Data);
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDF(Attachments filePath)
        {
            try
            {
                bool IsPdfFile = Models.CheckFile.IsPdfFile(filePath.FileName.FileName, filePath.FileName);
                if (IsPdfFile)
                {
                    if (filePath.FileName.Length <= 20 * 1024 * 1024)
                    {
                        return Json(new { result = "true", mesg = "Pdf file upload successfully" });
                    }
                    else
                    {
                        return Json(new { result = "false", mesg = "file size should be less than or equal to 20MB" });
                    }
                }
                else
                {
                    return Json(new { result = "false", mesg = "Please attach pdf only" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", mesg = ex.Message });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> DecisionEAC(ApplicationBasicDetails AppDetail)
        {
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "DecisionByEAC";

                Attachments attachment = new Attachments();
                if (AppDetail.NocFileName != null)
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    attachment = await Models.FileAttachment.FileUpload(AppDetail.NocFileName, AppDetail.states.StateCode.ToString(), AppDetail.ApplicationCode, appSettings, UserId, "EAC_APPROVE");
                    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                    attachment.AttachmentID = rData.Item1.AttachmentID;
                }
                AppDetail.UploadFileId = attachment.AttachmentID;
                AppDetail.EAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                AppDetail.EAC_Details.EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                AppDetail.EAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                var RemarkData = JsonConvert.DeserializeObject<List<EAC_Condition_Remarks>>(AppDetail.EAC_Schedule.Remarks);
                var Data = await _internal.EACNew.SP_IN_EAC_Decision(AppDetail);
                await _internal.EACNew.SP_IN_EAC_ConditionRemarks(AppDetail.ApplicationCode, UserId, RemarkData);
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;

                ViewData["ReturnValue"] = AppDetail.OutputID;
                TempData["Return_Success"] = AppDetail.ErrorMessage;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);

                if (AppDetail.OutputID != 0)
                {
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationApprovedAndRejectedEAC;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("DecisionEACIndex", "EACNEW");
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                }

                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("Approved", AppDetail.ApplicationCode);
                SP_IN_GetUserAssignDetailFromEO(AppDetail.ApplicationCode);
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> RejectEAC(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("Reject", ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "SaveDecision_EAC");
                SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RejectEAC(ApplicationBasicDetails AppDetail)
        {
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "DecisionByEAC";
                Attachments attachment = new Attachments();
                if (AppDetail.NocFileName != null)
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    attachment = await Models.FileAttachment.FileUpload(AppDetail.NocFileName, AppDetail.states.StateCode.ToString(), AppDetail.ApplicationCode, appSettings, UserId, "EAC_REJECT");
                    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                    attachment.AttachmentID = rData.Item1.AttachmentID;
                }
                AppDetail.UploadFileId = attachment.AttachmentID;
                AppDetail.EAC_Details.EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                var Data = await _internal.EACNew.SP_IN_EAC_Decision(AppDetail);
                ViewData["ReturnValue"] = AppDetail.OutputID;
                TempData["Return_Success"] = AppDetail.ErrorMessage;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;

                if (AppDetail.OutputID != 0)
                {
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.EACRejected;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("DecisionEACIndex", "EACNEW");
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                }
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("Reject", AppDetail.ApplicationCode);
                SP_IN_GetUserAssignDetailFromEO(AppDetail.ApplicationCode);
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> APC_EAC(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("APC", ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "APCEAC_View");
                //SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> APC_EAC(ApplicationBasicDetails AppDetail)
        {
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "DecisionByEAC";
                Attachments attachment = new Attachments();
                if (AppDetail.NocFileName != null)
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    attachment = await Models.FileAttachment.FileUpload(AppDetail.NocFileName, AppDetail.states.StateCode.ToString(), AppDetail.ApplicationCode, appSettings, UserId, "EAC_APC");
                    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                    attachment.AttachmentID = rData.Item1.AttachmentID;
                }
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                objEmailBodyContant.Date = AppDetail.EAC_Details.RR_DateSubmittedAsString;

                AppDetail.EAC_Details.EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                AppDetail.UploadFileId = attachment.AttachmentID;
                var Data = await _internal.EACNew.SP_IN_EAC_Decision(AppDetail);
                ViewData["ReturnValue"] = AppDetail.OutputID;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                if (AppDetail.OutputID != 0)
                {
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.EACApprovedSubjectedToReviseReport;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("DecisionEACIndex", "EACNEW");
                }
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("APC", AppDetail.ApplicationCode);
                //SP_IN_GetUserAssignDetailFromEO(AppDetail.ApplicationCode);
                var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "APCEAC_View");
                return View(Data1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }


        public async Task<IActionResult> RAD_EAC(Int64 ApplicationCode)
        {
            try
            {

                //ValidateUser();
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("RAD", ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "RADEAC_View");
                // SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> RAD_Decision(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Datas = await _unitOfWork.CommonRepository.SP_Comman_Action(ApplicationCode.ToString(), "RAD_Action", "RAD_Action");
                ViewBag.RAD_Decisions = Datas.Item1;
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "SaveDecision_EAC");
                //if(Data != null && Data.EAC_Details.RR_PP_RevisedReportFilePath != null)
                //{
                //    Data.EAC_Details.RR_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(Data.EAC_Details.RR_PP_RevisedReportFilePath);
                //}
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RAD_Decision(ApplicationBasicDetails AppDetail)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                var Data = await _internal.EACNew.SP_IN_UPSERT_RAD(AppDetail.ApplicationCode, true, AppDetail.EAC_Details.EAC_Observations, UserId, "RAD_Decision_Validate", AppDetail.EAC_Details.ActionId);
                ViewData["ReturnValue"] = Data.Item1;
                TempData["Return_Success"] = Data.Item2;
                SetSessionValue(Data.Item1, Data.Item2);
                if (Data.Item1 != 0)
                {
                    return RedirectToAction("RADEACIndex", "EACNEW");
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                }
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RAD_EAC(ApplicationBasicDetails AppDetail)
        {
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "DecisionByEAC";
                //Attachments attachment = new Attachments();
                //if (AppDetail.NocFileName != null)
                //{
                //    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                //    attachment = await Models.FileAttachment.FileUpload(AppDetail.NocFileName, AppDetail.states.StateCode.ToString(), AppDetail.ApplicationCode, appSettings, UserId, "RAD_EAC");
                //    var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                //    attachment.AttachmentID = rData.Item1.AttachmentID;
                //}
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                //var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                objEmailBodyContant.MailBCC = AppDataByAppCode.Item1.OfficeEmail;
                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                objEmailBodyContant.Date = AppDetail.EAC_Details.RR_DateSubmittedAsString;

                //AppDetail.EAC_Details.EAC_MoM_FilePath = Convert.ToString(attachment.AttachmentID);
                //AppDetail.UploadFileId = attachment.AttachmentID;
                var Data = await _internal.EACNew.SP_IN_EAC_Decision(AppDetail);
                ViewData["ReturnValue"] = AppDetail.OutputID;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                if (AppDetail.OutputID != 0)
                {
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.EACRADReport;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("DecisionEACIndex", "EACNEW");
                }
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("RAD", AppDetail.ApplicationCode);
                //SP_IN_GetUserAssignDetailFromEO(AppDetail.ApplicationCode);
                var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "RADEAC_View");
                return View(Data1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ReScheduleRequestReceivedIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "ReScheduleRequestReceived", System.DateTime.Now, 0);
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

        public async Task<IActionResult> CompletedEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "CompletedEAC", System.DateTime.Now, 0);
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

        public async Task<IActionResult> Completed_EAC_View(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "Completed_EAC_View");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> ReScheduleRequestReceived(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                ByPassRescheduleValue();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                ViewData["Holidays"] = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                var avg = ViewData["abc"] as List<EAC_Schedule>;
                ViewData["abc"] = avg;
                var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(ApplicationCode);
                ViewBag.EACMeetingModeType = MeetingMode.Item1;
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReScheduleRequestReceived(ApplicationBasicDetails AppDetail)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "ReScheduleRequestReceived";
                var Data = await _internal.EACNew.SP_IN_EAC_Schedule(AppDetail);
                ViewBag.EACTimeSlot = await _internal.EACNew.I_sp_EACTimeSlot();
                ViewData["ReturnValue"] = AppDetail.OutputID;
                TempData["Return_Success"] = AppDetail.ErrorMessage;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                if (AppDetail.OutputID != 0)
                {
                    return RedirectToAction("ReScheduleRequestReceivedIndex", "EACNEW");
                }
                else
                {
                    TempData["Return_Error"] = AppDetail.ErrorMessage;//vinita
                }
                var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(AppDetail.ApplicationCode);
                ViewBag.EACMeetingModeType = MeetingMode.Item1;
                var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                return View(Data1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> BulkEAC_Grid(DateTime? EAC_Date, string EAC_TypeCode, string selectSession)
        {
            try
            {
                ViewBag.EAC_TypeCode = EAC_TypeCode;
                ViewBag.EAC_Session = selectSession;
                if (EAC_TypeCode != null && EAC_TypeCode != "" && EAC_Date != null)
                {
                    if (EAC_TypeCode == "Internal")
                    {
                        EAC_TypeCode = "1";
                    }
                    if (EAC_TypeCode == "External")
                    {
                        EAC_TypeCode = "2";
                    }
                    ViewBag.EAC_Date = EAC_Date != null ? EAC_Date.Value.ToString("yyyy-MM-dd") : "";

                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                    //ValidateUser();
                    List<EAC_Schedule> objTimeSlot = new List<EAC_Schedule>();
                    objTimeSlot = SP_IN_GetTimeSlotByOfficeId(Convert.ToDateTime(EAC_Date), EAC_TypeCode, selectSession);
                    ViewBag.TimeSlotIdDetailCount = objTimeSlot.Count;
                    ViewBag.TimeSlotIdDetail = JsonConvert.SerializeObject(objTimeSlot.Select(x => x.TimeSlotID));
                    var Data = _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "Bulk_EAC", EAC_Date == null ? System.DateTime.Now : EAC_Date, Convert.ToInt32(EAC_TypeCode));
                    var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                    ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                    var MeetingMode = await _unitOfWork.CommonRepository.GetAllMeetingMode(0);
                    ViewBag.EACMeetingModeType = MeetingMode.Item1;
                    var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                    Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                    if (ReturnValue != 0)
                    {
                        ViewData["ReturnValue"] = ReturnValue;
                        ViewData["ReturnMessage"] = ReturnMessage;
                        HttpContext.Session.SetInt32("ReturnValue", 0);
                        HttpContext.Session.SetString("ReturnMessage", "");
                    }
                    return View(Data.Result);
                }
                else
                {
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> BulkEACSchedule(string eAC_Schedule, string ModeType, string EAC_TypeCode, string Session, string EmailBCC)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                List<ECABulkSchedule> BulkEac = new List<ECABulkSchedule>();
                BulkEac = JsonConvert.DeserializeObject<List<ECABulkSchedule>>(eAC_Schedule);

                DateTime? EAC_Date = Convert.ToDateTime(BulkEac.FirstOrDefault().EAC_Date);
                int EACTCode = (EAC_TypeCode == "Internal") ? 1 : 2;
                var rData = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "Bulk_EAC", EAC_Date == null ? System.DateTime.Now : EAC_Date, EACTCode);

                ViewBag.EAC_Session = Session;
                ViewBag.EAC_TypeCode = EAC_TypeCode;
                ViewBag.EAC_Date = EAC_Date != null ? EAC_Date.Value.ToString("yyyy-MM-dd") : "";
                List<ApplicationBasicDetails> ListofData = new List<ApplicationBasicDetails>();
                ListofData = rData.ToList();
                ListofData = ListofData.Where(x => BulkEac.Any(y => y.ApplicationCode == x.ApplicationCode.ToString())).ToList();

                var result = await _internal.EACNew.sp_IN_MailBodyContent("SCHEDULE");
                MailBodyContent objMDData = result.Item1.FirstOrDefault() as MailBodyContent;
                if (result.Item2 == 1)
                {
                    List<EAC_Schedule> objTimeSlot = new List<EAC_Schedule>();
                    objTimeSlot = SP_IN_GetTimeSlotByOfficeId(Convert.ToDateTime(EAC_Date), EAC_TypeCode, Session);

                    string EACTime = objTimeSlot.FirstOrDefault().TimeSlot.Split("-")[0];
                    if (BulkEac.FirstOrDefault().EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.online)
                    {
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", BulkEac.FirstOrDefault().EAC_No);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_NUMBER", BulkEac.FirstOrDefault().EAC_MeetingNo);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_TYPE_MODE_NAME", "Online");
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_PASSWORD", BulkEac.FirstOrDefault().EAC_MeetingPassword);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_LINK", BulkEac.FirstOrDefault().WebexLink);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DATE", BulkEac.FirstOrDefault().EAC_Date);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TIME", EACTime);
                    }
                    else if (BulkEac.FirstOrDefault().EAC_MeetingModeTypeCode == (int)enumMeetingTypeCode.offline)
                    {
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_NO", BulkEac.FirstOrDefault().EAC_No);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_MEETING_TYPE_MODE_NAME", "Offline");
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_DATE", BulkEac.FirstOrDefault().EAC_Date);
                        objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TIME", EACTime);
                    }
                    string myString = IterateListDataForPreview(ListofData);
                    objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_EAC_TABLE_DATA", myString);

                }

                if (ModeType == "Preview")
                {
                    return Json(new
                    {
                        result = "Preview",
                        data = objMDData.TemplateBody
                    });

                }
                else
                {
                    Int32 CreatedBy = UserId;
                    bool isActive = true;
                    string Query = "BulkSchedule";
                    bool isAccepted = false;
                    int EAC_ActionID = 0;
                    var Data = await _internal.EACNew.SP_IN_BulkEAC_Schedule(BulkEac, CreatedBy, Query, isActive, EAC_ActionID, isAccepted, EmailBCC);
                    ViewData["ReturnValue"] = Data.Item1;
                    TempData["Return_Success"] = Data.Item2;
                    ViewData["ReturnMessage"] = Data.Item2;
                    var NewUrl = @Url.Action("NewEAC_Grid", "EACNEW");
                    if (Data.Item1 == 1)
                    {
                        return Json(new
                        {
                            result = "Redirect",
                            url = NewUrl,
                            data = "EAC Has been scheduled & Mail sent to PP"
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            result = "Redirect",
                            url = NewUrl,
                            data = Data.Item2
                        }); ;
                    }

                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }

        }

        private string IterateListDataForPreview(List<ApplicationBasicDetails> ListofData)
        {
            try
            {

                string myString = "";
                myString = myString + " <table class=\"table  table-bordered\">\n";
                myString = myString + "   <tr>\n";
                myString = myString + "     <th style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'>S.No</th>\n";
                myString = myString + "     <th style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'>App Code<br/>App No</th>\n";
                myString = myString + "     <th style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'>Project Name<br/> Proposal</th>\n";
                myString = myString + "     <th style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'>App Type<br/> Quantam(KLD)</th>\n";
                myString = myString + "     <th style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'>Area Type Category</th>\n";
                myString = myString + "   </tr>\n";
                myString = myString + "   <tbody>";
                int Counter = 0;
                foreach (var item in ListofData)
                {
                    Counter = Counter + 1;
                    myString = myString + "<tr>";
                    myString = myString + "<td style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'> " + Counter + "</td>";
                    myString = myString + "<td style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'> " + item.ApplicationCode + "<br/>" + item.ApplicationNumber + "</td>";
                    myString = myString + "<td style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'> " + item.ProjectName + "<br/>" + item.applicationPurpose.AppPurposeDesc + "</td>";
                    myString = myString + "<td style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'> " + item.applicationType.AppTypeDesc + "<br/>" + item.QuantumKLD + "</td>";
                    myString = myString + "<td style='color:#000;border:1px solid #d3d3d3;border-collapse:collapse;padding: 5px 10px;'> " + item.AreaTypeCatDesc + "<br/>" + item.EAC_Types.EAC_Type + "</td>";
                    myString = myString + "</tr>";
                }

                myString = myString + "   </tbody>";
                myString = myString + " </table>\n";
                return myString;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return "";
            }
        }


        [HttpPost]
        public IActionResult AppAttachment(Attachments attachment)
        {
            try
            {

                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                //string decrypted;
                string filename;
                string AppBasicFile;
                string newPath1;
                string newPath;
                string filePath1;
                string encryptedPath;

                Boolean isFileType = false;

                isFileType = IsPdfFile(attachment);

                if (isFileType == true)
                {
                    if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                    {
                        Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                        var workingDirectory = Environment.CurrentDirectory;
                        var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, attachment.StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString());

                        if (!Directory.Exists(folderpath))
                        {
                            Directory.CreateDirectory(folderpath);
                        }

                        string FileExtensionName1 = Path.GetExtension(attachment.FileName.FileName);
                        AppBasicFile = attachment.AttachmentTypeCode + FileExtensionName1;

                        filename = attachment.AttachmentName + "_" + attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;

                        filePath1 = Path.Combine(folderpath, filename);

                        using (var stream = new FileStream(filePath1, FileMode.Create))
                        {
                            attachment.FileName.CopyTo(stream);
                        }

                        encryptedPath = Encrypt(filePath1);

                        newPath = folderpath + "/" + filename;

                        newPath1 = appSettings.Value.FolderLocation + "/" + attachment.StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + filename;

                        if (attachment.OldPath != null)
                        {
                            string decryptedPath = Decrypt(attachment.OldPath);
                            string filename1 = Path.GetFileName(decryptedPath);
                            var filescheck1 = Path.Combine(folderpath, filename1);
                            if (System.IO.File.Exists(filescheck1))
                            {
                                System.IO.File.Delete(filescheck1);
                            }
                        }

                        attachment.NewFileName = filename;
                        attachment.FilePath = "";
                        attachment.uploadFile.FileType = attachment.AttachmentName;
                        attachment.isActive = true;
                        attachment.CreatedBy = UserId;
                        attachment.uploadFile.FolderPath = newPath1;
                        attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                        var a = _internal.evaluationStageDetails.sp_EvaluationAttachment(attachment);
                        var result = new Attachments
                        {
                            FullPath = encryptedPath,
                            AttachmentID = a.Result.Item2
                        };
                        return Json(result);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
            return BadRequest("No file was uploaded");
        }

        public string Decrypt(string cipherText)
        {
            string EncryptionKey = "JUIGFD78Y789";
            if (cipherText != null)
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            return cipherText;
        }
        public string Encrypt(string clearText)
        {
            string EncryptionKey = "JUIGFD78Y789";
            if (clearText != null)
            {
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            return clearText;
        }
        static bool IsPdfFile(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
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
            catch (Exception ex)
            {
                return false;
            }
        }
        public IActionResult ViewFile(string fileName)
        {
            try
            {
                string decryptedFileName = Decrypt(fileName);

                // Assuming decryptedFileName is the correct file path after decryption
                if (System.IO.File.Exists(decryptedFileName))
                {
                    return PhysicalFile(decryptedFileName, "application/pdf");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
            return NotFound();
        }
        public void SP_IN_Get_Count_Application_EACHistory()
        {
            try
            {

                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;

                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
            }
        }


        public void SetSessionValue(long ReturnValue, string ReturnMessage)
        {
            HttpContext.Session.SetInt32("ReturnValue", 0);
            HttpContext.Session.SetString("ReturnMessage", "");
            HttpContext.Session.SetInt32("ReturnValue", Convert.ToInt32(ReturnValue));
            HttpContext.Session.SetString("ReturnMessage", ReturnMessage);
        }


        public List<EAC_Schedule> SP_IN_GetTimeSlotByOfficeId(DateTime EAC_Date, string EAC_TypeCode, string Session)
        {
            List<EAC_Schedule> TimeSlots = new List<EAC_Schedule>();
            try
            {
                if (EAC_TypeCode != null)
                {
                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                    var Datas = _internal.EACNew.SP_IN_GetTimeSlotByOfficeId(UserId, EAC_Date, 0, Convert.ToInt32(RoleId[0]), "", Session);
                    if (Datas.Result.Item2 == 0)
                    {
                        ViewData["ReturnValue"] = Datas.Result.Item2;
                        ViewData["ReturnMessage"] = Datas.Result.Item3;
                    }
                    return Datas.Result.Item1;
                }

            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
            }
            return TimeSlots;
        }

        public async Task<IActionResult> MovementHistoryDetails(string ApplicationCode)
        {

            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "HISTORY_DETAIL";
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, DateTime.Now, DateTime.Now, ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    ViewBag.movhistorydata = result.Item1;
                    return View(result.Item1);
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
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        public async Task<IActionResult> EAC_View(Int64 ApplicationCode)
        {

            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(ApplicationCode, UserId);
                // var resultD = await _ppUnitOfWork.applicationNOCAP.SP_Pp_ApplicationInvoicePaymentDetails(ApplicationCode, UserId);
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.FullFilePath = Models.CheckFile.Encrypt(i.FullFilePath));
                resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.InvoiceFilePath = Models.CheckFile.Encrypt(i.InvoiceFilePath));

                //----Additional Attach------>
                var result = await _ppUnitOfWork.applicationBasicDetails.GetAdditionalAttachment(ApplicationCode);
                result.Item1.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewData["AdditionalDatas"] = result.Item1;

                if (resultD.Item2 == 1)
                {
                    ViewBag.PaymentDetailsRecord = resultD.Item1;
                    // return View();
                }
                else
                {
                    TempData["Return_Error"] = resultD.Item3;
                    // return View();
                }
                //---Meeting details------->
                var scheduleData = await _internal.EACNew.sp_IN_EAC_ScheduleDetail(ApplicationCode, UserId, 0, 0, "ScheduledViewATPP");
                if (scheduleData.Item2 == 1)
                {
                    var meetingList = scheduleData.Item1.Select(item =>
                    {
                        item.EAC_Schedule.EAC_MeetingModeTypeName = Enum.GetName(typeof(enumMeetingTypeCode), item.EAC_Schedule.EAC_MeetingModeTypeCode);
                        return item;
                    }).ToList();
                    ViewData["MeetingDetails"] = meetingList; 
                }

                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var DatasList = await _internal.hodRdApproval.I_sp_Pp_ApplicationBasicDetailsForm(ApplicationCode, Convert.ToInt64(UserId));

                var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                var data_RecommendedChangeQuantumListReport = await _internal.reccommendationStage.I_sp_RecommendedChangeQuantumListReport(ApplicationCode);
                ViewData["RecommendedChangeQuantumListReport"] = data_RecommendedChangeQuantumListReport.Item1;

                if (DatasList.Item1.applicationPurpose.AppPurposeCode == 2)
                {
                    ////////////////////// For Partial View Nocap Details---------------------------------
                    var datas2 = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, 0);
                    ViewBag.ApplicationBasicDetail = datas2.Item1;
                    await GetAllAppTypeName();
                    await GetAllApplicationSubType(datas2.Item1.ApplicationTypeCode);
                    ///////////////-------------------------------------------------------------------------
                    await GetSelfInspectionForView(DatasList.Item1.ApplicationCode);
                    if (DatasList.Item1.RefNOCNumber != null)
                    {
                        await GetNOCAPChargesPendingForView(DatasList.Item1.ApplicationCode);
                        var NOCAPChangeHistoryForOfficeChangeList = await _internal.renewableCapPayment.GetAllNOCAPChangeHistoryForOfficeChangeList(DatasList.Item1.ApplicationCode);
                        ViewData["NOCAPChangeHistoryForOfficeChangeList"] = NOCAPChangeHistoryForOfficeChangeList.Item1;
                        ViewBag.NOCAPChangeHistoryForOfficeChangeListCount = NOCAPChangeHistoryForOfficeChangeList.Item1.Count();
                        if (DatasList.Item1.IsAvailRebate == true)
                        {
                            await GetSiteInspectionForView(DatasList.Item1.ApplicationCode);
                        }
                    }
                    ViewData["AppBasicDetails"] = DatasList.Item1;
                    //  return View(datas.Item1);
                }


                await MovementHistoryDetails(Convert.ToString(ApplicationCode));
                FormEvaluationDetails(ApplicationCode);
                datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                datas.Item1.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();

                string encryptedFilePath = Models.CheckFile.Encrypt(datas.Item4);
                ViewBag.EvaluationFilePath = encryptedFilePath;
                foreach (var data in datas.Item1.EOAttachment)
                {
                    if (data.EO_IsValid == true)
                    {
                        data.EO_IsValidAndRaiseQuery = 1;
                    }
                    else
                    {
                        data.EO_IsValidAndRaiseQuery = 0;
                    }
                }
                ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;
                var EacSummaryGet = await _internal.EACNew.SP_IN_EACSummary_ForDashBoard(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                //EacSummaryGet.Item1.eAC_Schedules.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                ViewData["EACDatasummaryList"] = EacSummaryGet.Item1;
                ViewBag.EACDatasummaryListCount = EacSummaryGet.Item1.eAC_Schedules.Count;
                var data1 = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, 0, Convert.ToInt32(RoleId[0]));

                data1.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().
                    ForEach(x =>
                    {
                        if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                        x.EO_Remarks = "";

                    });

                data1.Item1.iN_EvaluationOfficerActionDetailsS.ToList()
                    .ForEach(m =>
                    {
                        if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                        if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                    });

                ViewBag.raisequerydetail = data1.Item1.iN_EvaluationOfficerActionDetailsS;
                ViewBag.raisequerydetailCount = data1.Item1.iN_EvaluationOfficerActionDetailsS.Count;

                CreateQRCode(datas.Item1.FilePath);

                // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                DatasList.Item1.eoVerifiedStructures = Eoresult.Item1;
                ///---------------------------------------------------------------

                ViewData["AppBasicDetails"] = DatasList.Item1;
                return View(datas.Item1);

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }

        }

        [HttpPost]
        public IActionResult CreateQRCode(string filepath)
        {
            try
            {
                filepath = Models.CheckFile.Encrypt(filepath);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string UrlWithPath = BaseUrl + "/DownloadFile/GenerateFile?FilePath=" + filepath;

                QRCodeGenerator QrGenerator = new QRCodeGenerator();
                QRCodeData QrCodeInfo = QrGenerator.CreateQrCode(UrlWithPath, QRCodeGenerator.ECCLevel.Q);
                QRCode QrCode = new QRCode(QrCodeInfo);
                Bitmap QrBitmap = QrCode.GetGraphic(60);
                byte[] bitmapArray;
                using (MemoryStream stream = new MemoryStream())
                {
                    QrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    bitmapArray = stream.ToArray();
                }
                string QrUri = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitmapArray));
                ViewBag.QrCodeUri = QrUri;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }

        }
        public async System.Threading.Tasks.Task GetSelfInspectionForView(Int64? AppCode)
        {
            try
            {
                long ApplicationCode = Convert.ToInt64(AppCode);
                List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
                var data1 = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(new Guid(), ApplicationCode);

                if (data1.Item1.ARRWH_PhotoFilePath != null)
                {
                    data1.Item1.ARRWH_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_PhotoFilePath);
                }

                if (data1.Item1.ARRWH_ReportFilePath != null)
                {
                    data1.Item1.ARRWH_ReportFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_ReportFilePath);
                }

                if (data1.Item1.STP_PhotoFilePath != null)
                {
                    data1.Item1.STP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.STP_PhotoFilePath);
                }

                if (data1.Item1.ETP_PhotoFilePath != null)
                {
                    data1.Item1.ETP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ETP_PhotoFilePath);
                }

                if (data1.Item1.OtherAttachmentFileData != null)
                {
                    data1.Item1.OtherAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.OtherAttachmentFileData);
                }

                if (data1.Item1.WQAttacmentFilePath != null)
                {
                    data1.Item1.WQAttacmentFilePath = Models.CheckFile.Encrypt(data1.Item1.WQAttacmentFilePath);
                }

                if (data1.Item1.FLMeter_CalibrationCertFilePath != null)
                {
                    data1.Item1.FLMeter_CalibrationCertFilePath = Models.CheckFile.Encrypt(data1.Item1.FLMeter_CalibrationCertFilePath);
                }

                if (data1.Item1.WAuditAttachmentFileData != null)
                {
                    data1.Item1.WAuditAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.WAuditAttachmentFileData);
                }
                if (data1.Item1.SCDetails.TelemetryVendorDetail != null && data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath != null)
                {
                    data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath = Models.CheckFile.Encrypt(data1.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath);
                }
                ViewData["SelfInspectionList"] = data1.Item1;
                var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ApplicationCode);
                ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ApplicationCode, "INSPECTION");
                WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
                WorkflowMeterData.Item1.Where(x => x.DataFilePdfPath != null).ToList().ForEach(x => x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath));
                WorkflowMeterData.Item1.Where(x => x.DataFileExcelPath != null).ToList().ForEach(x => x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath));
                ViewBag.workflowMeterData = WorkflowMeterData.Item1;
                var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ApplicationCode, "INSPECTION");

                GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
                var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ApplicationCode, "INSPECTION");

                if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
                {
                    data1.Item1.PZ_isConstructed_String = PiezometerDetails.Item1.PZ_isConstructed;
                    data1.Item1.PZ_Remarks = PiezometerDetails.Item1.PZ_Remarks_Part2;
                    PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                    PiezometerDetails.Item1.ListPZDetails.Where(x => x.DataAttachmentPath != null).ToList().ForEach(x => x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath));
                    PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                    ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
                    ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
                }
                var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(ApplicationCode);
                ViewBag.ExcessQuantumWD = rData.Item1;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
            }

        }
        //public async System.Threading.Tasks.Task GetSelfInspectionForView(Int64? AppCode)
        //{
        //    long ApplicationCode = Convert.ToInt64(AppCode);
        //    List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
        //    var data1 = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(new Guid(), ApplicationCode);
        //    ViewData["SelfInspectionList"] = data1.Item1;
        //    if (data1.Item1.ARRWH_PhotoFilePath != null)
        //    {
        //        data1.Item1.ARRWH_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_PhotoFilePath);
        //    }

        //    if (data1.Item1.ARRWH_ReportFilePath != null)
        //    {
        //        data1.Item1.ARRWH_ReportFilePath = Models.CheckFile.Encrypt(data1.Item1.ARRWH_ReportFilePath);
        //    }

        //    if (data1.Item1.STP_PhotoFilePath != null)
        //    {
        //        data1.Item1.STP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.STP_PhotoFilePath);
        //    }

        //    if (data1.Item1.ETP_PhotoFilePath != null)
        //    {
        //        data1.Item1.ETP_PhotoFilePath = Models.CheckFile.Encrypt(data1.Item1.ETP_PhotoFilePath);
        //    }

        //    if (data1.Item1.OtherAttachmentFileData != null)
        //    {
        //        data1.Item1.OtherAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.OtherAttachmentFileData);
        //    }

        //    if (data1.Item1.WQAttacmentFilePath != null)
        //    {
        //        data1.Item1.WQAttacmentFilePath = Models.CheckFile.Encrypt(data1.Item1.WQAttacmentFilePath);
        //    }

        //    if (data1.Item1.FLMeter_CalibrationCertFilePath != null)
        //    {
        //        data1.Item1.FLMeter_CalibrationCertFilePath = Models.CheckFile.Encrypt(data1.Item1.FLMeter_CalibrationCertFilePath);
        //    }

        //    if (data1.Item1.WAuditAttachmentFileData != null)
        //    {
        //        data1.Item1.WAuditAttachmentFileData = Models.CheckFile.Encrypt(data1.Item1.WAuditAttachmentFileData);
        //    }

        //    var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ApplicationCode);
        //    ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
        //    var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ApplicationCode, "INSPECTION");
        //    WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
        //    WorkflowMeterData.Item1.Where(x => x.DataFilePdfPath != null).ToList().ForEach(x => x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath));
        //    WorkflowMeterData.Item1.Where(x => x.DataFileExcelPath != null).ToList().ForEach(x => x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath));
        //    ViewBag.workflowMeterData = WorkflowMeterData.Item1;
        //    var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ApplicationCode, "INSPECTION");

        //    GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //    ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
        //    var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ApplicationCode, "INSPECTION");

        //    if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
        //    {
        //        data1.Item1.PZ_isConstructed_String = PiezometerDetails.Item1.PZ_isConstructed;
        //        data1.Item1.PZ_Remarks = PiezometerDetails.Item1.PZ_Remarks_Part2;
        //        PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //        PiezometerDetails.Item1.ListPZDetails.Where(x => x.DataAttachmentPath != null).ToList().ForEach(x => x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath));
        //        PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
        //        ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
        //        ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
        //    }
        //    var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(ApplicationCode);
        //    ViewBag.ExcessQuantumWD = rData.Item1;
        //}
        public async System.Threading.Tasks.Task GetSiteInspectionForView(Int64? AppCode)
        {
            try
            {
                long ln_AppCode = Convert.ToInt64(AppCode);
                var DataSiteInspection = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(ln_AppCode);
                if (DataSiteInspection.Item1 != null)
                {
                    DataSiteInspection.Item1.PhotoPath_STP = Models.CheckFile.Encrypt(DataSiteInspection.Item1.PhotoPath_STP);
                    var dataRS_siteInspec = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(ln_AppCode, DataSiteInspection.Item1.SiteInspectionID);
                    dataRS_siteInspec.Item1.ToList().ForEach(x =>
                    {
                        x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                        x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString());
                    });
                    var ListRS_INSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "INSIDE").ToList(); // Filter based on LocationOfStructure;
                    var ListRS_OUTSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "OUTSIDE").ToList(); // Filter based on LocationOfStructure;
                    ViewData["ListRS_INSIDE"] = ListRS_INSIDE;
                    ViewData["ListRS_OUTSIDE"] = ListRS_OUTSIDE;
                    var dataPZ_siteInspec = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(ln_AppCode);
                    dataPZ_siteInspec.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                    ViewData["SiteInspection_PZDetails"] = dataPZ_siteInspec.Item1;
                }



                var dataRebate_siteInspec = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(ln_AppCode);
                // var applicationbasic = await _unitOfWork.ApplicationBasicDetails.FindAsync(appCode);
                var newData = await _internal.siteInspection.GetListConditionAsPerNOC(ln_AppCode);

                ViewData["ConditionAsPerNOC"] = newData.Item1;
                ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
                ViewData["siteinspecAvailableRebateDetails"] = dataRebate_siteInspec.Item1;
                ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;

            }

        }
        public async System.Threading.Tasks.Task GetNOCAPChargesPendingForView(Int64? AppCode)
        {
            try
            {

                long ln_AppCode = Convert.ToInt64(AppCode);
                var result = await _internal.renewableCapPayment.NOCAPPendingChargeForApprovalReport(ln_AppCode);
                if (result.Item3 == 1)
                {
                    ViewData["NOCAP_Charge_Verification"] = result.Item1;
                    ViewData["NOCAP_Charge_Details"] = result.Item2;
                    var filePath = result.Item5; // Inspect this value
                    if (filePath != null)
                    {
                        string encryptedFilePath = Models.CheckFile.Encrypt(filePath);
                        ViewBag.NOCAP_NocapNOCFilePathID = encryptedFilePath;
                    }
                    else
                    {
                        // Log or handle the case where filePath is null
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;

            }

        }


        public void EACNo_Prefix()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "st", Value = "st"},
                    new Domain.Entities.Common.CommonChar { Name = "nd", Value = "nd"},
                    new Domain.Entities.Common.CommonChar { Name = "rd", Value = "rd"},
                    new Domain.Entities.Common.CommonChar { Name = "th", Value = "th"}
                };
            ViewBag.EACNo_Prefix = CommonChar;
        }
        public async Task<IActionResult> FormEvaluationDetails(long ApplicationCode)
        {
            try
            {


                var fromEvaultion = await _internal.reccommendationStage.FormEvaluvationDetails(ApplicationCode);

                if (fromEvaultion.Item2 == 1)
                {
                    EvaluvationFormDetails obj = new EvaluvationFormDetails();
                    obj = Newtonsoft.Json.JsonConvert.DeserializeObject<EvaluvationFormDetails>(fromEvaultion.Item1);
                    ViewData["FromEvaluvationData"] = obj;

                }
                else
                {
                    ViewData["FormEvaluationData"] = new EvaluvationFormDetails
                    {
                        QuantumChanges = "[]",
                        ApplicationNonCompliancePenalty = "[]",
                        ExcessQuantumWDDetail = "[]",
                        EOGWStructure = "[]"
                    };
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }
        public async Task<IActionResult> CancelEAC(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "SaveDecision_EAC");
                return View(Data);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CancelEAC(ApplicationBasicDetails AppDetail)
        {
            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
                AppDetail.EAC_Schedule.CreatedBy = UserId;
                AppDetail.EAC_Schedule.isActive = true;
                AppDetail.EAC_Schedule.Query = "CancelEAC";
                AppDetail.EAC_Details.EAC_DecisionCode = 6;
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(AppDetail.ApplicationCode);
                objEmailBodyContant.ApplicationCode = AppDetail.ApplicationCode;
                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                objEmailBodyContant.MailBCC = AppDetail.EAC_Schedule.EmailBCC;
                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                objEmailBodyContant.Date = AppDetail.EAC_Details.RR_DateSubmittedAsString;
                var Data = await _internal.EACNew.SP_IN_EAC_Cancel(AppDetail);
                ViewData["ReturnValue"] = AppDetail.OutputID;
                ViewData["ReturnMessage"] = AppDetail.ErrorMessage;
                SetSessionValue(AppDetail.OutputID, AppDetail.ErrorMessage);
                if (AppDetail.OutputID != 0)
                {
                    if (IsSMSFired)
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.CancelEAC;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                    }
                    return RedirectToAction("DecisionEACIndex", "EACNEW");
                }
                ViewBag.EAC_Decisions = await _ICommonReposotory.SP_GET_IN_EACDecision("RAD", AppDetail.ApplicationCode);
                var Data1 = await _internal.EACNew.sp_IN_EAC_ListFormDetail(AppDetail.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "RADEAC_View");
                return View(Data1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }
        public async Task<IActionResult> ByPassEAC(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.sp_IN_EAC_ListFormDetail(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]), 0, "ApplicationCode");
                return View(Data.Result);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }


        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            return Json(data);
        }
        public async Task<ActionResult> GetAllApplicationSubType(int AppTypeCode)
        {
            var data = await _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);
            ViewBag.AllApplicationSubType = data;
            return Json(data);
        }
        public async Task<IActionResult> PaymentHead(long AppCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var Penalties = await _internal.evaluationStageDetailNew.PenaltiesOnInspectionForRenew(AppCode);
                if (Penalties.Item2 == 1)
                {
                    ViewBag.PenaltiesDatas = Penalties.Item1;
                    ViewBag.PenaltiesDatasIsImposed = Penalties.Item1.Exists(x => x.UserId > 0);
                }

                ViewBag.ApplicationCode = AppCode;
                //var result = await _internal.renewableCapPayment.GetRenewPendingChargeDetails(AppCode);
                //ViewBag.ListOfPaymentHead = result.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public async Task<IActionResult> ModificationEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "ModificationEACIndex", System.DateTime.Now, 0);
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

        #region EAC MODIFICATION (ANKUR 03-07-2025)

        [HttpGet]
        public async Task<IActionResult> ModificationEAC(int ApplicationCode)
        {
            try
            {
                //ValidateUser();
                var Data = await _internal.EACNew.sp_IN_EAC_ModificationDetailsForm(ApplicationCode, "EAC_Details");

                if (Data.Item1.EAC_MoM_FilePath != null)
                {
                    Data.Item1.EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.EAC_MoM_FilePath);
                }

                if (Data.Item1.RR_EAC_MoM_FilePath != null)
                {
                    Data.Item1.RR_EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.RR_EAC_MoM_FilePath);
                }

                if (Data.Item1.RR_PP_RevisedReportFilePath != null)
                {
                    Data.Item1.RR_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(Data.Item1.RR_PP_RevisedReportFilePath);
                }

                if (Data.Item1.RAD_PP_RevisedReportFilePath != null)
                {
                    Data.Item1.RAD_PP_RevisedReportFilePath = Models.CheckFile.Encrypt(Data.Item1.RAD_PP_RevisedReportFilePath);
                }

                if (Data.Item1.RAD_EAC_MoM_FilePath != null)
                {
                    Data.Item1.RAD_EAC_MoM_FilePath = Models.CheckFile.Encrypt(Data.Item1.RAD_EAC_MoM_FilePath);
                }


                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                return View(Data.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "  Internal Error -" + ex.InnerException;
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> ModificationEAC(EAC_Details eAC_Details, bool IsQuantumChange)
        {
            try
            {

                //eAC_Details.CreatedBy = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                eAC_Details.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                Attachments attachment = new Attachments();
                //if (eAC_Details.IsQuantumChange == true)
                //{
                string Msg = "";
                if ((eAC_Details.QuantumKLD * 365) < eAC_Details.QuantumKLY && eAC_Details.QuantumKLD != 0)
                {
                    Msg = "Abstraction Quantum KLY must be less or equal to [Abstraction KLD*365]";
                    //return Json(new { result = "false", messageData = Mesg, applicationCode = eAC_Details.ApplicationCode });
                }
                if (eAC_Details.DeWateringQuantumKLD * 365 < eAC_Details.DeWateringQuantumKLY && eAC_Details.DeWateringQuantumKLD != 0)
                {
                    Msg = "Dewatering Quantum KLY must be less or equal to [Dewatering KLD*365]";
                    //return Json(new { result = "false", messageData = Mesg, applicationCode = eAC_Details.ApplicationCode });
                }
                if (eAC_Details.SwimmingPoolQuantumKLD * 365 < eAC_Details.SwimmingPoolQuantumKLY && eAC_Details.SwimmingPoolQuantumKLD != 0)
                {
                    Msg = "Swimming Pool Quantum KLY must be less or equal to [Swimming Pool KLD*365]";
                    //return Json(new { result = "false", messageData = Mesg, applicationCode = eAC_Details.ApplicationCode });
                }
                if (Msg != "")
                {
                    TempData["Return_Error"] = Msg;
                    return RedirectToAction("ModificationEAC", new { ApplicationCode = eAC_Details.ApplicationCode });
                }
                else
                {
                    var Datas = await _internal.evaluationStageDetailNew.sp_RecommendedQuantumKLD(eAC_Details.ApplicationCode, eAC_Details.QuantumKLD, eAC_Details.QuantumKLY, eAC_Details.DeWateringQuantumKLD, eAC_Details.DeWateringQuantumKLY, eAC_Details.SwimmingPoolQuantumKLD, eAC_Details.SwimmingPoolQuantumKLY, eAC_Details.QuantumChangeRemarks, eAC_Details.CreatedBy,eAC_Details.SpecialConditionforNOC, "EAC");


                }
                //}
                foreach (var file in Request.Form.Files)
                {
                    if (file.Length > 0)
                    {
                        var workingDirectory = Environment.CurrentDirectory;
                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, eAC_Details.StateCode.ToString(), DateTime.Now.Year.ToString(), eAC_Details.ApplicationCode.ToString(), "attachment");
                        string filename;
                        string newPath1;
                        string newPath;
                        string filePath1;
                        string encryptedPath;
                        string FileExtensionName1;

                        // Optionally map files by name
                        switch (file.Name)
                        {
                            case "MOMAttachments":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "MOMAttachment" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;


                                attachment.ApplicationCode = eAC_Details.ApplicationCode;
                                attachment.uploadFile.FileType = "EAC_APPROVE";
                                attachment.isActive = true;
                                attachment.CreatedBy = eAC_Details.CreatedBy;
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                eAC_Details.EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;

                            case "RR_EAC_MoM_FilePath":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RR_EAC_MoM_FilePath" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                                attachment.ApplicationCode = eAC_Details.ApplicationCode;
                                attachment.uploadFile.FileType = "EAC_APPROVE";
                                attachment.isActive = true;
                                attachment.CreatedBy = eAC_Details.CreatedBy;
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                eAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;

                            case "RR_PP_RevisedReportFilePath":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RR_PP_RevisedReportFilePath" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                                attachment.ApplicationCode = eAC_Details.ApplicationCode;
                                attachment.uploadFile.FileType = "EAC_RR_BY_PP";
                                attachment.isActive = true;
                                attachment.CreatedBy = eAC_Details.CreatedBy;
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                eAC_Details.RR_PP_RevisedReportFilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;

                            case "RAD_EAC_MoM_FilePath":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RAD_EAC_MoM_FilePath" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                                attachment.ApplicationCode = eAC_Details.ApplicationCode;
                                attachment.uploadFile.FileType = "RAD_EAC_MoM_FilePath";
                                attachment.isActive = true;
                                attachment.CreatedBy = eAC_Details.CreatedBy;
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                eAC_Details.RAD_EAC_MoM_FilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;

                            case "RAD_PP_RevisedReportFilePath":
                                if (!Directory.Exists(folderpath))
                                {
                                    Directory.CreateDirectory(folderpath);
                                }

                                FileExtensionName1 = Path.GetExtension(file.FileName);

                                filename = eAC_Details.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + "RAD_PP_RevisedReportFilePath" + FileExtensionName1;

                                filePath1 = Path.Combine(folderpath, filename);

                                using (var stream = new FileStream(filePath1, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                encryptedPath = Models.CheckFile.Encrypt(filePath1);

                                newPath = folderpath + "/" + filename;

                                newPath1 = appSettings.Value.FolderLocation + "/" + eAC_Details.StateCode + "/" + DateTime.Now.Year + "/" + eAC_Details.ApplicationCode.ToString() + "/" + "attachment" + "/" + filename;

                                attachment.ApplicationCode = eAC_Details.ApplicationCode;
                                attachment.uploadFile.FileType = "RAD_PP_RevisedReportFilePath";
                                attachment.isActive = true;
                                attachment.CreatedBy = eAC_Details.CreatedBy;
                                attachment.uploadFile.FolderPath = newPath1;
                                attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                                rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                                eAC_Details.RAD_PP_RevisedReportFilePath = Convert.ToString(rData.Item1.AttachmentID);
                                break;
                        }
                    }
                }

                var EacData = await _internal.EACNew.sp_IN_EAC_Details_Update(eAC_Details, "EAC_DETAILS_UPDATE");

                if (EacData.Item2 == 1)
                {
                    ViewData["ReturnValue"] = EacData.Item2;
                    ViewData["ReturnMessage"] = EacData.Item3;
                    TempData["Return_Success"] = EacData.Item3;

                }
                else
                {
                    ViewData["ReturnValue"] = EacData.Item2;
                    TempData["Return_Error"] = EacData.Item3;
                    return View();
                }
                return RedirectToAction("ModificationEACIndex");
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                throw;
            }

        }
        public IActionResult OpenViewFile(string fileName)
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

        [HttpPost]
        public async Task<IActionResult> UpdateQuantumChangeSection(string JsonData)
        {
            eNiwarn.Domain.Entities.Internal.EAC.EAC_Details objData = new Domain.Entities.Internal.EAC.EAC_Details();
            objData = Newtonsoft.Json.JsonConvert.DeserializeObject<eNiwarn.Domain.Entities.Internal.EAC.EAC_Details>(JsonData);
            long UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            //ValidateUser();
            var Mesg = "";
            try
            {
                if (objData.QuantumKLD * 365 < objData.QuantumKLY && objData.QuantumKLD != 0)
                {
                    Mesg = "Abstraction Quantum KLY must be less or equal to [Abstraction KLD*365]";
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode });
                }
                if (objData.DeWateringQuantumKLD * 365 < objData.DeWateringQuantumKLY && objData.DeWateringQuantumKLD != 0)
                {
                    Mesg = "Dewatering Quantum KLY must be less or equal to [Dewatering KLD*365]";
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode });
                }
                var Datas = await _internal.evaluationStageDetailNew.sp_RecommendedQuantumKLD(objData.ApplicationCode, objData.QuantumKLD, objData.QuantumKLY, objData.DeWateringQuantumKLD, objData.DeWateringQuantumKLY, objData.SwimmingPoolQuantumKLD,objData.SwimmingPoolQuantumKLY, objData.QuantumChangeRemarks, UserId, objData.SpecialConditionforNOC, "EAC");
                if (Datas.Item3 == 1) // No Work Flow Changes
                {
                    Mesg = Datas.Item2;
                }
                else if (Datas.Item3 == 2) //  Work Flow Changes
                {
                    Mesg = Datas.Item2;
                }
                else if (Datas.Item3 == 3) // Office &  Work Flow Changes
                {
                    Mesg = Datas.Item2;
                    // return Json(new { result = "redirect", url = Url.Action("EvaluationProcessIndex", "EvaluationProcessStage") });
                }
                else
                {
                    Mesg = Datas.Item2;
                    return Json(new { result = "false", messageData = Mesg, applicationCode = objData.ApplicationCode, retVal = Datas.Item3 });
                }
                return Json(new { result = "true", messageData = Mesg, applicationCode = objData.ApplicationCode, retVal = Datas.Item3 });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messageData = ex.Message, applicationCode = objData.ApplicationCode, retVal = 0 });
            }
        }

        #endregion

        public async Task<IActionResult> CancelEACIndex()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = await _internal.EACNew.sp_IN_EAC_ListForm(0, UserId, Convert.ToInt32(RoleId[0]), 0, "CancelEAC", System.DateTime.Now, 0);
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
    }
}
