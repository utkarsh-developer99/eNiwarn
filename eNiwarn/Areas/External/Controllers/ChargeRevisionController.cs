using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.External.Controllers
{
    [Authorize]
    public class ChargeRevisionController : BaseController
    {
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private readonly IUnitOfWork _unitOfWork; 
        public ChargeRevisionController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork,  IOptions<AppSettings> appSettings)
        { 
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork; 
            _appSettings = appSettings; 
        }
        public async Task<IActionResult> ChargeRevisionRequest(string AppCode, long InvoiceId, long CRCId, string Query)
        {
            eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest objCRR = new Domain.Entities.ChargeRevision.ChargeRevisionRequest();
            try
            {
                eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest objChargeRevision = new Domain.Entities.ChargeRevision.ChargeRevisionRequest();
                var rDtaa = await _ppUnitOfWork.chargeRevisionRequest.GetChargeRevisionRequestById(CRCId);
                objChargeRevision = rDtaa.Item1;

                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
                var checkResult = await _ppUnitOfWork.chargeRevisionRequest.CheckOnPPChargeRevisionRequest(lng_AppCode, InvoiceId, Query);
                if (checkResult.Item1 == 0)
                {
                    TempData["Return_Error"] = checkResult.Item2;
                    return RedirectToAction("ApplicationChargePayment", "AppBasicDetails", new { Area = "External", ApplicationCode = _unitOfWork.customIDataProtection.Decode(lng_AppCode.ToString()), InvoiceId = InvoiceId, StateCode = getDataAppBasic.Item1.states.StateCode });
                }
                else
                {
                    if (Query == "CANCEL_REQUEST" && checkResult.Item1 == 1)
                    {
                        foreach (var obj in objChargeRevision.ChargeRevisionDetails)
                        {
                            if (System.IO.File.Exists(obj.RequestedFilePath))
                            {
                                System.IO.File.Delete(obj.RequestedFilePath);
                            }
                        }
                        TempData["Return_Success"] = checkResult.Item2;
                        return RedirectToAction("ApplicationChargePayment", "AppBasicDetails", new { Area = "External", ApplicationCode = _unitOfWork.customIDataProtection.Decode(lng_AppCode.ToString()), InvoiceId = InvoiceId, StateCode = getDataAppBasic.Item1.states.StateCode });
                    }
                    else
                    {
                    var result = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail_ForPayment(lng_AppCode, "HeadWise", "", InvoiceId);
                    if (result.Item2 == 0)
                    {
                        TempData["Return_Error"] = result.Item3;
                    }
                    objCRR.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));
                    objCRR.InvoiceId = InvoiceId;
                    ViewData["ChargeCalculation"] = result.Item1;
                    return View(objCRR);
                }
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
        public async Task<IActionResult> UpsertChargeRevision(Domain.Entities.ChargeRevision.ChargeRevisionRequest objData)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(objData.ApplicationCode, Convert.ToInt64(userID));
                objData.ChargeRevisionDetails = JsonConvert.DeserializeObject<List<Domain.Entities.ChargeRevision.ChargeRevisionDetails>>(objData.hdnJsonData);
                objData.ChargeRevisionDetails.ForEach(x =>
                {
                    x.PdfFilePath = Request.Form.Files.GetFile("PdfFilePath[" + x.PaymentHeadId + "]");
                    x.CreatedBy = userID;
                });
                objData.CreatedBy = userID;
                string FolderName = "ChargeRevisionRequest";
                if (objData.ChargeRevisionDetails.Count > 0)
                {
                    foreach (var objD in objData.ChargeRevisionDetails)
                    {
                        if (objD.PdfFilePath != null)
                        {
                            var DataFU = await Models.CheckFile.GeneralUploadFile(objData.ApplicationCode.ToString(), Models.FilePrefixName.CHARGE_REVISION_REQUEST_PAYMENT_DATA_PDF + "_INV_" + objData.InvoiceId.ToString() + "_PH_" + objD.PaymentHeadId, getDataAppBasic.Item1.states.StateCode.ToString(), objD.PdfFilePath, FolderName, _appSettings);
                            if (DataFU.Item1 == 1)
                            {
                                objD.RequestedFilePath = DataFU.Item3;
                            }
                            else
                            {
                                TempData["Return_Error"] = objD.PaymentHeadId + " File Error  Attacment File :" + DataFU.Item2;
                                return RedirectToAction("ChargeRevisionRequest", "AppBasicDetails", new { Area = "External", AppCode = _unitOfWork.customIDataProtection.Decode(objData.ApplicationCode.ToString()), InvoiceId = objData.InvoiceId });
                            }
                        }
                    }
                }
                var result = await _ppUnitOfWork.chargeRevisionRequest.UpsertChargeRevision(objData, "REQUEST");
                if (result.Item1 == 1)
                {
                    TempData["Return_Success"] = result.Item2;
                    return RedirectToAction("ApplicationChargePayment", "AppBasicDetails", new { Area = "External", ApplicationCode = _unitOfWork.customIDataProtection.Decode(objData.ApplicationCode.ToString()), InvoiceId = objData.InvoiceId, StateCode = getDataAppBasic.Item1.states.StateCode });
                }
                else
                {
                    TempData["Return_Error"] = result.Item2;
                    return RedirectToAction("ChargeRevisionRequest", "AppBasicDetails", new { Area = "External", AppCode = _unitOfWork.customIDataProtection.Decode(objData.ApplicationCode.ToString()), InvoiceId = objData.InvoiceId });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("ChargeRevisionRequest", "AppBasicDetails", new { Area = "External", AppCode = _unitOfWork.customIDataProtection.Decode(objData.ApplicationCode.ToString()), InvoiceId = objData.InvoiceId });
            }
        }

        public async Task<IActionResult> RequestedChargeRevision()
        {
            List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfChargeR = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            { 
                var userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))); 
                var result = await _ppUnitOfWork.chargeRevisionRequest.GetRequestedList(userID);
                if (result.Item2 == 1)
                {
                    ListOfChargeR = result.Item1;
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

       
    }
}
