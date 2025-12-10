using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class RateCalculationController : InternalBaseController
    {
        public int appCode { get; set; }

        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public IActionResult Index()
        {
            // var appCode = HttpContext.Session.GetInt32("_UserID");

            ApplicationRateCalculated(Convert.ToInt64(appCode));

            return View();


        }
        public RateCalculationController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }
        public async Task<IActionResult> ApplicationRateCalculated(long appCode)
        {
            // var userID = HttpContext.Session.GetInt32("_UserID");
            // ViewDataSample(Convert.ToInt32(userID));

            if (appCode != 0)
            {
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.FindAsync(appCode);
                ViewData["AppBasicDetails"] = getDataAppBasic;

                // ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(appCode);

                var DataRateCalculationBinding = await _ppUnitOfWork.applicationChargeCalculation.RateCalculate(appCode);
                ViewBag.DataRateCalculation = DataRateCalculationBinding.Item1;
            } 
            // return Json(new { result = "Redirect", url = Url.Action("BreakupWaterRequirements", "AppBasicDetails") });

            return View();

        }
    }
}
