using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class MailLogController : InternalBaseController
    {
        private readonly IMailLogRepository _mailLog;
        public MailLogController(IMailLogRepository mailLog)
        {
            _mailLog = mailLog;
        }

        public async Task<IActionResult> MailLog()
        {
            try
            {
                var result = await _mailLog.SP_GetMailLog("ONLOAD", "", "", "");
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                }
                var Data = (List<eNiwarn.Domain.Entities.Common.MailLogs>)result.Item1;
                return View(Data);

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> MailLog(string Type, string ApplicationCode, string FromDate, string ToDate)
        {
            try
            {
                string Action = "SEARCH";
                if (!ApplicationCode.IsNullOrEmpty())
                {
                    FromDate = "";
                    ToDate = "";
                }
                else
                {
                    ApplicationCode = "";
                }
                var result = await _mailLog.SP_GetMailLog("SEARCH", ApplicationCode, FromDate, ToDate);
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                }
                var Data = (List<eNiwarn.Domain.Entities.Common.MailLogs>)result.Item1;
                return View(Data);

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResendMail(long Id)
        {
            try
            {
                var resultD = await _mailLog.SP_GetMailLog("SEARCH", Id.ToString(), "", "");
                MailLogs objML = new MailLogs();
                objML = ((List<eNiwarn.Domain.Entities.Common.MailLogs>)resultD.Item1).ToList().First();
                if (objML != null && objML.IsSuccess == false)
                {
                    var result = await _mailLog.SendEmail(objML);
                    if (result.Item1 == 1)
                    {
                        TempData["ReturnValue"] = result.Item1;
                        TempData["ReturnMessage"] = result.Item2;
                    }
                    else
                    {
                        TempData["ReturnValue"] = result.Item1;
                        TempData["ReturnMessage"] = result.Item2;
                    }
                }
                var result_Data = await _mailLog.SP_GetMailLog("ONLOAD", "", "", "");
                var Data = (List<eNiwarn.Domain.Entities.Common.MailLogs>)result_Data.Item1;
                return View("MailLog", Data);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View("MailLog");

            }
        }
    }
}
