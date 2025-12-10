using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Grievance;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;

//using System.Web.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class GrievanceResponseController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfWork _unitOfWork;
        public GrievanceResponseController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {


            _configuration = configuration;
            _ppUnitOfWork = ppUnitOfWork;
            _unitOfWork = unitOfWork;
        }



        #region Get Methods
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [HttpGet]
        public async Task<IActionResult> ExportToExcel(string FilterType)
        {
            var data = await _ppUnitOfWork.grievanceAction.GetPendingList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            foreach (var item in data.Item1)
            {
                var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(item.GrievanceRefNumber);
                item.Grievance = data2.Item1;
            }


            var columnMappings = new Dictionary<string, string>
            {
                { "GrievanceRefNumber", "Grievance ID" }
                ,{ "GrievanceDetails", "Grievance Details" }
                ,{ "GrievanceCatName","Grievance Category"}
                ,{ "GrievanceSubCatName", "Sub Category" }
                ,{ "Status", "Status" }
                ,{ "CreatedOn", "Submitted On" }


            };

            var content = ExcelExportHelper.ExportToExcel<Grievance>(data.Item1.Select(x => x.Grievance).ToList(), columnMappings, reportTitle: "Pending");

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PendingGrievances.xlsx");
        }
        [HttpGet]
        public async Task<IActionResult> ExportToGrievance(eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus enumGrievanceStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined)
        {
            var data = await _ppUnitOfWork.grievance.GetListForToUserID(intGrievanceOfficerID: Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")), enu_: enumGrievanceStatus);


            var columnMappings = new Dictionary<string, string>
            {
                { "GrievanceRefNumber", "Grievance ID" }
                ,{ "GrievanceDetails", "Grievance Details" }
                ,{ "GrievanceCatName","Grievance Category"}
                ,{ "GrievanceSubCatName", "Sub Category" }
                ,{ "CreatedOn", "Submitted On" }


            };

            var content = ExcelExportHelper.ExportToExcel<Grievance>(data.Item1, columnMappings, reportTitle: enumGrievanceStatus.ToString());

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportToGrievance.xlsx");
        }
        [HttpGet]
        public async Task<IActionResult> ExportToActionTaken()
        {
            var data = await _ppUnitOfWork.grievanceAction.GetActionTakenList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));


            var columnMappings = new Dictionary<string, string>
            {
                { "GrievanceRefNumber", "Grievance ID" }
                ,{ "FromUserName", "From User" }
                ,{ "Remarks","Remarks"}
                ,{ "CreatedOn", "Received On" }
                ,{ "ModifiedOn", "Resolved On" }


            };

            var content = ExcelExportHelper.ExportToExcel<GrievanceAction>(data.Item1, columnMappings);

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportToActionTaken.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {

            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
            var data = await _ppUnitOfWork.grievanceAction.GetPendingList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            var ActionTaken = await _ppUnitOfWork.grievanceAction.GetActionTakenList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            ViewBag.ActionTakenCount = ActionTaken.Item1.Count();
            var data2 = await _ppUnitOfWork.grievance.GetListForToUserID(intGrievanceOfficerID: Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            ViewBag.Grievance = data2.Item1;

            if (RoleId.Contains(((int)eNiwarn.Domain.Entities.CommonEnum.CommonEnum.enumUserRole.GO).ToString()))
            {

                return View("~/Areas/Internal/Views/GrievanceResponse/GODashboard.cshtml", data.Item1);
            }
            else
                return View("~/Areas/Internal/Views/GrievanceResponse/CODashboard.cshtml", data.Item1);


        }
        [HttpGet]
        public async Task<IActionResult> GrievanceDetails(string GrievRefNumber)
        {
            var data = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(GrievRefNumber);
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            if (data.Item1.InternalFileName != "")
            {
                ViewBag.FileData = Models.CheckFile.Encrypt(Path.Combine(folderpath, data.Item1.InternalFileName));
            }
            // return View(data.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/GrievanceDetails.cshtml", data.Item1);

        }

        /// <summary>
        /// List to take movement history
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> MovementHistory(string GrievRefNumber)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            var data = await _ppUnitOfWork.grievanceAction.GetTrack(GrievRefNumber);
            foreach (var item in data.Item1)
            {
                var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(item.GrievanceRefNumber);
                item.Grievance = data2.Item1;
                if (item.InternalFileName != "")
                    item.EncryptedFilePath = Models.CheckFile.Encrypt(Path.Combine(folderpath, item.InternalFileName));
            }

            // return View(data.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/MovementHistory.cshtml", data.Item1);


        }
        /// <summary>
        /// List to take action
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Inbox()
        {
            var data = await _ppUnitOfWork.grievanceAction.GetPendingList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));

            foreach (var item in data.Item1)
            {
                var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(item.GrievanceRefNumber);
                item.Grievance = data2.Item1;
            }

            //  return View(data.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/_InboxPartial.cshtml", data.Item1);

        }
        [HttpGet]
        public async Task<IActionResult> ActionTaken()
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            var data = await _ppUnitOfWork.grievanceAction.GetActionTakenList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            foreach (var item in data.Item1)
            {
                if (item.InternalFileName != "")
                {

                    //  item.EncryptedFilePath = "ViewFile?fileName=" + HttpUtility.UrlEncode(Models.CheckFile.Encrypt(Path.Combine(folderpath, item.InternalFileName))) + "&externalFileName=" + item.ExternalFileName;
                    item.EncryptedFilePath = Models.CheckFile.Encrypt(Path.Combine(folderpath, item.InternalFileName));
                }
            }

            return PartialView("~/Areas/Internal/Views/GrievanceResponse/_ActionTaken.cshtml", data.Item1);

        }
        /// <summary>
        /// Track the action time line based on GrievRefNumber
        /// </summary>
        /// <param name="GrievRefNumber"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Track(string GrievRefNumber)
        {
            var data = await _ppUnitOfWork.grievanceAction.GetTrack(GrievRefNumber);
            // foreach (var item in data.Item1)
            //  {
            // var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(item.GrievanceRefNumber);
            // item.Grievance = data2.Item1;
            // }

            //return View(data.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/Track.cshtml", data.Item1);

        }



        [HttpGet]
        public async Task<IActionResult> ResponseDetails(string GrievRefNumber, int ActionHistoryID)
        {
            var dataAction = await _ppUnitOfWork.grievanceAction.GetResponseDetails(GrievRefNumber, ActionHistoryID);
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            if (dataAction.Item1.InternalFileName != "")
            {
                ViewBag.FileData = Models.CheckFile.Encrypt(Path.Combine(folderpath, dataAction.Item1.InternalFileName));
            }
            //    return View(dataAction.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/ResponseDetails.cshtml", dataAction.Item1);
        }
        [HttpGet]
        public async Task<IActionResult> QueryRaisedList()
        {
            var data = await _ppUnitOfWork.grievanceAction.GetGrievanceQueryList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            List<GrievanceAction> list_GrievanceActionHistory = data.Item1;
            return View(list_GrievanceActionHistory);

        }

        [HttpGet]
        public async Task<IActionResult> PendingQueryResponse()
        {
            var data = await _ppUnitOfWork.grievanceQuery.GetGrievanceQueryList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")), strQuery: "GET_QUERY_RaisedTo_LIST");
            List<GrievanceQueryViewModel> list_GrievanceActionHistory = data.Item1;
            list_GrievanceActionHistory = list_GrievanceActionHistory.Where(x => x.IsResponded == false).ToList();
            return View(list_GrievanceActionHistory);

        }
        [HttpGet]
        public async Task<IActionResult> PendingGrievanceList()
        {
            var data = await _ppUnitOfWork.grievanceAction.GetListForToUserID(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            List<GrievanceAction> list_GrievanceActionHistory = data.Item1;
            list_GrievanceActionHistory = list_GrievanceActionHistory.Where(x => x.Grievance.Status != Domain.Entities.Common.EnumComman.GrievanceStatus.Closed).ToList();
            return View(list_GrievanceActionHistory);


        }

        [HttpGet]
        public async Task<IActionResult> GrievanceList(eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus enumGrievanceStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined)
        {
            switch (enumGrievanceStatus)
            {
                case Domain.Entities.Common.EnumComman.GrievanceStatus.Submitted:
                    ViewBag.CurrentStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.Submitted;// "Submitted";
                    break;

                case Domain.Entities.Common.EnumComman.GrievanceStatus.Inprocess:
                    ViewBag.CurrentStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.Inprocess;// "Inprocess";
                    break;
                case Domain.Entities.Common.EnumComman.GrievanceStatus.Closed:
                    ViewBag.CurrentStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.Closed;// "Resolved";
                    break;
                case Domain.Entities.Common.EnumComman.GrievanceStatus.Escalated:
                    ViewBag.CurrentStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.Escalated;// "Escalated";
                    break;

            }

            var data = await _ppUnitOfWork.grievance.GetListForToUserID(intGrievanceOfficerID: Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")), enu_: enumGrievanceStatus);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/_GrievanceListPartial.cshtml", data.Item1);

        }
        [HttpGet]
        public async Task<IActionResult> ResponseReceivedList()
        {
            var data = await _ppUnitOfWork.grievanceAction.GetResponseReceivedList(Convert.ToInt32(HttpContext.Session.GetString("InternalUserId")));
            foreach (var item in data.Item1)
            {
                var data2 = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(item.GrievanceRefNumber);
                item.Grievance = data2.Item1;
            }

            return View(data.Item1);

        }


        [HttpGet]
        public async Task<IActionResult> GrievanceResponseList(string GrievanceRefNumber)
        {
            var data = await _ppUnitOfWork.grievanceResponse.GetListForGrievanceRefNumber(GrievanceRefNumber);
            return View(data.Item1);

        }
        [HttpGet]
        public async Task<IActionResult> GetGrievanceResponseDetail(string GrievResponseCode)
        {
            var data = await _ppUnitOfWork.grievanceResponse.GetListForResponseCode(Convert.ToInt64(GrievResponseCode));
            return View(data.Item1);

        }
        [HttpGet]
        public async Task<IActionResult> AddGrievanceResponse(string GrievRefNumber, int ActionHistoryID)
        {
            var dataAction = await _ppUnitOfWork.grievanceAction.GetAllActionStatus(eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo.Yes);
            ViewBag.ActionList = dataAction.Item1;
            TempData["ActionHistoryID"] = ActionHistoryID;
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var data = await _ppUnitOfWork.grievance.GetGrievanceForGrievRefNumber(GrievRefNumber);
            ViewBag.Grievance = data.Item1;
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");
            if (data.Item1.InternalFileName != "")
            {
                ViewBag.FileData = Models.CheckFile.Encrypt(Path.Combine(folderpath, data.Item1.InternalFileName));
            }
            // return View(data.Item1);
            return PartialView("~/Areas/Internal/Views/GrievanceResponse/AddGrievanceResponse.cshtml", data.Item1);
        }
        
        #endregion

        #region Post Methods
        [HttpPost]
        public async Task<IActionResult> SubmitGrievanceQuery(eNiwarn.Domain.Entities.Grievance.GrievanceAction obj_GrievanceActionHistory, IFormFile ExternalFile, int ResponseType, string strQuery)
        {
            string filePath = null;
            try
            {

                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = "";

                string encryptedPath;
                if (ExternalFile != null && ExternalFile.FileName != "" && ExternalFile.FileName != null && ExternalFile.Length > 0)
                {
                    if (Models.Utility.IsPdfFile(ExternalFile) == true)
                    {
                        var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "GrievanceAttachment");

                        if (!Directory.Exists(folderpath))
                        {
                            Directory.CreateDirectory(folderpath);
                        }

                        filename = Regex.Replace(obj_GrievanceActionHistory.GrievanceRefNumber, "[^a-zA-Z0-9]", "") + "-" + TempData["ActionHistoryID"];

                        obj_GrievanceActionHistory.InternalFileName = filename;
                        filePath = Path.Combine(folderpath, filename);
                        if (System.IO.File.Exists(filePath))
                            System.IO.File.Delete(filePath);                        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            ExternalFile.CopyTo(stream);
                        }
                    }
                    else
                    {
                        return Json(new { success = false, message = "Only PDF files are allowed." });
                    }
                    obj_GrievanceActionHistory.ExternalFileName = ExternalFile.FileName;
                    obj_GrievanceActionHistory.InternalFileName = filename;
                }
                obj_GrievanceActionHistory.ActionHistoryID = Convert.ToInt32(TempData["ActionHistoryID"]);
                switch (ResponseType)
                {
                    case 1:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.ForwardToConcerningOfficer;
                        break;
                    case 2:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.ForwardToNICTeam;
                        break;
                    case 3:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.ReplyToApplicant;
                        break;
                    case 4:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.Escalated;
                        break;
                    case 5:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.ReplyQuery;
                        break;
                    default:
                        obj_GrievanceActionHistory.Action = Domain.Entities.Common.EnumComman.GrievanceAction.NotDefined;
                        break;

                }

                obj_GrievanceActionHistory.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var data = await _ppUnitOfWork.grievanceAction.Submit(obj_GrievanceActionHistory, "RaiseGrievanceQuery_OR_CloseGrievance");

                if (data.Item1 != 0)
                    return Json(new { success = true, grieResCode = data.Item2.ToString(), message = "Grievance reply has been submitted successfully." });
                else
                {
                    if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return Json(new { success = false, grieResCode = 0, message = "Grievance has not been submitted successfully." });
                }

            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                return Json(new { success = false, grieResCode = 0, message = "An error occurred while submitting the grievance." });
            }
        }

        #endregion
        public IActionResult ViewFile(string fileName, string externalFileName)
        {
            fileName = Models.CheckFile.Decrypt(fileName);
            if (System.IO.File.Exists(fileName))
            {
                return PhysicalFile(fileName, "application/pdf", externalFileName);
            }

            return NotFound();
        }
    }
}
