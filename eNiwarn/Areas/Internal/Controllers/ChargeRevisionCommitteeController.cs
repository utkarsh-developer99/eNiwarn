using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class ChargeRevisionCommitteeController : InternalBaseController
    {
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUnitOfinternal _internal;
        public ChargeRevisionCommitteeController(IPpUnitOfWork ppUnitOfWork, IConfiguration configuration, IUnitOfWork unitOfWork, IUnitOfinternal iunternal)
        {
            _ppUnitOfWork = ppUnitOfWork;
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _internal = iunternal;
        }
        public async Task<IActionResult> ChargeRevisionCommitteeIndex(int CRCAction)
        {
            List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfChargeR = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            {
                if (CRCAction == null)
                {
                    CRCAction = 1;
                }
                if (CRCAction == 0)
                {
                    CRCAction = 1;
                }
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetListByAssignedUser(UserId);
                if (result.Item2 == 1)
                {
                    ListOfChargeR = result.Item1.Where(x => x.CRC_Action == CRCAction).ToList();
                    ListOfChargeR.ForEach(x =>
                    {
                        x.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                    });
                    return View(ListOfChargeR);
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return View(ListOfChargeR);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfChargeR);
            }
        }

        public async Task<IActionResult> ChargeRevisionCommitteeProcess(long ChargeRevisionId)
        {
            eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest objChargeRevision = new Domain.Entities.ChargeRevision.ChargeRevisionRequest();

            try
            {
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionRequestById(ChargeRevisionId);
                if (result.Item2 == 1)
                {
                    objChargeRevision = result.Item1;
                    objChargeRevision.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                    return View(objChargeRevision);
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return View(objChargeRevision);
                }
            }
            catch (Exception ex)
            {
                return View(objChargeRevision);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpsertCRC_Process(Domain.Entities.ChargeRevision.ChargeRevisionRequest objData)
        {
            objData.ChargeRevisionDetails = JsonConvert.DeserializeObject<List<Domain.Entities.ChargeRevision.ChargeRevisionDetails>>(objData.hdnJsonData);
            Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
            objData.ChargeRevisionDetails.ForEach(x => { x.ChargeRevisionId = objData.ChargeRevisionId; x.CRCUserId = UserId; });
            try
            {
                objData.CreatedBy = UserId;
                var result = await _ppUnitOfWork.chargeRevisionRequest.UpsertChargeRevision(objData, "CRC_IN_PROCESS");
                if (result.Item1 == 1)
                {
                    TempData["Return_Success"] = result.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "" + ex.InnerException?.ToString();
                return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
            }
        }

        public async Task<IActionResult> CRC_Schedule()
        {
            eNiwarn.Domain.Entities.ChargeRevision.CRCSchedule objCRCSchedule = new Domain.Entities.ChargeRevision.CRCSchedule();
            List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> objChargeRevision = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            {
                GetMeetingTypeArea();
                GetMeetingIds();
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetCRCListForSchedule(UserId);
                if (result.Item2 == 1)
                {
                    objChargeRevision = result.Item1;
                    objCRCSchedule.ListCRCRequest = objChargeRevision;
                    objCRCSchedule.CreatedBy = UserId;
                    return View(objCRCSchedule);
                }
                else
                {
                    TempData["Return_Error"] = result.Item3;
                    return View(objCRCSchedule);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "" + ex.InnerException?.ToString();
                return View(objCRCSchedule);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpsertCRCSchedule(eNiwarn.Domain.Entities.ChargeRevision.CRCSchedule objCRCSchedule)
        {
            try
            {
                List<Domain.Entities.ChargeRevision.ChargeRevisionForReport> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionForReport>();
                var rData = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionForReport(objCRCSchedule.hdnJsonData, "GET_CRC_ON_SCHEDULE_BY_SELECTED_APP");
                ListOfData = rData.Item1;

                string TableTemplate = GenerateHtmlTable(ListOfData);

                if (objCRCSchedule.hdnCommitteeJsonData != null)
                {
                    objCRCSchedule.ListCRCCommittee = JsonConvert.DeserializeObject<List<Domain.Entities.ChargeRevision.CRCScheduleCommittee>>(objCRCSchedule.hdnCommitteeJsonData);
                }
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                objCRCSchedule.CreatedBy = UserId;
                var result = await _ppUnitOfWork.chargeRevisionRequest.UpsertCRCSchedule(objCRCSchedule, "SCHEDULE");
                if (result.Item1 == 1)
                {
                    bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                    if (IsSMSFired)
                    {
                        var resultMail = await _internal.EACNew.sp_IN_MailBodyContent("CRC_SCHEDULE");
                        MailBodyContent objMDData = resultMail.Item1.FirstOrDefault() as MailBodyContent;
                        if (resultMail.Item2 == 1)
                        {
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_ID", objCRCSchedule.MeetingId);
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_SCHEDULE_DATE", objCRCSchedule.ScheduleDate.ToString("dd/MM/yyyy"));
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_SCHEDULE_TIME", objCRCSchedule.ScheduleTime);
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_PASSWORD", objCRCSchedule.MeetingPassword);
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_MEETING_LINK", objCRCSchedule.MeetingLink);
                            objMDData.TemplateBody = objMDData.TemplateBody.Replace("$_TABLE_BODY", TableTemplate);
                        }
                        EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                        objEmailBodyContant.EACTemplateBody = objMDData.TemplateBody;
                        objEmailBodyContant.objCRCSchedule.MeetingId = objCRCSchedule.MeetingId;
                        objEmailBodyContant.objCRCSchedule.ListCRCCommittee = objCRCSchedule.ListCRCCommittee;
                        objEmailBodyContant.UserEmail = objCRCSchedule.ListCRCCommittee.FirstOrDefault().Email;
                        objEmailBodyContant.MailCC = objCRCSchedule.CCMail;

                        objEmailBodyContant.QueryEvent = enumQueryEvent.ChargeRevisionScheduleMeeting;
                        var userActionDetails = new IN_EvaluationOfficerActionDetails
                        {
                            FromUser = InternalUserName,
                        };
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                    }

                    TempData["Return_Success"] = result.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("CRC_Schedule", "ChargeRevisionCommittee");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "" + ex.InnerException?.ToString();
                return View();
            }
        }


        private string GenerateHtmlTable(List<Domain.Entities.ChargeRevision.ChargeRevisionForReport> ListOfData)
        {
            string ReturnString = "";
            try
            {
                int Counter = 0;
                string TableBody = "";
                long LastAppCode = 0;
                string RowStyle = "#e2e6fd";
                string LastRowStyle = RowStyle;
                foreach (var item in ListOfData)
                {
                    Counter = Counter + 1;
                    string InvoiceId = item.InvoiceId.ToString();
                    string ComName = item.CompanyName;
                    string AppCode = item.ApplicationCode.ToString();
                    string AppNumber = item.ApplicationNumber;
                    string RequestedDate = item.RequestedDate.ToString("dd/MM/yyyy");
                    if (LastAppCode == item.ApplicationCode)
                    {
                        AppCode = "";
                        AppNumber = "";
                        ComName = "";
                        RequestedDate = "";
                        InvoiceId = "";
                    }
                    else
                    {
                        RowStyle = (RowStyle == LastRowStyle) ? "#f3f1ed" : "#e2e6fd";
                    }

                    TableBody = TableBody + $@"<tr style=""background-color:{RowStyle};"">
                                    <td style=""padding:8px; border:1px solid #ddd; text-align:center;"">{Counter}</td>
                                    <td style=""padding:8px; border:1px solid #ddd;"">{AppCode}<br/>{AppNumber}</td>
                                    <td style=""padding:8px; border:1px solid #ddd;"">{ComName}</td>
                                    <td style=""padding:8px; border:1px solid #ddd;"">{InvoiceId}<br/>{RequestedDate}</td> 
                                    <td style=""padding:8px; border:1px solid #ddd;"">{item.PaymentHead}</td> 
                                    </tr>";
                    LastAppCode = item.ApplicationCode;
                }

                return TableBody;
            }
            catch (Exception ex)
            {
                return ReturnString;
            }
        }

        public async Task<IActionResult> CRC_Cancel(long ChargeRevisionId)
        {
            int CRCAction = 4;

            eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest objCRR = new Domain.Entities.ChargeRevision.ChargeRevisionRequest();
            List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfChargeR = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            {
                var rData = await _ppUnitOfWork.chargeRevisionRequest.GetCRCScheduleByChargeRevisionId(ChargeRevisionId);
                if (rData.Item2 == 1)
                {
                    Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                    var result = await _ppUnitOfWork.chargeRevisionRequest.GetListByAssignedUser(UserId);
                    if (result.Item2 == 1)
                    {
                        ListOfChargeR = result.Item1.Where(x => x.CRC_Action == CRCAction).ToList();
                        ListOfChargeR.ForEach(x =>
                        {
                            x.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                        });
                        objCRR = ListOfChargeR.Find(x => x.ChargeRevisionId == ChargeRevisionId);
                        ViewBag.CRCScheduleData = rData.Item1;
                        ViewBag.CRCCDetails = objCRR;
                        ViewBag.ShowModal = true;
                        return View("ChargeRevisionCommitteeIndex", ListOfChargeR);
                    }
                    else
                    {
                        TempData["Return_Error"] = result.Item3;
                        return View("ChargeRevisionCommitteeIndex", ListOfChargeR);
                    }
                }
                else
                {
                    TempData["Return_Error"] = rData.Item3;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfChargeR);
            } 
        }
        [HttpPost]
        public async Task<IActionResult> UpsertCRCScheduleCancel(long ChargeRevisionId,string ReasonForCancel)
        { 
            try
            {
                Int64 UserId = Convert.ToInt64(HttpContext.Session.GetString("InternalUserId"));
                var rData = await _ppUnitOfWork.chargeRevisionRequest.CancelMeeting(UserId, ChargeRevisionId, ReasonForCancel);
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "" + ex.InnerException?.ToString();
                return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
            }
        }

        public async Task<IActionResult> CRCCommitteeDecision(long ChargeRevisionId)
        {
            eNiwarn.Domain.Entities.ChargeRevision.CRCCommitteeDecision objCRR = new Domain.Entities.ChargeRevision.CRCCommitteeDecision();
            try
            {
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionRequestById(ChargeRevisionId);
                if (result.Item2 == 1)
                {
                    objCRR.ApplicationCode = result.Item1.ApplicationCode;
                    objCRR.ChargeRevisionId = result.Item1.ChargeRevisionId;
                    objCRR.chargeRevisionRequest = result.Item1;
                    objCRR.chargeRevisionRequest.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                    return View(objCRR);
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return View(objCRR);
                } 
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objCRR);
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertCRCCommitteeDecision(eNiwarn.Domain.Entities.ChargeRevision.CRCCommitteeDecision objData)
        {
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (objData.CommitteeFile != null)
                {
                    var DataFU = await Models.CheckFile.GeneralUploadFile(objData.ApplicationCode.ToString(), objData.ChargeRevisionId+ "-"+Models.FilePrefixName.COMMITTIEE_DECISION_ATTACHMNT, objData.StateCode.ToString(), objData.CommitteeFile,"CommitteeDecision", appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.CommitteeFilePath = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = "Error Attacment File :" + DataFU.Item2;
                        return RedirectToAction("CRCCommitteeDecision", "ChargeRevisionCommittee", new { Area = "Internal", ChargeRevisionId = objData.ChargeRevisionId });
                    }
                }
                var result = await _ppUnitOfWork.chargeRevisionRequest.UpsertCommitteeDecision(objData, "CRC_COMMITTEE_DECISION");
                if (result.Item1 == 1)
                {
                    TempData["Return_Success"] = result.Item2;
                    return RedirectToAction("ChargeRevisionCommitteeIndex", "ChargeRevisionCommittee");
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("CRCCommitteeDecision", "ChargeRevisionCommittee", new { Area = "Internal", ChargeRevisionId = objData.ChargeRevisionId });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + "" + ex.InnerException?.ToString();
                return RedirectToAction("CRCCommitteeDecision", "ChargeRevisionCommittee", new { Area = "Internal", ChargeRevisionId = objData.ChargeRevisionId }); 
            }
        }
        public async Task<IActionResult> CRCApproval (long ChargeRevisionId)
        {
            eNiwarn.Domain.Entities.ChargeRevision.CRCCommitteeDecision objCRR = new Domain.Entities.ChargeRevision.CRCCommitteeDecision();
            try
            {
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionRequestById(ChargeRevisionId);
                if (result.Item2 == 1)
                {
                    objCRR.ApplicationCode = result.Item1.ApplicationCode;
                    objCRR.ChargeRevisionId = result.Item1.ChargeRevisionId;
                    objCRR.chargeRevisionRequest = result.Item1;
                    objCRR.chargeRevisionRequest.ChargeRevisionDetails.ForEach(y => y.RequestedFilePath = Models.CheckFile.Encrypt(y.RequestedFilePath));
                    return View(objCRR);
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return View(objCRR);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objCRR);
            }
        }

        public void GetMeetingTypeArea()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "ONLINE", Value = "Y",B_Value=true,Int_Value=1},
                    new Domain.Entities.Common.CommonChar { Name = "OFFLINE", Value = "N",B_Value=false,Int_Value=2}
                };
            ViewBag.MeetingType = CommonChar;
        } 
        public void GetMeetingIds()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "st", Int_Value=1},
                    new Domain.Entities.Common.CommonChar { Name = "nd", Int_Value=2},
                    new Domain.Entities.Common.CommonChar { Name = "rd", Int_Value=3},
                    new Domain.Entities.Common.CommonChar { Name = "th", Int_Value=4}, 
                };
            ViewBag.MeetingIdType = CommonChar;
        }

    }
}
