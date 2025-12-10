using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Entities.ApiLayer;
using NuGet.Common;
using System.Text;
using System.Xml;
using eNiwarn.Models;
using System.Text.Encodings.Web;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using Newtonsoft.Json;
using static Dapper.SqlMapper;
using eNiwarn.Domain.Entities.PP;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using System;

namespace eNiwarn.Areas.External.Controllers
{
    public class PaymentStatusController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IOptions<OnlinePaymentKeys> _onlinePaymentKeys;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;


        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;

        public PaymentStatusController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IOptions<OnlinePaymentKeys> onlinePaymentKeys, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _onlinePaymentKeys = onlinePaymentKeys;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _environment = environment;
        }

        public async Task<IActionResult> OnlinePaymentStatus()
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            eNiwarn.Domain.Entities.Payment.OnlinePayment obj_OnlinePayment = null;
            try
            {
                ApplicationInvoiceMaster entity = new ApplicationInvoiceMaster();
                var context = _httpContextAccessor.HttpContext;
                var formCollection = context.Request.Form;
                XmlDocument xmlDoc = new XmlDocument();
                foreach (var key in formCollection.Keys)
                {
                    string decodedAuthenticationToken = Encoding.UTF8.GetString(Convert.FromBase64String(formCollection["BharatkoshResponse"]));
                    xmlDoc.LoadXml(decodedAuthenticationToken);
                    XmlNodeList elemList = Utility.GetRSAKey(xmlDoc, _onlinePaymentKeys);

                    XmlNodeList nodes = null;
                    for (int i = 0; i < elemList.Count; i++)
                    {

                        var obj_OnlinePayment2 = await _ppUnitOfWork.onlinePayment.Populate(elemList[i].Attributes["orderCode"].Value);
                        obj_OnlinePayment = obj_OnlinePayment2.Item1;

                        #region switch
                        switch (elemList[i].Attributes["status"].Value.ToUpper())
                        {
                            #region cases
                            case "SUCCESS":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.SUCCESS;
                                break;
                            case "FAIL":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.FAIL;
                                break;
                            case "TERMINATE":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.TERMINATE;
                                break;
                            case "CREATED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.Created;
                                break;
                            case "QUITED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.Quited;
                                break;
                            case "DELETED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.Deleted;
                                break;
                            case "HOLD":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.HOLD;
                                break;
                            case "REINITIATION":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.ReInitiation;
                                break;
                            case "STATUS UNKNOWN/ABORT":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.StatusUnknownAbort;
                                break;
                            case "No RECORD FOUND":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.NoRecordsFound;
                                break;
                            case "BOOKED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.BOOKED;
                                break;
                            case "PENDING":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.PENDING;
                                break;
                            case "EXPIRED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.EXPIRED;
                                break;
                            case "FAILED OR REFUND IF RECEIVED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.FailedOrRefundIfReceived;

                                break;
                            case "REFUND SETTLED":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.RefundSettled;
                                break;
                            case "OFFDSCRD":
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.OFFDSCRD;
                                break;

                            //ReceiptStatus
                            case "PAYMENT INITIATED":
                                obj_OnlinePayment.ReceiptStatus = Domain.Entities.Common.EnumComman.ReceiptStatus.PaymentInitiated;
                                break;
                            case "CONFIRMED":
                                obj_OnlinePayment.ReceiptStatus = Domain.Entities.Common.EnumComman.ReceiptStatus.Confirmed;

                                break;
                            case "INCOMPLETE":
                                obj_OnlinePayment.ReceiptStatus = Domain.Entities.Common.EnumComman.ReceiptStatus.Incomplete;


                                break;
                            case "SUBMITTED":
                                obj_OnlinePayment.ReceiptStatus = Domain.Entities.Common.EnumComman.ReceiptStatus.Submitted;


                                break;

                            default:
                                obj_OnlinePayment.PaymentStatus = Domain.Entities.Common.EnumComman.PaymentStatus.NotDefined;
                                obj_OnlinePayment.ReceiptStatus = Domain.Entities.Common.EnumComman.ReceiptStatus.NotDefined;

                                break;
                                #endregion
                        }
                        #endregion
                        obj_OnlinePayment.StatusXX = elemList[i].Attributes["status"].Value.ToUpper();
                    }
                    XmlNodeList elemList2 = xmlDoc.GetElementsByTagName("reference");

                    obj_OnlinePayment.TransactionRefNo = Convert.ToString(elemList2[0].Attributes["id"].Value);
                    obj_OnlinePayment.OnlinePaymentXMLReceived = xmlDoc.OuterXml;
                    var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(obj_OnlinePayment.ApplicationCode, obj_OnlinePayment.CreatedBy);
                    getDataAppBasic.Item1.DecodeId = _unitOfWork.customIDataProtection.Decode(obj_OnlinePayment.ApplicationCode.ToString());
                    ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
                    var a = await _ppUnitOfWork.onlinePayment.SetResponse(obj_OnlinePayment);

                    var obj_OnlinePayment3 = await _ppUnitOfWork.onlinePayment.Populate(obj_OnlinePayment.MerchantBatchCode);
                    obj_OnlinePayment = obj_OnlinePayment3.Item1;
                    //   ViewUserData(obj_OnlinePayment.CreatedBy);
                    if (obj_OnlinePayment.PaymentStatus == EnumComman.PaymentStatus.SUCCESS)
                    {
                        _ppUnitOfWork.invoiceJournal.add_invoiceLog(obj_OnlinePayment.ApplicationCode, getDataAppBasic.Item1.states.StateCode, obj_OnlinePayment.MerchantBatchCode, "first call", "Payment Status");
                        var dataNewByte = await GenerateInvoicePDF(getDataAppBasic.Item1.DecodeId.ToString(), getDataAppBasic.Item1.states.StateCode, obj_OnlinePayment.MerchantBatchCode);

                        _ppUnitOfWork.invoiceJournal.add_invoiceLog(obj_OnlinePayment.ApplicationCode, getDataAppBasic.Item1.states.StateCode, obj_OnlinePayment.MerchantBatchCode, "final last call", dataNewByte.Item3);

                        TempData["InvoiceByteArray"] = Convert.ToBase64String(dataNewByte.Item1); // Encode to base64
                       
                        var AppDataByAppCode = await _unitOfWork.ApplicationBasicDetails.FindAsync(obj_OnlinePayment.ApplicationCode);
                        var allUserDetails = ViewData["UserData"] as Users;
                        if (IsSMSFired)
                        {
                            objEmailBodyContant.ApplicationCode = obj_OnlinePayment.ApplicationCode;
                            objEmailBodyContant.UserID = allUserDetails.UserID;
                            objEmailBodyContant.UserEmail = allUserDetails.Email;
                            objEmailBodyContant.Amount = obj_OnlinePayment.PaidAmount.ToString();
                            objEmailBodyContant.MobileNo = allUserDetails.Mobile;
                            objEmailBodyContant.Name = allUserDetails.FirstName + " " + allUserDetails.LastName;
                            objEmailBodyContant.ApplicationNumber = AppDataByAppCode.ApplicationNumber;
                            objEmailBodyContant.ProjectName = AppDataByAppCode.ProjectName;
                            objEmailBodyContant.QueryEvent = enumQueryEvent.PaymentSuccesful;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                        }
                    }
                    else if (obj_OnlinePayment.PaymentStatus == EnumComman.PaymentStatus.PENDING)
                    {
                        var AppDataByAppCode = await _unitOfWork.ApplicationBasicDetails.FindAsync(obj_OnlinePayment.ApplicationCode);
                        var allUserDetails = ViewData["UserData"] as Users;
                        if (IsSMSFired)
                        {
                            objEmailBodyContant.ApplicationCode = obj_OnlinePayment.ApplicationCode;
                            objEmailBodyContant.UserID = allUserDetails.UserID;
                            objEmailBodyContant.UserEmail = allUserDetails.Email;
                            objEmailBodyContant.Amount = obj_OnlinePayment.PaidAmount.ToString();
                            objEmailBodyContant.MobileNo = allUserDetails.Mobile;
                            objEmailBodyContant.Name = allUserDetails.FirstName + " " + allUserDetails.LastName;
                            objEmailBodyContant.ApplicationNumber = AppDataByAppCode.ApplicationNumber;
                            objEmailBodyContant.ProjectName = AppDataByAppCode.ProjectName;
                            objEmailBodyContant.QueryEvent = enumQueryEvent.RenewalPaymentPending;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant,null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
            }
            return View(obj_OnlinePayment);
        }



        //Generate Invoice PDF using iText
        //public async Task<IActionResult> test()
        //{
        //    try
        //    {
        //        var dataNewByte = await GenerateInvoicePDF(_unitOfWork.customIDataProtection.Decode("10"), 10, "5d76ea72-20b4-45db-a817-97cf36c5b62b");
        //        if (dataNewByte.Item2 == 1)
        //        {
        //            TempData["InvoiceByteArray"] = Convert.ToBase64String(dataNewByte.Item1); // Encode to base64

        //        }
        //        else
        //    {
        //            TempData["Return_Error"] = dataNewByte.Item3;
        //        }

        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Return_Error"] = ex.Message + " - " + ex.InnerException;
        //        return View();
        //}

        //}

        private async Task<(byte[], int, string)> GenerateInvoicePDF(string ApplicationCode, int StateCode, string ReceiptId)
        {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            // long lng_AppCode = Convert.ToInt64(ApplicationCode);
            try
            {
                var data = await _unitOfWork.CompanyRepository.GetUserByIDAppCodeCompanyList(lng_AppCode);
                ViewData["CompanyProfile"] = data;

                var chargeCalculationData = await _ppUnitOfWork.applicationBasicDetails.PaymentReceiptsDetails(lng_AppCode, ReceiptId);

                var ListData = chargeCalculationData.chargeCalculations
                                .Where(x => x.IsPaymentComplete == true)
                                .Select(x => new InvoiceItem
                                {
                                    DescriptionName = x.PaymentHead,
                                    TransactionDate = x.TransactionDate,
                                    Amount = x.Amount
                                })
                                .ToList();

                // In Real-time you will get the data from the database
                var invoice = new Invoice
                {
                    OfficeName = chargeCalculationData.offices.OfficeName,
                    Address = chargeCalculationData.offices.Address,
                    StateName = chargeCalculationData.offices.StateName,
                    PinCode = chargeCalculationData.offices.PinCode,
                    ReceiptID = ReceiptId,

                    ApplicationNumber = chargeCalculationData.ApplicationNumber,
                    ProjectName = chargeCalculationData.ProjectName,
                    AppTypeDesc = chargeCalculationData.AppTypeDesc,
                    AppPurposeDesc = chargeCalculationData.AppPurposeDesc,
                    CompanyPANCardNo = data.CompanyPANCardNo,
                    CompanyGSTNo = data.CompanyGSTNo,

                };
                invoice.Items.AddRange(ListData);
                string wwwPath = _environment.WebRootPath;
                invoice.wwwPathFile = wwwPath;

                //Set the Total Amount
                invoice.TotalAmount = invoice.Items.Sum(x => x.Amount);

                //Create an Instance of PDFService
                PDFService pdfService = new PDFService();

                //Call the GeneratePDF method passing the Invoice Data
                var pdfFile = pdfService.GeneratePDF(invoice);
                if (pdfFile.Item2 ==1)
                {

                    var dataSaved = await SavedFileForReceiptID(pdfFile.Item1.ToArray(), lng_AppCode, StateCode.ToString(), ReceiptId);

                    //Return the PDF File
                    // return File(pdfFile, "application/pdf", filename);

                    return (pdfFile.Item1.ToArray(), 1, pdfFile.Item3);
                }
                else
                {
                    return (pdfFile.Item1.ToArray(), 1, pdfFile.Item3);
                }

            }
            catch (Exception ex)
            {
                _ppUnitOfWork.invoiceJournal.add_invoiceLog(lng_AppCode, StateCode, ReceiptId, ex.Message + " GenerateInvoicePDF  - " + ex.InnerException, "Exception check");
                return (null, 0, ex.Message + " - " + ex.InnerException);
            }
        }

        private async Task<(bool, string)> SavedFileForReceiptID(byte[] pdfFile, long lng_AppCode, string StateCode, string receiptId)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {

                    byte[] pdfBytes = pdfFile.ToArray();

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    // Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
                    //var UserId = 3;

                    string filename = lng_AppCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "_" + "Receipt.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = lng_AppCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "Receipt",
                        isActive = true,
                        IsDeleted = false,
                        ReceiptId = receiptId,
                        // CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                    if (result.Item2 == 1)
                    {
                        // Return the file as a FileResult
                        return (true, "Success");
                    }
                    else
                    {
                        return (false, "Fail");

                    }
                }
            }
            catch (Exception ex)
            {
                string str = ex.Message + "SavedFileForReceiptID  ex " + ex.InnerException;
                _ppUnitOfWork.invoiceJournal.add_invoiceLog(lng_AppCode, Convert.ToInt32(StateCode), receiptId, str, "Exception check");

                return (false, ex.Message + " - " + ex.InnerException);
            }

        }



        //[HttpPost]
        //public IActionResult DownloadFile(string base64Data)
        //{
        //    // Convert the Base64 string back to a byte array
        //    byte[] fileBytes = Convert.FromBase64String(base64Data);

        //    // Set the file name and MIME type for the file
        //    string fileName = "Invoice.pdf";
        //    string contentType = "application/pdf";
        //    // Set the file name and content type
        // //   string fileName = "yourfile.ext";
        //   // string contentType = "application/octet-stream";

        //    // Return the file as a downloadable response
        //    return File(fileBytes, contentType, fileName);
        //}


        public async Task<IActionResult> PaymentReceipts(string ApplicationCode, int StateCode, string ReceiptId)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
                // TempData["AlertTest"] = ApplicationCode + " = " + StateCode + " = " + ReceiptId;
                var data = await _unitOfWork.CompanyRepository.GetUserByIDAppCodeCompanyList(lng_AppCode);
                ViewData["CompanyProfile"] = data;
                var chargeCalculationData = await _ppUnitOfWork.applicationBasicDetails.PaymentReceiptsDetails(lng_AppCode, ReceiptId);
                TempData["ReceiptId"] = ReceiptId;
                TempData.Keep("ReceiptId");
                return View(chargeCalculationData);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
    }
}
