using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.User;
using System;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using Microsoft.Extensions.Options;
using eNiwarn.Infrastructure.Data.DataAccess.PP.SelfCompliance;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Emit;
using System.Xml.Linq;
using eNiwarn.Controllers;
using Microsoft.Exchange.WebServices.Data;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using QRCoder;
using Newtonsoft.Json.Converters;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace eNiwarn.Areas.External.Controllers
{
    public class SelfInspectionController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;

        public SelfInspectionController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _configuration = configuration;
        }

        #region Inspection
        public async Task<IActionResult> SelfInspectionIndex()
        {
            List<Domain.Entities.PP.ApplicationBasicDetails> ListofData = new List<Domain.Entities.PP.ApplicationBasicDetails>();
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //-- Rejected NOC--->
                var Rejected = await _ppUnitOfWork.selfInspection.ShowOnPPVerificationNOCForRejected(userID, "GET_ALL_NOCAP_Reject_LIST");
                ViewData["NOCRejected"] = Rejected.Item1;
                var rData = await _ppUnitOfWork.selfInspection.GetListForInspection(userID);
                if (rData.Item2 == 1)
                {
                    rData.Item1.Where(x => x.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    return View(rData.Item1);
                }
                else
                {
                    TempData["Return_Error"] = rData.Item3;
                    return View(ListofData);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListofData);
            }

        }


        public async Task<IActionResult> GetApplicationBasicDetails(long ln_AppCode)
        {
            // Retrieve and encode the user ID from the session
            var userIDa = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

            // Get application basic details
            var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(ln_AppCode, Convert.ToInt64(userIDa));

            if (getDataAppBasic.Item2 > 0)
            {
                // Store the result in ViewData if required
                ViewData["AppBasicDetails"] = getDataAppBasic.Item1;
            }
            return View();
            // Return a view or any other appropriate response
            //  return View("YourViewName"); // Replace "YourViewName" with the actual view name
        }


        public async Task<IActionResult> SelfInspection(string ACode, Guid RaiseQuerySelfInspectionId)
        {
            Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    GetWhetherWFMInstalled();
                    GetSelfCompWFMOutletType();
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    // Check Compliance Is Compleated
                    var rSelfComp = await _ppUnitOfWork.selfInspection.CheckComplianceIsCompleted(OldAppCode);
                    if (rSelfComp.Item1 == 2)
                    {
                        return RedirectToAction("EditRenewNocapApplication", "Renew", new { Area = "External", RefApplicationNOCNumber = rSelfComp.Item2 });
                    }
                    if (rSelfComp.Item1 == 1)
                    {
                        var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), OldAppCode);
                        if (rData.Item2 == 1)
                        {
                            var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(rData.Item1.FirstOrDefault().AppCode);
                            ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                        }

                        var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                        if (rInspData.Item2 == 1 && NocNumber == null)
                        {
                            objInsp = rInspData.Item1;
                            if (rData.Item1.Count > 0)
                            {
                                objInsp.SCDetails = rData.Item1.FirstOrDefault();
                            }
                            else
                            {
                                var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                                if (IData.Item2 == 1)
                                {
                                    objInsp.SCDetails = IData.Item1.FirstOrDefault();
                                }

                            }

                            objInsp.WFMInstalled_String = (rInspData.Item1.WFMInstalled == null) ? "" : (rInspData.Item1.WFMInstalled == true) ? "Y" : "N";
                            objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                            return View(objInsp);
                        }
                        else
                        {
                            if (rData.Item1.Count > 0)
                            {
                                objInsp.SelfComplianceID = rData.Item1.FirstOrDefault().SelfComplianceID;
                                objInsp.AppCode = rData.Item1.FirstOrDefault().AppCode;
                                objInsp.SCDetails = rData.Item1.FirstOrDefault();
                                objInsp.WFMInstalledNos = Convert.ToInt32(rData.Item1.FirstOrDefault().WFMInstalledNos);
                                objInsp.WFMOutletTypeCode = Convert.ToInt32(rData.Item1.FirstOrDefault().WFMOutletTypeCode);
                                objInsp.CommonOutletValue = Convert.ToInt32(rData.Item1.FirstOrDefault().CommonOutletValue);
                                objInsp.InspNoOfStructures = Convert.ToInt32(rData.Item1.FirstOrDefault().GWAbstractionStructuresNos);
                                objInsp.WFMInstalled_String = (rData.Item1.FirstOrDefault().WFMInstalled == null) ? "" : (rData.Item1.FirstOrDefault().WFMInstalled == true) ? "Y" : "N";
                            }
                            else
                            {
                                // Only For NoCap
                                var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                                if (IData.Item2 == 1)
                                {
                                    objInsp.SelfComplianceID = IData.Item1.FirstOrDefault().SelfComplianceID;
                                    objInsp.AppCode = IData.Item1.FirstOrDefault().AppCode;
                                    objInsp.SCDetails = IData.Item1.FirstOrDefault();
                                    objInsp.WFMInstalledNos = Convert.ToInt32(IData.Item1.FirstOrDefault().WFMInstalledNos);
                                    objInsp.WFMOutletTypeCode = Convert.ToInt32(IData.Item1.FirstOrDefault().WFMOutletTypeCode);
                                    objInsp.CommonOutletValue = Convert.ToInt32(IData.Item1.FirstOrDefault().CommonOutletValue);
                                    objInsp.InspNoOfStructures = Convert.ToInt32(IData.Item1.FirstOrDefault().GWAbstractionStructuresNos);
                                    objInsp.WFMInstalled_String = (IData.Item1.FirstOrDefault().WFMInstalled == null) ? "" : (IData.Item1.FirstOrDefault().WFMInstalled == true) ? "Y" : "N";
                                }
                            }
                            if (rInspData.Item3.Contains("EXCEPTION:"))
                            {
                                TempData["Return_Error"] = rInspData.Item3;
                            }
                            objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                            return View(objInsp);
                        }
                    }
                    else
                    {
                        TempData["Return_Warning"] = rSelfComp.Item2;
                        return RedirectToAction("SelfInspectionIndex", "SelfInspection", new { Area = "External" });
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting Application data";
                    return RedirectToAction("SelfInspectionIndex", "SelfInspection", new { Area = "External" });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return View(objInsp);
            }
        }

        public async Task<IActionResult> UpsertSelfInspection(Domain.Entities.PP.SelfCompliance.SelfInspection objData)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                objData.DateOfInspection = DateTime.Now;
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (!(objData.DateOfInspection.Date <= DateTime.Today && objData.DateOfInspection >= objData.SCDetails.NOCStartDate.Date))
                {
                    TempData["Return_Error"] = "Inspection date " + objData.DateOfInspection + " less or equal(<=) to Today Date And greater or equal to (>=) NOC Start Date " + objData.SCDetails.NOCStartDate;
                    return RedirectToAction("SelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    objData.CreatedBy = userID;
                    objData.WFMInstalled = objData.WFMInstalled_String == "Y" ? true : false;
                    var rData = await _ppUnitOfWork.selfInspection.UpsertSelfInspection(objData);
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(objData.AppCode);
                        if (resultOldNew.Item4 == 1)
                        {
                            OldAppCode = resultOldNew.Item1;
                            NewApplicationCode = resultOldNew.Item2;
                            objData.AppCode = NewApplicationCode;
                        }

                        // if NOC Kly Is Greater than Inspection Noc then then
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (!IsOpenExcessQuantumWDPage(objData.SCDetails.AreaTypeCatDesc, Convert.ToDecimal(objData.SCDetails.QuantumKLY_Total), objData.AnnualGWQuantumTotal))
                            {
                                // Delete if Condition not Matched  (Kly Is Greater than Inspection Noc then then)
                                var EQData = await _ppUnitOfWork.selfInspection.DeleteExcessQuantumDetail(userID, objData.AppCode);
                            }
                            return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = rData.Item3 });
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            return RedirectToAction("SelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                {
                    return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                }
                else
                {
                    return RedirectToAction("SelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
            }
        }

        private bool IsOpenExcessQuantumWDPage(string AreaTypeCatDec, decimal NoCapAnnualQuantum, decimal SelfInspectionAnnualQuantum)
        {
            try
            {
                if (AreaTypeCatDec == "Safe" || AreaTypeCatDec == "Semi Critical")
                {
                    // 10 %
                    decimal NewQuantum = NoCapAnnualQuantum + (NoCapAnnualQuantum / 100) * 10;
                    if (NewQuantum < SelfInspectionAnnualQuantum)
                    {
                        return true;
                    }
                }
                else
                {
                    // 5 %
                    decimal NewQuantum = NoCapAnnualQuantum + (NoCapAnnualQuantum / 100) * 5;
                    if (NewQuantum < SelfInspectionAnnualQuantum)
                    {
                        return true;
                    }

                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IActionResult> GetExcessQuantumWD(string ACode)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    ExcessQuantumWDDetail excessQuantumWD = new ExcessQuantumWDDetail();
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(NewApplicationCode);
                    if (rData.Item2 == 1)
                    {
                        var format = "dd/MM/yyyy"; // your datetime format
                        var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = format };
                        var ListOfPaymentHead = JsonConvert.SerializeObject(rData.Item1, dateTimeConverter);
                        return Content(ListOfPaymentHead);
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item3;
                        return Json(excessQuantumWD);
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting application details";
                }
                return Json("");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return Json("");
            }
        }

        public async Task<IActionResult> ExcessQuantumWD1(string ACode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    ExcessQuantumWDDetail excessQuantumWD = new ExcessQuantumWDDetail();
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var rData = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(NewApplicationCode);
                    if (rData.Item2 == 1)
                    {
                        ViewBag.ExcessQuantumWD = rData.Item1;
                        excessQuantumWD.AppCode = NewApplicationCode;
                        excessQuantumWD.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        return View(excessQuantumWD);
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item3;
                        return View(excessQuantumWD);
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting application details";
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> ExcessQuantumWD1(ExcessQuantumWDDetail excessQuantumWD)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var RemarkData = JsonConvert.DeserializeObject<List<ExcessQuantumWDDetail>>(excessQuantumWD.ListAllData);

                var newList = RemarkData.Where(x => x.ExcessQuantumKLD != 0 && x.NoOfDays != 0).ToList();
                var Data = await _ppUnitOfWork.selfInspection.ExcessQuantumDetailForSI(Convert.ToInt32(userID), excessQuantumWD.AppCode, newList, excessQuantumWD.RaiseQuerySelfInspectionId, excessQuantumWD.RaiseQueryResponse);
                if (Data.Item1 == 1)
                {
                    if (excessQuantumWD.RaiseQuerySelfInspectionId != null && excessQuantumWD.RaiseQuerySelfInspectionId != new Guid())
                    {
                        TempData["Return_Success"] = Data.Item2;
                        return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = excessQuantumWD.AppCode });
                    }
                    else
                    {
                        TempData["Return_Success"] = Data.Item2;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(excessQuantumWD.AppCode.ToString()) });
                    }
                }
                else
                {
                    TempData["Return_Error"] = Data.Item2;
                    return RedirectToAction("ExcessQuantumWD", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(excessQuantumWD.AppCode.ToString()), excessQuantumWD.RaiseQuerySelfInspectionId, excessQuantumWD.AppCode });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("ExcessQuantumWD", "SelfInspection", new
                {
                    Area = "External",
                    ACode = _unitOfWork.customIDataProtection.Decode(excessQuantumWD.AppCode.ToString()),
                    excessQuantumWD.RaiseQuerySelfInspectionId
                });
            }
        }
        public async Task<IActionResult> WaterFlowMeterInspection(Guid WFMID, string ACode, Guid SelfInspectionID, string Mode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                TempData["RaiseQuerySelfInspectionId"] = RaiseQuerySelfInspectionId.ToString();
                TempData.Keep("RaiseQuerySelfInspectionId");
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    await GetAquiferType();
                    await GetPrincipalAquifer();
                    await GetMajorAquifer();
                    await GetAllLiftingDevice();
                    await GetAllTypeOfAbstractionStructure();

                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, NewApplicationCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                    }
                    Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objWFM = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();

                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), objInsp.AppCode, "INSPECTION");
                    if (rData.Item2 == 1)
                    {
                        rData.Item1.ForEach(x =>
                        {
                            x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath);
                            x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath);
                            x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath);
                            x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.AppCode.ToString());
                            x.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        });
                        objWFM = (WFMID == new Guid()) ? new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails() : rData.Item1.Where(x => x.WFMID == WFMID).FirstOrDefault();
                        objWFM.WFMInstalledNos = objInsp.WFMInstalledNos;
                        objWFM.SelfComplianceID = objSCD.SelfComplianceID;
                        objWFM.AppCode = objInsp.AppCode;
                        objWFM.StateCode = objInsp.StateCode;
                        objWFM.Mode = Mode;
                        ViewBag.ListOfWorkFlowDetail = rData.Item1;
                        objWFM.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    }
                    else
                    {
                        objWFM.WFMInstalledNos = objInsp.WFMInstalledNos;
                        objWFM.SelfComplianceID = objSCD.SelfComplianceID;
                        objWFM.AppCode = objInsp.AppCode;
                        objWFM.StateCode = objSCD.StateCode;
                        objWFM.Mode = Mode;
                        ViewBag.ListOfWorkFlowDetail = rData.Item1;
                        objWFM.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    }
                    if(RaiseQuerySelfInspectionId!=new Guid())
                    {
                        return View(objWFM);
                    }
                    if (objWFM.WFMInstalledNos > 0)
                    {
                        return View(objWFM);
                    }
                    else
                    {
                        return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objInsp.AppCode.ToString()) });
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting Application data";
                    return View();
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertWaterFlowMeterInspection(Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData, string SaveDraft)
        {
            TempData.Peek("RaiseQuerySelfInspectionId");
            TempData.Keep("RaiseQuerySelfInspectionId");
            Guid RaiseQuerySelfInspectionId = new Guid(TempData["RaiseQuerySelfInspectionId"].ToString());
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (SaveDraft == "DELETE")
                {
                    objData.IsDeleted = true;
                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "INSPECTION");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                }
                else
                {


                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.GeoTaggedPhoto);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = LatLongData.Item4;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_FLOW_METER_GEO_TAGGED, objData.StateCode.ToString(), objData.GeoTaggedPhoto, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.Latitude = Convert.ToDecimal(LatLongData.Item1);
                            objData.Longitude = Convert.ToDecimal(LatLongData.Item2);
                            objData.GeoTaggedPhotoPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = DataFU.Item2;
                            return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                        }
                    }

                    if (objData.DataFileExcel != null)
                    {
                        // Excel 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_FLOW_METER_DATA_EXCEL, objData.StateCode.ToString(), objData.DataFileExcel, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.DataFileExcelPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Excel :" + DataFU.Item2;
                            return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                        }
                    }
                    if (objData.DataFilePdf != null)
                    {
                        // PDF 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_FLOW_METER_DATA_PDF, objData.StateCode.ToString(), objData.DataFilePdf, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.DataFilePdfPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                            return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                        }
                    }

                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "INSPECTION");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });

            }
        }
        public async Task<IActionResult> DeleteWorkFlowMeterDetails(Guid WFMId, long AppCode)
        {
            TempData.Peek("RaiseQuerySelfInspectionId");
            TempData.Keep("RaiseQuerySelfInspectionId");
            Guid RaiseQuerySelfInspectionId = new Guid(TempData["RaiseQuerySelfInspectionId"].ToString());
            try
            {

                Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                objData.AppCode = AppCode;
                objData.IsDeleted = true;
                objData.WFMID = WFMId;
                objData.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                objData.WFMInstallationDate = DateTime.Now;
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "INSPECTION");
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = new Guid(), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = new Guid(), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()), SelfInspectionID = new Guid(), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
            }
        }
        public async Task<IActionResult> GoToNextPageFromWFM(long AppCode, Guid SelfInspectionID, string SaveDraft, Guid RaiseQuerySelfInspectionId, string RaiseQueryResponse)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                }
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (SaveDraft == "Prev")
                {
                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), OldAppCode);
                    var InspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (InspData.Item2 == 1)
                    {
                        objInsp = InspData.Item1;
                        if (rData.Item1.Count > 0)
                        {
                            objInsp.SCDetails = rData.Item1.FirstOrDefault();
                        }
                        else
                        {
                            var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, AppCode);
                            if (IData.Item2 == 1)
                            {
                                objInsp.SCDetails = IData.Item1.FirstOrDefault();
                            }

                        }
                    }
                    return RedirectToAction("SelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()) });
                }
                if (SaveDraft == "Next")
                {
                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                    }
                    eNiwarn.Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();
                    objData.IsFinalSubmit = true;
                    objData.CreatedBy = userID;
                    objData.AppCode = objInsp.AppCode;
                    objData.SelfInspectionID = objInsp.SelfInspectionID;
                    objData.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    objData.RaiseQueryResponse = RaiseQueryResponse;
                    objData.WFMInstallationDate = DateTime.Now;

                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "FINAL_SUBMIT");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()) });
                        }

                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()), SelfInspectionID = SelfInspectionID });
                        }
                    }

                }
                else
                {
                    return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()), SelfInspectionID = SelfInspectionID });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                if (RaiseQuerySelfInspectionId != null && RaiseQuerySelfInspectionId != new Guid())
                {
                    return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = AppCode });
                }
                else
                {
                    return View();
                }
            }

        }
        public async Task<IActionResult> GroundWaterAbstractionInspection(string ACode, Guid SCGWAbstractionID, string Mode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                TempData["RaiseQuerySelfInspectionId_GW"] = RaiseQuerySelfInspectionId.ToString();
                TempData.Keep("RaiseQuerySelfInspectionId_GW");

                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                    }

                    await GetAllTypeOfAbstractionStructure();
                    await GetStructureStatus();
                    await GetAllGetWorkFlowMeterDetails(new Guid(), NewApplicationCode);

                    Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objGWS = new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), NewApplicationCode, "INSPECTION");
                    if (rData.Item2 == 1)
                    {

                        rData.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x =>
                        {
                            x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                            x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.AppCode.ToString());
                            x.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                            x.MeterID = (x.WFMID == new Guid() ? "NOT_INSTALLED" : x.MeterID);
                        });
                        objGWS = (SCGWAbstractionID == new Guid()) ? new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail() : rData.Item1.Where(x =>
                        x.GWAbstractionStructureID == SCGWAbstractionID).FirstOrDefault();

                        objGWS.SelfComplianceID = objSCD.SelfComplianceID;
                        objGWS.AppCode = objInsp.AppCode;
                        objGWS.Mode = Mode;
                        objGWS.StateCode = objInsp.StateCode;
                        objGWS.SelfInspectionID = objInsp.SelfInspectionID;
                        objGWS.GWAbstractionStructuresNos = objInsp.InspNoOfStructures;
                        objGWS.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        objGWS.WFMOutletTypeCode = objInsp.WFMOutletTypeCode;
                        objGWS.WFMInstalled = objInsp.WFMInstalled;
                        objGWS.WFMInstalledNos = objInsp.WFMInstalledNos;
                        ViewBag.ListOfGWSData = rData.Item1;
                        return View(objGWS);
                    }
                    else
                    {
                        objGWS.SelfComplianceID = objSCD.SelfComplianceID;
                        objGWS.AppCode = objInsp.AppCode;
                        objGWS.Mode = Mode;
                        objGWS.StateCode = objInsp.StateCode;
                        objGWS.SelfInspectionID = objInsp.SelfInspectionID;
                        objGWS.GWAbstractionStructuresNos = objInsp.InspNoOfStructures;
                        objGWS.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        objGWS.WFMOutletTypeCode = objSCD.WFMOutletTypeCode;
                        objGWS.WFMInstalled = objInsp.WFMInstalled;
                        objGWS.WFMInstalledNos = objInsp.WFMInstalledNos;
                        ViewBag.ListOfGWSData = rData.Item1;
                        return View(objGWS);
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting Application data";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertGroundWaterAbstractionInspection(Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData, string SaveDraft)
        {
            TempData.Peek("RaiseQuerySelfInspectionId_GW");
            TempData.Keep("RaiseQuerySelfInspectionId_GW");
            Guid RaiseQuerySelfInspectionId = new Guid(TempData["RaiseQuerySelfInspectionId_GW"].ToString());
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, objData.AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }
                else
                {
                    var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, objData.AppCode);
                    if (IData.Item2 == 1)
                    {
                        objSCD = IData.Item1.FirstOrDefault();
                    }
                }


                if (objData.FileName != null)
                {
                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.FileName);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = LatLongData.Item4;
                        return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_GROUND_WATER_ABSTRACTION_GEO_TAGGED, objData.StateCode.ToString(), objData.FileName, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.Latitute = Convert.ToDecimal(LatLongData.Item1);
                            objData.Longitute = Convert.ToDecimal(LatLongData.Item2);
                            objData.PhotoPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "ERORR Geo Tagged Image :" + DataFU.Item2;
                            return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                        }
                    }
                }



                objData.IsFinalSubmit = false;
                objData.CreatedBy = userID;
                var rResult = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfGWAbstractionStructDetail(objData, "INSPECTION");
                if (rResult.Item1 == 1)
                {
                    TempData["Return_Success"] = rResult.Item2;
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                }
                else
                {
                    TempData["Return_Error"] = rResult.Item2;
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
            }
        }
        public async Task<IActionResult> DeleteGroundWaterAbstractionStructure(Guid SCGWAbstractionID, long AppCode)
        {
            TempData.Peek("RaiseQuerySelfInspectionId_GW");
            TempData.Keep("RaiseQuerySelfInspectionId_GW");
            Guid RaiseQuerySelfInspectionId = new Guid(TempData["RaiseQuerySelfInspectionId_GW"].ToString());
            try
            {
                Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData = new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                objData.AppCode = AppCode;
                objData.IsDeleted = true;
                objData.GWAbstractionStructureID = SCGWAbstractionID;
                objData.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfGWAbstractionStructDetail(objData, "INSPECTION");
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()), RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId });
            }

        }
        public async Task<IActionResult> GoToNextPageFromGWS(long AppCode, Guid SelfInspectionID, string SaveDraft, Guid RaiseQuerySelfInspectionId, string RaiseQueryResponse)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                }

                // -----------------Only For Quantum Kld pickup--------------------------
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), OldAppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }
                else
                {
                    var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, NewApplicationCode);
                    if (IData.Item2 == 1)
                    {
                        objSCD = IData.Item1.FirstOrDefault();
                    }
                }
                //------------------------------------------------------------------


                Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                if (rInspData.Item2 == 1)
                {
                    objInsp = rInspData.Item1;
                }


                if (SaveDraft == "Prev")
                {
                    if (objInsp.WFMInstalledNos > 0)
                    {
                        return RedirectToAction("WaterFlowMeterInspection", "SelfInspection", new { Area = "External", WFMID = 0, ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()), SelfInspectionID = SelfInspectionID });
                    }
                    else
                    {
                        return RedirectToAction("SelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()) });
                    }
                }
                if (SaveDraft == "Next")
                {
                    eNiwarn.Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData = new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail();
                    objData.IsFinalSubmit = true;
                    objData.CreatedBy = userID;
                    objData.SelfInspectionID = objInsp.SelfInspectionID;
                    objData.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    objData.RaiseQueryResponse = RaiseQueryResponse;
                    objData.AppCode = objInsp.AppCode;
                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfGWAbstractionStructDetail(objData, "FINAL_SUBMIT");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (objSCD.QuantumKLD_Total > 10)
                            {
                                return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()), SelfInspectionID = SelfInspectionID });
                            }
                            else
                            {
                                return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }

                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()) });
                        }
                    }
                }
                else
                {
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", SCGWAbstractionID = new Guid(), ACode = _unitOfWork.customIDataProtection.Decode(NewApplicationCode.ToString()) });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                if (RaiseQuerySelfInspectionId != null && RaiseQuerySelfInspectionId != new Guid())
                {
                    return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = AppCode });
                }
                else
                {
                    return View();
                }
            }
        }
        public async Task<IActionResult> TelemetryVendorInspection(string ACode, Guid SelfInspectionID, Guid RaiseQuerySelfInspectionId)
        {
            long OldAppCode = 0;
            long NewApplicationCode = 0;
            string NocNumber = null;
            Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail OBJVD = new Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail();
            try
            {
                GetTelemetryList();
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }

                    GetWhetherWFMInstalled();
                    var rDataCom = await _ppUnitOfWork.selfComplianceDetail.GetTelemetryVendorDetails(OldAppCode, "COMPLIANCE");
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetTelemetryVendorDetails(NewApplicationCode, "INSPECTION");
                    rData.Item1.Where(x => x.TelFilePdfPath != null).ToList().ForEach(x => x.TelFilePdfPath = Models.CheckFile.Encrypt(x.TelFilePdfPath));
                    if (rData.Item2 == 1)
                    {
                        if (rData.Item1.Count > 0)
                        {
                            OBJVD = rData.Item1.FirstOrDefault();
                        }

                    }
                    else
                    {
                        if (rDataCom.Item1.Count > 0)
                        {
                            OBJVD = rDataCom.Item1.FirstOrDefault();
                        }
                    }
                    OBJVD.SelfInspectionID = SelfInspectionID;
                    OBJVD.SelfComplianceID = objSCD.SelfComplianceID;
                    OBJVD.AppCode = NewApplicationCode;
                    OBJVD.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting Application Details";
                }
                return View(OBJVD);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(OBJVD);
            }
        }
        public async Task<IActionResult> UpsertTelemetryDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail objData, string SaveDraft)
        {
            try
            {
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    objData.CreatedBy = Convert.ToInt32(userID);
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    if (objData.TelFilePdf != null)
                    {
                        // PDF 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_TEL_DATA_PDF, objData.StateCode.ToString(), objData.TelFilePdf, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.TelFilePdfPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                            return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertTelemetryDetails(objData, "TELEMETRY_INSPECTION");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (SaveDraft == "Save")
                            {
                                return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID });
                            }
                            else
                            {
                                return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", AppCode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID, RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
            }
        }
        public async Task<IActionResult> WaterLevelMonitoringWells(string ACode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    GetWhetherWFMInstalled();
                    GetPiezometerList();
                    await GetMonitoringType();
                    await GetMonitoringStructureType();
                    await GetWaterQualityType();
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objDataSC2 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(NewApplicationCode, "INSPECTION");
                    if (rData.Item2 == 1)
                    {
                        objDataSC2 = rData.Item1;
                    }
                    if (objDataSC2 == null)
                    {
                        objDataSC2 = new SelfComplianceDetailPart2();
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                        objInsp.SCDetails = objSCD;
                        objInsp.AppCode = NewApplicationCode;
                        objInsp.SelfCompliancePart2ID = objDataSC2.SelfCompliancePart2ID;
                        if (objInsp.PZ_isConstructed == null)
                        {
                            objInsp.PZ_isConstructed = objDataSC2.PZ_isConstructed_Part2;
                            objInsp.PZ_isConstructed_String = objDataSC2.PZ_isConstructed;
                            objInsp.PZ_NoOfStructures = objDataSC2.PZ_NoOfStructures_Part2;
                            objInsp.PZ_Remarks = objDataSC2.PZ_Remarks_Part2;
                            objInsp.ListPZDetails = objDataSC2.ListPZDetails;
                        }
                        else
                        {
                            objInsp.ListPZDetails = objDataSC2.ListPZDetails;
                        }
                        if (objInsp.ListPZDetails.Count > 0)
                        {
                            objInsp.ListPZDetails.ForEach(x =>
                            {
                                x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                                x.DataAttachmentPath = (x.DataAttachmentPath == null) ? null : Models.CheckFile.Encrypt(x.DataAttachmentPath);
                            });
                        }
                        if (objInsp.AddlKeyWells_isConstructed == null)
                        {
                            objInsp.AddlKeyWells_isConstructed = objDataSC2.AddlKeyWells_isConstructed_Part2;
                            objInsp.AddlKeyWells_isConstructed_String = (objDataSC2.AddlKeyWells_isConstructed_Part2 == true) ? "Y" : "N";
                            objInsp.AddlKeyWell_NoOfStructures = objDataSC2.AddlKeyWell_NoOfStructures_Part2;
                            objInsp.AddlKeyWells_Remarks = objDataSC2.AddlKeyWells_Remarks_Part2;
                            objInsp.ListKWDetail = objDataSC2.ListKWDetail;
                        }
                        else
                        {
                            objInsp.AddlKeyWells_isConstructed_String = (objInsp.AddlKeyWells_isConstructed == true) ? "Y" : "N";
                            objInsp.ListKWDetail = objDataSC2.ListKWDetail;
                        }
                        if (objInsp.ListKWDetail.Count > 0)
                        {
                            objInsp.ListKWDetail.ForEach(x =>
                            {
                                x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                                x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath);
                            });
                        }
                        objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        return View(objInsp);
                    }
                    else
                    {
                        objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                        return View(objInsp);
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting Application details.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertWaterLevelMonitoringWells(Domain.Entities.PP.SelfCompliance.SelfInspection objData, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));


                // -----------------Only For Quantum Kld pickup--------------------------
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), objData.AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }
                else
                {
                    var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, objData.AppCode);
                    if (IData.Item2 == 1)
                    {
                        objSCD = IData.Item1.FirstOrDefault();
                    }
                }
                //------------------------------------------------------------------

                if (SaveDraft == "Prev")
                {
                    if (objSCD.QuantumKLD_Total > 10)
                    {
                        return RedirectToAction("TelemetryVendorInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), SelfInspectionID = objData.SelfInspectionID });
                    }
                    else
                    {
                        return RedirectToAction("GroundWaterAbstractionInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                else
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    objData.ListPZDetails = new List<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>();
                    objData.ListKWDetail = new List<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>();
                    if (objData.PZ_isConstructed == 1)
                    {
                        objData.ListPZDetails = JsonConvert.DeserializeObject<List<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>>(objData.PZDetails);
                        objData.ListPZDetails.ForEach(x =>
                        {
                            x.PhotoPathFile = Request.Form.Files.GetFile("PhotoPathFile[" + x.Row_No + "]");
                            x.DataAttachmentFile = Request.Form.Files.GetFile("DataAttachmentFile[" + x.Row_No + "]");
                            x.AppCode = objData.AppCode; x.DwlrIsInstalled = (x.DwlrIsInstalled_String == "Y" ? true : false);
                            x.SelfInspectionID = objData.SelfInspectionID;
                            x.SelfCompliancePart2ID = objData.SelfCompliancePart2ID;
                            x.InspectionDate = DateTime.Now;
                        });
                    }
                    if (objData.AddlKeyWells_isConstructed_String == "Y")
                    {
                        objData.ListKWDetail = JsonConvert.DeserializeObject<List<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>>(objData.KWDetails);
                        objData.ListKWDetail.ForEach(x =>
                        {
                            x.PhotoPathFileKW = Request.Form.Files.GetFile("PhotoPathFileKW[" + x.Row_No + "]");
                            x.InspDataAttachmentFile = Request.Form.Files.GetFile("InspDataAttachmentFile[" + x.Row_No + "]");
                            x.AppCode = objData.AppCode;
                            x.SelfInspectionID = objData.SelfInspectionID;
                            x.SelfCompliancePart2ID = objData.SelfCompliancePart2ID;
                            x.InspectionDate = DateTime.Now;
                        });
                    }

                    if (objData.PZ_NoOfStructures != objData.ListPZDetails.Count && objData.PZ_NoOfStructures != 0 && objData.PZ_isConstructed == 1)
                    {
                        TempData["Return_Error"] = "List of Piezometer Must be equal to No of Piezometer Number";
                        return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }

                    if (objData.AddlKeyWell_NoOfStructures != objData.ListKWDetail.Count && objData.AddlKeyWell_NoOfStructures != null && objData.AddlKeyWell_NoOfStructures != 0 && objData.AddlKeyWells_isConstructed == true)
                    {
                        TempData["Return_Error"] = "List of key Well Must be equal to No of key Well Number";
                        return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }
                    if (objData.ListPZDetails.Count > 0)
                    {
                        foreach (var objD in objData.ListPZDetails)
                        {
                            if (objD.PhotoPathFile != null)
                            {
                                var LatLongData = await Models.CheckFile.GetLatLongOfImage(objD.PhotoPathFile);
                                if (LatLongData.Item3 == 0)
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Piezometer :" + LatLongData.Item4;
                                    return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                }
                                else
                                {
                                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_LEVEL_MONITORING_WELL_PZD_GEO_TAGGED + "_" + objD.Row_No + "_" + objD.AppCode, objData.SCDetails.StateCode.ToString(), objD.PhotoPathFile, appSettings);
                                    if (DataFU.Item1 == 1)
                                    {
                                        objD.PhotoPath = DataFU.Item3;
                                        objD.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                        objD.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                    }
                                    else
                                    {
                                        TempData["Return_Error"] = objD.Row_No + " File Error Piezometer:" + DataFU.Item2;
                                        return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                    }
                                }
                            }
                            if (objD.DataAttachmentFile != null)
                            {
                                var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_LEVEL_MONITORING_WELL_PZD_DATA_PDF + "_" + objD.Row_No + "_" + objD.AppCode, objData.SCDetails.StateCode.ToString(), objD.DataAttachmentFile, appSettings);
                                if (DataFU.Item1 == 1)
                                {
                                    objD.DataAttachmentPath = DataFU.Item3;
                                }
                                else
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Piezometer  Data Attacment File :" + DataFU.Item2;
                                    return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                }
                            }
                        }

                    }
                    if (objData.ListKWDetail.Count > 0)
                    {
                        foreach (var objD in objData.ListKWDetail)
                        {
                            if (objD.PhotoPathFileKW != null)
                            {
                                var LatLongData = await Models.CheckFile.GetLatLongOfImage(objD.PhotoPathFileKW);
                                if (LatLongData.Item3 == 0)
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Additional Key Well :" + LatLongData.Item4;
                                    return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                }
                                else
                                {
                                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_LEVEL_MONITORING_WELL_AKW_GEO_TAGGED + "_" + objD.Row_No + "_" + objD.AppCode, objData.SCDetails.StateCode.ToString(), objD.PhotoPathFileKW, appSettings);
                                    if (DataFU.Item1 == 1)
                                    {
                                        objD.PhotoPath = DataFU.Item3;
                                        objD.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                        objD.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                    }
                                    else
                                    {
                                        TempData["Return_Error"] = objD.Row_No + " File Error Additional Key Well :" + DataFU.Item2;
                                        return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                    }
                                }
                            }
                            if (objD.InspDataAttachmentFile != null)
                            {
                                var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_LEVEL_MONITORING_WELL_AKW_DATA_PDF + "_" + objD.Row_No + "_" + objD.AppCode, objData.SCDetails.StateCode.ToString(), objD.InspDataAttachmentFile, appSettings);
                                if (DataFU.Item1 == 1)
                                {
                                    objD.DataAttachmentPath = DataFU.Item3;
                                }
                                else
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Additional Key Well Data Attacment File :" + DataFU.Item2;
                                    return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                                }
                            }

                        }
                    }
                    objData.CreatedBy = Convert.ToInt32(userID);
                    var rData = await _ppUnitOfWork.selfInspection.UpsertSelfInspection_WellMonitor(objData, "INSPECTION");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (SaveDraft == "Next")
                            {
                                return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                            }
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
            }
        }

        public async Task<IActionResult> WaterQualityReport(string ACode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    GetWhetherWFMInstalled();
                    await GetWaterQualityType();
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objDataSC2 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(OldAppCode, "COMPLIANCE");
                    if (rData.Item2 == 1)
                    {
                        objDataSC2 = rData.Item1;
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                        objInsp.SelfCompliancePart2ID = objDataSC2.SelfCompliancePart2ID;
                        if (objInsp.WQIsOk == null)
                        {
                            objInsp.WaterQuality = (objDataSC2.WQIsOk == true) ? "Y" : "N";
                            objInsp.WQIsOk = objDataSC2.WQIsOk;
                            objInsp.WaterQualityType = objDataSC2.WaterQualityType;
                            objInsp.WQNoOfSample = objDataSC2.WQNoOfSample;
                            objInsp.WQAttacmentFilePath = objDataSC2.WQAttacmentFilePath;
                            objInsp.WQRemarks = objDataSC2.WQRemarks;
                        }
                        else
                        {
                            objInsp.WaterQuality = (objInsp.WQIsOk == true) ? "Y" : "N";
                        }

                        objInsp.WQAnalysedByGovString_Mine = (objInsp.WQAnalysedByGov_Mine == true) ? "Y" : "N";

                        objInsp.SCDetails = objSCD;
                        ViewBag.SelfComplianceDetail = objSCD;
                    }
                    objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    return View(objInsp);
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting application detail";
                    return View();
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertWaterQualityReport(Domain.Entities.PP.SelfCompliance.SelfInspection objData, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("WaterLevelMonitoringWells", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();


                    if (objData.WQAttacmentFile != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_QUALITY_ATTACHMNT, objData.SCDetails.StateCode.ToString(), objData.WQAttacmentFile, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.WQAttacmentFilePath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error Attacment File :" + DataFU.Item2;
                            return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }
                    if (objData.AttacmentFile_Mine != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_MINE_SEEPAGE_ATTACHMNT, objData.SCDetails.StateCode.ToString(), objData.AttacmentFile_Mine, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.AttacmentFile_Mine_Path = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error Mine Attacment File :" + DataFU.Item2;
                            return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", AppCode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }

                    objData.CreatedBy = Convert.ToInt32(userID);
                    var rData = await _ppUnitOfWork.selfInspection.UpsertSelfInspection_WellMonitor(objData, "WATER_QUALITY");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (SaveDraft == "Next")
                            {
                                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
            }
        }

        public async Task<IActionResult> OtherReports(string ACode, Guid RaiseQuerySelfInspectionId)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                    GetWhetherWFMInstalled();
                    await GetWaterQualityType();
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objDataSC2 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(OldAppCode, "COMPLIANCE");
                    if (rData.Item2 == 1)
                    {
                        objDataSC2 = rData.Item1;
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objDataSC3 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3();
                    var rDataSC3 = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart3(OldAppCode);
                    if (rDataSC3.Item2 == 1)
                    {
                        objDataSC3 = rDataSC3.Item1;
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                        objInsp.SelfCompliancePart2ID = objDataSC2.SelfCompliancePart2ID;
                        objInsp.SCDetails = objSCD;
                        if (objInsp.FLMeter_isCalibrated == null)
                        {
                            objInsp.FLMeter_isCalibrated_Insp = (objDataSC2.FLMeter_isCalibrated_Part2 == true) ? "Y" : "N";
                            objInsp.FLMeter_isCalibrated = objDataSC2.FLMeter_isCalibrated_Part2;
                            objInsp.FLMeter_CalibrationDate = objDataSC2.FLMeter_CalibrationDate_Part2;
                            objInsp.FLMeter_CalibrationCertFilePath = objDataSC2.FLMeter_CalibrationCertFilePath_Part2;
                            objInsp.FLMeter_Remarks = objDataSC2.FLMeter_Remarks_Part2;
                        }
                        else
                        {
                            objInsp.FLMeter_isCalibrated_Insp = (objInsp.FLMeter_isCalibrated == true) ? "Y" : "N";
                        }

                        if (objInsp.ARRWH_isImplemented == null)
                        {
                            objInsp.ARRWH_isImplemented_Insp = (objDataSC2.ARRWH_isImplemented_Part2 == true) ? "Y" : "N";
                            objInsp.ARRWH_isImplemented = objDataSC2.ARRWH_isImplemented_Part2;

                            objInsp.ARRWH_ReportFilePath = objDataSC2.ARRWH_ReportFilePath_Part2;
                            objInsp.ARRWH_PhotoFilePath = objDataSC2.ARRWH_PhotoFilePath_Part2;
                            objInsp.ARRWH_PhotoFile_Latitude = objDataSC2.ARRWH_PhotoFile_Latitude;
                            objInsp.ARRWH_PhotoFile_Longitude = objDataSC2.ARRWH_PhotoFile_Longitude;
                            objInsp.ARRWH_Remarks = objDataSC2.ARRWH_Remarks_Part2;
                        }
                        else
                        {
                            objInsp.ARRWH_isImplemented_Insp = (objInsp.ARRWH_isImplemented == true) ? "Y" : "N";
                        }

                        if (objInsp.STP_isInstalled == null)
                        {
                            objInsp.STP_isInstalled_Insp = (objDataSC2.STP_isInstalled_Part2 == true) ? "Y" : "N";
                            objInsp.STP_isInstalled = objDataSC2.STP_isInstalled_Part2;
                            objInsp.STP_PhotoFilePath = objDataSC2.STP_PhotoFilePath_Part2;
                            objInsp.STP_PhotoFile_Latitude = objDataSC2.STP_PhotoFile_Latitude;
                            objInsp.STP_PhotoFile_Longitude = objDataSC2.STP_PhotoFile_Longitude;
                            objInsp.STP_Remarks = objDataSC2.STP_Remarks_Part2;
                        }
                        else
                        {
                            objInsp.STP_isInstalled_Insp = (objInsp.STP_isInstalled == true) ? "Y" : "N";
                        }

                        if (objInsp.ETP_isInstalled == null)
                        {
                            objInsp.ETP_isInstalled_Insp = (objDataSC2.ETP_isInstalled_Part2 == true) ? "Y" : "N";
                            objInsp.ETP_isInstalled = objDataSC2.ETP_isInstalled_Part2;
                            objInsp.ETP_PhotoFilePath = objDataSC2.ETP_PhotoFilePath_Part2;
                            objInsp.ETP_Photo_Latitude = objDataSC2.ETP_Photo_Latitude;
                            objInsp.ETP_Photo_Longitude = objDataSC2.ETP_Photo_Longitude;
                            objInsp.ETP_Remarks = objDataSC2.ETP_Remarks_Part2;
                        }
                        else
                        {
                            objInsp.ETP_isInstalled_Insp = (objInsp.ETP_isInstalled == true) ? "Y" : "N";
                        }
                        if (objInsp.SCDetails.ApplicationTypeCode == 2 && objInsp.SCDetails.QuantumKLD_Total > 100)
                        {
                            if (objInsp.WaterAudit_KLD == null || objInsp.WaterAudit_KLY == null)
                            {
                                objInsp.WARIsSubmitted = (objDataSC3.WaterAudit_isConducted_Part3 == true) ? "Y" : "N";
                                objInsp.WAuditReportIsSubmitted = objDataSC3.WaterAudit_isConducted_Part3;
                                objInsp.WAuditAttachmentFileData = objDataSC3.WaterAudit_ReportFilePath_Part3;
                                objInsp.WaterAudit_ReductionPercentage = objDataSC3.WaterAudit_ReductionPercentage;
                                objInsp.WaterAudit_KLD = objDataSC3.WaterAudit_KLD;
                                objInsp.WaterAudit_KLY = objDataSC3.WaterAudit_KLY;
                                objInsp.WaterAudit_Remarks = objDataSC3.WaterAudit_Remarks_Part3;
                            }
                            else
                            {
                                objInsp.WARIsSubmitted = (objInsp.WAuditReportIsSubmitted == true) ? "Y" : "N";
                            }
                        }
                        else
                        {
                            objInsp.WARIsSubmitted = null;
                        }
                        if (objInsp.TreatedWaterIsUsed != null)
                        {
                            objInsp.TreatedWaterUse = (objInsp.TreatedWaterIsUsed == true) ? "Y" : "N";
                        }

                    }
                    objInsp.RaiseQuerySelfInspectionId = RaiseQuerySelfInspectionId;
                    return View(objInsp);
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting application details.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertOtherReports(Domain.Entities.PP.SelfCompliance.SelfInspection objData, string SaveDraft)
        {
            try
            {
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("WaterQualityReport", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                    if (objData.FLMeter_CalibrationCertFile != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_FLOW_METER_CALIBRATION_CERTIFICATE, objData.SCDetails.StateCode.ToString(), objData.FLMeter_CalibrationCertFile, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.FLMeter_CalibrationCertFilePath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error FLMeter_CalibrationCertFilePath :" + DataFU.Item2;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }
                    if (objData.ARRWH_ReportFilePath_Insp != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_ARRWH_REPORT_ATTACHMENT, objData.SCDetails.StateCode.ToString(), objData.ARRWH_ReportFilePath_Insp, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.ARRWH_ReportFilePath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error ARRWH_ReportFilePath_Insp :" + DataFU.Item2;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }
                    if (objData.ARRWH_PhotoFilePath_Insp != null)
                    {
                        var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.ARRWH_PhotoFilePath_Insp);
                        if (LatLongData.Item3 == 0)
                        {
                            TempData["Return_Error"] = " File Error ARRWH_PhotoFilePath_Insp :" + LatLongData.Item4;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                        else
                        {
                            var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_ARRWH_GEO_TAGGED_IMAGE, objData.SCDetails.StateCode.ToString(), objData.ARRWH_PhotoFilePath_Insp, appSettings);
                            if (DataFU.Item1 == 1)
                            {
                                objData.ARRWH_PhotoFilePath = DataFU.Item3;
                                objData.ARRWH_PhotoFile_Latitude = Convert.ToDecimal(LatLongData.Item1);
                                objData.ARRWH_PhotoFile_Longitude = Convert.ToDecimal(LatLongData.Item2);
                            }
                            else
                            {
                                TempData["Return_Error"] = " File Error ARRWH_PhotoFilePath_Insp :" + DataFU.Item2;
                                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                            }
                        }
                    }
                    if (objData.STP_PhotoFilePath_Insp != null)
                    {
                        var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.STP_PhotoFilePath_Insp);
                        if (LatLongData.Item3 == 0)
                        {
                            TempData["Return_Error"] = " File Error STP_PhotoFilePath_Insp :" + LatLongData.Item4;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                        else
                        {
                            var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_STP_GEO_TAGGED_IMAGE, objData.SCDetails.StateCode.ToString(), objData.STP_PhotoFilePath_Insp, appSettings);
                            if (DataFU.Item1 == 1)
                            {
                                objData.STP_PhotoFilePath = DataFU.Item3;
                                objData.STP_PhotoFile_Latitude = Convert.ToDecimal(LatLongData.Item1);
                                objData.STP_PhotoFile_Longitude = Convert.ToDecimal(LatLongData.Item2);
                            }
                            else
                            {
                                TempData["Return_Error"] = " File Error STP_PhotoFilePath_Insp :" + DataFU.Item2;
                                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                            }
                        }
                    }
                    if (objData.ETP_PhotoFilePath_Insp != null)
                    {
                        var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.ETP_PhotoFilePath_Insp);
                        if (LatLongData.Item3 == 0)
                        {
                            TempData["Return_Error"] = " File Error ETP_PhotoFilePath_Insp :" + LatLongData.Item4;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                        else
                        {
                            var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_ETP_GEO_TAGGED_IMAGE, objData.SCDetails.StateCode.ToString(), objData.ETP_PhotoFilePath_Insp, appSettings);
                            if (DataFU.Item1 == 1)
                            {
                                objData.ETP_PhotoFilePath = DataFU.Item3;
                                objData.ETP_Photo_Latitude = Convert.ToDecimal(LatLongData.Item1);
                                objData.ETP_Photo_Longitude = Convert.ToDecimal(LatLongData.Item2);
                            }
                            else
                            {
                                TempData["Return_Error"] = " File Error STP_PhotoFilePath_Insp :" + DataFU.Item2;
                                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                            }
                        }
                    }
                    if (objData.AttachmentFile != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_AUDIT_ATTACHMENT_DATA, objData.SCDetails.StateCode.ToString(), objData.AttachmentFile, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.WAuditAttachmentFileData = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error AttachmentFile :" + DataFU.Item2;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }
                    if (objData.OtherAttachmentFile != null)
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.INSP_WATER_AUDIT_OTHER_ATTACHMENT_DATA, objData.SCDetails.StateCode.ToString(), objData.OtherAttachmentFile, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.OtherAttachmentFileData = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = "Error OtherAttachmentFile :" + DataFU.Item2;
                            return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                        }
                    }
                    objData.CreatedBy = Convert.ToInt32(userID);
                    var rData = await _ppUnitOfWork.selfInspection.UpsertSelfInspection_WellMonitor(objData, "OTHER_REPORT");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (objData.RaiseQuerySelfInspectionId != null && objData.RaiseQuerySelfInspectionId != new Guid())
                        {
                            return RedirectToAction("QueryraisedAction", "ExRaisedQuery", new { Area = "External", ApplicationCode = objData.AppCode });
                        }
                        else
                        {
                            if (SaveDraft == "Next")
                            {
                                return RedirectToAction("ViewSelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), TypeD = "OnRunningPage" });
                                // return RedirectToAction("PenaltiesCalculation", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                            }
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), RaiseQuerySelfInspectionId = objData.RaiseQuerySelfInspectionId });
            }
        }
        public async Task<IActionResult> PenaltiesCalculation(string ACode)
        {
            try
            {
                long OldAppCode = 0;
                long NewApplicationCode = 0;
                string NocNumber = null;
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                await GetApplicationBasicDetails(ln_AppCode);
                var resultOldNew = await _unitOfWork.CommonRepository.GetOldAndNewApplicationCodeByAppCode(ln_AppCode);
                if (resultOldNew.Item4 == 1)
                {
                    OldAppCode = resultOldNew.Item1;
                    NewApplicationCode = resultOldNew.Item2;
                    NocNumber = resultOldNew.Item3;
                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    //ViewDataSample(Convert.ToInt32(userID));

                    GetWhetherWFMInstalled();
                    await GetWaterQualityType();
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                    var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, OldAppCode);
                    if (result.Item2 == 1)
                    {
                        objSCD = result.Item1.FirstOrDefault();
                    }
                    else
                    {
                        var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(userID, OldAppCode);
                        if (IData.Item2 == 1)
                        {
                            objSCD = IData.Item1.FirstOrDefault();
                        }
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objDataSC2 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(OldAppCode, "COMPLIANCE");
                    if (rData.Item2 == 1)
                    {
                        objDataSC2 = rData.Item1;
                    }
                    Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objDataSC3 = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3();
                    var rDataSC3 = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart3(OldAppCode);
                    if (rDataSC3.Item2 == 1)
                    {
                        objDataSC3 = rDataSC3.Item1;
                    }

                    Domain.Entities.PP.SelfCompliance.SelfInspection objInsp = new Domain.Entities.PP.SelfCompliance.SelfInspection();
                    var rInspData = await _ppUnitOfWork.selfInspection.GetSelfInspection(NewApplicationCode);
                    if (rInspData.Item2 == 1)
                    {
                        objInsp = rInspData.Item1;
                        objInsp.SelfCompliancePart2ID = objDataSC2.SelfCompliancePart2ID;
                        objInsp.SCDetails = objSCD;
                    }

                    // Penalties
                    var Penalties = await _ppUnitOfWork.selfInspection.PenaltiesOnInspectionForRenew(NewApplicationCode);
                    if (Penalties.Item2 == 1)
                    {
                        ViewBag.PenaltiesData = Penalties.Item1;
                    }
                    ViewBag.Is1_Or_2_RenewalNoCap = Penalties.Item4;
                    return View(objInsp);
                }
                else
                {
                    TempData["Return_Error"] = "Error while getting application details.";
                    return RedirectToAction("PenaltiesCalculation", "SelfInspection", new { Area = "External", ACode = ACode });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PenaltiesCalculation", "SelfInspection", new { Area = "External", ACode = ACode });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpsertOnPenalties(Domain.Entities.PP.SelfCompliance.SelfInspection objData, string SaveDraft)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                //ViewDataSample(Convert.ToInt32(userID));
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("ViewSelfInspection", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), TypeD = "OnRunningPage" });
                    // return RedirectToAction("OtherReports", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    objData.CreatedBy = Convert.ToInt32(userID);
                    var rData1 = await _ppUnitOfWork.selfInspection.UpsertSelfInspection_WellMonitor(objData, "FINAL_SUBMIT");
                    if (rData1.Item1 == 1)
                    {
                        var AppDataByAppCode = await _ppUnitOfWork.selfInspection.SP_IN_GetEMailAndSMSData(objData.AppCode);

                        if (IsSMSFired)
                        {
                            objEmailBodyContant.ApplicationCode = objData.AppCode;
                            objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                            objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                            objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                            objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                            objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                            objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                            objEmailBodyContant.QueryEvent = enumQueryEvent.SelfInspectionDone;
                            //objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                            await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                            await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);

                            if (AppDataByAppCode.Item1.ApplicationPurposeCode == 2 && AppDataByAppCode.Item1.RefNOCNumber != null && AppDataByAppCode.Item1.RefNOCNumber != "")
                            {
                                objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationForwardedForPendingChargesVerification;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                            }
                        }

                        TempData["Return_Success"] = rData1.Item2;
                        return RedirectToAction("Index", "ProfileDashboard", new { area = "" });
                    }
                    else
                    {
                        TempData["Return_Error"] = rData1.Item2;
                        return RedirectToAction("PenaltiesCalculation", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PenaltiesCalculation", "SelfInspection", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
            }
        }


        #endregion
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDF(IFormFile FileName)
        {
            try
            {
                if (FileName != null)
                {
                    bool IsPdfFile = Models.CheckFile.IsPdfFile(FileName.FileName, FileName);
                    if (IsPdfFile)
                    {
                        return Json(new { result = "true", messsageD = "Pdf file is Okay" });
                    }
                    else
                    {
                        return Json(new { result = "false", messsageD = "Pdf file is not valid" });
                    }
                }
                return Json(new { result = "false", messsageD = "Pdf file is not valid" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedGeoTaggedPhoto(IFormFile FileName)
        {
            try
            {
                if (FileName != null)
                {
                    var IsGeoTaggedFile = await Models.CheckFile.GetLatLongOfImage(FileName);
                    if (IsGeoTaggedFile.Item3 == 1)
                    {
                        return Json(new { result = "true", messsageD = IsGeoTaggedFile.Item4 });
                    }
                    else
                    {
                        return Json(new { result = "false", messsageD = IsGeoTaggedFile.Item4 });
                    }
                }
                return Json(new { result = "false", messsageD = "File is not valid for Geo-Tagged Image" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckExcelOrCsv(IFormFile FileName)
        {
            try
            {
                if (FileName != null)
                {
                    bool IsPdfFile = Models.CheckFile.IsExcelOrCSVFile(FileName.FileName, FileName);
                    if (IsPdfFile)
                    {
                        return Json(new { result = "true", messsageD = "file is Okay" });
                    }
                    else
                    {
                        return Json(new { result = "false", messsageD = "File is not valid for Excel Or Csv" });
                    }
                }
                return Json(new { result = "false", messsageD = "File is not valid for Excel Or Csv" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }
        public void GetPiezometerList()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Int_Value=1},
                    new Domain.Entities.Common.CommonChar { Name = "NO",Int_Value=2},
                    new Domain.Entities.Common.CommonChar { Name = "Not Applicable as per NOC",Int_Value=3}
                };
            ViewBag.PiezometerDropdown = CommonChar;
        }
        public void GetTelemetryList()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Int_Value=1},
                    new Domain.Entities.Common.CommonChar { Name = "NO",Int_Value=2},
                };
            ViewBag.TelemetryDropdown = CommonChar;
        }
        public void GetWhetherWFMInstalled()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "Y",B_Value=true},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "N",B_Value=false}
                };
            ViewBag.WhetherWFMInstalledData = CommonChar;
        }
        public async Task<ActionResult> GetMonitoringStructureType()
        {
            var data = await _unitOfWork.CommonRepository.GetMonitoringStructureType();
            if (data.Item2 == 1)
            {
                data.Item1.Add(new Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType { MonitoringStructureTypeID = -1, MonitoringStructureTypeName = "-Select-" });
            }
            ViewBag.MonitoringStructureType = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetMonitoringType()
        {
            var data = await _unitOfWork.CommonRepository.GetMonitoringType();
            if (data.Item2 == 1)
            {
                data.Item1.Add(new Domain.Entities.Common.SelfCompliance.M_MonitoringType { MonitoringTypeID = -1, MonitoringTypeName = "-Select-" });
            }
            ViewBag.MonitoringType = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetWaterQualityType()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "Fresh", Value = "Fresh"},
                    new Domain.Entities.Common.CommonChar { Name = "Saline", Value = "Saline"}
                };
            ViewBag.WaterQualityType = CommonChar;
            return Json(CommonChar);
        }
        public async Task<ActionResult> GetAquiferType()
        {
            var data = await _unitOfWork.CommonRepository.GetAquiferType();
            ViewBag.AllAquiferType = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetPrincipalAquifer()
        {
            var data = await _unitOfWork.CommonRepository.GetPrincipalAquifer();
            ViewBag.AllPrincipalAquifer = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetMajorAquifer()
        {
            var data = await _unitOfWork.CommonRepository.GetMajorAquifer();
            ViewBag.AllMajorAquifer = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetAllLiftingDevice()
        {
            var data = await _unitOfWork.CommonRepository.GetAllLiftingDevice();
            ViewBag.AllLiftingDevice = data;
            return Json(data);
        }
        public async Task<ActionResult> GetAllTypeOfAbstractionStructure()
        {
            var data = await _unitOfWork.CommonRepository.GetAllTypeOfAbstractionStructure();
            ViewBag.AllTypeOfAbstractionStructure = data;
            return Json(data);
        }
        public async Task<ActionResult> GetSelfCompWFMOutletType()
        {
            var data = await _unitOfWork.CommonRepository.GetSelfCompWFMOutletType();
            ViewBag.SelfCompWFMOutletType = data.Item1;
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetStructureStatus()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "EXISTING", Value = "EXISTING"},
                    new Domain.Entities.Common.CommonChar { Name = "PROPOSED", Value = "PROPOSED"}
                };
            ViewBag.StructureStatusData = CommonChar;
            return Json(CommonChar);
        }
        public async Task<ActionResult> GetAllGetWorkFlowMeterDetails(Guid SelfComplianceID, long AppCode)
        {
            var data = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), AppCode, "INSPECTION");
            ViewBag.AllGetWorkFlowMeterDetails = data.Item1;
            return Json(data.Item1);
        }


        //[HttpPost]
        //public async Task<IActionResult> GetWorkFlowMeterDetailByID(Guid SelfComplianceID, Guid WFMID, long AppCode)
        //{
        //    WorkFlowMeterDetails objWFM = new WorkFlowMeterDetails();
        //    var rData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(WFMID, AppCode, "INSPECTION");
        //    if (rData.Item2 == 1)
        //    {
        //        objWFM.MeterID = rData.Item1[0].MeterID;
        //        objWFM.TypeOfAbstStructDesc = rData.Item1[0].TypeOfAbstStructDesc;
        //        objWFM.LiftingDeviceDesc = rData.Item1[0].LiftingDeviceDesc;
        //        objWFM.AquiferType = rData.Item1[0].AquiferType;
        //        objWFM.PrincipalAquifer = rData.Item1[0].PrincipalAquifer;
        //        objWFM.MajorAquifer = rData.Item1[0].MajorAquifer;
        //        objWFM.DrillingAgencyDetails = rData.Item1[0].DrillingAgencyDetails;
        //        objWFM.DataLoggerID = rData.Item1[0].DataLoggerID;
        //        objWFM.WFMInstallationDate = rData.Item1[0].WFMInstallationDate;
        //        objWFM.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(rData.Item1[0].GeoTaggedPhotoPath);
        //        objWFM.Remarks = rData.Item1[0].Remarks;
        //    }
        //    return Json(objWFM);
        //}

        public async Task<IActionResult> ViewSelfInspection(Guid SelfComplianceID, string ACode, string TypeD)
        {
            List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
            try
            {
                ViewData["EligibleForNexAndPreviousButton"] = (TypeD == "OnRunningPage") ? "YES" : "NO";
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var data = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(SelfComplianceID, ln_AppCode);
                if (data.Item1.SCDetails.TelemetryVendorDetail != null && data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath!=null)
                {
                    data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath = Models.CheckFile.Encrypt(data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath);
                }
                ViewData["SelfInspectionList"] = data.Item1;
                if (IsOpenExcessQuantumWDPage(data.Item1.SCDetails.AreaTypeCatDesc, Convert.ToDecimal(data.Item1.SCDetails.QuantumKLY_Total), data.Item1.AnnualGWQuantumTotal))
                {

                    var withdrawalDetails = await _ppUnitOfWork.selfInspection.GetExcessQuantumWDByAppCodeDetailForInspection(ln_AppCode);
                    if (withdrawalDetails.Item2 == 1)
                    {
                        ViewBag.ExcessQuantumWD = withdrawalDetails.Item1;
                    }
                    else
                    {
                        TempData["Return_Error"] = withdrawalDetails.Item3;
                    }
                }
                if (data.Item1.ARRWH_PhotoFilePath != null)
                {
                    data.Item1.ARRWH_PhotoFilePath = Models.CheckFile.Encrypt(data.Item1.ARRWH_PhotoFilePath);
                }

                if (data.Item1.ARRWH_ReportFilePath != null)
                {
                    data.Item1.ARRWH_ReportFilePath = Models.CheckFile.Encrypt(data.Item1.ARRWH_ReportFilePath);
                }

                if (data.Item1.STP_PhotoFilePath != null)
                {
                    data.Item1.STP_PhotoFilePath = Models.CheckFile.Encrypt(data.Item1.STP_PhotoFilePath);
                }

                if (data.Item1.ETP_PhotoFilePath != null)
                {
                    data.Item1.ETP_PhotoFilePath = Models.CheckFile.Encrypt(data.Item1.ETP_PhotoFilePath);
                }

                if (data.Item1.OtherAttachmentFileData != null)
                {
                    data.Item1.OtherAttachmentFileData = Models.CheckFile.Encrypt(data.Item1.OtherAttachmentFileData);
                }

                if (data.Item1.WQAttacmentFilePath != null)
                {
                    data.Item1.WQAttacmentFilePath = Models.CheckFile.Encrypt(data.Item1.WQAttacmentFilePath);
                }

                if (data.Item1.FLMeter_CalibrationCertFilePath != null)
                {
                    data.Item1.FLMeter_CalibrationCertFilePath = Models.CheckFile.Encrypt(data.Item1.FLMeter_CalibrationCertFilePath);
                }

                if (data.Item1.WAuditAttachmentFileData != null)
                {
                    data.Item1.WAuditAttachmentFileData = Models.CheckFile.Encrypt(data.Item1.WAuditAttachmentFileData);
                }

                var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ln_AppCode);
                ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ln_AppCode, "INSPECTION");
                WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => { x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath); x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath); x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath); });
                ViewBag.workflowMeterData = WorkflowMeterData.Item1;
                var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "INSPECTION");

                GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
                var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "INSPECTION");

                if (PiezometerDetails.Item1.PZ_isConstructed != null)
                {
                    data.Item1.PZ_isConstructed_String = PiezometerDetails.Item1.PZ_isConstructed;
                    data.Item1.PZ_Remarks = PiezometerDetails.Item1.PZ_Remarks_Part2;
                }
                PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                PiezometerDetails.Item1.ListPZDetails.Where(x => x.DataAttachmentPath != null).ToList().ForEach(x => x.DataAttachmentPath = Models.CheckFile.Encrypt(x.DataAttachmentPath));
                PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
                ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListofData);
            }
        }
    }
}
