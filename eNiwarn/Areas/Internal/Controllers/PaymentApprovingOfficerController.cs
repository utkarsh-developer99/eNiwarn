using eNiwarn.Controllers;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using eNiwarn.Domain.Entities.Payment;
using System.Text.RegularExpressions;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class PaymentApprovingOfficerController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public PaymentApprovingOfficerController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
        }
        //public ActionResult ValidateUser()
        //{
        //    var data = HttpContext.Session.GetString("SessionInternalUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
        //        if (UserId == null)
        //        {
        //            return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //        }
        //        return View();
        //    }
        //    else
        //    {
        //        return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //    }
        //}
        public async Task<IActionResult> Index(long ApplicationCode, string TransactionRefNo, bool Status)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var data = await _ppUnitOfWork.directPayment.PopulateByTransStausUserID(TransactionRefNo, Status, UserId);

                var AppData = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(ApplicationCode, data.Item1.CreatedBy);
                ViewData["ApplicationDetails"] = AppData.Item1;
                var Actiondata = await _ppUnitOfWork.directPaymentRequestAction.GetList();
                var filteredList = Actiondata.Item1.Where(x => x.ActionID != 3).ToList();
                ViewBag.ActionList = filteredList;
               
                return View("PaymentApprovingOfficer", data.Item1);
            }
            catch (Exception Ex)
            {

                throw;
            }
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

        [HttpPost]
        public async Task<ActionResult> Submit(DirectPaymentExt model)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                model.ModifiedBy = UserId;
                var (result, message) = await _ppUnitOfWork.directPayment.Update(model);
                if (result > 0)
                {
                    
                    // Success - maybe you want to clear model?
                    ModelState.Clear();
                    TempData["SuccessMessage"] = "Payment updated successfully.";
                    model.Status = true;
                }
                else
                {
                    TempData["ErrorMessage"] = "Payment updated not successfully.";
                }
              
                return RedirectToAction("Index", "PaymentApprovingOfficer", new { area = "Internal",
                    ApplicationCode = model.ApplicationCode,
                    TransactionRefNo = model.TransactionRefNo,
                    Status = model.Status
                });

                
                // return View("PaymentApprovingOfficer");
                // return View("DirectPayment", await GetDirectPaymentViewModel());
            }
            catch (Exception ex)
            {
                return View("PaymentApprovingOfficer");
            }
            finally
            {
                //var AppNoList = await _ppUnitOfWork.applicationBasicDetails.GetApplicationNumberListByUserID(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
                //ViewBag.AllApplicationNumber = AppNoList.Item1;
            }
        }
    }
}
