using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Emit;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.User;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Hosting;
using eNiwarn.Domain.Entities.Internal.EAC;
using Microsoft.SqlServer.Server;
using System.Data;
using eNiwarn.Controllers;

namespace eNiwarn.Areas.Internal.Controllers.EAC
{
    public class EACListController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public EACListController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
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
        public async Task<IActionResult> Index()
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]),"EAC");
                return View(Data.Result.Item1);
            }
            catch (Exception Ex)
            {
                return View();
            }
        }
        public async Task<IActionResult> EACIndex(string ActionId)
        {
            try
            {
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == "2")
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "SELECT_LIST_SUBMITED_DATA";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");

                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                if (Data.Result.Item2 == 0)
                {
                    TempData["ReturnValue"] = Datas.Result.Item2;
                    TempData["ReturnMessage"] = Datas.Result.Item3;
                }
                if (Datas.Result.Item2 == 0)
                {
                    TempData["ReturnValue"] = Datas.Result.Item2;
                    TempData["ReturnMessage"] = Datas.Result.Item3;
                }
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> EvaluationProcess(Int64 ApplicationCode)
        {
            try
            {
                //ValidateUser();
                CommanDropDownBind();
                SP_IN_GetUserAssignDetailFromEO(ApplicationCode);
                GetActionStatus(Convert.ToInt64(ApplicationCode));
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var DataRateCalculationBinding = await _ppUnitOfWork.applicationChargeCalculation.RateCalculate(ApplicationCode);
                if (DataRateCalculationBinding.Item2 > 1)
                {
                    ViewBag.DataRateCalculation = DataRateCalculationBinding.Item1;

                    var datas = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    if (datas.Item2 == 0)
                    {
                        TempData["ReturnValue"] = datas.Item2;
                        TempData["ReturnMessage"] = datas.Item3;
                    }
                    TempData["FinalSubmissionViewModelList"] = datas.Item1;
                    return View(datas.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = DataRateCalculationBinding.Item2;
                    TempData["ReturnMessage"] = DataRateCalculationBinding.Item3;
                    return View();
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
        public async Task<IActionResult> EvaluationProcess(FinalSubmissionViewModel objentity)
        {
            try
            {
                int ActionStageId = 0;
                //ValidateUser();
                SP_IN_GetUserAssignDetailFromEO(objentity.applicationBasicDetails.ApplicationCode);
                CommanDropDownBind();
                ActionStageId = GetActionStatus(objentity.applicationBasicDetails.ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                ///SP_IN_GetUserAssignDetailFromEO(objentity.applicationBasicDetails.ApplicationCode);
                objentity.applicationBasicDetails.evaluationStageDetail.isActive = true;
                objentity.applicationBasicDetails.evaluationStageDetail.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                objentity.applicationBasicDetails.evaluationStageDetail.CreatedBy = UserId;

                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.CreatedBy = UserId;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.isActive = true;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.StageID = ActionStageId;

                if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 5)
                {
                    var data = await _internal.evaluationStageDetails.SP_IN_RaiseQuery(objentity.applicationBasicDetails);
                }
                else
                {
                    var dataRaiseQuery = await _internal.evaluationStageDetails.SP_IN_ApplicationMovementHistory(objentity.applicationBasicDetails, objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.InternalUser_Id, SystemIP);
                    TempData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                    TempData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                    if (objentity.applicationBasicDetails.OutputID != 0)
                    {
                        await _internal.evaluationStageDetails.SP_IN_EvaluationOfficerActionDetails(objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails);
                        TempData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                        TempData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                        if (objentity.applicationBasicDetails.OutputID != 0)
                        {
                            if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 1)
                            {
                                var data = await _internal.evaluationStageDetails.SP_IN_EvaluationStageDetail(objentity.applicationBasicDetails);
                            }
                        }
                    }
                }

                ////Rate Calculated Bind Data Start
                var DataRateCalculationBinding = await _ppUnitOfWork.applicationChargeCalculation.RateCalculate(objentity.applicationBasicDetails.ApplicationCode);
                ViewBag.DataRateCalculation = DataRateCalculationBinding.Item1;
                ////Rate Calculated Bind Data End

                var datas = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.applicationBasicDetails.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                TempData["FinalSubmissionViewModelList"] = datas.Item1;
                if (datas.Item2 == 0)
                {
                    TempData["ReturnValue"] = datas.Item2;
                    TempData["ReturnMessage"] = datas.Item3;
                }
                return View(datas);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "SELECT_LIST_DATA");
            foreach (StagewiseActions action in Data.Result)
            {
                Obj = new StagewiseActions();
                Obj.ActionID = action.ActionID;
                Obj.StageID = action.StageID;
                Obj.ActionStatus = action.ActionStatus;
                ListAction.Add(Obj);
            }
            StageId = ListAction[0].StageID;
            ViewBag.GetActionStatus = ListAction;
            return StageId;
        }
        public void CommanDropDownBind()
        {
            EnumComman Obj = new EnumComman();
            List<EnumComman> ListOffice = new List<EnumComman>();
            Obj = new EnumComman();
            Obj.Value = 1;
            Obj.Text = "Yes";
            ListOffice.Add(Obj);
            Obj = new EnumComman();
            Obj.Value = 0;
            Obj.Text = "No";
            ListOffice.Add(Obj);
            ViewBag.Comman = ListOffice;
        }
        public int SP_IN_GetUserAssignDetailFromEO(Int64 ApplicationCode)
        {
            int StageId = 0;
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            var Data = _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Other",0, 0);
            foreach (Users_Internal action in Data.Result.Item1)
            {
                Obj = new Users_Internal();
                Obj.UserID = action.UserID;
                Obj.UserName = action.UserName;

                ListUsers_Internaln.Add(Obj);
            }

            ViewBag.GetListUsers = ListUsers_Internaln;
            return StageId;
        }
        public async Task<IActionResult> ScheduleEAC(Int64 ApplicationCode)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                ViewData["Holidays"] = rData.Item1;
                var result = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["LinkActiveClass"] = result.Item1;
                ViewData["EACTimeSlot"] = await _internal.EACNew.I_sp_EACTimeSlot();
                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<IActionResult> FinalSubmissionByEAC(long ApplicationCode, DateTime datePikById, string TimeslotList, string EmailID, string WebexLink)
        {
            if (ApplicationCode != 0)
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var data = await _internal.evaluationStageDetails.sp_Submit(Convert.ToInt64(ApplicationCode), Convert.ToDateTime(datePikById), Convert.ToString(TimeslotList), Convert.ToString(EmailID), Convert.ToString(WebexLink));
                return Json(data.Item1);
            }
            return BadRequest("App Code Not Found..");
        }
        public async Task<IActionResult> EACDecision(Int64 ApplicationCode)
        {
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

            // ViewData["EACDetails"] = await _internal.EACNew.sp_EACDecision();
            ViewData["LinkActiveClass"] = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
            return View();

        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult AppAttachmentBasicDetails(Attachments attachment)
        {
            string decrypted;
            string filename = null;

            if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null)
            {
                //var data = HttpContext.Session.GetString("SessionUser");
                //var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var workingDirectory = Environment.CurrentDirectory;
                //  decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID)); 
                var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + DateTime.Now.Year);  //+ decrypted);
                Directory.CreateDirectory(folderpath);
                if (attachment.FileName != null && attachment.FileName.Length > 0)
                {
                    string AppBasicFile = null;
                    string FileExtensionName = Path.GetExtension(attachment.FileName.FileName);

                    AppBasicFile = "MOMAttachments.pdf";


                    filename = attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
                    var filePathCheck = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UsersDocuments\\" + DateTime.Now.Year, filename);

                    var filePath = Path.Combine("UsersDocuments\\" + DateTime.Now.Year, filename);
                    using (var stream = new FileStream(filePathCheck, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }

                    string newPath = "/" + DateTime.Now.Year + "/" + filename;
                    var databinding = _ppUnitOfWork.applicationBasicDetails.FindAsync(attachment.ApplicationCode);
                    ApplicationBasicDetails applicationBasicDetails = databinding.Result;
                    applicationBasicDetails.ExistingNOCFilePath = filePath;

                    _ppUnitOfWork.applicationBasicDetails.UpdateAsync(applicationBasicDetails);

                    return Json(newPath);
                }
            }
            else
            {
                //deleteAppBasicAtt(attachment);
            }


            return BadRequest("No file was uploaded");
        }
        public async Task<IActionResult> FinalSubmissionByEACDecision(long ApplicationCode, string ObservationEAC, string Revisedreport)
        {
            if (ApplicationCode != 0)
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var data = await _internal.evaluationStageDetails.sp_SubmitEACDecision(Convert.ToInt64(ApplicationCode), Convert.ToString(ObservationEAC), Convert.ToString(Revisedreport), UserId);
                return Json(data);
            }
            return BadRequest("App Code Not Found..");
        }
        public async Task<IActionResult> EACDecisionGrid(string ActionId)
        {
            try
            {
                if (ActionId == null)
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == "2")
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "SELECT_LIST_SUBMITED_DATA";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                if (Data.Result.Item2 == 0)
                {
                    TempData["ReturnValue"] = Datas.Result.Item2;
                    TempData["ReturnMessage"] = Datas.Result.Item3;
                }
                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> ReScheduleEACgrid(string ActionId)
        {
            try
            {
                if (ActionId == null)
                {
                    ActionId = "100";
                }
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Application Received in Evaluation Stage ";
                }

                else if (ActionId == "2")
                {
                    ActionName = "Application Return in Evaluation Stage ";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Application Sent From Evaluation Stage ";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Application Reject From Evaluation Stage ";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Application Raise Query From Evaluation Stage ";
                }
                else if (ActionId == null)
                {
                    ActionName = "Evaluation Stage ";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                ViewBag.EvaluationProcessActionId = ActionId;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "SELECT_LIST_SUBMITED_DATA";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                if (Data.Result.Item2 == 0)
                {
                    TempData["ReturnValue"] = Datas.Result.Item2;
                    TempData["ReturnMessage"] = Datas.Result.Item3;
                }

                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }
        public async Task<IActionResult> ReScheduleEAC(Int64 ApplicationCode)
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                var rData = await _ppUnitOfWork.RaiseQueryDetail.HolidayDetails();
                ViewData["Holidays"] = rData.Item1;
                ViewData["LinkActiveClass"] = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                ViewData["EACTimeSlot"] = await _internal.EACNew.I_sp_EACTimeSlot();

                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }

        }
    }
}
