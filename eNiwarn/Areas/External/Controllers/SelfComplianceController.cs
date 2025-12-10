using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using eNiwarn.Domain.Entities.PP;
using System.Xml.Linq;
using Microsoft.Exchange.WebServices.Data;
using System;
using MetadataExtractor;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Reflection.Emit;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.External.Controllers
{
    public class SelfComplianceController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public SelfComplianceController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }

        public async Task<IActionResult> SelfCompliance()
        {
            List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>();
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), 0);
                if (rData.Item2 == 1)
                {
                    rData.Item1.ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.AppCode.ToString()));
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
        #region PART1 SELF_COMPLIANCE
        public async Task<IActionResult> SelfComplianceDetails(string ACode)
        {
            eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();

            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                GetWhetherWFMInstalled();
                GetPiezometerList();
                await GetSelfCompWFMOutletType();
                if (ln_AppCode != 0)
                {
                    var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), ln_AppCode);
                    if (rData.Item2 == 1)
                    {
                        objSCD = rData.Item1.FirstOrDefault();
                        var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(rData.Item1.FirstOrDefault().AppCode);
                        ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                        return View(objSCD);
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item3;
                        return View(objSCD);
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Data not found";
                    return View(objSCD);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objSCD);
            }
        }

        [HttpPost]

        public async Task<IActionResult> UpsertSelfCompliance(eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objData, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfCompliance(objData);
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    if (objData.WFMInstalled == false)
                    {
                        return RedirectToAction("SelfCompliance", "SelfCompliance", new { Area = "External" });
                    }
                    else
                    {
                        return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("SelfComplianceDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> WaterFlowMeterDetails(string ACode, Guid WFMId, string Mode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objWFM = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), ln_AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }

                await GetAquiferType();
                await GetPrincipalAquifer();
                await GetMajorAquifer();
                await GetAllLiftingDevice();
                await GetAllTypeOfAbstractionStructure();

                var rData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), objSCD.AppCode, "COMPLIANCE");
                if (rData.Item2 == 1)
                {
                    rData.Item1.ForEach(x => { x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath); x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath); x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.AppCode.ToString()); });
                    objWFM = (WFMId == new Guid()) ? new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails() : rData.Item1.Where(x => x.WFMID == WFMId).FirstOrDefault();

                    objWFM.SelfComplianceID = objSCD.SelfComplianceID;
                    objWFM.AppCode = objSCD.AppCode;
                    objWFM.WFMInstalledNos = objSCD.WFMInstalledNos;
                    objWFM.Mode = Mode;
                    objWFM.StateCode = objSCD.StateCode;
                    ViewBag.ListOfWorkFlowDetail = rData.Item1;
                    return View(objWFM);
                }
                else
                {
                    objWFM.SelfComplianceID = objSCD.SelfComplianceID;
                    objWFM.AppCode = objSCD.AppCode;
                    objWFM.Mode = Mode;
                    objWFM.WFMInstalledNos = objSCD.WFMInstalledNos;
                    objWFM.StateCode = objSCD.StateCode;
                    ViewBag.ListOfWorkFlowDetail = rData.Item1;
                    return View(objWFM);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objWFM);
            }

        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertWorkFlowMeterDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), objData.AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }

                objData.CreatedBy = Convert.ToInt32(userID);
                objData.IsFinalSubmit = false;
                objData.SelfInspectionID = new Guid();
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                if (SaveDraft == "DELETE")
                {
                    objData.IsDeleted = true;
                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "COMPLIANCE");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                else
                {
                    if (objData.GeoTaggedPhoto != null)
                    {
                        var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.GeoTaggedPhoto);
                        if (LatLongData.Item3 == 0)
                        {
                            TempData["Return_Error"] = LatLongData.Item4;
                            return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                        else
                        {
                            var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM1_WATER_FLOW_METER_GEO_TAGGED, objData.StateCode.ToString(), objData.GeoTaggedPhoto, appSettings);
                            if (DataFU.Item1 == 1)
                            {
                                objData.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                objData.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                objData.GeoTaggedPhotoPath = DataFU.Item3;
                            }
                            else
                            {
                                TempData["Return_Error"] = DataFU.Item2;
                                return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                        }
                    }
                    if (objData.DataFileExcel != null)
                    {
                        // Excel 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COMP_WATER_FLOW_METER_DATA_EXCEL, objData.StateCode.ToString(), objData.DataFileExcel, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.DataFileExcelPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Excel :" + DataFU.Item2;
                            return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                    if (objData.DataFilePdf != null)
                    {
                        // PDF 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COMP_WATER_FLOW_METER_DATA_PDF, objData.StateCode.ToString(), objData.DataFilePdf, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.DataFilePdfPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                            return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "COMPLIANCE");
                    if (rData.Item1 == 1)
                    {
                        TempData["Return_Success"] = rData.Item2;
                        if (SaveDraft == "Next")
                        {
                            return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                        else
                        {
                            Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objWFM = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();
                            var rWFData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), objSCD.AppCode, "COMPLIANCE");
                            ViewBag.ListOfWorkFlowDetail = rWFData.Item1;
                            return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
            }

        }



        public async Task<IActionResult> GoToNextPageFromWFM(long AppCode, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("SelfComplianceDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }
                if (SaveDraft == "Next")
                {
                    return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }
                else
                {
                    return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }


        public async Task<IActionResult> DeleteWorkFlowMeterDetails(Guid WFMId, long AppCode)
        {
            try
            {
                Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData = new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                objData.AppCode = AppCode;
                objData.IsDeleted = true;
                objData.WFMID = WFMId;
                objData.WFMInstallationDate = DateTime.Now;
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertWorkFlowMeterDetails(objData, "COMPLIANCE");
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return View();
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

        public async Task<IActionResult> GroundWaterAbstractionStructure(string ACode, Guid SCGWAbstractionID, string Mode)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objGWS = new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), ln_AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }


                await GetAllTypeOfAbstractionStructure();
                await GetStructureStatus();
                await GetAllGetWorkFlowMeterDetails(ln_AppCode);
                var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "COMPLIANCE");
                if (rData.Item2 == 1)
                {
                    rData.Item1.ToList().ForEach(x =>
                    {
                        x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                        x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.AppCode.ToString());
                        x.MeterID = (x.WFMID == new Guid() ? "NOT_INSTALLED" : x.MeterID);
                    });

                    objGWS = (SCGWAbstractionID == new Guid()) ? new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail() : rData.Item1.Where(x => x.GWAbstractionStructureID == SCGWAbstractionID).FirstOrDefault();

                    objGWS.SelfComplianceID = objSCD.SelfComplianceID;
                    objGWS.AppCode = objSCD.AppCode;
                    objGWS.Mode = Mode;
                    objGWS.StateCode = objSCD.StateCode;
                    objGWS.StructureCount = objSCD.StructureCount;
                    objGWS.GWAbstractionStructuresNos = objSCD.GWAbstractionStructuresNos;
                    objGWS.WFMOutletTypeCode = objSCD.WFMOutletTypeCode;
                    objGWS.TotalQuantum_Kld = objSCD.QuantumKLD_Total;
                    ViewBag.ListOfGWSData = rData.Item1;
                    return View(objGWS);
                }
                else
                {

                    objGWS.SelfComplianceID = objSCD.SelfComplianceID;
                    objGWS.AppCode = objSCD.AppCode;
                    objGWS.Mode = Mode;
                    objGWS.StateCode = objSCD.StateCode;
                    objGWS.StructureCount = objSCD.StructureCount;
                    objGWS.GWAbstractionStructuresNos = objSCD.GWAbstractionStructuresNos;
                    objGWS.WFMOutletTypeCode = objSCD.WFMOutletTypeCode;
                    objGWS.TotalQuantum_Kld = objSCD.QuantumKLD_Total;
                    ViewBag.ListOfGWSData = rData.Item1;
                    return View(objGWS);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objGWS);
            }
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertSelfGWAbstractionStructDetail(eNiwarn.Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                if (objData.FileName != null)
                {
                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.FileName);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = LatLongData.Item4;
                        return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM1_GROUND_WATER_ABSTRACTION_GEO_TAGGED, objData.StateCode.ToString(), objData.FileName, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.Latitute = Convert.ToDecimal(LatLongData.Item1);
                            objData.Longitute = Convert.ToDecimal(LatLongData.Item2);
                            objData.PhotoPath = DataFU.Item3;
                            objData.CreatedBy = Convert.ToInt32(userID);
                            objData.IsFinalSubmit = false;
                            var rResult = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfGWAbstractionStructDetail(objData, "COMPLIANCE");
                            if (rResult.Item1 == 1)
                            {
                                TempData["Return_Success"] = rResult.Item2;
                                return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                TempData["Return_Error"] = rResult.Item2;
                                return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = DataFU.Item2;
                            return View();
                        }
                    }
                }
                else
                {
                    TempData["Return_Error"] = "Please attach image first";
                    return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });

                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        public async Task<IActionResult> DeleteGroundWaterAbstractionStructure(Guid SCGWAbstractionID, long AppCode)
        {
            try
            {
                Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData = new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail();
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                objData.CreatedBy = Convert.ToInt32(userID);
                objData.AppCode = AppCode;
                objData.IsDeleted = true;
                objData.GWAbstractionStructureID = SCGWAbstractionID;
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfGWAbstractionStructDetail(objData, "COMPLIANCE");
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return View();
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }
        public async Task<IActionResult> GoToNextPageFromGWS(long AppCode, string SaveDraft)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), AppCode);
                if (rData.Item2 == 1)
                {
                    objSCD = rData.Item1.FirstOrDefault();
                }
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("WaterFlowMeterDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }
                if (SaveDraft == "Next")
                {
                    if (objSCD.QuantumKLD_Total > 10)
                    {
                        return RedirectToAction("TelemetryVendorDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                    }
                    else
                    {
                        return RedirectToAction("TelemetryVendorDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                    }
                }
                else
                {
                    return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(AppCode.ToString()) });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }
        public async Task<IActionResult> TelemetryVendorDetails(string ACode)
        {
            Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail OBJVD = new Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail();
            try
            {
                GetTelemetryList();
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), ln_AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                }

                GetWhetherWFMInstalled();
                var rData = await _ppUnitOfWork.selfComplianceDetail.GetTelemetryVendorDetails(ln_AppCode, "COMPLIANCE");
                rData.Item1.Where(x => x.TelFilePdfPath != null).ToList().ForEach(x => x.TelFilePdfPath = Models.CheckFile.Encrypt(x.TelFilePdfPath));

                if (rData.Item2 == 1)
                {
                    if (rData.Item1.Count > 0)
                    {
                        OBJVD = rData.Item1.FirstOrDefault();
                    }
                    OBJVD.SelfComplianceID = objSCD.SelfComplianceID;
                    OBJVD.AppCode = objSCD.AppCode;
                }
                else
                {
                    OBJVD.SelfComplianceID = objSCD.SelfComplianceID;
                    OBJVD.AppCode = objSCD.AppCode;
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
                string Query = "STAGE_TELEMETRY";
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("GroundWaterAbstractionStructure", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    if (SaveDraft == "Final")
                    {
                        Query = "FINAL_SUBMIT";
                        objData.FinalSubmit = true;
                    }

                    var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                    objData.CreatedBy = Convert.ToInt32(userID);
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    if (objData.TelFilePdf != null)
                    {
                        // PDF 
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.COMP_TEL_DATA_PDF, objData.StateCode.ToString(), objData.TelFilePdf, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.TelFilePdfPath = DataFU.Item3;
                        }
                        else
                        {
                            TempData["Return_Error"] = " File Error in  Data File Pdf :" + DataFU.Item2;
                            return RedirectToAction("TelemetryVendorDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }

                    var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertTelemetryDetails(objData, Query);
                    if (rData.Item1 == 1)
                    {
                        if (objData.FinalSubmit == false)
                        {
                            TempData["IsSubmitedForFinal"] = "YES";
                            TempData["Return_Success"] = rData.Item2;
                            return RedirectToAction("TelemetryVendorDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                        else
                        {
                            TempData["Return_Success"] = rData.Item2;
                            return RedirectToAction("SelfCompliance", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = rData.Item2;
                        return RedirectToAction("TelemetryVendorDetails", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        #endregion

        #region PART2 SELF_COMPLIANCE 
        public async Task<IActionResult> SelfComplianceDetailPart2(string ACode)
        {
            Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objData = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(Convert.ToInt32(userID), ln_AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                    ViewBag.SelfComplianceDetail = objSCD;
                }

                GetPiezometerList();
                GetWhetherWFMInstalled();
                await GetMonitoringType();
                await GetMonitoringStructureType();
                await GetWaterQualityType();
                var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "COMPLIANCE");
                if (rData.Item2 == 1)
                {
                    rData.Item1.ApplicationTypeCode = objSCD.ApplicationTypeCode;
                    rData.Item1.ApplicationTypeName = objSCD.ApplicationTypeName;
                    rData.Item1.SelfComplianceID = objSCD.SelfComplianceID;
                    rData.Item1.StateCode = objSCD.StateCode;
                    return View(rData.Item1);
                }
                else
                {
                    objData.ApplicationTypeCode = objSCD.ApplicationTypeCode;
                    objData.ApplicationTypeName = objSCD.ApplicationTypeName;
                    objData.SelfComplianceID = objSCD.SelfComplianceID;
                    objData.AppCode = objSCD.AppCode;
                    objData.StateCode = objSCD.StateCode;
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(objData);
            }

        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertSelfCompliancePart2(eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objData)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                objData.ListPZDetails = new List<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>();
                objData.ListKWDetail = new List<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>();
                objData.ListPZDetails = JsonConvert.DeserializeObject<List<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>>(objData.PZDetails);
                objData.ListPZDetails.ForEach(x => { x.PhotoPathFile = Request.Form.Files.GetFile("PhotoPathFile[" + x.Row_No + "]"); x.AppCode = objData.AppCode; x.DwlrIsInstalled = (x.DwlrIsInstalled_String == "Y" ? true : false); });

                objData.ListKWDetail = JsonConvert.DeserializeObject<List<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>>(objData.KWDetails);
                objData.ListKWDetail.ForEach(x => { x.PhotoPathFileKW = Request.Form.Files.GetFile("PhotoPathFileKW[" + x.Row_No + "]"); x.AppCode = objData.AppCode; });

                if (objData.PZ_NoOfStructures_Part2 != objData.ListPZDetails.Count)
                {
                    TempData["Return_Error"] = "List of Piezometer Must be equal to No of Piezometer Number";
                    return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                if (objData.AddlKeyWell_NoOfStructures_Part2 != objData.ListKWDetail.Count)
                {
                    TempData["Return_Error"] = "List of key Well Must be equal to No of key Well Number";
                    return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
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
                                return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_PIEZOMETER_GEO_TAGGED + "_" + objD.Row_No + "_" + objD.AppCode, objData.StateCode.ToString(), objD.PhotoPathFile, appSettings);
                                if (DataFU.Item1 == 1)
                                {
                                    objD.PhotoPath = DataFU.Item3;
                                    objD.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                    objD.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                }
                                else
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Piezometer:" + DataFU.Item2;
                                    return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                                }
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
                                return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                            }
                            else
                            {
                                var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_ADDITIONAL_KEY_WELL_GEO_TAGGED + "_" + objD.Row_No + "_" + objD.AppCode, objData.StateCode.ToString(), objD.PhotoPathFileKW, appSettings); //await UploadFileInDirectory(objData);
                                if (DataFU.Item1 == 1)
                                {
                                    objD.PhotoPath = DataFU.Item3;
                                    objD.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                    objD.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                }
                                else
                                {
                                    TempData["Return_Error"] = objD.Row_No + " File Error Additional Key Well :" + DataFU.Item2;
                                    return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                                }
                            }
                        }
                    }
                }
                if (objData.WQAttacmentFile != null)
                {
                    // PDF 
                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_WATER_QUALITY_REPORT_PDF, objData.StateCode.ToString(), objData.WQAttacmentFile, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.WQAttacmentFilePath = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Water Quality Attacment File :" + DataFU.Item2;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }

                }
                if (objData.FLMeter_CalibrationCertFile != null)
                {
                    // PDF 
                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_FLOW_METER_CALIBRATION_CERTIFICATE, objData.StateCode.ToString(), objData.FLMeter_CalibrationCertFile, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.FLMeter_CalibrationCertFilePath_Part2 = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  FLMeter Calibration Cert Attacment File :" + DataFU.Item2;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                if (objData.ARRWH_ReportFilePath != null)
                {
                    // PDF 
                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_ARTIFICIAL_RECHARGE_CONVSERVATION_REPORT_ATT, objData.StateCode.ToString(), objData.ARRWH_ReportFilePath, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.ARRWH_ReportFilePath_Part2 = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  ARRWH Report Attacment File :" + DataFU.Item2;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                if (objData.ARRWH_PhotoFilePath != null)
                {
                    // Geo Tagged Photo 
                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.ARRWH_PhotoFilePath);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = " ARRWH Photo File :" + LatLongData.Item4;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_ARTIFICIAL_RECHARGE_CONVSERVATION_GEO_TAGGED, objData.StateCode.ToString(), objData.ARRWH_PhotoFilePath, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.ARRWH_PhotoFilePath_Part2 = DataFU.Item3;
                            objData.ARRWH_PhotoFile_Latitude = Convert.ToDecimal(LatLongData.Item1);
                            objData.ARRWH_PhotoFile_Longitude = Convert.ToDecimal(LatLongData.Item2);
                        }
                        else
                        {
                            TempData["Return_Error"] = "ARRWH Photo File :" + DataFU.Item2;
                            return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }

                }
                if (objData.STP_PhotoFilePath != null)
                {
                    // Geo Tagged Photo 
                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.STP_PhotoFilePath);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = " STP Photo File :" + LatLongData.Item4;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_SEWAGE_TREATMENT_GEO_TAGGED, objData.StateCode.ToString(), objData.STP_PhotoFilePath, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.STP_PhotoFilePath_Part2 = DataFU.Item3;
                            objData.STP_PhotoFile_Latitude = Convert.ToDecimal(LatLongData.Item1);
                            objData.STP_PhotoFile_Longitude = Convert.ToDecimal(LatLongData.Item2);
                        }
                        else
                        {
                            TempData["Return_Error"] = "STP Photo File :" + DataFU.Item2;
                            return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                }
                if (objData.ETP_PhotoFilePath != null)
                {
                    // Geo Tagged Photo 
                    var LatLongData = await Models.CheckFile.GetLatLongOfImage(objData.ETP_PhotoFilePath);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = " ETP Photo File :" + LatLongData.Item4;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                    else
                    {
                        var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_EFFLUENT_TREATMENT_GEO_TAGGED, objData.StateCode.ToString(), objData.ETP_PhotoFilePath, appSettings);
                        if (DataFU.Item1 == 1)
                        {
                            objData.ETP_PhotoFilePath_Part2 = DataFU.Item3;
                            objData.ETP_Photo_Latitude = Convert.ToDecimal(LatLongData.Item1);
                            objData.ETP_Photo_Longitude = Convert.ToDecimal(LatLongData.Item2);
                        }
                        else
                        {
                            TempData["Return_Error"] = "ETP Photo File :" + DataFU.Item2;
                            return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                        }
                    }
                }
                if (objData.AnyOtherAttachmentFilePath != null)
                {
                    // PDF
                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM2_OTHER_ATTCHMENT, objData.StateCode.ToString(), objData.AnyOtherAttachmentFilePath, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.AnyOtherAttachmentFilePath_Part2 = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Any Other Attachment File :" + DataFU.Item2;
                        return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                    }
                }
                objData.CreatedBy = Convert.ToInt32(userID);
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfComplianceDetailPart2(objData, "COMPLIANCE");
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("SelfCompliance", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SelfComplianceDetailPart2", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
            }

        }

        public async Task<IActionResult> SelfComplianceDetailPart3(string ACode)
        {
            Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objData = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));

                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objSCD = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();
                var result = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetail(userID, ln_AppCode);
                if (result.Item2 == 1)
                {
                    objSCD = result.Item1.FirstOrDefault();
                    ViewBag.SelfComplianceDetail = objSCD;
                }

                GetWhetherWFMInstalled();

                var rData = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart3(ln_AppCode);
                if (rData.Item2 == 1)
                {
                    objData.SelfComplianceID = objSCD.SelfComplianceID;
                    rData.Item1.StateCode = objSCD.StateCode;
                    return View(rData.Item1);
                }
                else
                {
                    objData.SelfComplianceID = objSCD.SelfComplianceID;
                    objData.AppCode = objSCD.AppCode;
                    objData.StateCode = objSCD.StateCode;
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return View(objData);
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpsertSelfComplianceDetailPart3(eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objData)
        {
            try
            {
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                if (objData.WaterAudit_ReportFilePath != null && objData.WaterAudit_ReportFilePath.Length > 0)
                {
                    // PDF
                    var DataFU = await Models.CheckFile.UploadFileForSelfCompliance(objData.AppCode.ToString(), objData.SelfComplianceID.ToString(), Models.FilePrefixName.SELF_COM3_ATTCHMENT, objData.StateCode.ToString(), objData.WaterAudit_ReportFilePath, appSettings);
                    if (DataFU.Item1 == 1)
                    {
                        objData.WaterAudit_ReportFilePath_Part3 = DataFU.Item3;
                    }
                    else
                    {
                        TempData["Return_Error"] = " File Error in  Any Other Attachment File :" + DataFU.Item2;
                        return RedirectToAction("SelfComplianceDetailPart3", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), Models = objData });
                    }
                }
                objData.CreatedBy = Convert.ToInt32(userID);
                var rData = await _ppUnitOfWork.selfComplianceDetail.UpsertSelfComplianceDetailPart3(objData);
                if (rData.Item1 == 1)
                {
                    TempData["Return_Success"] = rData.Item2;
                    return RedirectToAction("SelfCompliance", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()) });
                }
                else
                {
                    TempData["Return_Error"] = rData.Item2;
                    return RedirectToAction("SelfComplianceDetailPart3", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), Models = objData });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "EXCEPTION :" + ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SelfComplianceDetailPart3", "SelfCompliance", new { Area = "External", ACode = _unitOfWork.customIDataProtection.Decode(objData.AppCode.ToString()), Models = objData });
            }
        }

        #endregion

        public async Task<IActionResult> ViewSelfCompliance(Guid SelfComplianceID, string ACode)
        {
            List<SelfComplianceDetail> ListofData = new List<SelfComplianceDetail>();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
                var data = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceSummary(SelfComplianceID, ln_AppCode);
                data.Item1.SelfComplianceDetailPart2.ARRWH_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ARRWH_PhotoFilePath_Part2);
                data.Item1.SelfComplianceDetailPart2.ARRWH_ReportFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ARRWH_ReportFilePath_Part2);
                data.Item1.SelfComplianceDetailPart2.STP_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.STP_PhotoFilePath_Part2);
                data.Item1.SelfComplianceDetailPart2.ETP_PhotoFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.ETP_PhotoFilePath_Part2);
                data.Item1.SelfComplianceDetailPart2.AnyOtherAttachmentFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.AnyOtherAttachmentFilePath_Part2);
                data.Item1.SelfComplianceDetailPart2.WQAttacmentFilePath = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.WQAttacmentFilePath);
                data.Item1.SelfComplianceDetailPart2.FLMeter_CalibrationCertFilePath_Part2 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart2.FLMeter_CalibrationCertFilePath_Part2);
                if (data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3 != null)
                {
                    data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3 = Models.CheckFile.Encrypt(data.Item1.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3);
                }
                if (data.Item1.TelemetryVendorDetail != null && data.Item1.TelemetryVendorDetail.TelFilePdfPath!=null)
                {
                    data.Item1.TelemetryVendorDetail.TelFilePdfPath = Models.CheckFile.Encrypt(data.Item1.TelemetryVendorDetail.TelFilePdfPath);
                }
                ViewData["SelfComplianceList"] = data.Item1;
                var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ln_AppCode);
                ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ln_AppCode, "COMPLIANCE");

                WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => { x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath); x.DataFilePdfPath = Models.CheckFile.Encrypt(x.DataFilePdfPath); x.DataFileExcelPath = Models.CheckFile.Encrypt(x.DataFileExcelPath); });
                ViewBag.workflowMeterData = WorkflowMeterData.Item1;
                var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "COMPLIANCE");
                GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
                var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "COMPLIANCE");
                if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
                {
                    data.Item1.SelfComplianceDetailPart2.PZ_isConstructed = PiezometerDetails.Item1.PZ_isConstructed;
                    data.Item1.SelfComplianceDetailPart2.PZ_Remarks_Part2 = PiezometerDetails.Item1.PZ_Remarks_Part2;
                }
                if (PiezometerDetails.Item1 != null)
                {
                    PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                    PiezometerDetails.Item1.ListKWDetail.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                    ViewBag.piezometerdetails = PiezometerDetails.Item1.ListPZDetails;
                    ViewBag.keywelldetails = PiezometerDetails.Item1.ListKWDetail;
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListofData);
            }
        }

        public IActionResult ViewFile(string fileName)
        {
            try
            {
                string decryptedFileName = Models.CheckFile.Decrypt(fileName);
                // Assuming decryptedFileName is the correct file path after decryption
                if (System.IO.File.Exists(decryptedFileName))
                {
                    string contentType;
                    string extension = Path.GetExtension(decryptedFileName).ToLower();

                    switch (extension)
                    {
                        case ".pdf":
                            contentType = "application/pdf";
                            break;
                        case ".jpg":
                        case ".jpeg":
                            contentType = "image/jpeg";
                            break;
                        case ".png":
                            contentType = "image/png";
                            break;
                        case ".gif":
                            contentType = "image/gif";
                            break;
                        case ".xls":
                            contentType = "application/vnd.ms-excel";
                            break;
                        case ".xlsx":
                            contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            break;
                        case ".csv":
                            contentType = "text/csv";
                            break;
                        default:
                            // If the extension is not recognized, return UnsupportedMediaType
                            return new UnsupportedMediaTypeResult();
                    }

                    return PhysicalFile(decryptedFileName, contentType);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception)
            {
                return NotFound();
            }
        }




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
        public async Task<ActionResult> GetSelfCompWFMOutletType()
        {
            var data = await _unitOfWork.CommonRepository.GetSelfCompWFMOutletType();
            ViewBag.SelfCompWFMOutletType = data.Item1;
            return Json(data.Item1);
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
        public async Task<ActionResult> GetAllGetWorkFlowMeterDetails(long AppCode)
        {
            var data = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), AppCode, "COMPLIANCE");
            ViewBag.AllGetWorkFlowMeterDetails = data.Item1;
            return Json(data.Item1);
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

        //public void ViewDataSample(int id)
        //{
        //    Users vMUsers = new Users();
        //    vMUsers = _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(id));
        //    ViewData["UserData"] = new Users
        //    {
        //        UserID = vMUsers.UserID,
        //        CompanyName = vMUsers.CompanyName,
        //        Email = vMUsers.Email,
        //        Mobile = vMUsers.Mobile,
        //        PANCardNo = vMUsers.PANCardNo,
        //        FirstName = vMUsers.FirstName,
        //        LastName = vMUsers.LastName,
        //        LastLogin = vMUsers.LastLogin,
        //        isActive = vMUsers.isActive

        //    };
        //}


    }
}
