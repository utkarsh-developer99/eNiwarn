using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Diagnostics.Metrics;
using System.Net;

namespace eNiwarn.Controllers
{
    public class CommonController : BaseCommonController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAdminUnitOfWork _AdunitOfWork;
        private readonly IUnitOfinternal _internal;
        public CommonController(IUnitOfWork unitOfWork, IAdminUnitOfWork AdminUnitOfWork, IUnitOfinternal iunternal)
        {
            _unitOfWork = unitOfWork;
            _AdunitOfWork = AdminUnitOfWork;
            _internal = iunternal;

        }
        //public CommonController(IAdminUnitOfWork unitOfWork)
        //{
        //    _AdunitOfWork = unitOfWork;
        //}

        public IActionResult Index()
        {

            return View();
        }

        [HttpPost]
        public JsonResult GetAllApplicantType()
        {
            var data = _unitOfWork.CommonRepository.GetAllApplicantType();
            return Json(data.Result);
        }

        [HttpPost]
        public JsonResult GetAllState(string Query)
        {
            var data = _unitOfWork.CommonRepository.GetAllStates(Query);
            return Json(data.Result);
        }


        [HttpPost]
        public JsonResult GetAllDistrict(int stateCode, string Query)
        {
             
            var data = _unitOfWork.CommonRepository.GetAllDistricts(stateCode, Query);

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllSubDistrictBlocks(int stateCode, int districtCode)
        {
            var data = _unitOfWork.CommonRepository.GetAllSubDistrictBlocks(stateCode, districtCode);

            return Json(data.Result);
        }

        [HttpPost]
        public JsonResult GetAllCompany()
        {

            int userID = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
            var data = _unitOfWork.CompanyRepository.GetUserByIDCompanyList(3);

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllAppPurposeName()
        {
            var data = _unitOfWork.CommonRepository.GetAllApplicationPurpose();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllAppTypeName()
        {
            var data = _unitOfWork.CommonRepository.GetAllApplicationTypes();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllWaterQuality()
        {
            var data = _unitOfWork.CommonRepository.GetAllWaterQuality();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllApplicationTypeCategories(int ApplicationSubTypeCode)
        {
            var data = _unitOfWork.CommonRepository.GetAllApplicationTypeCategories(Convert.ToInt32(ApplicationSubTypeCode));

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllMSMEType()
        {
            var data = _unitOfWork.CommonRepository.GetAllMSMEType();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllGroundWaterUtilization()
        {
            var data = _unitOfWork.CommonRepository.GetAllGWUtilizationFor();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllTypeofStructure()
        {
            var data = _unitOfWork.CommonRepository.GetAllTypeOfAbstractionStructure();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllLiftingDevice()
        {
            var data = _unitOfWork.CommonRepository.GetAllLiftingDevice();

            return Json(data.Result);
        }

        [HttpPost]
        public JsonResult GetAllForms()
        {
            var data = _unitOfWork.CommonRepository.GetAllForms();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllFormAttachments(string AppCode)
        {
            var data = _unitOfWork.AdminUnitOfWork.formAttachments.GetAttachementsByAppCodeList(Convert.ToInt64(AppCode));

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllQuantum()
        {
            var data = _unitOfWork.AdminUnitOfWork.formQuantum.GetAllAsync();

            return Json(data.Result);
        }
        [HttpPost]
        public JsonResult GetAllIncomeCategory()
        {
            var data = _unitOfWork.CommonRepository.GetAllIncomeCategory();

            return Json(data.Result);
        }

        [HttpPost]
        public async Task<IActionResult> GetAllNBCAccommodationType()
        {
            var data = await _unitOfWork.CommonRepository.GetAllNBCAccommodationType();

            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetAllNBCBuildingType()
        {
            var data = await _unitOfWork.CommonRepository.GetAllNBCBuildingType();

            return Json(data);
        }
        [HttpPost]
        public async Task<IActionResult> GetResidentialWaterCapecity(int TotalPopulation)
        {
            var data = await _unitOfWork.CommonRepository.GetResidentialWaterCapecity(TotalPopulation);

            return Json(data);
        }


        [HttpPost]
        public async Task<IActionResult> GetAllWaterRequirementCategoryList()
        {
            var data = await _AdunitOfWork.formWaterRequirementCategory.GetAllAsync();
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetAllAreaCategories()
        {
            var data = await _AdunitOfWork.formAreaTypeCategory.GetAllAsync();
            return Json(data);
        }

        [HttpPost]
        public JsonResult GetAllApplicationSubType(int AppTypeCode)
        {
            var data = _AdunitOfWork.formApplicationSubType.GetAllApplicationSubType(AppTypeCode);

            return Json(data.Result);
        }
        [HttpPost]
        public async Task<IActionResult> GetAllOfficeType()
        {
            var data = await _AdunitOfWork.formOfficeType.GetAllAsync();
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetAllApplicationtype()
        {
            var data = await _AdunitOfWork.formApplicationType.GetAllAsync();
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetRole()
        {
            UserRole Obj = new UserRole();
            //List<UserRole> ListOffice = new List<UserRole>();
            var Data = await _unitOfWork.CommonRepository.GetUserRole();
            return Json(Data);
        }

        public async Task<IActionResult> GetAllApplicationMenu()
        {
            var data = await _AdunitOfWork.formApplicationLink.GetAllAsync();
            return Json(data);
        }


        public async Task<IActionResult> GetAllChargeHead()
        {
            var data = await _unitOfWork.CommonRepository.GetChargeHead();

            return Json(data);
        }

        public async Task<IActionResult> GetInst_Goverment()
        {
            var data = await _AdunitOfWork.formInst_Governments.GetAllAsync();
            return Json(data);
        }

        public async Task<IActionResult> GetInst_Ministry()
        {
            var data = await _AdunitOfWork.formInst_Ministry.GetAllAsync();
            return Json(data);
        }

        public async Task<IActionResult> GetInst_department()
        {
            var data = await _AdunitOfWork.formInst_Departments.GetAllAsync();
            return Json(data);
        }
        public async Task<ActionResult> GetSelfCompWFMOutletType()
        {
            var data = await _unitOfWork.CommonRepository.GetSelfCompWFMOutletType();
            return Json(data.Item1);
        }
        public async Task<ActionResult> GetAllOffice()
        {
            var data = _AdunitOfWork.formOffice.GetAllAsync();
            return Json(data.Result);
        }
        public async Task<ActionResult> GetAllGeology()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_GetGeology();            
            return Json(data.Item1);
        }
        [HttpPost]
        public async Task<IActionResult> GetAllApplicationAdminMove()
        {
            var data = await _unitOfWork.CommonRepository.GetApplicationAdminMoveList();
            return Json(data);
        }
        [HttpPost]
        public async Task<IActionResult> GetAllUserRoleAppTransfer()
        {
            var data = await _unitOfWork.CommonRepository.GetUserRoleAppTransfer();
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> PaymentHeadCalculate(string formData)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<NocapPendingChargeVerificationDetails>(formData);
                var result = await _internal.renewableCapPayment.SP_IN_CalculateNOCAPPendingCharges(data);
                // var result = PaymentDetail;
                ViewBag.NocapPendingChargeVerificationDetails = result.Item4;
                return Json(new { success = true, message = "Data saved successfully", result.Item3, result.Item4 });

            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message });
            }

        }
        public async Task<IActionResult> GetAction()
        {
            var data = await _unitOfWork.userHelpDesk.GetCommonAction("Internal_ACTION");

            return Json(data);
        }

        public async Task<IActionResult> PendingChargeVerificationView(long AppCode)
        {
            try
            {
                var data = HttpContext.Session.GetString("SessionUser");
                if (data != null)
                {
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data); 
                    ViewBag.RoleIdToCheeck = SessionUser.RoleID;
                    if (SessionUser.RoleID != 2)
                    {
                        TempData["Return_Error"] = "Url Not Authorised";
                        return RedirectToAction("Index", "ProfileDashboard");
                    }
                } 
                    //ValidateUser();
                    Int32 UserId = 0;//Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                // var GetNOCAP_Charge_Action = await _unitOfWork.CommonRepository.Get_NOCAP_Charge_Action("HOD", "All");
                //ViewBag.NOCAP_Charge_Action = GetNOCAP_Charge_Action.Item1;

                ViewBag.DecodeID = _unitOfWork.customIDataProtection.Decode(AppCode.ToString());
                var result = await _internal.renewableCapPayment.GetPendingChargeVerificationForApprovalByAppCode(AppCode, UserId, "View");

                if (result.Item5.FullNocapNOCFilePath != null)
                {
                    var NOCFilePath = Models.CheckFile.Encrypt(result.Item5.FullNocapNOCFilePath);
                    //  ViewBag.NocapNOCFilePathID = NOCFilePath;
                    result.Item5.FullNocapNOCFilePath = NOCFilePath;
                }
                if (result.Item5.FullSelfComplianceFilePath != null)
                {
                    var SelfCompliencePath = Models.CheckFile.Encrypt(result.Item5.FullSelfComplianceFilePath);
                    //ViewBag.SelfComplienceFilePath = SelfCompliencePath;
                    result.Item5.FullSelfComplianceFilePath = SelfCompliencePath;
                }
                if (result.Item5.FullPenaltiesWaveOffRequestFilePath != null)
                {
                    result.Item5.FullPenaltiesWaveOffRequestFilePath = Models.CheckFile.Encrypt(result.Item5.FullPenaltiesWaveOffRequestFilePath);
                }
                ViewData["NOCNumberAllData"] = result.Item4;
                ViewData["RenewNocapForApplication"] = result.Item5;

                ViewData["ReturnValue"] = result.Item2;
                ViewData["ReturnMessage"] = result.Item3;

                // await GetAllAppTypeName();
                var datas = await _internal.renewableCapPayment.sp_IN_ApplicationFinalSubmissionDetailForm(AppCode, UserId, 0);
                if (datas.Item1.FullPath != null)
                {
                    datas.Item1.FullPath = Models.CheckFile.Encrypt(datas.Item1.FullPath);
                }
                ViewBag.ApplicationBasicDetail = datas.Item1;
                //await GetAllApplicationSubType(datas.Item1.ApplicationTypeCode);

                //ViewBag.AppSubTypeCode1 = datas.Item1.AppSubTypeCode;

                return View(result.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }
        public IActionResult ViewFile(string fileName)
        {
            try
            {
                fileName = Models.CheckFile.Decrypt(fileName);
                string BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string decryptedFileName = BaseUrl + fileName;
                if (System.IO.File.Exists(fileName))
                {
                    return PhysicalFile(fileName, "application/pdf");
                }
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return NotFound();
        }
        [HttpGet]
        public IActionResult GetAttachment(string path)
        {
            if (string.IsNullOrEmpty(path))
                return BadRequest();

            var decryptedPath = Models.CheckFile.Decrypt(path);
            if (!System.IO.File.Exists(decryptedPath))
                return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(decryptedPath);
            return File(fileBytes, "application/pdf");
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckFileSize(IFormFile FileName, int SizeInMB)
        {
            try
            {
                //2 * 1024 * 1024; // 2 MB
                long _SizeLimit = SizeInMB * 1024 * 1024;
                if (FileName != null)
                {
                    if (FileName.Length > _SizeLimit)
                    {
                        return Json(new { result = "false", messsageD = "File exceeds the maximum allowed size of " + SizeInMB + " MB" });
                    }
                    else
                    {
                        return Json(new { result = "true", messsageD = "Pdf file is Okay" });
                    }
                }
                return Json(new { result = "false", messsageD = "Pdf file is not valid" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", messsageD = ex.Message + " " + ex.InnerException?.ToString() });
            }
        }
    }
}
