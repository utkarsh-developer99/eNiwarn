using Microsoft.AspNetCore.Mvc;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.User;
using System.Net;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.Internal;
using System.Net.Mail;
using System;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class HolidaysController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public HolidaysController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
        }
        public async Task<IActionResult> Holidays(Int64 ApplicationCode)
        {
            try
            { 
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var dt = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));

                var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                ViewData["Holidays"] = rData.Item1;
                ViewData["LinkActiveClass"] = dt.Item1;

                return View();
            }
            catch (Exception ex)
            { 
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();

            }

        }

    }
}
