using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.User;
using System;
using eNiwarn.Infrastructure.Interface.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Payment;
using Microsoft.Extensions.Options;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class DashBoardController : InternalBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfinternal _internal;
        // const string SessionUserID = "_UserID";

        public DashBoardController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
        }
        #region Dashboard      
        public async Task<IActionResult> InternalDashboard()
        {
            Int32 InternalUserOfficeTypeID = Convert.ToInt32(HttpContext.Session.GetString("InternalUserOfficeTypeID"));
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            //ViewDataSample(Convert.ToInt32(UserId));
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
            var siteInpection_Data = await _internal.evaluationStageDetailNew.SP_IN_Get_SiteInspectionInternalDashBoardData(UserId, Convert.ToInt32(RoleId[0]), 0, 0, "UserWise");
            ViewData["siteInpection_Data"] = siteInpection_Data.Item1;
            var data_RecommendedQuantumKLD = await _internal.reccommendationStage.I_sp_RecommendedQuantumKLDList(UserId);
            ViewData["RecommendedQuantumKLD"] = data_RecommendedQuantumKLD.Item1.ToList().Count;
            var Data = await _internal.evaluationStageDetails.SP_IN_Get_InternalDashBoardData(UserId, Convert.ToInt32(RoleId[0]), 0, 0, "UserWise");
            var NOCAPChargesVerification = await _internal.evaluationStageDetailNew.NOCAP_Charge_Verification_Count_For_DashBoard(UserId, "EO");
            ViewData["NOCAPChargesVerification"] = NOCAPChargesVerification.Item3;
            ViewData["HODChargeVerificationCount"] = NOCAPChargesVerification.Item4;
            ViewData["EACTypeModificationCount"] = NOCAPChargesVerification.Item5;
            ViewData["EAC_CountModificationCount"] = NOCAPChargesVerification.Item6;

            var directPayments = await _ppUnitOfWork.directPayment.GetListForToInternalUser(UserId);

            ViewBag.DirectPayments = directPayments.Item1;
            #region Grievance Query Related ViewBag
            var queryStats = await _ppUnitOfWork.grievanceAction.GetPendingCount(UserId);

            ViewBag.InprocessGrieCount = queryStats;


            #endregion

            return View(Data.Item1);
        }
        public IActionResult DownloadFile(string fileName)
        {
            string[] arr = fileName.Split(",");
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "DirectPaymentAttachment");
            string filePath = Path.Combine(folderpath, arr[0]);

            if (System.IO.File.Exists(filePath))
            {
                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                var fileExtension = Path.GetExtension(filePath);
                var mimeType = "application/pdf"; // Default MIME type, you can change this based on the file extension
                                                  // Use arr[1] as the downloaded file name
                var downloadFileName = arr[1];
                return File(fileBytes, mimeType, downloadFileName);
            }
            else
            {
                return NotFound(); // Return 404 if file doesn't exist
            }
        }
        #endregion

    }

}
