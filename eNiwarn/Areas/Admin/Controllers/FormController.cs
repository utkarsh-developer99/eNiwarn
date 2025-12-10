using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.Internal.UaerAndRole;
using eNiwarn.Infrastructure.Interface.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.SqlServer.Server;
using LocalReport = AspNetCore.Reporting.LocalReport;
using Newtonsoft.Json;
using System.Data;
using System.Security.AccessControl;
using System.Text;
using static eNiwarn.Domain.Base.Comman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using AspNetCore.Reporting;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using Microsoft.EntityFrameworkCore.Infrastructure;
using QRCoder;
using System.Drawing;
using AspNetCore.Reporting.ReportExecutionService;
using iText.IO.Image;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using eNiwarn.Infrastructure.Interface.Internal;
using System.Reflection.Emit;
using Org.BouncyCastle.Utilities.Zlib;
using eNiwarn.Infrastructure.Data.DataAccess.Admin.Form;
//using System.Web.Mvc;
namespace eNiwarn.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class FormController : BaseController
    {
        private readonly IAdminUnitOfWork _unitOfWork;
        private readonly IUnitOfWork _unitOfWork1;
        private readonly IMovementHistroyReport _movementHistroyReport;
        private readonly IFormApplicationBasicDetails _formApplicationBasicDetails;
        private readonly IUser_internal _user_Internal;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        private readonly IUnitOfinternal _internal;
        

        public FormController(IAdminUnitOfWork unitOfWork, IMovementHistroyReport movementHistroyReport, IUnitOfWork unitOfWork1, IFormApplicationBasicDetails formApplicationBasicDetails, IUser_internal user_Internal, IWebHostEnvironment webHostEnvironment, IPpUnitOfWork ppUnitOfWork, IUnitOfinternal iunternal)
        {
            _unitOfWork = unitOfWork;
            _movementHistroyReport = movementHistroyReport;
            _unitOfWork1 = unitOfWork1;
            _formApplicationBasicDetails = formApplicationBasicDetails;
            _user_Internal = user_Internal;
            _webHostEnvironment = webHostEnvironment;
            _ppUnitOfWork = ppUnitOfWork;
            _internal = iunternal;
        }

        public IActionResult Index()
        {

            return View();
        }

        public IActionResult PPUserFormDynamic()
        {
            return View();
        }

        #region Application Basic Details Form
        public async Task<IActionResult> ApplicationBasicDetailsDetails(int id)
        {
            return View();
        }
        public async Task<IActionResult> ApplicationBasicDetailsCreate()
        {
            var Data = _unitOfWork.formApplicationBasicDetails.GetAllAsync();
            ViewBag.ApplicationData = Data.Result;
            return View();
        }
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public IActionResult ApplicationBasicDetailsCreate(Ad_ApplicationBasicDetails ad_ApplicationBasicDetails)
        {
            var Data = _unitOfWork.formApplicationBasicDetails.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_ApplicationBasicDetails != null)
                {
                    _unitOfWork.formApplicationBasicDetails.InsertAsync(ad_ApplicationBasicDetails);
                    // _unitOfWork.formApplicationBasicDetails.UpdateAsync(ad_ApplicationBasicDetails);

                }
            }
            else
            {
                if (ad_ApplicationBasicDetails.ApplicationBasicDetailsCode > 0)
                {
                    _unitOfWork.formApplicationBasicDetails.UpdateAsync(ad_ApplicationBasicDetails);
                }
                //var Update = _unitOfWork.formApplicationBasicDetails.GetAllAsync();
            }

            ViewBag.ApplicationData = Data.Result;

            return View();
        }

        public async Task<IActionResult> ApplicationBasicDetailsEdit(int id)
        {
            if (id != null)
            {
                var data = await _unitOfWork.formApplicationBasicDetails.FindAsync(id);
                return Json(data);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplicationBasicDetailsEdit(Ad_ApplicationBasicDetails ad_ApplicationBasicDetails)
        {
            if (ad_ApplicationBasicDetails != null)
            {
                _unitOfWork.formApplicationBasicDetails.UpdateAsync(ad_ApplicationBasicDetails);
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ApplicationBasicDetailsDelete(int id)
        {


            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Location Details
        public async Task<IActionResult> LocationDetailsCreate()
        {
            var Data = _unitOfWork.formLocationDetails.GetAllAsync();
            ViewData["LocationDetails"] = Data.Result;
            ViewBag.LocationDetails = Data.Result;
            return View();
        }
        [HttpPost]
        public IActionResult LocationDetailsCreate(Ad_LocationDetails ad_LocationDetails)
        {
            var Data = _unitOfWork.formLocationDetails.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_LocationDetails != null)
                {
                    _unitOfWork.formLocationDetails.InsertAsync(ad_LocationDetails);
                }
            }
            else
            {
                if (ad_LocationDetails.LocationDetailsCode > 0)
                {
                    _unitOfWork.formLocationDetails.UpdateAsync(ad_LocationDetails);
                }
            }

            return View();
        }

        #endregion

        #region Water Requirement Of Details
        public IActionResult WaterRequirementOfDetailsCreate()
        {
            var Data = _unitOfWork.formWaterRequirementOfDetails.GetAllAsync();
            ViewBag.WaterRequirementOfDetails = Data.Result;
            return View();
        }
        [HttpPost]
        public IActionResult WaterRequirementOfDetailsCreate(Ad_WaterRequirementOfDetails ad_WaterRequirementOfDetails)
        {
            var Data = _unitOfWork.formWaterRequirementOfDetails.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_WaterRequirementOfDetails != null)
                {
                    _unitOfWork.formWaterRequirementOfDetails.InsertAsync(ad_WaterRequirementOfDetails);
                }
            }
            else
            {
                if (ad_WaterRequirementOfDetails.WaterRequirementOfDetailsCode > 0)
                {
                    _unitOfWork.formWaterRequirementOfDetails.UpdateAsync(ad_WaterRequirementOfDetails);
                }
            }


            return View();
        }

        #endregion

        #region Breakup Of Water Requirement
        public IActionResult BreakupOfWaterRequirementCreate()
        {
            var Data = _unitOfWork.formBreakupOfWaterRequirementOfDetails.GetAllAsync();
            //ViewData["ApplicationBasicDetails"] = Data.Result;
            ViewBag.BreakupOfWaterRequirement = Data.Result;
            return View();
        }
        [HttpPost]
        public IActionResult BreakupOfWaterRequirementCreate(Ad_BreakupOfWaterRequirement ad_BreakupOfWaterRequirement)
        {
            var Data = _unitOfWork.formLocationDetails.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_BreakupOfWaterRequirement != null)
                {
                    _unitOfWork.formBreakupOfWaterRequirementOfDetails.InsertAsync(ad_BreakupOfWaterRequirement);
                }
            }
            else
            {
                if (ad_BreakupOfWaterRequirement.BreakupOfWaterRequirementCode > 0)
                {
                    _unitOfWork.formBreakupOfWaterRequirementOfDetails.UpdateAsync(ad_BreakupOfWaterRequirement);
                }
            }
            return View();
        }

        #endregion

        #region Groundwater Abstraction Structure Existing
        public IActionResult GroundWaterAbstractionStructureExistingCreate()
        {
            var Data = _unitOfWork.formGroundWaterAbstractionStructureExisting.GetAllAsync();
            //ViewData["ApplicationBasicDetails"] = Data.Result;
            ViewBag.GroundWaterAbstractionStructureExisting = Data.Result;
            return View();
        }
        [HttpPost]
        public IActionResult GroundWaterAbstractionStructureExistingCreate(Ad_GroundwaterAbstractionStructureExisting ad_GroundwaterAbstractionStructureExisting)
        {
            var Data = _unitOfWork.formGroundWaterAbstractionStructureExisting.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_GroundwaterAbstractionStructureExisting != null)
                {
                    _unitOfWork.formGroundWaterAbstractionStructureExisting.InsertAsync(ad_GroundwaterAbstractionStructureExisting);
                }
            }
            else
            {
                if (ad_GroundwaterAbstractionStructureExisting.GroundwaterAbstractionStructureExistingCode > 0)
                {
                    _unitOfWork.formGroundWaterAbstractionStructureExisting.UpdateAsync(ad_GroundwaterAbstractionStructureExisting);
                }
            }

            return View();
        }

        #endregion

        #region Groundwater Abstraction Structure Proposed
        public IActionResult GroundWaterAbstractionStructureProposedCreate()
        {
            var Data = _unitOfWork.formGroundWaterAbstractionStructureProposed.GetAllAsync();
            //ViewData["ApplicationBasicDetails"] = Data.Result;
            ViewBag.GroundWaterAbstractionStructureProposed = Data.Result;

            return View();
        }
        [HttpPost]
        public IActionResult GroundWaterAbstractionStructureProposedCreate(Ad_GroundwaterAbstractionStructureProposed ad_GroundwaterAbstractionStructureProposed)
        {
            var Data = _unitOfWork.formGroundWaterAbstractionStructureProposed.GetAllAsync();
            if (Data.Result.Count() == 0)
            {
                if (ad_GroundwaterAbstractionStructureProposed != null)
                {
                    _unitOfWork.formGroundWaterAbstractionStructureProposed.InsertAsync(ad_GroundwaterAbstractionStructureProposed);
                }
            }
            else
            {
                if (ad_GroundwaterAbstractionStructureProposed.GroundwaterAbstractionStructureProposedCode > 0)
                {
                    _unitOfWork.formGroundWaterAbstractionStructureProposed.UpdateAsync(ad_GroundwaterAbstractionStructureProposed);
                }
            }

            return View();
        }

        #endregion

        #region Attachments  
        [HttpGet]
        public async Task<IActionResult> AttachmentsCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> GetAllAttachmentsList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formAttachments.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formAttachments.GetAllAsync();
                return Json(data.Result);
            }
        }
        [HttpPost]
        public IActionResult AttachmentsCreate(Ad_Attachments ad_Attachments)
        {
            if (ad_Attachments != null)
            {
                if (ad_Attachments.AttachmentsCode == 0)
                {
                    ad_Attachments.ActionDetail = "INSERT_DATA";
                }
                else
                {
                    ad_Attachments.ActionDetail = "UPDATE_DATA";
                }
                ad_Attachments.isActive = true;
                _unitOfWork.formAttachments.InsertAsync(ad_Attachments);
            }
            return Ok();
        }
        [HttpPost]
        public async Task<JsonResult> DeleteAttachmentIdByID(long AppCode)
        {
            if (AppCode > 0)
            {
                _unitOfWork.formAttachments.DeleteAsync(AppCode);
            }
            return Json("");
        }

        #endregion

        #region ApplicantType done
        [HttpGet]
        public async Task<IActionResult> ApplicantTypeCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicantTypeCreate(ApplicantType applicantType)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicantType.ApplicantTypeCode > 0)
            {
                applicantType.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicantType.UpdateAsync(applicantType);
                return Ok();
            }
            else
            {
                applicantType.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formApplicantType.InsertAsync(applicantType);
                return Ok();
            }

        }
        [HttpPost]
        public async Task<JsonResult> GetApplicantTypeList(long AppCode)
        {

            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicantType.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formApplicantType.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteApplicantTypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicantType.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }

        #endregion

        #region ApplicationPurpose done

        public IActionResult ApplicationPurposeCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ApplicationPurposeCreate(ApplicationPurpose applicationPurpose)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationPurpose.AppPurposeCode > 0)
            {
                applicationPurpose.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationPurpose.UpdateAsync(applicationPurpose);
                return Json("Update Successfully ");
            }
            else
            {
                applicationPurpose.CreatedBy = SessionUser.UserID;
                _unitOfWork.formApplicationPurpose.InsertAsync(applicationPurpose);
                return Json("Added Successfully");
            }

        }
        [HttpPost]
        public async Task<IActionResult> GetApplicationPurposeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicationPurpose.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = await _unitOfWork.formApplicationPurpose.GetAllAsync();
                // var applicationBasicDetails = JsonConvert.SerializeObject(data);
                return Json(data);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteApplicactionPurposebyID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            {

                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationPurpose.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region AreaTypeCategory done
        public IActionResult AreaTypeCategoryCreate()
        {
            var data = _unitOfWork.formAreaTypeCategory.GetAllAsync();
            ViewBag.AreaTypeCategory = data.Result;
            return View();
        }

        [HttpPost]
        public IActionResult AreaTypeCategoryCreate(AreaTypeCategory areaTypeCategory)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (areaTypeCategory.AreaTypeCatCode > 0)
            {
                areaTypeCategory.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formAreaTypeCategory.UpdateAsync(areaTypeCategory);
                return Ok();
            }
            else
            {
                areaTypeCategory.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formAreaTypeCategory.InsertAsync(areaTypeCategory);
                return Ok();
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetAreaTypeCategoryList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formAreaTypeCategory.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formAreaTypeCategory.GetAllAsync();
                return Json(data.Result);
            }

        }

        [HttpPost]
        public async Task<JsonResult> DeleteAreaTypeCategoryByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formAreaTypeCategory.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region ApplicationStatus 
        public IActionResult ApplicationStatusCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ApplicationStatusCreate(ApplicationStatus applicationStatus)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationStatus.AppStatusCode > 0)
            {
                applicationStatus.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationStatus.UpdateAsync(applicationStatus);
                return Ok();
            }
            else
            {
                applicationStatus.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formApplicationStatus.InsertAsync(applicationStatus);
                return Ok();
            }
        }

        public async Task<JsonResult> GetApplicationStatusList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicationStatus.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formApplicationStatus.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteApplicationStatusTypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationStatus.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion 

        #region ApplicationType
        public IActionResult ApplicationTypeCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationTypeCreate(ApplicationType applicationType)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationType.AppTypeCode > 0)
            {
                applicationType.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationType.UpdateAsync(applicationType);
                return Ok();
            }
            else
            {
                applicationType.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formApplicationType.InsertAsync(applicationType);
                return Ok();
            }
        }

        public async Task<JsonResult> GetApplicationTypeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicationType.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formApplicationType.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteApplicationTypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationType.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }

        #endregion

        #region ApplicationTypeCategory
        public IActionResult ApplicationTypeCategoryCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationTypeCategoryCreate(ApplicationTypeCategory applicationTypeCategory)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationTypeCategory.AppTypeCatCode > 0)
            {
                applicationTypeCategory.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationTypeCategory.UpdateAsync(applicationTypeCategory);
                return Ok();
            }
            else
            {
                applicationTypeCategory.CreatedBy = SessionUser.UserID;
                _unitOfWork.formApplicationTypeCategory.InsertAsync(applicationTypeCategory);
                return Ok();
            }

            return Ok();
        }

        public async Task<JsonResult> GetApplicationTypeCategoryList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicationTypeCategory.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formApplicationTypeCategory.GetAllAsync();
                return Json(data.Result);
            }

        }

        [HttpPost]
        public async Task<JsonResult> DeleteApplicationTypeCategoryByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationTypeCategory.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region AreaType
        public IActionResult AreaTypeCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AreaTypeCreate(AreaType areaType)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (areaType.AreaTypeCode > 0)
            {
                areaType.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formAreaType.UpdateAsync(areaType);
                return Ok();
            }
            else
            {
                areaType.CreatedBy = SessionUser.UserID;
                _unitOfWork.formAreaType.InsertAsync(areaType);
                return Ok();
            }
        }

        public async Task<JsonResult> GetAreaTypeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formAreaType.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formAreaType.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteAreaTypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formAreaType.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region Forms

        public IActionResult FormsCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FormsCreate(Forms forms)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (forms.FormCode > 0)
            {
                forms.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formFormDetail.UpdateAsync(forms);
                return Ok();
            }
            else
            {
                forms.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formFormDetail.InsertAsync(forms);
                return Ok();
            }

        }

        public async Task<JsonResult> GetFormsList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formFormDetail.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = await _unitOfWork.formFormDetail.GetAllAsync();
                return Json(data);
            }

        }
        [HttpPost]

        public async Task<JsonResult> DeleteFormsByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formFormDetail.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region GWRequirement
        public IActionResult GWRequirementCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GWRequirementCreate(GWRequirement gWRequirement)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (gWRequirement.GWActivityCode > 0)
            {
                gWRequirement.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formGWRequirement.UpdateAsync(gWRequirement);
                return Ok();
            }
            else
            {
                gWRequirement.CreatedBy = SessionUser.UserID;
                _unitOfWork.formGWRequirement.InsertAsync(gWRequirement);
                return Ok();
            }
        }

        public async Task<JsonResult> GetGWRequirementList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formGWRequirement.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formGWRequirement.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteGWRequirementByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formGWRequirement.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }

        #endregion

        #region LiftingDevice
        public IActionResult LiftingDeviceCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LiftingDeviceCreate(LiftingDevice liftingDevice)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (liftingDevice.LiftingDeviceCode > 0)
            {
                liftingDevice.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formLiftingDevice.UpdateAsync(liftingDevice);
                return Ok();
            }
            else
            {
                liftingDevice.CreatedBy = SessionUser.UserID;
                _unitOfWork.formLiftingDevice.InsertAsync(liftingDevice);
                return Ok();
            }
        }

        public async Task<JsonResult> GetLiftingDeviceList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formLiftingDevice.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formLiftingDevice.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteLiftingDeviceByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formLiftingDevice.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region MSMEType
        public IActionResult MSMETypeCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> MSMETypeCreate(MSMEType mSMEType)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (mSMEType.MSMETypeCode > 0)
            {
                mSMEType.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formMSMEType.UpdateAsync(mSMEType);
                return Ok();
            }
            else
            {
                mSMEType.CreatedBy = SessionUser.UserID;
                _unitOfWork.formMSMEType.InsertAsync(mSMEType);
                return Ok();
            }


        }
        public async Task<JsonResult> GetMSMETypeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formMSMEType.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formMSMEType.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteMSMETypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formMSMEType.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region Quantum
        public IActionResult QuantumCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> QuantumCreate(Quantum quantum)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (quantum.QuantumCode > 0)

            {
                quantum.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formQuantum.UpdateAsync(quantum);
                return Ok();
            }
            else
            {
                quantum.CreatedBy = SessionUser.UserID;
                _unitOfWork.formQuantum.InsertAsync(quantum);
                return Ok();
            }
        }

        public async Task<JsonResult> GetQuantumList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formQuantum.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formQuantum.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteQuantumByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formQuantum.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region TypeOfAbstractionStructure
        public IActionResult TypeOfAbstractionStructureCreate()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TypeOfAbstractionStructureCreate(TypeOfAbstractionStructure typeOfAbstractionStructure)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (typeOfAbstractionStructure.TypeOfAbstStructCode > 0)
            {
                typeOfAbstractionStructure.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formTypeOfAbstractionStructure.UpdateAsync(typeOfAbstractionStructure);
                return Ok();
            }
            else
            {
                typeOfAbstractionStructure.CreatedBy = SessionUser.UserID;
                _unitOfWork.formTypeOfAbstractionStructure.InsertAsync(typeOfAbstractionStructure);
                return Ok();
            }
        }
        public async Task<JsonResult> GetTypeOfAbstractionStructureList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formTypeOfAbstractionStructure.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formTypeOfAbstractionStructure.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteTypeOfAbstractionStructureByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formTypeOfAbstractionStructure.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region WaterAvailability
        public IActionResult WaterAvailabilityCreate()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> WaterAvailabilityCreate(WaterAvailability waterAvailability)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (waterAvailability.WACode > 0)
            {
                waterAvailability.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterAvailability.UpdateAsync(waterAvailability);
                return Ok();
            }
            else
            {
                waterAvailability.CreatedBy = SessionUser.UserID;
                _unitOfWork.formWaterAvailability.InsertAsync(waterAvailability);
                return Ok();
            }
        }

        public async Task<JsonResult> GetWaterAvailabilityList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formWaterAvailability.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formWaterAvailability.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteWaterAvailabilityByID(long AppCode)
        {

            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterAvailability.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region WaterQuality
        public IActionResult WaterQualityCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> WaterQualityCreate(WaterQuality waterQuality)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (waterQuality.WaterQualityCode > 0)
            {
                waterQuality.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterQuality.UpdateAsync(waterQuality);
                return Ok();
            }
            else
            {
                waterQuality.CreatedBy = SessionUser.UserID;
                _unitOfWork.formWaterQuality.InsertAsync(waterQuality);
                return Ok();
            }
        }

        public async Task<JsonResult> GetWaterQualityList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formWaterQuality.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formWaterQuality.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteWaterQualityByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterQuality.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region WaterRequirmentActivity
        public IActionResult WaterRequirmentActivityCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> WaterRequirmentActivityCreate(WaterRequirementActivity waterRequirementActivity)
        {
            if (waterRequirementActivity.WaterRequirementActivityCode > 0)
            {
                _unitOfWork.formWaterRequirementActivity.UpdateAsync(waterRequirementActivity);
                return Ok();
            }
            else
            {
                _unitOfWork.formWaterRequirementActivity.InsertAsync(waterRequirementActivity);
                return Ok();
            }
        }

        public async Task<JsonResult> GetWaterRequirmentActivityList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formWaterRequirementActivity.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = await _unitOfWork.formWaterRequirementActivity.GetAllAsync();
                return Json(data);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteWaterRequirmentActivityByID(long AppCode)
        {
            if (AppCode > 0)
            {
                _unitOfWork.formWaterRequirementActivity.DeleteAsync(AppCode);
            }
            return Json("");
        }
        #endregion

        #region WaterRequirementCategory
        [HttpGet]
        public async Task<IActionResult> WaterRequirementCategoryCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> WaterRequirementCategoryCreate(WaterRequirementCategory waterRequirementCategory)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (waterRequirementCategory.WaterRequirementCategoryCode > 0)
            {
                waterRequirementCategory.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterRequirementCategory.UpdateAsync(waterRequirementCategory);
                return Ok();
            }
            else
            {
                waterRequirementCategory.CreatedBy = SessionUser.UserID;
                _unitOfWork.formWaterRequirementCategory.InsertAsync(waterRequirementCategory);
                return Ok();
            }

        }
        [HttpPost]
        public async Task<JsonResult> GetWaterRequirementCategoryList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formWaterRequirementCategory.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formWaterRequirementCategory.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteWaterRequirementCategoryByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formWaterRequirementCategory.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }

        #endregion

        #region OfficeType
        [HttpGet]
        public async Task<IActionResult> OfficeTypeCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> OfficeTypeCreate(OfficeType officeType)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (officeType.OfficeTypeID > 0)
            {
                officeType.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formOfficeType.UpdateAsync(officeType);
                return Ok();
            }
            else
            {
                officeType.CreatedBy = SessionUser.UserID;
                _unitOfWork.formOfficeType.InsertAsync(officeType);
                return Ok();
            }

        }
        [HttpPost]
        public async Task<JsonResult> GetOfficeTypeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formOfficeType.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = _unitOfWork.formOfficeType.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<JsonResult> DeleteOfficeTypeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formOfficeType.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }

        #endregion

        #region Office
        [HttpGet]
        public async Task<IActionResult> OfficeCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> OfficeCreate(Office office)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            String errormsg = "";
            if (office.OfficeID > 0)
            {
                office.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formOffice.UpdateAsync(office);
                return Ok();
            }
            else
            {
                office.CreatedBy = SessionUser.UserID;
                _unitOfWork.formOffice.InsertAsync(office);
                errormsg = office.ErrorMessage;
                if (office.OutputID == 0)
                {
                    //ViewData["msg"] = errormsg;
                    return Json(new { status = errormsg });
                }
                else
                {
                    //ViewData["msg"] = errormsg;
                    return Json(new { status = errormsg });

                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetOfficeList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formOffice.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = _unitOfWork.formOffice.GetAllAsync();
                return Json(data.Result);
            }

        }
        [HttpPost]
        public async Task<IActionResult> DeleteOfficeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formOffice.DeleteAsync(AppCode);
                return Ok();
            }
            return Ok();
        }

        #endregion

        #region EvaluationStageValidate
        public IActionResult EvaluationStageValidateCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> EvaluationStageValidateCreate(EvaluationStageValidate evaluationStageValidate)
        {
            if (evaluationStageValidate.IN_Is_EvaluationStageDetails_ID > 0)
            {
                _unitOfWork.formEvaluationStageValidate.UpdateAsync(evaluationStageValidate);
                return Ok();
            }
            else
            {
                _unitOfWork.formEvaluationStageValidate.InsertAsync(evaluationStageValidate);
                return Ok();
            }


        }
        [HttpPost]
        public async Task<JsonResult> GetEvaluationStageValidateList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formEvaluationStageValidate.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = await _unitOfWork.formEvaluationStageValidate.GetAllAsync();
                return Json(data);
            }

        }

        [HttpPost]
        public async Task<JsonResult> DeleteEvaluationStageValidateByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formEvaluationStageValidate.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region RegionalOffice
        public IActionResult RegionalOfficeCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegionalOfficeCreate(RegionalOffice regionalOffice)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (regionalOffice.RegionalOffCode > 0)
            {
                regionalOffice.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formRegionalOffice.UpdateAsync(regionalOffice);
                return Ok();
            }
            else
            {
                regionalOffice.CreatedBy = SessionUser.UserID;
                _unitOfWork.formRegionalOffice.InsertAsync(regionalOffice);
                return Ok();
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetRegionalOfficeList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formRegionalOffice.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = await _unitOfWork.formRegionalOffice.GetAllAsync();
                return Json(data);
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeletRegionalOfficeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formRegionalOffice.DeleteAsync(AppCode);
                return Ok();
            }
            return Ok();
        }

        #endregion

        #region ApplicationLink
        public IActionResult ApplicationLinkCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationLinkCreate(ApplicationMenu applicationMenu)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationMenu.ApplicationLinkID > 0)
            {
                applicationMenu.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationLink.UpdateAsync(applicationMenu);
                return Ok();
            }
            else
            {
                applicationMenu.CreatedBy = SessionUser.UserID;
                _unitOfWork.formApplicationLink.InsertAsync(applicationMenu);
                return Ok();
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetApplicationLinkList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formApplicationLink.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = await _unitOfWork.formApplicationLink.GetAllAsync();
                return Json(data);
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplicationLinkByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationLink.DeleteAsync(AppCode);
                return Ok();
            }
            return Ok();
        }
        #endregion

        #region Mapping_Role_ApplicationMenu       
        public IActionResult MappingRoleApplicationLinkCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> MappingRoleApplicationLinkCreate(Mapping_Role_Applicationmenu mappingRoleApplicationLink)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);


            mappingRoleApplicationLink.CreatedBy = SessionUser.UserID;
            //var dt= await _unitOfWork.formMappingRoleApplicationLink.InsertAsync(mappingRoleApplicationLink);
            _unitOfWork.formMappingRoleApplicationLink.InsertAsync(mappingRoleApplicationLink);
            return Ok();

        }

        [HttpPost]
        public async Task<IActionResult> GetMappingRoleApplicationLinkList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formMappingRoleApplicationLink.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = await _unitOfWork.formMappingRoleApplicationLink.GetAllAsync();
                return Json(data);
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeleteMappingRoleApplicationLinkByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode >= 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formMappingRoleApplicationLink.DeleteAsync(AppCode, ModifiedBy);
                return Ok();
            }
            return Ok();
        }
        #endregion

        #region Fix Charge
        public IActionResult ApplicationChargeCreate()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplicationChargeCreate(M_ApplicationCharge applicationCharge)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (applicationCharge.Id > 0)
            {
                applicationCharge.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationCharge.UpdateAsync(applicationCharge);
                return Ok();
            }
            else
            {
                applicationCharge.CreatedBy = Convert.ToInt32(SessionUser.UserID);
                _unitOfWork.formApplicationCharge.InsertAsync(applicationCharge);
                return Ok();
            }

        }

        public async Task<JsonResult> GetApplicationChargeList(long AppCode)
        {
            if (AppCode != 0)
            {
                var dataFind = await _unitOfWork.formApplicationCharge.FindAsync(AppCode);
                return Json(dataFind);
            }
            else
            {
                var data = await _unitOfWork.formApplicationCharge.GetAllAsync();
                var modifiedData = data.Select(x => new
                {
                    Id = x.Id,
                    //ChargeHeadID = x.ChargeHeadID,
                    ChargeDesc = x.ChargeDesc,
                    Fees = x.Fees,
                    IsValid = x.IsValid ? "Active" : "Inactive",
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                });
                return Json(modifiedData);
            }

        }
        [HttpPost]

        public async Task<JsonResult> DeleteApplicationChargeByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formApplicationCharge.DeleteAsync(AppCode, ModifiedBy);
            }
            return Json("");
        }
        #endregion

        #region Inst_Goverments

        public IActionResult Inst_govermentCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Inst_govermentCreate(Inst_Governments inst_Governments)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (inst_Governments.Id > 0)
            {
                inst_Governments.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Governments.UpdateAsync(inst_Governments);
                return Ok();
            }
            else
            {
                inst_Governments.CreatedBy = SessionUser.UserID;
                _unitOfWork.formInst_Governments.InsertAsync(inst_Governments);
                return Ok();
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetInst_govermentList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formInst_Governments.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = _unitOfWork.formInst_Governments.GetAllAsync();
                return Json(data.Result);
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeleteInst_govermentByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Governments.DeleteAsync(AppCode, ModifiedBy);
                return Ok();
            }
            return Ok();
        }


        #endregion

        #region Inst_Ministry
        public IActionResult Inst_MinistryCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Inst_MinistryCreate(Inst_Ministry inst_Ministry)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (inst_Ministry.Id > 0)
            {
                inst_Ministry.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Ministry.UpdateAsync(inst_Ministry);
                return Ok();
            }
            else
            {
                inst_Ministry.CreatedBy = SessionUser.UserID;
                _unitOfWork.formInst_Ministry.InsertAsync(inst_Ministry);
                return Ok();
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetInst_MinistryList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formInst_Ministry.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = await _unitOfWork.formInst_Ministry.GetAllAsync();
                return Json(data);
            }

        }


        [HttpPost]
        public async Task<IActionResult> DeleteInst_MinistryByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Ministry.DeleteAsync(AppCode, ModifiedBy);
                return Ok();
            }
            return Ok();
        }


        #endregion

        #region Inst_Departments
        public IActionResult Inst_DepartmentCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Inst_DepartmentCreate(Inst_Departments inst_Departments)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (inst_Departments.Id > 0)
            {
                inst_Departments.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Departments.UpdateAsync(inst_Departments);
                return Ok();
            }
            else
            {
                inst_Departments.CreatedBy = SessionUser.UserID;
                _unitOfWork.formInst_Departments.InsertAsync(inst_Departments);
                return Ok();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetInst_DepartmentList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formInst_Departments.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = _unitOfWork.formInst_Departments.GetAllAsync();
                return Json(data.Result);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Inst_DepartmentByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Departments.DeleteAsync(AppCode, ModifiedBy);
                return Ok();
            }
            return Ok();
        }
        #endregion

        #region Inst_Office_Organization
        public IActionResult Inst_Office_OrganizationCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Inst_Office_OrganizationCreate(Inst_Office_Organization inst_Office_Organization)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (inst_Office_Organization.Id > 0)
            {
                inst_Office_Organization.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Office_Organization.UpdateAsync(inst_Office_Organization);
                return Ok();
            }
            else
            {
                inst_Office_Organization.CreatedBy = SessionUser.UserID;
                _unitOfWork.formInst_Office_Organization.InsertAsync(inst_Office_Organization);
                return Ok();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetInst_Office_OrganizationList(long AppCode)
        {
            if (AppCode > 0)
            {
                var Finddata = await _unitOfWork.formInst_Office_Organization.FindAsync(AppCode);
                return Json(Finddata);
            }
            else
            {
                var data = _unitOfWork.formInst_Office_Organization.GetAllAsync();
                return Json(data.Result);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Inst_Office_OrganizationByID(long AppCode)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);
            if (AppCode > 0)
            {
                long ModifiedBy = SessionUser.UserID;
                _unitOfWork.formInst_Office_Organization.DeleteAsync(AppCode, ModifiedBy);
                return Ok();
            }
            return Ok();
        }
        #endregion

        public async Task<IActionResult> MovementHistoryReport()
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                var result = await _movementHistroyReport.Sp_MovementHistoryReport("ONLOAD", DateTime.Now, DateTime.Now, "");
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
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        [HttpPost]
        public async Task<IActionResult> MovementHistoryReport(string ApplicationCode, string FromDate, string ToDate)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "ON_APPLICATION_CODE";
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                if (ApplicationCode == "" || ApplicationCode == null)
                {
                    Type = "BETWEEN_DATE";
                    From = Convert.ToDateTime(FromDate);
                    To = Convert.ToDateTime(ToDate);
                }
                if (ApplicationCode == "" || ApplicationCode == null && FromDate == null && ToDate == null)
                {
                    Type = "ONLOAD";
                    From = DateTime.Now;
                    To = DateTime.Now;
                }
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, From, To, ApplicationCode);
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    ViewBag.AppCode = ApplicationCode;
                    ViewBag.FromDate = FromDate;
                    ViewBag.ToDate = ToDate;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = result.Item2;
                    TempData["ReturnMessage"] = result.Item3;
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        public async Task<IActionResult> MovementHistoryDetails(string ApplicationCode)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "HISTORY_DETAIL";
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, DateTime.Now, DateTime.Now, ApplicationCode);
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
                    return View(result.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        #region Inst_Office_Organization
        public async Task<IActionResult> EAC(long AppCode, string AppNo)
        {
            try
            {
                var Data = await _unitOfWork.formEAC.SP_IN_EAC_CountUpgrade(AppCode, AppNo);

                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                long ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (Data.Item2 != 0)
                {
                    ViewData["ReturnValue"] = Data.Item2;
                    ViewData["ReturnMessage"] = Data.Item3;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Item1);
            }
            catch (Exception Ex)
            {

                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = Ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> EAC(ApplicationBasicDetails applicationBasicDetails, long ApplicationCode, int EACCount)
        {
            try
            {
                var Data = await _unitOfWork.formEAC.SP_IN_EAC_CountUpgrade(applicationBasicDetails, ApplicationCode, EACCount);
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                long ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {

                    ViewData["ReturnValue"] = Data.Item2;
                    ViewData["ReturnMessage"] = Data.Item3;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                    var Data1 = await _unitOfWork.formEAC.SP_IN_EAC_CountUpgrade(0, "");
                    return View(Data1.Item1);
                }
                return View();
            }
            catch (Exception Ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = Ex.Message;
                return View();
            }

        }
        #endregion

        #region AquiferType
        public async Task<IActionResult> GetAllAquiferType()
        {
            try
            {
                var data = await _unitOfWork.formAquiferType.GetAquiferType(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> AquiferTypeCreate(long id, string Mode)
        {
            M_AquiferType objData = new M_AquiferType();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formAquiferType.GetAquiferType(id);
                    objData = data.Item1.FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }
        [HttpPost]
        public async Task<IActionResult> AquiferTypeCreate(M_AquiferType m_Aquifer)
        {
            try
            {
                M_AquiferType objData = new M_AquiferType();
                if (m_Aquifer.Mode == "Delete")
                {
                    m_Aquifer.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formAquiferType.UpsertM_AquiferType(m_Aquifer);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllAquiferType");
                }
                else
                {
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }





        }


        #endregion

        #region M_MajorAquifer
        public async Task<IActionResult> GetAllMajorAquifer()
        {
            try
            {
                var data = await _unitOfWork.formMajorAquifer.GetMajorType(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> MajorAquiferCreate(long id, string Mode)
        {
            M_MajorAquifer objData = new M_MajorAquifer();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formMajorAquifer.GetMajorType(id);
                    objData = data.Item1.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }
        [HttpPost]
        public async Task<IActionResult> MajorAquiferCreate(M_MajorAquifer m_Major)
        {
            try
            {
                M_MajorAquifer objData = new M_MajorAquifer();
                if (m_Major.Mode == "Delete")
                {
                    m_Major.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formMajorAquifer.UpsertM_MajorAquifer(m_Major);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllMajorAquifer");
                }
                else
                {
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }





        }
        #endregion

        #region PrincipalAquifier
        public async Task<IActionResult> GetAllPrincipalAquifier()
        {
            try
            {
                var data = await _unitOfWork.formPrincipalAquifer.GetPrincipalAquifers(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> PrincipalAquifierCreate(long id, string Mode)
        {
            M_PrincipalAquifer objData = new M_PrincipalAquifer();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formPrincipalAquifer.GetPrincipalAquifers(id);
                    objData = data.Item1.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }
        [HttpPost]
        public async Task<IActionResult> PrincipalAquifierCreate(M_PrincipalAquifer m_Principal)
        {
            try
            {
                M_PrincipalAquifer objData = new M_PrincipalAquifer();
                if (m_Principal.Mode == "Delete")
                {
                    m_Principal.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formPrincipalAquifer.UpsertM_PrincipalAquifer(m_Principal);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllPrincipalAquifier");
                }
                else
                {
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion

        public async Task<IActionResult> MovementHistoryView()
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                var result = await _movementHistroyReport.Sp_MovementHistoryReport("ONLOAD", DateTime.Now, DateTime.Now, "");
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
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        [HttpPost]
        public async Task<IActionResult> MovementHistoryView(string ApplicationCode, string FromDate, string ToDate)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "ON_APPLICATION_CODE";
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                if (ApplicationCode == "" || ApplicationCode == null)
                {
                    Type = "BETWEEN_DATE";
                    From = Convert.ToDateTime(FromDate);
                    To = Convert.ToDateTime(ToDate);
                }
                var result = await _movementHistroyReport.Sp_MovementHistoryReport(Type, From, To, ApplicationCode);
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
                    return View(ListMH);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        public async Task<IActionResult> MovementHistoryViewDetails(string ApplicationCode)
        {
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                string Type = "HISTORY_DETAIL";
                var result = await _movementHistroyReport.Sp_Rpt_MovementHistoryView(Type, DateTime.Now, DateTime.Now, ApplicationCode);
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
                    return View(result.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(ListMH);
            }

        }

        #region MonitoringType
        public async Task<IActionResult> GetAllMonitoringType()
        {
            try
            {
                var data = await _unitOfWork.formMonitoringType.GetMonitoringType(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> MonitoringTypeCreate(long id, string Mode)
        {
            M_MonitoringType objData = new M_MonitoringType();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formMonitoringType.GetMonitoringType(id);
                    objData = data.Item1.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }

        [HttpPost]
        public async Task<IActionResult> MonitoringTypeCreate(M_MonitoringType m_monitoringType)
        {
            try
            {
                M_MonitoringType objData = new M_MonitoringType();
                if (m_monitoringType.Mode == "Delete")
                {
                    m_monitoringType.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formMonitoringType.UpsertM_MonitoringType(m_monitoringType);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllMonitoringType");
                }
                else
                {
                    ViewData["msg"] = rdata.Item2;
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion

        #region MonitoringStructureType
        public async Task<IActionResult> GetAllMonitoringStructureType()
        {
            try
            {
                var data = await _unitOfWork.formMonitoringStructureType.GetMonitoringStructureType(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> MonitoringStructureTypeCreate(long id, string Mode)
        {
            M_MonitoringStructureType objData = new M_MonitoringStructureType();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formMonitoringStructureType.GetMonitoringStructureType(id);
                    objData = data.Item1.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }

        [HttpPost]
        public async Task<IActionResult> MonitoringStructureTypeCreate(M_MonitoringStructureType m_monitoringStructure)
        {
            try
            {
                M_MonitoringStructureType objData = new M_MonitoringStructureType();
                if (m_monitoringStructure.Mode == "Delete")
                {
                    m_monitoringStructure.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formMonitoringStructureType.UpsertM_MonitoringStructureType(m_monitoringStructure);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllMonitoringStructureType");
                }
                else
                {
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }
        #endregion

        #region M_Attachment
        public IActionResult M_attachmentCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> M_attachmentCreate(M_Attachment m_Attachment)
        {
            var data = HttpContext.Session.GetString("SessionUser");
            var SessionUser = JsonConvert.DeserializeObject<Users>(data);

            if (m_Attachment.AttachmentCode > 0)
            {
                m_Attachment.ModifiedBy = SessionUser.UserID;
                _unitOfWork.formM_Attachement.UpdateAsync(m_Attachment);
            }
            return Ok();
        }

        public async Task<IActionResult> GetAttachment(long id)
        {
            if (id > 0)
            {
                var Finddata = await _unitOfWork.formM_Attachement.FindAsync(id);
                return Json(Finddata.Item1);
            }
            else
            {
                var data = await _unitOfWork.formM_Attachement.Getallasync();
                return Json(data.Item1);
            }
            return Ok();
        }

        #endregion

        #region RenewalQuantamConditions
        public async Task<IActionResult> GetAllRenewalQuantamConditions()
        {
            try
            {
                var data = await _unitOfWork.formRenewal_Quantum_Conditions.GetRenewalQuantamCondition(0);
                return View(data.Item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public async Task<IActionResult> RenewalQuantamConditionsCreate(long id, string Mode)
        {
            Renewal_Quantum_Conditions objData = new Renewal_Quantum_Conditions();
            try
            {
                if (id > 0)
                {
                    var data = await _unitOfWork.formRenewal_Quantum_Conditions.GetRenewalQuantamCondition(id);
                    objData = data.Item1.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return View();
            }
            objData.Mode = Mode;
            return View(objData);

        }

        [HttpPost]
        public async Task<IActionResult> RenewalQuantamConditionsCreate(Renewal_Quantum_Conditions renewal_Quantum_Conditions)
        {
            try
            {
                Renewal_Quantum_Conditions objData = new Renewal_Quantum_Conditions();
                if (renewal_Quantum_Conditions.Mode == "Delete")
                {
                    renewal_Quantum_Conditions.IsDeleted = true;
                }
                var rdata = await _unitOfWork.formRenewal_Quantum_Conditions.UpsertRenewalQuantamCondition(renewal_Quantum_Conditions);
                if (rdata.Item1 != 0)
                {
                    if (rdata.Item1 == 1)
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    else
                    {
                        TempData["msg"] = rdata.Item2;
                    }
                    objData.Mode = "Submit";
                    return RedirectToAction("GetAllRenewalQuantamConditions");
                }
                else
                {
                    objData.Mode = "Submit";
                    return View(objData);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        #endregion

        public async Task<IActionResult> GetErrorData()
        {
            List<ApplicationFinalSubmission_onError> listonerror = new List<ApplicationFinalSubmission_onError>();
            try
            {
                var data = await _unitOfWork.formfinalSubmission_OnError.GetSubMissionOnError("GETDATA", "", null, null, "");
                if (data.Item2 == 1)
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    return View(data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    return View(listonerror);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(listonerror);
            }
        }


        [HttpPost]
        public async Task<IActionResult> GetErrorData(string ApplicationCode, string OfficeID, string FromDate, string ToDate)
        {
            List<ApplicationFinalSubmission_onError> listonerror = new List<ApplicationFinalSubmission_onError>();
            try
            {
                string Type = "ON_ApplicationCode";
                DateTime? From = null;
                DateTime? To = null;

                if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                {

                    From = Convert.ToDateTime(FromDate);
                    To = Convert.ToDateTime(ToDate);
                }

                if (string.IsNullOrEmpty(ApplicationCode))
                {
                    Type = "";
                }

                var data = await _unitOfWork.formfinalSubmission_OnError.GetSubMissionOnError("GETDATA", OfficeID, Convert.ToDateTime(FromDate), Convert.ToDateTime(ToDate), ApplicationCode);

                if (data.Item2 == 1)
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    return View(data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    return View(listonerror);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(listonerror);
            }

        }

        #region Rebate report forword HOD and EO File Send 
        public async Task<IActionResult> RebateReport(string ApplicationCode, string FromDate, string ToDate)
        {
            try
            {
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                From = Convert.ToDateTime(FromDate);
                To = Convert.ToDateTime(ToDate);

                var Data = await _unitOfWork.formEAC.SP_IN_Rebate_All(ApplicationCode, FromDate, ToDate);

                if (Data.Item2 != 0)
                {
                    ViewBag.dataList = Data.Item1;
                    ViewBag.AppCode = ApplicationCode;
                    ViewBag.FromDate = FromDate;
                    ViewBag.ToDate = ToDate;
                }
                else
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                }
                return View();
            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message;
                return View();
            }
        }

        #endregion

        #region Recommended Change Quantum report forword HOD and EO File Send 
        public async Task<IActionResult> RecommendedChangeQuantumReport(string ApplicationCode, string FromDate, string ToDate)
        {
            try
            {
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                From = Convert.ToDateTime(FromDate);
                To = Convert.ToDateTime(ToDate);

                var Data = await _unitOfWork.formEAC.SP_IN_RecommendedChangeQuantum_All(ApplicationCode, FromDate, ToDate);

                if (Data.Item2 != 0)
                {
                    ViewBag.dataList = Data.Item1;
                    ViewBag.AppCode = ApplicationCode;
                    ViewBag.FromDate = FromDate;
                    ViewBag.ToDate = ToDate;
                }
                else
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                }
                return View();
            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message;
                return View();
            }
        }

        #endregion

        public async Task<IActionResult> PendingChargeVerification(string ApplicationCode, string FromDate, string ToDate)
        {
            List<PendingChargeVerification> listerror = new List<PendingChargeVerification>();
            try
            {
                //DateTime From = DateTime.Now;
                //DateTime To = DateTime.Now;
                //From = Convert.ToDateTime(FromDate);
                //To = Convert.ToDateTime(ToDate);
                var data = await _unitOfWork.formpendingChargeVerification.GetPendingChargeVerification(ApplicationCode, FromDate, ToDate, "GETDATA");
                if (data.Item2 == 1)
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    ViewBag.AppCode = ApplicationCode;
                    ViewBag.FromDate = FromDate;
                    ViewBag.ToDate = ToDate;
                    return View(data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                    return View(listerror);
                }
            }

            catch (Exception Ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = Ex.Message;
                return View(listerror);
            }

        }

        #region DRAFT APPLICATION DELETED (ANKUR 07-101-2024)

        public async Task<IActionResult> DraftApplicationDeleted()
        {
            try
            {
                var userID = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var data = await _unitOfWork1.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
                var resultD = await _unitOfWork.formApplicationBasicDetails.GetAllApplicationListForDelete();
                if (resultD.Item2 == 1)
                {
                    foreach (var attachment in resultD.Item1)
                    {
                        if (attachment.NocFilePath != null)
                        {
                            attachment.NocFilePath = Models.CheckFile.Encrypt(attachment.NocFilePath);
                        }
                        if (attachment.PaymentReceiptFilePath != null)
                        {
                            attachment.PaymentReceiptFilePath = Models.CheckFile.Encrypt(attachment.PaymentReceiptFilePath);
                        }
                    }
                    List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
                    resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork1.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    ListOfData = resultD.Item1.Where(x => x.Submitted == null || x.Submitted == 0 || x.Submitted == 1).ToList();
                    ViewBag.CompanyProfile = data;
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(ListOfData);
                }
                else
                {
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(resultD.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        #endregion

        #region UPDATE GEOLOGY (ANKUR 10-10-2024)

        public async Task<IActionResult> UpdateGeology()
        {
            try
            {
                var userID = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var data = await _unitOfWork1.CompanyRepository.GetUserByIDCompanyList(Convert.ToInt32(userID));
                var resultD = await _unitOfWork.formApplicationBasicDetails.GetAllApplicationListForUpdateGeology();
                if (resultD.Item2 == 1)
                {
                    foreach (var attachment in resultD.Item1)
                    {
                        if (attachment.NocFilePath != null)
                        {
                            attachment.NocFilePath = Models.CheckFile.Encrypt(attachment.NocFilePath);
                        }
                        if (attachment.PaymentReceiptFilePath != null)
                        {
                            attachment.PaymentReceiptFilePath = Models.CheckFile.Encrypt(attachment.PaymentReceiptFilePath);
                        }
                    }
                    List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
                    resultD.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork1.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    ListOfData = resultD.Item1.Where(x => x.ActionId == 2).ToList();
                    await GetAllGeology();
                    ViewBag.CompanyProfile = data;
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(ListOfData);
                }
                else
                {
                    TempData["ReturnValue"] = resultD.Item2;
                    TempData["ReturnMessage"] = resultD.Item3;
                    return View(resultD.Item1);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGeology(Int64 applicationCode, int Geology)
        {
            var resultD = await _unitOfWork.formApplicationBasicDetails.UpdateGeology(applicationCode, Geology);

            if (resultD.Item1 == 1)
            {
                TempData["ToastrStatus"] = "success";
                TempData["ToastrMessage"] = "Geology Updated Successfully";
            }

            return Json(new { success = TempData["ToastrStatus"], message = TempData["ToastrMessage"] });
        }

        public async System.Threading.Tasks.Task GetAllGeology()
        {
            try
            {
                var data = await _unitOfWork1.CommonRepository.SP_M_GetGeology();
                if (data.Item2 == 1)
                {
                    ViewBag.AllGeology = data.Item1;
                }
                else
                {
                    TempData["Return_Error"] = data.Item3;
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
        }
        #endregion

        #region ExternalUser
        public async Task<IActionResult> ExternalUser(string FromDate, string ToDate)
        {
            List<Users> externalUser = new List<Users>();
            try
            {
                DateTime From = DateTime.Now;
                DateTime To = DateTime.Now;
                From = Convert.ToDateTime(FromDate);
                To = Convert.ToDateTime(ToDate);
                var data = await _unitOfWork.formExternalUser.GetExternalUser(FromDate, ToDate);
                if (data.Item2 != 0)
                {
                    ViewBag.dataList = data.Item1;
                }
                else
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
                }
                return View();
            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message;
                return View();
            }
        }
        #endregion

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> RptGetOrgDashBoardofficeStateDistrictWise(int OfficeId, int StateCode, int DistrictCode, int ApplicationTypeCode, string Query)
        {
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();
            try
            {

                var result = await _formApplicationBasicDetails.Rpt_GetOrgDashBoard_office_State_DistrictWise(OfficeId, StateCode, DistrictCode, ApplicationTypeCode, Query);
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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {

                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }


        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> GetDetailsofficeStateDistrictWise(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int UserID, int StateCode, string Query, string Pending)
        {
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();
            ViewBag.Query = Query;
            ViewBag.UserId = UserID;
            ViewBag.AppType = ApplicationTypeCode;
            try
            {

                if (Pending == "pending")
                {
                    var result2 = await _formApplicationBasicDetails.PendingReportDetails(
                        FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                        DistrictCode, UserID, StateCode, Query);


                    if (result2.Item2 == 1)
                    {
                        TempData["ReturnValue"] = result2.Item2;
                        TempData["ReturnMessage"] = result2.Item3;
                        return View(result2.Item1);
                    }
                    else
                    {
                        TempData["ReturnValue"] = result2.Item2;
                        TempData["ReturnMessage"] = result2.Item3;
                        return View(dataList);
                    }
                }
                var result = await _formApplicationBasicDetails.Sp_Get_office_State_DistrictWiseDetails(
                    FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                    DistrictCode, StateCode, Query);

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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }


        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> GetOfficerDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query, string Pending, int RoleID)
        {
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();
            ViewBag.Query = Query;
            ViewBag.Role_Id = RoleID;
            ViewBag.OfficeId_ForB = OfficeId;
            try
            {
                var result = await _formApplicationBasicDetails.GetOfficerDetailsByOffice(
                FromDate, ToDate, OfficeId, ApplicationTypeCode, ApplicationStatus,
                DistrictCode, StateCode, Query, RoleID);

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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }

        public ActionResult ApplicationAssign()
        {
            return View();
        }
        public async Task<IActionResult> Getinternaluser(int OfficeID, int RoleID)
        {
            var data = await _user_Internal.GetAllUserInternal(OfficeID, RoleID);

            var users = data.Item1.Select(u => new
            {
                userID = u.UserID,
                email = u.Email
            }).ToList();
            return Json(users); 
        }

        public async Task<IActionResult> GetinternaluserForToUser(int OfficeID, int RoleID)
        {
            var data = await _user_Internal.GetAllUserInternalForToUser(OfficeID, RoleID);

            var users = data.Item1.Select(u => new
            {
                userID = u.UserID,
                email = u.Email
            }).ToList();

            return Json(users);

        }

		public async Task<IActionResult> GetProjectName(int UserID, int RoleId, string ApplicationMove)
        {
			var data = await _unitOfWork.formapplicationAssign.GetProjectNamebyUserID(UserID, RoleId, ApplicationMove);
            var projectDetails = data.Item1.Select(p => new { ApplicationCode = p.ApplicationCode, ProjectName = p.ProjectName }).ToList();
            return Json(projectDetails);
        }

        [HttpPost]
        public async Task<IActionResult> AssignProject(string allApplicationCode, int FromUserID, int ToUserID, int RoleID, string ApplicationMove)
        {
            try
            {
                var applicationCodesList = new List<string>();
                applicationCodesList = allApplicationCode.Split(',').ToList();
                // applicationCodesList.AddRange(allApplicationCode);
                var data = await _unitOfWork.formapplicationAssign.UpdateTouserID(applicationCodesList, FromUserID, ToUserID, RoleID, ApplicationMove);
                if (data.Item1 == 1)
                {
                    TempData["Return_Success"] = data.Item2;
                    return View("ApplicationAssign");
                }
                else
                {
                    TempData["Return_Success"] = data.Item2;
                    return View("ApplicationAssign");
                }

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View("ApplicationAssign");
            }

        }


        [HttpGet]
        public async Task<IActionResult> GenerateVerification_Invoice()
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {

                var result = await _unitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(0, 0, "GetALL");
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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {

                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }



        //[HttpGet]
        //public async System.Threading.Tasks.Task<IActionResult> GenerateNocapVerification_Invoice(long ApplicationCode, long InvoiceId)
        //{
        //    try
        //    {
        //        string StateCode;
        //        int ReturnValue = 0;
        //        string ReturnMessage = "";
        //        var ApplicationBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(ApplicationCode, InvoiceId, "Invoice");
        //        string mimeType = "application/pdf";
        //        string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoice.rdlc";
        //        var localReport = new LocalReport(reportPath);
        //        localReport.AddDataSource("DS_Invoice", ApplicationBasicDetails.Item1);
        //        var res = localReport.Execute(RenderType.Pdf, 1, null, mimeType);
        //        StateCode = ApplicationBasicDetails.Item1[0].StateCode.ToString();
        //        using (MemoryStream ms = new MemoryStream())
        //        {

        //            byte[] pdfBytes = res.MainStream.ToArray();

        //            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
        //            // Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
        //            //var UserId = 3;

        //            string filename = ApplicationCode + "_" + InvoiceId + "_Invoice.pdf"; // Change the filename if needed
        //            string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");

        //            if (!Directory.Exists(folderpath))
        //            {
        //                Directory.CreateDirectory(folderpath);
        //            }

        //            string filePath = Path.Combine(folderpath, filename);
        //            string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice", filename);
        //            string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");

        //            // Save the PDF to the specified folder
        //            System.IO.File.WriteAllBytes(filePath, pdfBytes);

        //            UploadFile objModel = new UploadFile
        //            {
        //                ApplicationCode = ApplicationCode,
        //                FolderPath = filePath1,
        //                FileDrive = appSettings.Value.DriveLocation,
        //                FileType = "Invoice",
        //                isActive = true,
        //                IsDeleted = false,
        //                ReceiptId = InvoiceId.ToString(),
        //                InvoiceId = Convert.ToInt64(InvoiceId)
        //                // CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
        //            };

        //            var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);


        //            if (result.Item2 == 1)
        //            {
        //                // Return the file as a FileResult
        //                // return (true, "Success");
        //                TempData["ReturnValue"] = result.Item2;
        //                TempData["ReturnMessage"] = result.Item3;
        //                return RedirectToAction("GenerateVerification_Invoice");
        //            }
        //            else
        //            {
        //                // return (false, "Fail");
        //                TempData["ReturnValue"] = result.Item2;
        //                TempData["ReturnMessage"] = result.Item3;
        //                return View();

        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //string str = ex.Message + "SavedFileForReceiptID  ex " + ex.InnerException;
        //        //  _ppUnitOfWork.invoiceJournal.add_invoiceLog(lng_AppCode, Convert.ToInt32(StateCode), receiptId, str, "Exception check");

        //        // return (false, ex.Message + " - " + ex.InnerException);
        //        TempData["ReturnValue"] = 0;
        //        TempData["ReturnMessage"] = ex.Message;
        //        return View();
        //    }
        //}


        [HttpGet]
        public async Task<IActionResult> GenerateNocapVerification_Invoice(long ApplicationCode, long InvoiceId)
        {
            try
            {
                var applicationBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(ApplicationCode, InvoiceId, "Invoice");
                applicationBasicDetails.Item1.ForEach(x => x.AmountPendingInWord = eNiwarn.Infrastructure.Data.DataAccess.Common.GenericListToDataTableConverter.ConvertNumberToWords(Convert.ToDouble(x.AmountPending)));
                string mimeType = "application/pdf";
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoice.rdlc";
                var localReport = new LocalReport(reportPath);
                localReport.AddDataSource("DS_Invoice", applicationBasicDetails.Item1);
                var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                string stateCode = applicationBasicDetails.Item1[0].StateCode.ToString();
                byte[] pdfBytes = res.MainStream.ToArray();
                var (returnValue, returnMessage) = await SaveInvoicePdfToFile(ApplicationCode, InvoiceId, stateCode, pdfBytes);

                TempData["ReturnValue"] = returnValue;
                TempData["ReturnMessage"] = returnMessage;
                return RedirectToAction("GenerateVerification_Invoice");

            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        private async Task<(int ReturnValue, string ReturnMessage)> SaveInvoicePdfToFile(long ApplicationCode, long InvoiceId, string StateCode, byte[] pdfBytes)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            string filename = $"{ApplicationCode}_{InvoiceId}_{DateTime.Now.ToString("dd-MM-yyyy")}_Invoice.pdf";
            string folderPath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string filePath = Path.Combine(folderPath, filename);
            string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice", filename);

            try
            {
                System.IO.File.WriteAllBytes(filePath, pdfBytes);

                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = ApplicationCode,
                    FolderPath = filePath1,
                    FileDrive = appSettings.Value.DriveLocation,
                    FileType = "Invoice",
                    isActive = true,
                    IsDeleted = false,
                    ReceiptId = "",
                    InvoiceId = Convert.ToInt64(InvoiceId)
                };

                var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                return (result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                return (0, $"Error saving the file: {ex.Message}");
            }
        }


        public async System.Threading.Tasks.Task<IActionResult> DownLoadRPTWaterRequirmentActivityExcel()
        {
            string mimeType = "application/vnd.ms-excel";
            string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoice.rdlc";
            var dataFind = await _unitOfWork.formWaterRequirementActivity.GetAllAsync();
            DataTable DataList = GenericListToDataTableConverter.ConvertToDataTable<WaterRequirementActivity>(dataFind.ToList());
            var localReport = new LocalReport(reportPath);
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            //parameters.Add("ApplicationCode", "10");
            //localReport.AddDataSource("dsGetAllWaterRequirementActivity", DataList);
            var res = localReport.Execute(RenderType.Excel, 1, null, mimeType);
            return File(res.MainStream, mimeType);
        }
        private async Task<(bool, string)> SavedFileForReceiptID(byte[] pdfFile, long ApplicationCode, long InvoiceId)
        {
            try
            {
                string StateCode;
                int ReturnValue = 0;
                string ReturnMessage = "";
                var ApplicationBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(ApplicationCode, InvoiceId, "Invoice");
                string mimeType = "application/pdf";
                string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoice.rdlc";
                var localReport = new LocalReport(reportPath);
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                localReport.AddDataSource("DS_Invoice", ApplicationBasicDetails.Item1);
                var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                StateCode = ApplicationBasicDetails.Item1[0].StateCode.ToString();
                using (MemoryStream ms = new MemoryStream())
                {
                    byte[] pdfBytes = pdfFile.ToArray();
                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    string filename = ApplicationCode + "_" + InvoiceId + "_Invoice.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");
                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }
                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Invoice");
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = ApplicationCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "Invoice",
                        isActive = true,
                        IsDeleted = false,
                        ReceiptId = InvoiceId.ToString(),
                        InvoiceId = InvoiceId
                    };
                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                    if (result.Item2 == 1)
                    {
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
                return (false, ex.Message + " - " + ex.InnerException);
            }

        }
        private static bool IsPdfFile(IFormFile filePath)
        {
            try
            {
                if (filePath.FileName != "" && filePath.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.OpenReadStream());
                    string fileclass = "";
                    byte[] buffer;
                    buffer = br.ReadBytes(5);
                    var enc = new ASCIIEncoding();
                    var header = enc.GetString(buffer);
                    if (header.Trim() == "%PDF" || header.Trim() == "%PDF-")
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GenerateInvoice_Pending()
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                var result = await _unitOfWork.formInvoiceGenerate_Automatic.SP_Invoice_GenerateNocapVerification_Auto(0, 0, "GetPendingInvoice");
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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }

        [HttpGet]
        public async System.Threading.Tasks.Task<IActionResult> GenerateInvoice_PendingCharge(long ApplicationCode, long InvoiceId)
        {
            try
            {
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ObjAppBasicDetails = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                eNiwarn.Domain.Entities.PP.ApplicationBasicDetails ApplicationBasicDetails = new eNiwarn.Domain.Entities.PP.ApplicationBasicDetails();
                string StateCode;

                var Norm_Data = await _unitOfWork.formInvoiceGenerate_Automatic.GenerateInvoice_PendingCharge(ApplicationCode, InvoiceId, "GeneratePendingInvoice");
                ApplicationBasicDetails = Norm_Data.Item1;
                ObjAppBasicDetails.Add(Norm_Data.Item1); 

                decimal TotalFinalPaidAmount = 0;
                TotalFinalPaidAmount = ApplicationBasicDetails.pFMS_HeadWiseFinalPayment.Sum(x => x.FinalPaidAmount);
                ApplicationBasicDetails.pFMS_HeadWiseFinalPayment.ForEach(x => x.FinalPaidAmountInWord = eNiwarn.Infrastructure.Data.DataAccess.Common.GenericListToDataTableConverter.ConvertNumberToWords(Convert.ToDouble(TotalFinalPaidAmount)));

                string mimeType = "application/pdf";
                    string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\GenerateInvoiceWithDetails.rdlc";
                    var localReport = new LocalReport(reportPath);
                    Dictionary<string, string> Rparam = new Dictionary<string, string>();
                    localReport.AddDataSource("DS_GenerateInvoiceWithDetails", ObjAppBasicDetails);
                localReport.AddDataSource("DS_GenerateInvoiceWithDetails1", ApplicationBasicDetails.chargeCalculations);
                localReport.AddDataSource("DS_GenerateInvoiceWithDetails2", ApplicationBasicDetails.pFMS_HeadWiseFinalPayment);
                    var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                    StateCode = ApplicationBasicDetails.StateCode.ToString();
                    byte[] pdfBytes = res.MainStream.ToArray();
               
                var (returnValue, returnMessage) = await SaveInvoicePdfToFile(ApplicationCode, InvoiceId, StateCode, pdfBytes);

                TempData["ReturnValue"] = returnValue;
                TempData["ReturnMessage"] = returnMessage;
                return RedirectToAction("GenerateInvoice_Pending");

            }
            catch (Exception ex)
            {
                string str = ex.Message + "SavedFileForReceiptID  ex " + ex.InnerException;
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> InvoiceReceipt()
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                var result = await _unitOfWork.formInvoiceGenerate_Automatic.InvoiceReceipt_Automatic(0, 0, "GetReceiptList");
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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }


        [HttpGet]
        public async System.Threading.Tasks.Task<IActionResult> GenerateInvoiceReceipt(long ApplicationCode, long InvoiceId, int ReceiptSrNo, string MerchantBatchCode)
        {
            try
            {
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ObjAppBasicDetails = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                string StateCode;
                var ApplicationBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.InvoiceReceipt_Generate(ApplicationCode, InvoiceId, ReceiptSrNo, "ReceiptInvoice", MerchantBatchCode);
                ObjAppBasicDetails.Add(ApplicationBasicDetails.Item1);
                string mimeType = "application/pdf";
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                string reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\PaymentReceipt.rdlc";
                var localReport = new LocalReport(reportPath);
                localReport.AddDataSource("DS_PaymentReceipt", ObjAppBasicDetails);
                localReport.AddDataSource("DS_PaymentReceipt1", ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment);
                var res = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);
                StateCode = ApplicationBasicDetails.Item1.StateCode.ToString();
                byte[] pdfBytes = res.MainStream.ToArray();
                //var ReceiptId = ApplicationBasicDetails.Item1.pFMS_HeadWiseFinalPayment.FirstOrDefault().InvoiceReceiptDetailId.ToString();
                var (returnValue, returnMessage) = await SaveReceiptPdf(ApplicationCode, MerchantBatchCode, StateCode, pdfBytes);
                TempData["ReturnValue"] = returnValue;
                TempData["ReturnMessage"] = returnMessage;
                //return File(pdfBytes, mimeType, $"InvoiceReceipt_{ApplicationCode}_{MerchantBatchCode}.pdf");
                return RedirectToAction("InvoiceReceipt");
            }
            catch (Exception ex)
            {
                string str = ex.Message + "SavedFileForReceiptID  ex " + ex.InnerException;
                return View();
            }
        }

        private async Task<(int ReturnValue, string ReturnMessage)> SaveReceiptPdf(long ApplicationCode, string ReceiptId, string StateCode, byte[] pdfBytes)
        {
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = $"{ApplicationCode}_{DateTime.Now.ToString("yyyyMMddHHmmss")}Receipt.pdf";
                string folderPath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Receipt");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = Path.Combine(folderPath, filename);
                string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "Receipt", filename);
                var UserId = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                System.IO.File.WriteAllBytes(filePath, pdfBytes);
                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = ApplicationCode,
                    FolderPath = filePath1,
                    FileDrive = appSettings.Value.DriveLocation,
                    FileType = "Receipt",
                    isActive = true,
                    IsDeleted = false,
                    ReceiptId = ReceiptId,
                    CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
                };

                var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadReceiptFileMaster(objModel);
                return (result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                return (0, $"Error saving the file: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GeneratePendingNOC()
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                var result = await _unitOfWork.formInvoiceGenerate_Automatic.GetPendingNOCForGenerate();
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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> GenerateServerPendingNOC(long AppCode)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                var result = await _unitOfWork.formInvoiceGenerate_Automatic.GetPendingNOCForGenerate();
                var UserId = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));

                if (AppCode != 0)
                {
                    var appStatus = result.Item1.Find(x => x.ApplicationCode == AppCode).ApplicationStatus;
                    var StateCode = result.Item1.Find(x => x.ApplicationCode == AppCode).states.StateCode;

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    string filename = AppCode + "_NOC.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, Convert.ToString(StateCode), DateTime.Now.Year.ToString(), AppCode.ToString(), "NOC");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }
                    string filePath = Path.Combine(folderpath, filename);
                    string combinedPath = Path.Combine(filePath);
                    string qrCodeUri = CreateQRCode(filePath);

                    if (appStatus == "EXEMPTED")
                    {
                        var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetExemptionDetails(AppCode, Convert.ToInt64(UserId));
                        ViewData["AppBasicDetails"] = appBasicDetails.Item1;

                        // Return NOC details as a partial view to be injected into the modal
                        string nocDetailsHtml = await this.RenderViewAsync("~/Areas/Internal/Views/Shared/_Generate_ExemptionCertificate.cshtml", appBasicDetails.Item1);
                        return Json(new { nocDetails = nocDetailsHtml, qrCodeUri = qrCodeUri, stateCode = appBasicDetails.Item1.StateCode, applicationCode = appBasicDetails.Item1.ApplicationCode });
                    }
                    else
                    {
                        var appBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(AppCode, Convert.ToInt64(UserId));
                        // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                        var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(AppCode);
                        appBasicDetails.Item1.eoVerifiedStructures = Eoresult.Item1;
                        ///---------------------------------------------------------------
                        ViewData["AppBasicDetails"] = appBasicDetails.Item1;

                        if (appBasicDetails.Item2 == 0)
                        {
                            var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(AppCode, ViewBag.QrCodeUri, 0);
                            if (Detail.Item1 == 1)
                            {
                                var final_appBasicDetails = await _unitOfWork.formInvoiceGenerate_Automatic.I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(AppCode, Convert.ToInt64(UserId));
                                // Return NOC details as a partial view to be injected into the modal

                                string nocDetailsHtml = await this.RenderViewAsync("~/Areas/Admin/Views/Form/_Generate_NOCView.cshtml", final_appBasicDetails.Item1);
                                return Json(new { nocDetails = nocDetailsHtml, qrCodeUri = qrCodeUri });
                            }
                        }
                        else
                        {
                            string nocDetailsHtml = await this.RenderViewAsync("~/Areas/Admin/Views/Form/_Generate_NOCView.cshtml", appBasicDetails.Item1);
                            return Json(new { nocDetails = nocDetailsHtml, qrCodeUri = qrCodeUri });
                        }
                    }
                }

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
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
            }
        }

        // Helper method to render a view to string (for returning the NOC details HTML)
        public async Task<string> RenderViewAsync(string viewPath, object model)
        {
            var controllerContext = this.ControllerContext;
            var viewEngine = controllerContext.HttpContext.RequestServices.GetService(typeof(ICompositeViewEngine)) as ICompositeViewEngine;
            var tempDataProvider = controllerContext.HttpContext.RequestServices.GetService<ITempDataProvider>(); // Fix here

            var viewResult = viewEngine.GetView(null, viewPath, false);
            var viewDataDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), controllerContext.ModelState)
            {
                Model = model
            };

            using (var sw = new StringWriter())
            {
                var viewContext = new ViewContext(controllerContext, viewResult.View, viewDataDictionary, new TempDataDictionary(controllerContext.HttpContext, tempDataProvider), sw, new HtmlHelperOptions());
                await viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }
        }

        public async Task<IActionResult> GenerateNOCOnClick(long ApplicationCode)
        {
            try
            {
                List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ListOfABD = new List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>();
                var UserId = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                var result = await _unitOfWork.formInvoiceGenerate_Automatic.I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(ApplicationCode, Convert.ToInt64(UserId));


                ListOfABD.Add(result.Item1);
                string mimeType = "application/pdf";
                string reportPath = "";
                List<string> ExemptionData = new List<string>();
                if (result.Item1.IsExemption == true)
                {
                    reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\Generate_Exemption.rdlc";
                }
                else
                {
                    reportPath = $"{_webHostEnvironment.WebRootPath}\\Reports\\Generate_NOC.rdlc";
                }
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                Encoding.GetEncoding("windows-1252");


                var localReport = new LocalReport(reportPath);
                List<Comman_HeaderDetail> comman_HeaderDetails = new List<Comman_HeaderDetail>();
                comman_HeaderDetails.Add(result.Item1.comman_HeaderDetail);
                List<ApplicationProposedGWStructure> applicationProposedGWStructure = new List<ApplicationProposedGWStructure>();
                applicationProposedGWStructure.Add(result.Item1.applicationProposedGWStructure);
                List<ApplicationExistingGWStructure> applicationExistingGWStructure = new List<ApplicationExistingGWStructure>();
                applicationExistingGWStructure.Add(result.Item1.applicationExistingGWStructure);

                ApplicationExistingGWStructure objTotalStructure = new ApplicationExistingGWStructure();
                objTotalStructure.Existing_DWCount = result.Item1.applicationExistingGWStructure.Existing_DWCount + result.Item1.applicationProposedGWStructure.Proposed_DWCount;
                objTotalStructure.Existing_DCBCount = result.Item1.applicationExistingGWStructure.Existing_DCBCount + result.Item1.applicationProposedGWStructure.Proposed_DCBCount;
                objTotalStructure.Existing_BWCount = result.Item1.applicationExistingGWStructure.Existing_BWCount + result.Item1.applicationProposedGWStructure.Proposed_BWCount;
                objTotalStructure.Existing_TWCount = result.Item1.applicationExistingGWStructure.Existing_TWCount + result.Item1.applicationProposedGWStructure.Proposed_TWCount;
                objTotalStructure.Existing_MPuCount = result.Item1.applicationExistingGWStructure.Existing_MPuCount + result.Item1.applicationProposedGWStructure.Proposed_MPuCount;

                List<ApplicationExistingGWStructure> applicationTotalGWStructure = new List<ApplicationExistingGWStructure>();
                applicationTotalGWStructure.Add(objTotalStructure);

                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = ApplicationCode + "_NOC.pdf";
                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, result.Item1.StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
                string filePath = Path.Combine(folderpath, filename);
                string combinedPath = Path.Combine(filePath);
                string QRCodeBase64 = CreateQRCode(filePath);
                string QrCode = QRCodeBase64.Split(',')[1];
                ListOfABD.ForEach(x =>
                {
                    x.FullPath = QrCode;
                });

                string Parm1 = comman_HeaderDetails.FirstOrDefault().Org_AddressInHindi.Split(",")[0];
                comman_HeaderDetails.ForEach(x => x.Marquee_Message = Parm1);
                Dictionary<string, string> Rparam = new Dictionary<string, string>();
                localReport.AddDataSource("NOCDetails1", applicationExistingGWStructure);
                localReport.AddDataSource("NOCDetails2", comman_HeaderDetails);
                localReport.AddDataSource("NOCDetails3", applicationProposedGWStructure);

                localReport.AddDataSource("DS_TotalStructure", applicationTotalGWStructure);
                if (result.Item1.IsExemption == true)
                {
                    string HtmlTextForExemtion = "<tr><td colspan=\"2\"><p class=\"mb-0\" style=\"font-size:10px\">1. This is to certify that as per information furnished by the applicant, the ground water withdrawal comes under Exemption category as per S.O. 3289(E) dated 24/09/2020 by Department Of Water Resources, River Development and Ganga Rejuvenation, guidelines to regulate and control ground water extraction in India, 2020.</p><p class=\"mb-0\" style=\"font-size:10px\">2. This exemption letter is being issued under relevant provision(s) of extant guidelines.</p><p class=\"mb-0\" style=\"font-size:10px\">3. The firm shall install digital water flow meter on all ground water abstraction structures and maintain the logbook.</p><p class=\"mb-0\" style=\"font-size:10px\">4. This certificate is system generated and based on information provided by the applicant. CGWA has not verified the claim made by applicant. Any false information furnished/violation by the applicant, shall invite legal action against him/her as per S.O. 3289(E) dated 24/09/2020.</p><p class=\"mb-0\" style=\"font-size:10px\">5. If, at any stage, it is established that this exemption letter has been obtained on the basis of false/ fake document(s), the exemption letter shall be deemed cancelled and extant penal provisions shall be applied on the firm</p></td></tr>";
                    string HtmltextInHindi = "<tr><td colspan=\"2\"><p class=\"mb-0\" style=\"font-size:10px\">1. यह प्रमाणित किया जाता है कि आवेदक द्वारा दी गई जानकारी के अनुसार, भूजल निकासी एस.ओ. के अनुसार छूट श्रेणी के अंतर्गत आती है। जल संसाधन, नदी विकास और गंगा संरक्षण विभाग द्वारा 3289(ई) दिनांक 24/09/2020, भारत में भूजल निष्कर्षण को विनियमित और नियंत्रित करने के लिए दिशानिर्देश, 2020।</p><p class=\"mb-0\" style=\"font-size:10px\">2. यह इग्ज़ैमप्शन (छूट) पत्र वर्तमान दिशानिर्देशों के प्रासंगिक प्रावधानों के तहत जारी किया जा रहा है।</p><p class=\"mb-0\" style=\"font-size:10px\">3. फर्म सभी भूजल निष्कर्षण संरचनाओं पर डिजिटल जल प्रवाह मीटर स्थापित करेगी और लॉगबुक बनाए रखेगी।</p><p class=\"mb-0\" style=\"font-size:10px\">4. यह प्रमाण पत्र सिस्टम जनरेटेड है और आवेदक द्वारा प्रदान की गई जानकारी पर आधारित है। CGWA ने आवेदक द्वारा किए गए दावे का सत्यापन नहीं किया है। आवेदक द्वारा दी गई कोई भी गलत सूचना / उत्तघन, एसओ 3289 (ई) दिनांक 24/09/2020 के अनुसार उसके खिलाफ कानूनी कार्रवाई को आमंत्रित करेगा।</p><p class=\"mb-0\" style=\"font-size:10px\">5. यदि किसी भी स्तर पर यह स्थापित हो जाता है कि यह इग्ज़ैमप्शन (छूट) पत्र गलत / नकली दस्तावेज़ के आधार पर प्राप्त किया गया है, तो इग्ज़ैमप्शन (छूट) पत्र निरस्त माना जाएगा और फर्म पर मौजूदा दंडात्मक प्रावधान लागू किए जाएंगे।</p></td></tr>";

                    ListOfABD.ForEach(x => { x.NOC_Condition = HtmlTextForExemtion; x.NOC_Condition5 = HtmltextInHindi; });
                    localReport.AddDataSource("NOCDetails", ListOfABD);

                    var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(ApplicationCode);
                    ExemptionData = Exemption.Result.Item1;
                    List<Domain.Entities.Internal.EAC.EAC_Condition_Remarks> objListRemarks = new List<Domain.Entities.Internal.EAC.EAC_Condition_Remarks>();
                    foreach (string item in ExemptionData)
                    {
                        objListRemarks.Add(new Domain.Entities.Internal.EAC.EAC_Condition_Remarks { EAC_Remarks = item });
                    }
                    localReport.AddDataSource("NOCDetails4", objListRemarks);
                }
                else
                {
                    localReport.AddDataSource("NOCDetails4", result.Item1.list_EAC_Condition_Remarks);
                    localReport.AddDataSource("NOCDetails", ListOfABD);
                }

                var reportResult = localReport.Execute(RenderType.Pdf, 1, parameters: Rparam, mimeType);


                byte[] pdfBytes = reportResult.MainStream.ToArray();
                var resultD = await NOCSavePdfToFile(ApplicationCode, filePath, folderpath, appSettings.Value.DriveLocation, pdfBytes);
                return File(pdfBytes, mimeType);


                //TempData["ReturnValue"] = 0;
                //TempData["ReturnMessage"] = "";
                //return RedirectToAction("GeneratePendingNOC");
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return RedirectToAction("GeneratePendingNOC");
            }
        }

        private async Task<(int ReturnValue, string ReturnMessage)> NOCSavePdfToFile(long ApplicationCode, string filePath, string folderpath, string FileDrive, byte[] pdfBytes)
        {
            try
            {
                System.IO.File.WriteAllBytes(filePath, pdfBytes);
                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = ApplicationCode,
                    FolderPath = folderpath,
                    FileDrive = FileDrive,
                    FileType = "NOC",
                    isActive = true,
                    IsDeleted = false
                };
                var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadGenerateInvoice(objModel);
                return (result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                return (0, $"Error saving the file: {ex.Message}");
            }
        }

        private string CreateQRCode(string filepath)
        {
            try
            {
                filepath = Models.CheckFile.Encrypt(filepath);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string UrlWithPath = BaseUrl + "/DownloadFile/GenerateFile?FilePath=" + filepath;

                QRCodeGenerator QrGenerator = new QRCodeGenerator();
                QRCodeData QrCodeInfo = QrGenerator.CreateQrCode(UrlWithPath, QRCodeGenerator.ECCLevel.Q);
                QRCode QrCode = new QRCode(QrCodeInfo);
                Bitmap QrBitmap = QrCode.GetGraphic(60);
                byte[] bitmapArray;
                using (MemoryStream stream = new MemoryStream())
                {
                    QrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    bitmapArray = stream.ToArray();
                }
                string QrUri = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitmapArray));
                return QrUri;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

		public async Task<IActionResult> Generate_NOC(Int64 ApplicationCode, string StateCode, bool IsExemption)
        {
			try
			{
                var UserId = _unitOfWork1.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));
                //List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                string filename = ApplicationCode + "_NOC.pdf"; // Change the filename if needed
                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");
    
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
    
                string filePath = Path.Combine(folderpath, filename);
                string combinedPath = Path.Combine(filePath);
    
                string qrCodeUri = CreateQRCode(filePath);
                ViewBag.QrCodeUri = qrCodeUri;
    
                // var Detail = await _internal.hodRdApproval.Insert_Record_IN_NOC_Pdf_Detail(ApplicationCode, ViewBag.QrCodeUri, 0);
    
				if (IsExemption == false) // For NOC
				{
                var Datas = await _internal.hodRdApproval.sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(ApplicationCode, qrCodeUri, Convert.ToInt64(UserId));
                    // ------------------For EO Verified Structure Value Only for NOC PREVIEW------------------
                    var Eoresult = await _internal.evaluationStageDetailNew.GetEoVerifiedStructures(ApplicationCode);
                    Datas.Item1.eoVerifiedStructures = Eoresult.Item1;
                    ///---------------------------------------------------------------

                ViewData["AppBasicDetails"] = Datas.Item1;
                return View("Generate_NOC");
            }
				else
				{
					var appBasicDetails = await _ppUnitOfWork.applicationBasicDetails.GetExemptionDetails(ApplicationCode, Convert.ToInt64(UserId));
					if (appBasicDetails.Item2 > 0)
					{
                        var Exemption = await _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(ApplicationCode);
                        appBasicDetails.Item1.ExemptionRemarks = string.Join(" ", Exemption.Item1);
                        var ExemptionRemarks = JsonConvert.SerializeObject(Exemption.Item1);
                        ViewBag.ExemptionRemarks = JsonConvert.DeserializeObject<List<string>>(ExemptionRemarks);
                        return View("Generate_Exemption_On_Admin", appBasicDetails.Item1);
                    }
				}
				return View();
			}
             catch (Exception ex)
            {
				// Handle exceptions
				return Json(new { success = false, message = $"Error Generate Noc: {ex.Message}" });
			}
		}


        [HttpPost]
        public async Task<ActionResult> Export(IFormFile pdf, Int64 ApplicationCode, string StateCode)
        {
            try
            {
                if (pdf == null || pdf.Length == 0)
                {
                    return BadRequest("Invalid PDF file.");
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    await pdf.CopyToAsync(ms);
                    byte[] pdfBytes = ms.ToArray();

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                    Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("InternalUserId"));

                    string filename = ApplicationCode + "_" + "NOC.pdf"; // Change the filename if needed
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string filePath = Path.Combine(folderpath, filename);
                    string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC", filename);
                    string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), ApplicationCode.ToString(), "NOC");

                    string qrCodeUri = CreateQRCode(filePath);

                    // Save the PDF to the specified folder
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);

                    UploadFile objModel = new UploadFile
                    {
                        ApplicationCode = ApplicationCode,
                        FolderPath = filePath1,
                        FileDrive = appSettings.Value.DriveLocation,
                        FileType = "NOC",
                        isActive = true,
                        IsDeleted = false,
                        CreatedBy = UserId // Assuming userId is a nullable int
                    };

                    var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadFileMaster(objModel);
                    if (result.Item2 == 1)
                    {
                        // Return the file as a FileResult
                        return Json(new { success = true, message = "PDF saved successfully" });
                    }
                    else
                    {
                        return Json(new { success = false, message = $"Error saving PDF: {result.Item3}" });
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return Json(new { success = false, message = $"Error saving PDF: {ex.Message}" });
            }
        }
        	#region APPLICATION COMPLETE MOVEMENT HISTORY

		[HttpGet]
		public async Task<IActionResult> ApplicationCompleteMovementHistory()
		{
			List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
			try
			{
				var result1 = await _movementHistroyReport.Sp_CompleteApplicationHistoryReport("SHOW_APPLICATION_LIST");
				if (result1.Item2 == 1)
				{
					TempData["ReturnValue"] = result1.Item2;
					TempData["ReturnMessage"] = result1.Item3;
					return View(result1.Item1);
				}
				else
				{
					return View();
				}
			}
			catch (Exception ex)
			{
				TempData["ReturnValue"] = 0;
				TempData["ReturnMessage"] = ex.Message;
				return View(ListMH);
			}
		}


		[HttpPost]
		public async Task<IActionResult> ApplicationCompleteMovementHistory(long ApplicationCode)
		{
			List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
			try
			{
				var result = await _movementHistroyReport.Sp_CompleteMovementHistoryReport("COMPLETE_DETAIL", ApplicationCode);
				if (result.Item2 == 1)
				{
					TempData["ReturnValue"] = result.Item2;
					TempData["ReturnMessage"] = result.Item3;
					ViewBag.AppCode = ApplicationCode;
					ViewData["AppMovementDetails"] = result.Item1;
					//return Json(result.Item1);
					return PartialView("~/Areas/Admin/Views/Form/_MovementHistoryPartial.cshtml", result.Item1);
				}
				else
				{
					return View();
				}
			}
			catch (Exception ex)
			{
				TempData["ReturnValue"] = 0;
				TempData["ReturnMessage"] = ex.Message;
				return Json(ListMH);
			}
		}

		#endregion

        public async Task<IActionResult> NOCAP_Pending_ChargesList()
        {
            try
            {
                var resultD = await _unitOfWork.formpendingChargeVerification.GetAllNoCapRenewListOnEOSide("GET_LIST_ON_ADMINSIDE");
                foreach (var item in resultD.Item1)
                {
                    item.NocapNOCFilePathName = Models.CheckFile.Encrypt(item.NocapNOCFilePathName);
                }
                ViewBag.ListEORenewList = resultD.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

       [HttpGet]
        public async Task<IActionResult> BlockNameRealignment(long AppCode,long UserId)
        {
            try
            {
                ApplicationBasicDetails AppData = new ApplicationBasicDetails();
                var datas = await _unitOfWork.formpendingChargeVerification.NOCapRenewSubmissionDetailForm(AppCode);
                if (datas.Item2 == 1)
                {
                    AppData = datas.Item1;
                }
                return View(AppData);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> BlockNameRealignment(int UserID, long ApplicationCode, int BlockCode,int DistrictCode)
        {
            
            try
            {
                var datas = await _unitOfWork.formpendingChargeVerification.InsertBlockcode(UserID, ApplicationCode, BlockCode, DistrictCode, "BLOCK_INSERT");
                TempData["Return_Success"] = datas.Item2;
                return RedirectToAction("BlockNameRealignment",new { AppCode = ApplicationCode });
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }


        [HttpGet]
        public async Task<IActionResult> IssueDetailsMovementHistory(int To_UserId, string Query)
        {
            List<UserHelpDesk> dataList = new List<UserHelpDesk>();

            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var result = await _formApplicationBasicDetails.IssueMovementHistory((int)SessionUser.UserID, "");
                if (result.Item2 == 1)
                {
                    TempData["ReturnValue"] = result.Item2;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnMessage"] = result.Item3;
                    return View(dataList);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(dataList);
    }
}


        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> ViewIssueMovementHistory(int Id)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var result = await _unitOfWork1.userHelpDesk.ViewIssueDetailsMovementHistory(Id, (int)SessionUser.UserID, "");
                result.Item1.UserHelpDeskDetails.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                if (result.Item2 != 0)
                {
                    TempData["ReturnValue"] = result.Item2;
                    return View(result.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["Return_Error"] = result.Item3;
                    return View(new List<UserHelpDesk>());

                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(new List<UserHelpDesk>());
            }
        }
        public async Task<ActionResult> GetAllDistrict(int stateCode, string Query)
        {
            var data = await _unitOfWork1.CommonRepository.GetAllDistricts(stateCode, "GWRE");
            ViewBag.Disticts = data;
            return Json(data);
        }
    }
}
