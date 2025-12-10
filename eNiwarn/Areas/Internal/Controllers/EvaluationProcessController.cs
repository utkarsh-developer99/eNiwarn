using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using static Dapper.SqlMapper;


namespace eNiwarn.Areas.Internal.Controllers
{
    public class EvaluationProcessController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public EvaluationProcessController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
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
                var Data = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");
                return View(Data.Result.Item1);
            }
            catch (Exception Ex)
            {

                throw;
            }
        }

        public IActionResult EvaluationProcessIndex(string ActionId)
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

                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");

                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;

                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;
                }
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        public async Task<IActionResult> EvaluationProcess(Int64 ApplicationCode)
        {
            try
            {
                SP_IN_Get_Count_Application_EACHistory();
                //ValidateUser();
                CommanDropDownBind();
                AcceptOrRaiseQuery();
                await GetAllGeology();
                ///SP_IN_GetUserAssignDetailFromEO(ApplicationCode, 0);


                GetActionStatus(Convert.ToInt64(ApplicationCode));
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = ApplicationCode;
                // var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                var result_ApplicationChargeCalculate = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = result_ApplicationChargeCalculate.Item1;
                var EacSummary = await _internal.EACNew.sp_IN_EACSummary(ApplicationCode);
                ViewBag.EacSummary = EacSummary;
                if (result_ApplicationChargeCalculate.Item2 == 1)
                {
                    var datas = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                    datas.Item1.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationBasicDetails.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
                    datas.Item1.applicationBasicDetails.applicationInvoiceDetail.Where(x => !x.C11.IsNullOrEmpty()).ToList();
                    SP_IN_GetUserAssignDetailFromEO(ApplicationCode, 0);
                    if (datas.Item1.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS.FirstOrDefault().ApplicationCode != 0)
                    {
                        SP_IN_GetUserAssignDetailFromEO(ApplicationCode, 0);
                    }
                    else
                    {
                        List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
                        Users_Internal Obj = new Users_Internal();
                        Obj.UserID = 0;
                        Obj.UserName = "";
                        ListUsers_Internaln.Add(Obj);
                        ViewBag.GetListUsers = ListUsers_Internaln;

                    }
                    string encryptedFilePath = Models.CheckFile.Encrypt(datas.Item4);
                    ViewBag.EvaluationFilePath = encryptedFilePath;

                    foreach (var data in datas.Item1.applicationBasicDetails.EOAttachment)
                    {
                        if (data.EO_IsValid == true)
                        {
                            data.EO_IsValidAndRaiseQuery = 1;
                        }
                        else
                        {
                            data.EO_IsValidAndRaiseQuery = 0;
                        }
                    }
                    ViewData["FinalSubmissionViewModelList"] = datas.Item1;
                    if (datas.Item2 == 0)
                    {
                        ViewData["ReturnValue"] = datas.Item2;
                        ViewData["ReturnMessage"] = datas.Item3;
                    }
                    return View(datas.Item1);
                }
                else
                {
                    ViewData["FinalSubmissionViewModelList"] = null;
                    ViewData["ReturnValue"] = result_ApplicationChargeCalculate.Item2;
                    ViewData["ReturnMessage"] = result_ApplicationChargeCalculate.Item3;
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
        }

        public async Task<ActionResult> GetAllGeology()
        {
            var data = await _unitOfWork.CommonRepository.SP_M_GetGeology();
            ViewBag.AllGeology = data.Item1;
            return Json(data);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckedPDF(Attachments filePath)
        {
            try
            {
                bool IsPdfFile = Models.CheckFile.IsPdfFile(filePath.FileName.FileName, filePath.FileName);
                if (IsPdfFile)
                {
                    if (filePath.FileName.Length <= 20 * 1024 * 1024)
                    {
                        return Json(new { result = "true", mesg = "Pdf file upload successfully" });
                    }
                    else
                    {
                        return Json(new { result = "false", mesg = "file size should be less than or equal to 20MB" });
                    }
                }
                else
                {
                    return Json(new { result = "false", mesg = "Please attach pdf only" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "false", mesg = ex.Message });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EvaluationProcess(FinalSubmissionViewModel objentity)
        {
            try
            {
                SP_IN_Get_Count_Application_EACHistory();
                int ActionStageId = 0;
                //ValidateUser();
                AcceptOrRaiseQuery();
                await GetAllGeology();
                SP_IN_GetUserAssignDetailFromEO(objentity.applicationBasicDetails.ApplicationCode, 0);
                foreach (var item in objentity.applicationBasicDetails.EOAttachment)
                {
                    if (item.EO_IsValidAndRaiseQuery == 1)
                    {
                        item.EO_IsRaisedQuery = false;
                        item.EO_IsValid = true;
                    }
                    else
                    {
                        item.EO_IsRaisedQuery = true;
                        item.EO_IsValid = false;
                    }
                }
                CommanDropDownBind();
                ActionStageId = GetActionStatus(objentity.applicationBasicDetails.ApplicationCode);
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                string InternalUserName = HttpContext.Session.GetString("InternalUserName");
                string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");

                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                ///SP_IN_GetUserAssignDetailFromEO(objentity.applicationBasicDetails.ApplicationCode);
                objentity.applicationBasicDetails.evaluationStageDetail.isActive = true;
                objentity.applicationBasicDetails.evaluationStageDetail.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                objentity.applicationBasicDetails.evaluationStageDetail.CreatedBy = UserId;

                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.CreatedBy = UserId;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.isActive = true;
                objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.StageID = ActionStageId;
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 5)
                {
                    var data = await _internal.evaluationStageDetails.SP_IN_RaiseQuery(objentity.applicationBasicDetails);
                    ViewData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                    ViewData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                    SetSessionValue(objentity.applicationBasicDetails.OutputID, objentity.applicationBasicDetails.ErrorMessage);
                }
                else
                {
                    Attachments attachment = new Attachments();
                    if (objentity.FileName != null)
                    {
                        var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                        attachment = await Models.FileAttachment.FileUpload(objentity.FileName, objentity.applicationBasicDetails.states.StateCode.ToString(), objentity.applicationBasicDetails.ApplicationCode, appSettings, UserId, "EVO");
                        var rData = await _internal.EACNew.sp_FileUploadAttachment(attachment);
                        attachment.AttachmentID = rData.Item1.AttachmentID;
                    }
                    objentity.applicationBasicDetails.UploadFileId = attachment.AttachmentID;

                    Int32 InternalUser_Id = objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.InternalUser_Id;
                    var dataRaiseQuery = await _internal.evaluationStageDetails.SP_IN_ApplicationMovementHistory(objentity.applicationBasicDetails, InternalUser_Id,SystemIP);

                    ViewData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                    ViewData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                    SetSessionValue(objentity.applicationBasicDetails.OutputID, objentity.applicationBasicDetails.ErrorMessage);
                    if (objentity.applicationBasicDetails.OutputID != 0)
                    {
                        await _internal.evaluationStageDetails.SP_IN_EvaluationOfficerActionDetails(objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails);
                        ViewData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                        ViewData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                        SetSessionValue(objentity.applicationBasicDetails.OutputID, objentity.applicationBasicDetails.ErrorMessage);
                        if (objentity.applicationBasicDetails.OutputID != 0)
                        {
                            if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 1 || objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 4)
                            {
                                var data = await _internal.evaluationStageDetails.SP_IN_EvaluationStageDetail(objentity.applicationBasicDetails);
                                if (objentity.applicationBasicDetails.evaluationStageDetail.OutputID != 0)
                                {
                                    if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 1 || objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 4)
                                    {
                                        if (objentity.applicationBasicDetails.IsEAC == true)
                                        {
                                            var data1 = await _internal.evaluationStageDetails.SP_IN_EAC_Initialize(objentity.applicationBasicDetails.ApplicationCode, InternalUser_Id, 1, UserId);
                                        }
                                    }

                                }
                            }
                        }
                    }
                }

                ////Rate Calculated Bind Data Start
                ChargeCalculation chargeCalculation = new ChargeCalculation();
                chargeCalculation.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                // var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);
                var chargeCalculationData = await _ppUnitOfWork.applicationChargeCalculation.sp_IN_ApplicationChargeDetail(objentity.applicationBasicDetails.ApplicationCode, "All", "");
                ViewBag.DataRateCalculation = chargeCalculationData.Item1;
                ////Rate Calculated Bind Data End
                var EacSummary = await _internal.EACNew.sp_IN_EACSummary(objentity.applicationBasicDetails.ApplicationCode);
                ViewBag.EacSummary = EacSummary;

                var datas = await _internal.evaluationStageDetails.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.applicationBasicDetails.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
                if (datas.Item2 == 0)
                {
                    ViewData["ReturnValue"] = datas.Item2;
                    ViewData["ReturnMessage"] = datas.Item3;
                    //SetSessionValue(datas.Item2, datas.Item3);
                }
                if (objentity.applicationBasicDetails.evaluationStageDetail.OutputID != 0 || objentity.applicationBasicDetails.OutputID != 0)
                {
                    return RedirectToAction("EvaluationProcessIndex", "EvaluationProcess");
                }

                ViewData["FinalSubmissionViewModelList"] = datas.Item1;

                return View(datas.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }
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
        public void AcceptOrRaiseQuery()
        {
            EnumComman Obj = new EnumComman();
            List<EnumComman> ListOffice = new List<EnumComman>();
            Obj = new EnumComman();
            Obj.Value = 1;
            Obj.Text = "Accept";
            ListOffice.Add(Obj);
            Obj = new EnumComman();
            Obj.Value = 0;
            Obj.Text = "Raise Query";
            ListOffice.Add(Obj);
            ViewBag.AcceptOrRaiseQuery = ListOffice;
        }
        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "EO");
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

        public int SP_IN_GetUserAssignDetailFromEO(Int64 ApplicationCode, int InternalActionStatus)
        {
            int StageId = 0;
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            var Data = _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Other", InternalActionStatus, 0);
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


        public async Task<IEnumerable<Users_Internal>> SP_IN_GetUserAssignDetailFromEOInReject(Int64 ApplicationCode, int InternalActionStatus, int Geology)
        {
            EvaluationStageDetail ObjEvaluationStageDetail = new EvaluationStageDetail();
            var Datas = await _internal.evaluationStageDetails.SP_IN_ValidateApplication_EvaluationStage(ApplicationCode, 0, 0);
            // ObjEvaluationStageDetail = Datas.Item1;
            int StageId = 0;
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            if (InternalActionStatus == 1 || InternalActionStatus == 0)
            {
                if (Datas.Item2 == 1)
                {
                    var Data = await _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Other", InternalActionStatus, 0);
                    foreach (Users_Internal action in Data.Item1)
                    {
                        Obj = new Users_Internal();
                        Obj.UserID = action.UserID;
                        Obj.UserName = action.UserName;

                        ListUsers_Internaln.Add(Obj);
                    }
                }
                else
                {
                    var Data = await _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEOByGeology(ApplicationCode, "Other", InternalActionStatus, Geology);
                    foreach (Users_Internal action in Data)
                    {
                        Obj = new Users_Internal();
                        Obj.UserID = action.UserID;
                        Obj.UserName = action.UserName;

                        ListUsers_Internaln.Add(Obj);
                    }
                }
            }
            else if (InternalActionStatus == 4)
            {
                var Data = await _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEO(ApplicationCode, "Other", InternalActionStatus, 0);
                foreach (Users_Internal action in Data.Item1)
                {
                    Obj = new Users_Internal();
                    Obj.UserID = action.UserID;
                    Obj.UserName = action.UserName;

                    ListUsers_Internaln.Add(Obj);
                }
            }




            return ListUsers_Internaln.ToList();
        }
        public async Task<IEnumerable<Users_Internal>> SP_IN_GetUserAssignDetailFromEOByGeology(Int64 ApplicationCode, int InternalActionStatus, int Geology)
        {
            int StageId = 0;
            Users_Internal Obj;
            List<Users_Internal> ListUsers_Internaln = new List<Users_Internal>();
            var Data = await _unitOfWork.CommonRepository.SP_IN_GetUserAssignDetailFromEOByGeology(ApplicationCode, "Other", InternalActionStatus, Geology);
            foreach (Users_Internal action in Data)
            {
                Obj = new Users_Internal();
                Obj.UserID = action.UserID;
                Obj.UserName = action.UserName;

                ListUsers_Internaln.Add(Obj);
            }

            return ListUsers_Internaln.ToList();
        }
        public int GetToUser(Int64 ApplicationCode, int InternalActionStatus)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "EO");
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

        [HttpPost]
        public IActionResult AppAttachment(Attachments attachment)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
            //string decrypted;
            string filename;
            string AppBasicFile;
            string newPath1;
            string newPath;
            string filePath1;
            string encryptedPath;

            Boolean isFileType = false;

            isFileType = IsPdfFile(attachment);

            if (isFileType == true)
            {
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null && attachment.FileName.Length > 0)
                {
                    //var data = HttpContext.Session.GetString("SessionUser");
                    Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                    //var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    var workingDirectory = Environment.CurrentDirectory;
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, attachment.StateCode.ToString(), DateTime.Now.Year.ToString(), attachment.ApplicationCode.ToString());

                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }

                    string FileExtensionName1 = Path.GetExtension(attachment.FileName.FileName);
                    AppBasicFile = attachment.AttachmentTypeCode + FileExtensionName1;

                    filename = "EVO_" + attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;

                    filePath1 = Path.Combine(folderpath, filename);

                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }

                    encryptedPath = Models.CheckFile.Encrypt(filePath1);

                    newPath = folderpath + "/" + filename;

                    newPath1 = appSettings.Value.FolderLocation + "/" + attachment.StateCode + "/" + DateTime.Now.Year + "/" + attachment.ApplicationCode.ToString() + "/" + filename;

                    if (attachment.OldPath != null)
                    {
                        string decryptedPath = Models.CheckFile.Decrypt(attachment.OldPath);
                        string filename1 = Path.GetFileName(decryptedPath);
                        var filescheck1 = Path.Combine(folderpath, filename1);
                        if (System.IO.File.Exists(filescheck1))
                        {
                            System.IO.File.Delete(filescheck1);
                        }
                    }

                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = "EVO";
                    attachment.isActive = true;
                    attachment.CreatedBy = UserId;
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    var a = _internal.evaluationStageDetails.sp_EvaluationAttachment(attachment);
                    var result = new Attachments
                    {
                        FullPath = encryptedPath,
                        AttachmentID = a.Result.Item2
                    };
                    return Json(result);
                }
            }

            return BadRequest("No file was uploaded");
        }

        //public string Decrypt(string cipherText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    if (cipherText != null)
        //    {
        //        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //        using (Aes encryptor = Aes.Create())
        //        {
        //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //                {
        //                    cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                    cs.Close();
        //                }
        //                cipherText = Encoding.Unicode.GetString(ms.ToArray());
        //            }
        //        }
        //    }
        //    return cipherText;
        //}
        //public string Encrypt(string clearText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    if (clearText != null)
        //    {
        //        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //        using (Aes encryptor = Aes.Create())
        //        {
        //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //                {
        //                    cs.Write(clearBytes, 0, clearBytes.Length);
        //                    cs.Close();
        //                }
        //                clearText = Convert.ToBase64String(ms.ToArray());
        //            }
        //        }
        //    }
        //    return clearText;
        //}
        static bool IsPdfFile(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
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
        public IActionResult ViewFile(string fileName)
        {
            string decryptedFileName = Models.CheckFile.Decrypt(fileName);
            // Assuming decryptedFileName is the correct file path after decryption
            if (System.IO.File.Exists(decryptedFileName))
            {
                return PhysicalFile(decryptedFileName, "application/pdf");
            }

            return NotFound();
        }
        public void SP_IN_Get_Count_Application_EACHistory()
        {
            try
            {
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Datas = _internal.EACNew.SP_IN_Get_Count_Application_EACHistory(UserId, Convert.ToInt32(RoleId[0]), "EAC");
                ViewData["EAC_Movement_Histry"] = Datas.Result.Item1;
                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;
                }
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
            }
        }

        public void SetSessionValue(long ReturnValue, string ReturnMessage)
        {
            HttpContext.Session.SetInt32("ReturnValue", 0);
            HttpContext.Session.SetString("ReturnMessage", "");
            HttpContext.Session.SetInt32("ReturnValue", Convert.ToInt32(ReturnValue));
            HttpContext.Session.SetString("ReturnMessage", ReturnMessage);
        }


        public IActionResult ResponseReceivedIndex()
        {
            string ActionId = null;
            try
            {
                ActionId = "2";
                ViewBag.EvaluationProcessActionId = ActionId;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "SELECT_LIST_SUBMITED_DATA";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);

                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");

                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;

                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;
                }
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        public IActionResult QueryRaisedIndex()
        {
            try
            {
                string ActionId = "5";
                ViewBag.EvaluationProcessActionId = ActionId;
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                string Query = "AppRaiseQuery";
                var Data = _internal.evaluationStageDetails.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), Query);
                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");
                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;

                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;
                }
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }

        public IActionResult OutBoxIndex(string ActionId)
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

                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "All");

                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;

                if (Datas.Result.Item2 == 0)
                {
                    ViewData["ReturnValue"] = Datas.Result.Item2;
                    ViewData["ReturnMessage"] = Datas.Result.Item3;
                }
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result.Item1);
            }
            catch (Exception ex)
            {
                ViewData["ReturnValue"] = 0;
                ViewData["ReturnMessage"] = ex.Message;
                return View();
            }

        }
        public async Task<IActionResult> PaymentHead(long AppCode)
        {
            try
            {
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var GetAllPaymentHeads = await _unitOfWork.CommonRepository.GetAllPaymentHeads("SELECT_LIST_DATA");
                ViewBag.GetAllPaymentHeads = GetAllPaymentHeads;
                ViewBag.ApplicationCode = AppCode;
                //var result = await _internal.renewableCapPayment.GetRenewPendingChargeDetails(AppCode);
                //ViewBag.ListOfPaymentHead = result.Item1;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = "Error :" + ex.Message + " " + ex.InnerException?.ToString();
                return View();
            }

        }

    }
}
