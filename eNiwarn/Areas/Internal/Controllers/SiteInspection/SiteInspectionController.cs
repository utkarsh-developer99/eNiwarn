using eNiwarn.Controllers;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.CommonEnum;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.SiteInspection;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.Internal.SiteInspection;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.CodeAnalysis;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Controller;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace eNiwarn.Areas.Internal.Controllers.SiteInspection
{
    public class SiteInspectionController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;

        public SiteInspectionController(IUnitOfinternal @internal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {
            _internal = @internal;
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
            _configuration = configuration;
        }

        public async Task<IActionResult> SiteInspectionIndex()
        {
            string typeForAction = "HOD";
            List<SiteinspecAvailableRebateDetails> listAppBasicDetail = new List<SiteinspecAvailableRebateDetails>();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                await GetRebateActionType("EO", Convert.ToInt64(UserId));
                var Data = await _internal.siteInspection.GetListNOCForSiteInspection(UserId, typeForAction);

                Data.Item1.Where(x => x.SelfComplianceNOCAPFolderPath != null).ToList().ForEach(x => x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath));

                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ObjCount.Inbox = Data.Item1.Where(a => a.ActionId == 1 || a.ActionId == 3 || a.ActionId == 5).Count();
                ObjCount.OutBox = Data.Item1.Where(a => a.ActionId == 2 || a.ActionId == 4 || a.ActionId == 6).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;

                ViewBag.TypeOfAction = typeForAction;
                Data.Item1.ToList().ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.ApplicationCode.ToString()));

                listAppBasicDetail = Data.Item1.ToList();
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> SiteInspectionEOIndex()
        {
            List<SiteinspecAvailableRebateDetails> listAppBasicDetail = new List<SiteinspecAvailableRebateDetails>();
            try
            {
                string typeForAction = "EO";
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var Data = await _internal.siteInspection.GetListNOCForSiteInspection(UserId, typeForAction);
                Data.Item1.Where(x => x.SelfComplianceNOCAPFolderPath != null).ToList().ForEach(x => x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath));

                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ObjCount.Inbox = Data.Item1.Where(a => a.ActionId == 2).Count();
                ObjCount.OutBox = Data.Item1.Where(a => a.ActionId == 1 || a.ActionId == 3 || a.ActionId == 4 || a.ActionId == 5 || a.ActionId == 6).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;

                Data.Item1.ToList().ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.ApplicationCode.ToString()));

                listAppBasicDetail = Data.Item1.ToList();
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> RebateActionSiteInpection(long appCode)
        {
            var obj_sute_PZ = new SiteinspecAvailableRebateDetails();
            try
            {
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objDetail = new SelfComplianceDetail();
                var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(0, appCode);
                if (IData.Item2 == 1)
                {
                    objDetail = IData.Item1.FirstOrDefault();
                    ViewBag.SelfInspectionDetail = objDetail;
                }

                string _hod = "HOD";

                GetSelectYesAndNoRecommendedRenewal();
                var Data = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(appCode);
                if (Data.Item2 == 1)
                {
                    await GetRebateActionType(_hod, Convert.ToInt64(Data.Item1.EO_UserId));
                    await GetEOActionType(appCode, Convert.ToInt64(Data.Item1.EO_UserId));
                    Data.Item1.UserId = Data.Item1.EO_UserId;
                    return View(Data.Item1);
                }
                return View(obj_sute_PZ);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInspectionIndex");
            }
        }
        [HttpGet]
        public async Task<IActionResult> RejectByEOSiteInpection(long appCode)
        {
            var obj_sute_PZ = new SiteinspecAvailableRebateDetails();
            try
            {
                Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objDetail = new SelfComplianceDetail();
                var IData = await _ppUnitOfWork.selfInspection.GetApplicationDetailForInspection(0, appCode);
                if (IData.Item2 == 1)
                {
                    objDetail = IData.Item1.FirstOrDefault();
                    ViewBag.RejectByEOSiteDetail = objDetail;
                }
                GetSelectYesAndNoIsStructureMaintained();
                var Data = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(appCode);
                if (Data.Item2 == 1)
                {
                    return View(Data.Item1);
                }
                return View(obj_sute_PZ);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInspectionIndex");
            }
        }
        [HttpPost]
        public async Task<IActionResult> RejectByEOSiteInpection(long ApplicationCode, string EO_Remarks, string ActionDetail)
        {
            var obj_sute_PZ = new SiteinspecAvailableRebateDetails();
            try
            {
                try
                {
                    long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                    var Data = await _internal.siteInspection.RejectSiteInspectionByEO(UserId, 5, ApplicationCode, EO_Remarks);
                    TempData["Return_Success"] = Data.Item2;
                    return RedirectToAction("SiteInspectionEOIndex");
                }
                catch (Exception ex)
                {
                    TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                    return RedirectToAction("SiteInspectionEOIndex");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInspectionIndex");
            }
        }
        [HttpPost]
        public async Task<IActionResult> RebateActionSiteInpection(SiteinspecAvailableRebateDetails siteinspecAvailableRebate)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();

            var obj_sute_PZ = new SiteinspecAvailableRebateDetails();
            string SessionInternalUser = HttpContext.Session.GetString("SessionInternalUser");
            try
            {
                if (siteinspecAvailableRebate.ApplicationCode != 0)
                {
                    var dataSubmit = await _internal.siteInspection.submitForRebateSiteInspection(siteinspecAvailableRebate);
                    if (dataSubmit.Item1 == 1)
                    {
                        if (siteinspecAvailableRebate.ActionId == (int)CommonEnum.enumrebateActionStatus.ForwardOrReturnToEO)
                        {
                            var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(siteinspecAvailableRebate.ApplicationCode);
                            //  var allUserDetails = JsonConvert.DeserializeObject<Users_Internal>(SessionInternalUser);

                            if (IsSMSFired)
                            {
                                objEmailBodyContant.ApplicationCode = siteinspecAvailableRebate.ApplicationCode;
                                objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                                objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                                //objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                                objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                                objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                                objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                                objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                                objEmailBodyContant.QueryEvent = enumQueryEvent.SiteInspectionApproved;
                                await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                                await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);
                            }
                        }

                        TempData["Return_Success"] = dataSubmit.Item2;
                        return RedirectToAction("SiteInspectionIndex");
                    }
                    TempData["Return_Error"] = dataSubmit.Item2;
                    return RedirectToAction("RebateActionSiteInpection", new { appCode = siteinspecAvailableRebate.ApplicationCode });
                }
                return RedirectToAction("SiteInspectionIndex");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInspectionIndex");
            }
        }

        public async Task<IActionResult> SiteInpectionAction(long appCode)
        {
            var DataNew = new SiteInspectionDetail();
            try
            {
                DataNew.AppCode = appCode;
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                GetSelectYesAndNo();
                var newData = await _internal.siteInspection.GetListConditionAsPerNOC(appCode);
                ViewData["ConditionAsPerNOC"] = newData.Item1;
                TempData["StateCode"] = newData.Item1.StateCode;
                TempData.Keep("StateCode");
                var DataR = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(appCode);
                ViewData["FinalInspectIon"] = DataR.Item1;
                if (DataR.Item2 == 1)
                {
                    return View(DataR.Item1);
                }
                else
                {
                    return View(DataNew);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(DataNew);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SiteInpectionAction(SiteInspectionDetail siteInspection, string SaveDraft)
        {
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                GetSelectYesAndNo();
                siteInspection.CreatedBy = UserId;


                if (siteInspection.SiteInspectionID == 0)
                {
                    var DataR = await _internal.siteInspection.AddConditionAsPerNOCData(siteInspection);
                    if (DataR.Item2 == 1)
                    {
                        if (siteInspection.Nos_PZ > 0)
                        {
                            return RedirectToAction("PZSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = DataR.Item1.SiteInspectionID, no_PZ = DataR.Item1.Nos_PZ });
                        }
                        else if (siteInspection.NoOfRechargeStructuresInside > 0)
                        {
                            return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection.AppCode, siteInspectionID = DataR.Item1.SiteInspectionID, noOfRechargeStructuresInside = DataR.Item1.NoOfRechargeStructuresInside });
                        }
                        else if (siteInspection.NoOfRechargeStructuresOutside > 0)
                        {
                            return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection.AppCode, siteInspectionID = DataR.Item1.SiteInspectionID, noOfRechargeStructuresOutside = DataR.Item1.NoOfRechargeStructuresOutside });
                        }
                        else
                        {
                            return RedirectToAction("SubmitSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = DataR.Item1.SiteInspectionID });
                        }
                    }
                }
                else
                {
                    var DataUpdate = await _internal.siteInspection.UpdateConditionAsPerNOCData(siteInspection);
                    if (SaveDraft == "Save" && DataUpdate.Item1 == 1)
                    {
                        TempData["Return_Success"] = DataUpdate.Item2;
                        return RedirectToAction("SiteInpectionAction", new { appCode = siteInspection.AppCode });

                    }
                    else if (SaveDraft == "Next" && DataUpdate.Item1 == 1)
                    {
                        if (siteInspection.Nos_PZ > 0)
                        {
                            return RedirectToAction("PZSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID, no_PZ = siteInspection.Nos_PZ });
                        }
                        else if (siteInspection.NoOfRechargeStructuresInside > 0)
                        {
                            return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID, noOfRechargeStructuresInside = siteInspection.NoOfRechargeStructuresInside });
                        }
                        else if (siteInspection.NoOfRechargeStructuresOutside > 0)
                        {
                            return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID, noOfRechargeStructuresOutside = siteInspection.NoOfRechargeStructuresOutside });
                        }
                        else
                        {
                            return RedirectToAction("SubmitSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID });
                        }
                    }
                }
                return RedirectToAction("SiteInpectionAction", new { appCode = siteInspection.AppCode });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInpectionAction", new { appCode = siteInspection.AppCode });
            }

        }

        public async Task<IActionResult> PZSiteInpection(long appCode, long siteInspectionID, int no_PZ)
        {
            var obj_sute_PZ = new SiteInspection_PZDetails();
            try
            {
                GetSelectYesAndNoIsStructureMaintained();
                obj_sute_PZ.AppCode = appCode;
                obj_sute_PZ.SiteInspectionID = siteInspectionID;
                obj_sute_PZ.Nos_PZ = no_PZ;
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var newData = await _internal.siteInspection.GetListConditionAsPerNOC(appCode);
                ViewData["ConditionAsPerNOC"] = newData.Item1;
                var PZ_LIST = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(Convert.ToInt64(appCode));
                if (PZ_LIST.Item1.Count() == no_PZ)
                {
                    ViewBag.PZ_LIST_COUNT_VALUE = true;
                }
                else
                {
                    ViewBag.PZ_LIST_COUNT_VALUE = false;
                }
                if (PZ_LIST.Item2 == 1)
                {
                    PZ_LIST.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                    ViewBag.PZ_LIST = PZ_LIST.Item1;
                    return View(obj_sute_PZ);
                }
                else
                {
                    return View(obj_sute_PZ);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(obj_sute_PZ);
            }

        }

        public async Task<IActionResult> GoToNextPageFromPZSiteInpection(long AppCode, long SiteInspectionID, string SaveDraft)
        {
            var siteDataGet = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(AppCode);
            try
            {
                if (SaveDraft == "Prev")
                {
                    return RedirectToAction("SiteInpectionAction", new { appCode = AppCode });
                }
                if (SaveDraft == "Next")
                {
                    if (siteDataGet.Item1.NoOfRechargeStructuresInside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                    }
                    else if (siteDataGet.Item1.NoOfRechargeStructuresOutside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, NoOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                    }
                    else
                    {
                        return RedirectToAction("SubmitSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID });
                    }
                }
                else
                {
                    return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
            }

        }

        public async Task<IActionResult> SiteInpectionRechargeInside(long appCode, long siteInspectionID, int noOfRechargeStructuresInside)
        {
            var obj_sute_PZ = new SiteInspection_RechargeInsideAndOutsideDetails();
            try
            {
                GetSelectYesAndNoIsStructureMaintained();
                await GetRechargeStructureType();
                obj_sute_PZ.AppCode = appCode;
                obj_sute_PZ.SiteInspectionID = siteInspectionID;
                obj_sute_PZ.NoOfRechargeStructuresInside = noOfRechargeStructuresInside;
                var RS_LIST = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(appCode, siteInspectionID);
                if (RS_LIST.Item2 == 1)
                {
                    RS_LIST.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString()); });
                    var ListRS_INSIDE = RS_LIST.Item1.Where(x => x.LocationStatusFromPremises == "INSIDE").ToList(); // Filter based on LocationOfStructure;
                    ViewBag.RS_LIST = ListRS_INSIDE;
                    if (ListRS_INSIDE.Count() == noOfRechargeStructuresInside)
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = true;
                    }
                    else
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = false;
                    }

                    return View(obj_sute_PZ);
                }
                else
                {
                    if (RS_LIST.Item1.Count() == noOfRechargeStructuresInside)
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = true;
                    }
                    else
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = false;
                    }
                    return View(obj_sute_PZ);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(obj_sute_PZ);
            }

        }

        public async Task<IActionResult> GoToNextPageFromSiteInpectionRechargeInside(long AppCode, long SiteInspectionID, string SaveDraft)
        {
            var siteDataGet = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(AppCode);
            try
            {
                if (SaveDraft == "Prev")
                {
                    if (siteDataGet.Item1.Nos_PZ > 0)
                    {
                        return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                    }
                    else
                    {
                        return RedirectToAction("SiteInpectionAction", new { appCode = AppCode });
                    }
                }
                if (SaveDraft == "Next")
                {
                    if (siteDataGet.Item1.NoOfRechargeStructuresOutside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                    }
                    else
                    {
                        return RedirectToAction("SubmitSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID });
                    }
                }
                else
                {
                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
            }
        }

        public async Task<IActionResult> SiteInpectionRechargeOutside(long appCode, long siteInspectionID, int noOfRechargeStructuresOutside)
        {
            var obj_sute_PZ = new SiteInspection_RechargeInsideAndOutsideDetails();
            try
            {
                GetSelectYesAndNoIsStructureMaintained();
                await GetRechargeStructureType();
                obj_sute_PZ.AppCode = appCode;
                obj_sute_PZ.SiteInspectionID = siteInspectionID;
                obj_sute_PZ.NoOfRechargeStructuresOutside = noOfRechargeStructuresOutside;

                var DataR = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(appCode);
                var RS_LIST = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(appCode, siteInspectionID);
                if (RS_LIST.Item2 == 1)
                {
                    RS_LIST.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString()); });
                    var listRS_OUTSIDE = RS_LIST.Item1.Where(x => x.LocationStatusFromPremises == "OUTSIDE").ToList();// Filter based on LocationOfStructure;
                    ViewBag.RS_LIST = listRS_OUTSIDE;
                    if (listRS_OUTSIDE.Count() == noOfRechargeStructuresOutside)
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = true;
                    }
                    else
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = false;
                    }

                    return View(obj_sute_PZ);
                }
                else
                {
                    if (RS_LIST.Item1.Count() == noOfRechargeStructuresOutside)
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = true;
                    }
                    else
                    {
                        ViewBag.PZ_LIST_COUNT_VALUE = false;
                    }
                    return View(obj_sute_PZ);
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(obj_sute_PZ);
            }
        }

        public async Task<IActionResult> GoToNextPageFromSiteInpectionRechargeOutside(long AppCode, long SiteInspectionID, string SaveDraft)
        {
            var siteDataGet = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(AppCode);
            try
            {
                if (SaveDraft == "Prev")
                {
                    if (siteDataGet.Item1.NoOfRechargeStructuresInside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                    }
                    else if (siteDataGet.Item1.Nos_PZ > 0)
                    {
                        return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                    }
                    else
                    {
                        return RedirectToAction("SiteInpectionAction", new { appCode = AppCode });
                    }
                }
                if (SaveDraft == "Next")
                {
                    return RedirectToAction("SubmitSiteInpection", new { appCode = AppCode, siteInspectionID = SiteInspectionID });
                }
                else
                {
                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
            }
        }

        public async Task<IActionResult> SubmitSiteInpection(long appCode, long siteInspectionID)
        {
            var obj_sute_PZ = new SiteInspectionDetail();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                GetSelectYesAndNoIsStructureMaintained();
                await GetRebateActionType("EO", 1);
                await GetComplianceStatus();
                var siteDataGet = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(appCode);
                ViewBag.isSTPInstalled = siteDataGet.Item1.IsSTPInstalled;
                ViewBag.PhotoPath_STP = siteDataGet.Item1.PhotoPath_STP;
                ViewBag.EncryptPhotoPath_STP = Models.CheckFile.Encrypt(siteDataGet.Item1.PhotoPath_STP);
                return View(siteDataGet.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(obj_sute_PZ);
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubmitSiteInpection(SiteInspectionDetail siteInspection, string SaveDraft)
        {
            var siteDataGet = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(siteInspection.AppCode);
            try
            {
                if (SaveDraft == "Prev")
                {
                    if (siteDataGet.Item1.NoOfRechargeStructuresOutside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                    }
                    else if (siteDataGet.Item1.NoOfRechargeStructuresInside > 0)
                    {
                        return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                    }
                    else if (siteDataGet.Item1.Nos_PZ > 0)
                    {
                        return RedirectToAction("PZSiteInpection", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                    }
                    else
                    {
                        return RedirectToAction("SiteInpectionAction", new { appCode = siteDataGet.Item1.AppCode });
                    }
                }
                if (SaveDraft == "Next")
                {
                    if (siteDataGet.Item1.IsSTPInstalled == 0 && siteInspection.STP_ETP_FormFile == null)
                    {
                        if (System.IO.File.Exists(siteInspection.PhotoPath_STP))
                        {
                            System.IO.File.Delete(siteInspection.PhotoPath_STP);
                        }
                        var dataSubmit = await _internal.siteInspection.submit_SiteInspectionfinal(siteInspection);
                        if (dataSubmit.Item1 == 1)
                        {
                            TempData["Return_Success"] = dataSubmit.Item3;
                            // return RedirectToAction("SiteInspectionEOIndex");
                            return RedirectToAction("FinalViewSiteInpection", new { appcode = siteDataGet.Item1.AppCode, eo_Remarks = siteInspection.EO_Remarks });
                        }
                        else
                        {
                            if (dataSubmit.Item2 == 1)
                            {
                                TempData["Return_Error"] = dataSubmit.Item3;
                                return RedirectToAction("PZSiteInpection", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                            }
                            else if (dataSubmit.Item2 == 2)
                            {
                                TempData["Return_Error"] = dataSubmit.Item3;
                                return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                            }
                            else if (dataSubmit.Item2 == 3)
                            {
                                TempData["Return_Error"] = dataSubmit.Item3;
                                return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                            }
                            TempData["Return_Error"] = dataSubmit.Item3;
                        }
                    }
                    else
                    {
                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        TempData.Peek("StateCode");
                        TempData.Keep("StateCode");
                        var DataFU = await UploadFileForSiteInspection(siteDataGet.Item1.AppCode.ToString(), FilePrefixName.STP_ETP_SITE_INSPECTION_DATA, siteInspection.STP_ETP_FormFile, appSettings, TempData["StateCode"].ToString());
                        if (DataFU.Item1 == 1)
                        {
                            if (System.IO.File.Exists(siteInspection.PhotoPath_STP))
                            {
                                System.IO.File.Delete(siteInspection.PhotoPath_STP);
                            }
                            siteInspection.PhotoPath_STP = DataFU.Item3;
                            var dataSubmit = await _internal.siteInspection.submit_SiteInspectionfinal(siteInspection);
                            if (dataSubmit.Item1 == 1)
                            {
                                TempData["Return_Success"] = dataSubmit.Item3;
                                TempData["StateCode"] = null;
                                return RedirectToAction("FinalViewSiteInpection", new { appcode = siteDataGet.Item1.AppCode, eo_Remarks = siteInspection.EO_Remarks });
                            }
                            else
                            {
                                if (System.IO.File.Exists(DataFU.Item3))
                                {
                                    System.IO.File.Delete(DataFU.Item3);
                                }
                                if (dataSubmit.Item2 == 1)
                                {
                                    TempData["Return_Error"] = dataSubmit.Item3;
                                    return RedirectToAction("PZSiteInpection", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, no_PZ = siteDataGet.Item1.Nos_PZ });
                                }
                                else if (dataSubmit.Item2 == 2)
                                {
                                    TempData["Return_Error"] = dataSubmit.Item3;
                                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresInside = siteDataGet.Item1.NoOfRechargeStructuresInside });
                                }
                                else if (dataSubmit.Item2 == 3)
                                {
                                    TempData["Return_Error"] = dataSubmit.Item3;
                                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteDataGet.Item1.AppCode, siteInspectionID = siteDataGet.Item1.SiteInspectionID, noOfRechargeStructuresOutside = siteDataGet.Item1.NoOfRechargeStructuresOutside });
                                }
                                TempData["Return_Error"] = dataSubmit.Item3;
                            }
                        }
                    }
                    return RedirectToAction("SubmitSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID });
                }
                else
                {
                    return RedirectToAction("FinalViewSiteInpection", new { appcode = siteDataGet.Item1.AppCode, eo_Remarks = siteInspection.EO_Remarks });
                    //    return RedirectToAction("SubmitSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID });                       
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SubmitSiteInpection", new { appCode = siteInspection.AppCode, siteInspectionID = siteInspection.SiteInspectionID });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddSiteInspection_PZ_AttachedDetails(SiteInspection_PZDetails siteInspection_PZDetails)
        {
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                if (siteInspection_PZDetails.Nos_PZWithDWLR == 0 && siteInspection_PZDetails.FormFile == null && siteInspection_PZDetails.NosOfPZ_Remarks != "" && siteInspection_PZDetails.NosOfPZ_Remarks != null)
                {
                    TempData.Peek("StateCode");
                    TempData.Keep("StateCode");
                    var dataR = await _internal.siteInspection.SiteInspection_PZDetailsAttachment(siteInspection_PZDetails);
                    if (dataR.Item2 == 1)
                    {
                        TempData["Return_Success"] = dataR.Item3;
                        return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
                    }
                    else
                    {
                        TempData["Return_Error"] = dataR.Item3;
                        return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
                    }
                }
                else
                {
                    if (siteInspection_PZDetails.FormFile.FileName != "" && siteInspection_PZDetails.FormFile.FileName != null)
                    {
                        var LatLongData = await CheckFile.GetLatLongOfImage(siteInspection_PZDetails.FormFile);
                        if (LatLongData.Item3 == 0)
                        {
                            TempData["Return_Error"] = " ETP Photo File :" + LatLongData.Item4;
                            return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode });
                        }
                        else
                        {
                            TempData.Peek("StateCode");
                            TempData.Keep("StateCode");
                            var DataFU = await UploadFileForSiteInspection(siteInspection_PZDetails.AppCode.ToString(), FilePrefixName.PZ_SITE_INSPECTION_DATA, siteInspection_PZDetails.FormFile, appSettings, TempData["StateCode"].ToString());
                            if (DataFU.Item1 == 1)
                            {
                                siteInspection_PZDetails.PhotoPath = DataFU.Item3;
                                siteInspection_PZDetails.Latitude = Convert.ToDecimal(LatLongData.Item1);
                                siteInspection_PZDetails.Longitude = Convert.ToDecimal(LatLongData.Item2);
                                siteInspection_PZDetails.FolderName = FilePrefixName.PZ_SITE_INSPECTION_DATA;
                                var dataR = await _internal.siteInspection.SiteInspection_PZDetailsAttachment(siteInspection_PZDetails);
                                if (dataR.Item2 == 1)
                                {
                                    TempData["Return_Success"] = dataR.Item3;
                                    return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
                                }
                                else
                                {
                                    if (System.IO.File.Exists(DataFU.Item3))
                                    {
                                        System.IO.File.Delete(DataFU.Item3);
                                    }
                                    TempData["Return_Error"] = dataR.Item3;
                                    return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });

                                }
                            }
                            else
                            {
                                TempData["Return_Error"] = "File Error in  Any Other Attachment File :" + DataFU.Item2;
                                return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
                            }
                        }
                    }
                    else
                    {
                        TempData["Return_Error"] = "File Not Attachment";
                        return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PZSiteInpection", new { appCode = siteInspection_PZDetails.AppCode, siteInspectionID = siteInspection_PZDetails.SiteInspectionID, no_PZ = siteInspection_PZDetails.Nos_PZ });
            }
        }

        public async Task<ActionResult> DeleteAttachmentFile(string AttachmentId, string AppCode, string ImageUrl, int nos_PZ, long siteInspection_ID)
        {
            string lng_SiteInspectionPZ_ID = "";
            try
            {
                lng_SiteInspectionPZ_ID = _unitOfWork.customIDataProtection.Encode(AttachmentId);
                var data = await _internal.siteInspection.DeleteAttachmentFile(Convert.ToInt64(AppCode), lng_SiteInspectionPZ_ID);
                string FilePath = Models.CheckFile.Decrypt(ImageUrl);

                if (data.Item1 == 1)
                {
                    if (System.IO.File.Exists(FilePath))
                    {
                        System.IO.File.Delete(FilePath);
                    }
                    TempData["Return_Success"] = data.Item2;
                    return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = Convert.ToInt64(siteInspection_ID), no_PZ = nos_PZ });
                }

                TempData["Return_Error"] = data.Item2;
                return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = Convert.ToInt64(siteInspection_ID), no_PZ = nos_PZ });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("PZSiteInpection", new { appCode = AppCode, siteInspectionID = Convert.ToInt64(siteInspection_ID), no_PZ = nos_PZ });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddSiteInspection_RechargeInsideAndOutside_AttachedDetails(SiteInspection_RechargeInsideAndOutsideDetails siteInspection_RechargeInsideAndOutside)
        {
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                if (siteInspection_RechargeInsideAndOutside.FormFile.FileName != "" && siteInspection_RechargeInsideAndOutside.FormFile.FileName != null)
                {
                    var LatLongData = await CheckFile.GetLatLongOfImage(siteInspection_RechargeInsideAndOutside.FormFile);
                    if (LatLongData.Item3 == 0)
                    {
                        TempData["Return_Error"] = " ETP Photo File :" + LatLongData.Item4;
                        if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                        {
                            return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                        }
                        else
                        {
                            return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                        }
                    }
                    else
                    {
                        string FilePrefixNameString = "";
                        if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                        {
                            FilePrefixNameString = FilePrefixName.RS_INSIDE_SITE_INSPECTION_DATA;
                        }
                        else
                        {
                            FilePrefixNameString = FilePrefixName.RS_OUTSIDE_SITE_INSPECTION_DATA;
                        }
                        TempData.Peek("StateCode");
                        TempData.Keep("StateCode");
                        var DataFU = await UploadFileForSiteInspection(siteInspection_RechargeInsideAndOutside.AppCode.ToString(), FilePrefixNameString, siteInspection_RechargeInsideAndOutside.FormFile, appSettings, TempData["StateCode"].ToString());

                        if (DataFU.Item1 == 1)
                        {
                            siteInspection_RechargeInsideAndOutside.PhotoPath = DataFU.Item3;
                            siteInspection_RechargeInsideAndOutside.Latitude = Convert.ToDecimal(LatLongData.Item1);
                            siteInspection_RechargeInsideAndOutside.Longitude = Convert.ToDecimal(LatLongData.Item2);
                            siteInspection_RechargeInsideAndOutside.FolderName = FilePrefixNameString;
                            var dataR = await _internal.siteInspection.SiteInspectionRechareStructureDetailsAttachment(siteInspection_RechargeInsideAndOutside);
                            if (dataR.Item1 == 1)
                            {
                                TempData["Return_Success"] = dataR.Item2;
                                if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                                {
                                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                                }
                                else
                                {
                                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                                }
                            }
                            else
                            {
                                if (System.IO.File.Exists(DataFU.Item3))
                                {
                                    System.IO.File.Delete(DataFU.Item3);
                                }
                                TempData["Return_Error"] = dataR.Item2;
                                if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                                {
                                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                                }
                                else
                                {
                                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                                }
                            }
                        }
                        else
                        {
                            TempData["Return_Error"] = "File Error in  Any Other Attachment File :" + DataFU.Item2;
                            if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                            {
                                return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                            }
                            else
                            {
                                return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                            }
                        }
                    }
                }
                else
                {
                    TempData["Return_Error"] = "File Not Attachment";
                    if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                    {
                        return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                    }
                    else
                    {
                        return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                    }
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                if (siteInspection_RechargeInsideAndOutside.LocationStatusFromPremises == "INSIDE")
                {
                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, noOfRechargeStructuresInside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresInside });
                }
                else
                {
                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = siteInspection_RechargeInsideAndOutside.AppCode, siteInspectionID = siteInspection_RechargeInsideAndOutside.SiteInspectionID, NoOfRechargeStructuresOutside = siteInspection_RechargeInsideAndOutside.NoOfRechargeStructuresOutside });
                }
            }

        }

        public async Task<ActionResult> DeleteSiteInspection_RechargeInsideAndOutsideAttachmentFile(string AttachmentId, string AppCode, string ImageUrl, string locationStatusFromPremises, int nos_count, long siteInspection_ID)
        {
            string lng_SiteInspectionRS_ID = "";
            try
            {
                lng_SiteInspectionRS_ID = _unitOfWork.customIDataProtection.Encode(AttachmentId);
                var data = await _internal.siteInspection.DeleteRechareStructureDetailsAttachmentFile(Convert.ToInt64(AppCode), lng_SiteInspectionRS_ID);
                string FilePath = Models.CheckFile.Decrypt(ImageUrl);

                if (data.Item1 == 1)
                {
                    if (System.IO.File.Exists(FilePath))
                    {
                        System.IO.File.Delete(FilePath);
                    }
                    TempData["Return_Success"] = data.Item2;
                    if (locationStatusFromPremises == "INSIDE")
                    {
                        return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, noOfRechargeStructuresInside = nos_count });
                    }
                    else
                    {
                        return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, NoOfRechargeStructuresOutside = nos_count });
                    }
                }

                TempData["Return_Error"] = data.Item2;
                if (locationStatusFromPremises == "INSIDE")
                {
                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, noOfRechargeStructuresInside = nos_count });
                }
                else
                {
                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, NoOfRechargeStructuresOutside = nos_count });
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                if (locationStatusFromPremises == "INSIDE")
                {
                    return RedirectToAction("SiteInpectionRechargeInside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, noOfRechargeStructuresInside = nos_count });
                }
                else
                {
                    return RedirectToAction("SiteInpectionRechargeOutside", new { appCode = AppCode, siteInspectionID = siteInspection_ID, NoOfRechargeStructuresOutside = nos_count });
                }
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedGeoTaggedPhoto(IFormFile FileName)
        {
            try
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
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetListSiteInspection_AttachmentDetails(string appCode)
        {
            try
            {
                var dataR = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(Convert.ToInt64(appCode));

                if (dataR.Item2 == 1)
                {
                    dataR.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                    return Json(new { result = "true", dataList = dataR.Item1, messsageD = dataR.Item3 });
                }
                else
                {
                    return Json(new { result = "false", dataList = dataR.Item1.Count, messsageD = dataR.Item3 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }

        public static async Task<(int, string, string)> UploadFileForSiteInspection(string AppCode, string Prefix, IFormFile objFile, IOptions<AppSettings> appSettings, string? stateCode)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                {
                    string FolderNameForSelfCompliance = "SITE_INSPECTION";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), stateCode, AppCode, FolderNameForSelfCompliance);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), stateCode, AppCode, FolderNameForSelfCompliance, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), stateCode, AppCode, FolderNameForSelfCompliance, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public void GetSelectYesAndNo()
        {
            GetSelectYesAndNoWorkingStatusOfDWLR();
            GetSelectYesAndNoIsGWDataSubmitted();
            GetSelectYesAndNoIsWaterLevelDataSubmitted();
            GetSelectYesAndNoIsWaterQualityDataSubmitted();
            GetSelectYesAndNoIsWLWellsDataSubmittedRO();
            GetSelectYesAndNoIsSTPInstalled();
        }

        public void GetSelectYesAndNoWorkingStatusOfDWLR()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.WorkingStatusOfDWLR = CommonChar;
        }

        public void GetSelectYesAndNoIsGWDataSubmitted()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsGWDataSubmitted = CommonChar;
        }

        public void GetSelectYesAndNoIsWaterLevelDataSubmitted()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsWaterLevelDataSubmitted = CommonChar;
        }

        public void GetSelectYesAndNoIsWaterQualityDataSubmitted()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsWaterQualityDataSubmitted = CommonChar;
        }

        public void GetSelectYesAndNoIsWLWellsDataSubmittedRO()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsWLWellsDataSubmittedRO = CommonChar;
        }

        public void GetSelectYesAndNoIsSTPInstalled()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsSTPInstalled = CommonChar;
        }

        public void GetSelectYesAndNoIsStructureMaintained()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.IsStructureMaintained = CommonChar;
        }

        public async Task<ActionResult> GetRechargeStructureType()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_RechargeStructureType();
            ViewBag.RechargeStructureType = data.Item1;
            return Json(data.Item1);
        }

        public async Task<ActionResult> GetRebateActionType(string value, long user_id)
        {
            var listRabate = await _unitOfWork.CommonRepository.GetListRebateAction();
            var dtanew = new List<Domain.Entities.Common.M_Rebate_Action>();
            if (user_id == 0)
            {
                dtanew = listRabate.Item1.Where(x => x.SortName == value && (x.ActionId == 2 || x.ActionId == 6)).ToList();
            }
            else
            {
                dtanew = listRabate.Item1.Where(x => x.SortName == value && x.ActionId != 5).ToList();
            }
            ViewBag.ActionForRebate = dtanew;
            return Json(dtanew);
        }

        public async Task<ActionResult> GetEOActionType(long appCode, long user_id)
        {
            var listRabateEO = await _unitOfWork.CommonRepository.GetListEOAction(appCode);

            var new_listRabateEO = new List<Domain.Entities.Common.EO_Action>();
            if (user_id == 0)
            {
                new_listRabateEO = listRabateEO.Item1 as List<EO_Action>;
            }
            else
            {
                new_listRabateEO = listRabateEO.Item1.Where(x => x.UserID == user_id).ToList();
            }

            ViewBag.EoAction = new_listRabateEO;

            return Json(listRabateEO.Item1);
        }

        public void GetSelectYesAndNoRecommendedRenewal()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {
                    new Domain.Entities.Common.CommonChar { Name = "YES", Value = "1"},
                    new Domain.Entities.Common.CommonChar { Name = "NO", Value = "0"}
                };
            ViewBag.RecommendedRenewal = CommonChar;
        }

        public async Task<ActionResult> GetComplianceStatus()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_ComplianceStatus();
            ViewBag.ComplianceStatus = data.Item1;
            return Json(data.Item1);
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

        public async Task<IActionResult> ViewSiteInspection(long appCode)
        {
            SiteInspectionDetail ListofData = new SiteInspectionDetail();
            try
            {
                var DataSiteInspection = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(appCode);
                if (DataSiteInspection.Item1 != null)
                {
                    DataSiteInspection.Item1.PhotoPath_STP = Models.CheckFile.Encrypt(DataSiteInspection.Item1.PhotoPath_STP);
                    var dataRS_siteInspec = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(appCode, DataSiteInspection.Item1.SiteInspectionID);
                    dataRS_siteInspec.Item1.ToList().ForEach(x => {
                        x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                        x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString());
                    });
                    var ListRS_INSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "INSIDE").ToList(); // Filter based on LocationOfStructure;
                    var ListRS_OUTSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "OUTSIDE").ToList(); // Filter based on LocationOfStructure;
                    ViewData["ListRS_INSIDE"] = ListRS_INSIDE;
                    ViewData["ListRS_OUTSIDE"] = ListRS_OUTSIDE;
                    var dataPZ_siteInspec = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(appCode);
                    dataPZ_siteInspec.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                    ViewData["SiteInspection_PZDetails"] = dataPZ_siteInspec.Item1;
                }

                var dataRebate_siteInspec = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(appCode);
                var newData = await _internal.siteInspection.GetListConditionAsPerNOC(appCode);

                ViewData["ConditionAsPerNOC"] = newData.Item1;
                ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
                ViewData["siteinspecAvailableRebateDetails"] = dataRebate_siteInspec.Item1;
                ListofData = DataSiteInspection.Item1;

                return View(ListofData);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListofData);
            }
        }

        public async Task<IActionResult> ViewSelfInspectionForInternal(Guid SelfComplianceID, string ACode)
        {
            List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListofData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
                var data = await _ppUnitOfWork.selfInspection.GetSelfInspectionSummary(SelfComplianceID, ln_AppCode);
                if (data.Item1.SCDetails.TelemetryVendorDetail != null && data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath!=null)
                {
                    data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath = Models.CheckFile.Encrypt(data.Item1.SCDetails.TelemetryVendorDetail.TelFilePdfPath);
                }
                ViewData["SelfInspectionList"] = data.Item1;
                if (data.Item1.AnnualGWQuantumTotal > data.Item1.SCDetails.QuantumKLY_Total)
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
                WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
                ViewBag.workflowMeterData = WorkflowMeterData.Item1;
                var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "INSPECTION");

                GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
                var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "INSPECTION");

                if (PiezometerDetails.Item1 != null && PiezometerDetails.Item1.PZ_isConstructed != null)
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

        public async Task<IActionResult> ViewSelfComplianceForInternal(Guid SelfComplianceID, string ACode)
        {
            List<SelfComplianceDetail> ListofData = new List<SelfComplianceDetail>();
            try
            {
                long ln_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ACode));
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

                ViewData["SelfComplianceList"] = data.Item1;
                var BreakupGWFormBinding = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(ln_AppCode);
                ViewBag.BreakupGWRquirement = BreakupGWFormBinding;
                var WorkflowMeterData = await _ppUnitOfWork.selfComplianceDetail.GetWorkFlowMeterDetails(new Guid(), ln_AppCode, "COMPLIANCE");
                WorkflowMeterData.Item1.Where(x => x.GeoTaggedPhotoPath != null).ToList().ForEach(x => x.GeoTaggedPhotoPath = Models.CheckFile.Encrypt(x.GeoTaggedPhotoPath));
                ViewBag.workflowMeterData = WorkflowMeterData.Item1;
                var GroundWaterAbstraction = await _ppUnitOfWork.selfComplianceDetail.GetSelfCompGWAbstractionStructDetail(new Guid(), ln_AppCode, "COMPLIANCE");
                GroundWaterAbstraction.Item1.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
                ViewBag.groundwaterabstraction = GroundWaterAbstraction.Item1;
                var PiezometerDetails = await _ppUnitOfWork.selfComplianceDetail.GetSelfComplianceDetailPart2(ln_AppCode, "COMPLIANCE");
                if (PiezometerDetails.Item1.PZ_isConstructed != null)
                {
                    data.Item1.SelfComplianceDetailPart2.PZ_isConstructed = PiezometerDetails.Item1.PZ_isConstructed;
                    data.Item1.SelfComplianceDetailPart2.PZ_Remarks_Part2 = PiezometerDetails.Item1.PZ_Remarks_Part2;
                }
                PiezometerDetails.Item1.ListPZDetails.Where(x => x.PhotoPath != null).ToList().ForEach(x => x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath));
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

        public async Task<IActionResult> RejectSiteInspectionByEO(long ApplicationCode)
        {
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var Data = await _internal.siteInspection.RejectSiteInspectionByEO(UserId, 5, ApplicationCode, "");
                TempData["Return_Success"] = Data.Item2;
                return RedirectToAction("SiteInspectionEOIndex");
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return RedirectToAction("SiteInspectionEOIndex");
            }
        }

        #region VIEW SITE INSPECTION COMPLETED RECORD (ANKUR 04-10-2024)
        public async Task<IActionResult> ViewSiteInspectionCompleted()
        {
            string typeForAction = "HOD";
            List<SiteinspecAvailableRebateDetails> listAppBasicDetail = new List<SiteinspecAvailableRebateDetails>();
            try
            {
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var Data = await _internal.siteInspection.GetListNOCForSiteInspectionCompleted(UserId, typeForAction, "SHOW_SITE_INSPECTION_COMPLETED");

                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;

                ViewBag.TypeOfAction = typeForAction;
                Data.Item1.ToList().ForEach(x => x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.ApplicationCode.ToString()));

                listAppBasicDetail = Data.Item1.ToList();
                return View(listAppBasicDetail);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ViewSiteInspectionCompleted(long ApplicationCode, string FromDate, string ToDate)
        {
            List<SiteinspecAvailableRebateDetails> listAppBasicDetail = new List<SiteinspecAvailableRebateDetails>();
            try
            {
                string typeForAction = "HOD";
                long UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));

                var Data = await _internal.siteInspection.GetListNOCForSiteInspectionCompleted(UserId, typeForAction, "SHOW_SITE_INSPECTION_COMPLETED");

                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
                ViewData["InternalApplicationMovementCounter"] = ObjCount;

                string Type = "APPLICATION_CODE";
                DateTime From = new DateTime(1753, 1, 1);
                DateTime To = new DateTime(9999, 12, 31);

                if (ApplicationCode != 0 && string.IsNullOrEmpty(FromDate) && string.IsNullOrEmpty(ToDate))
                {
                    // Search by ApplicationCode only
                    Type = "APPLICATION_CODE";
                }
                else if (ApplicationCode == 0 && !string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                {
                    // Search by FromDate and ToDate only
                    Type = "BETWEEN_DATE";
                    From = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    To = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                else if (ApplicationCode != 0 && !string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                {
                    // Search by ApplicationCode, FromDate, and ToDate
                    Type = "APPLICATION_CODE_AND_DATE";
                    From = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    To = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }

                var result = await _internal.siteInspection.SearchListNOCForSiteInspection(UserId, Type, From, To, ApplicationCode, "SEARCH_SITE_INSPECTION");
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(listAppBasicDetail);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(listAppBasicDetail);
            }
        }

        #endregion

        public async System.Threading.Tasks.Task GetSiteInspectionForView(Int64? AppCode)
        {

            long ln_AppCode = Convert.ToInt64(AppCode);
            var DataSiteInspection = await _internal.siteInspection.GetByAppCodeSiteInspection_Details(ln_AppCode);
            if (DataSiteInspection.Item1 != null)
            {
                DataSiteInspection.Item1.PhotoPath_STP = Models.CheckFile.Encrypt(DataSiteInspection.Item1.PhotoPath_STP);
                var dataRS_siteInspec = await _internal.siteInspection.GetSiteInspectionRechareStructureDetailsAttachmentlist(ln_AppCode, DataSiteInspection.Item1.SiteInspectionID);
                dataRS_siteInspec.Item1.ToList().ForEach(x =>
                {
                    x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath);
                    x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.SiteInspectionRechareStructureID.ToString());
                });
                var ListRS_INSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "INSIDE").ToList();
                var ListRS_OUTSIDE = dataRS_siteInspec.Item1.Where(x => x.LocationStatusFromPremises == "OUTSIDE").ToList();
                ViewData["ListRS_INSIDE"] = ListRS_INSIDE;
                ViewData["ListRS_OUTSIDE"] = ListRS_OUTSIDE;
                var dataPZ_siteInspec = await _internal.siteInspection.GetSiteInspection_PZDetailsAttachmentlist(ln_AppCode);
                dataPZ_siteInspec.Item1.ToList().ForEach(x => { x.PhotoPath = Models.CheckFile.Encrypt(x.PhotoPath); x.DecodeId = _unitOfWork.customIDataProtection.Decode(x.PZ_ID.ToString()); });
                ViewData["SiteInspection_PZDetails"] = dataPZ_siteInspec.Item1;
            }
            var dataRebate_siteInspec = await _internal.siteInspection.GetByAppCodeNOCForSiteInspection(ln_AppCode);
            var newData = await _internal.siteInspection.GetListConditionAsPerNOC(ln_AppCode);

            ViewData["ConditionAsPerNOC"] = newData.Item1;
            ViewData["DataSiteInspection"] = DataSiteInspection.Item1;
            ViewData["siteinspecAvailableRebateDetails"] = dataRebate_siteInspec.Item1;
            ViewData["DataSiteInspection"] = DataSiteInspection.Item1;

        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> FinalViewSiteInpection(long AppCode, bool IsSubmit, int ActionId, string QueryType, long siteInspectionID, string eo_Remarks)
        {
            if (IsSubmit)
            {
                var dataSubmit = await _internal.siteInspection.FinalViewSubmit(AppCode, IsSubmit, ActionId, QueryType, eo_Remarks);
                dataSubmit.Item1.Where(x => x.PhotoPath_STP != null).ToList().ForEach(x => x.PhotoPath_STP = Models.CheckFile.Encrypt(x.PhotoPath_STP));
                if (dataSubmit.Item2 == 1)
                {
                    TempData["Return_Success"] = dataSubmit.Item3 ?? "Final Submitted Successfully.";
                    // return RedirectToAction("SiteInspectionIndex");
                    var sampleData = new { msg = "Final Submitted Successfully.", url = @Url.Action("SiteInspectionIndex", "SiteInspection") };
                    return Json(sampleData);
                }
                else
                {
                    TempData["Return_Error"] = dataSubmit.Item3 ?? "Final Submission Failed.";
                    return RedirectToAction("FinalViewSiteInpection", new { AppCode });
                }
            }
            TempData["EO_Remarks"] = eo_Remarks;
            await GetSiteInspectionForView(AppCode);
            await SubmitSiteInpection(AppCode, siteInspectionID);
            await SiteInpectionAction(AppCode);
            return View();
        }
    }
}
