using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using System.Security.Cryptography;
using System.Text;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Controllers;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Linq;
using iText.StyledXmlParser.Jsoup.Nodes;
using static eNiwarn.Domain.Entities.CommonEnum.CommonEnum;
using Microsoft.Extensions.Configuration;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;

namespace eNiwarn.Areas.Internal.Controllers
{
    public class RaiseQueryController : InternalBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        public RaiseQueryController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _internal = iunternal;
            _ppUnitOfWork = ppUnitOfWork;
            _configuration = configuration;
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
        public async Task<IActionResult> RaiseQueryIndex(int AppTypeCode)
        {
            List<ApplicationBasicDetails> listAppBasicDetail = new List<ApplicationBasicDetails>();
            try
            {
                string ActionId = "5";
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Fresh Evaluation Process Application";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Forward Evaluation Process Application";
                }
                else if (ActionId == "2")
                {
                    ActionName = "Return Evaluation Process Application";
                }
                else if (ActionId == "3")
                {
                    ActionName = "Approve Evaluation Process Application";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Reject Evaluation Process Application";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Query Response Received from PP";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                //ValidateUser();;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
              
                var Data =await _internal.evaluationStageDetailNew.SP_IN_Internal_EO_RE_APP_GridDetail(0, UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId), "EOResponseReceived");
                CountApplicationMovementHistory ObjCount = new CountApplicationMovementHistory();
                ObjCount.AllCount = Data.Item1.Count();
                ObjCount.BulkWaterSupplyCount = Data.Item1.Where(a => a.ApplicationTypeCode == 1).Count();
                ObjCount.IndustryCount = Data.Item1.Where(a => a.ApplicationTypeCode == 2).Count();
                ObjCount.InfrastructureCount = Data.Item1.Where(a => a.ApplicationTypeCode == 3).Count();
                ObjCount.MiningCount = Data.Item1.Where(a => a.ApplicationTypeCode == 4).Count();
				ObjCount.FilterName = "Response Received";
                ViewData["InternalApplicationMovementCounter"] = ObjCount;
                if (AppTypeCode == 0)
                {
                    listAppBasicDetail = Data.Item1.ToList();
                }
                else
                {
                    listAppBasicDetail = Data.Item1.Where(a => a.ApplicationTypeCode == AppTypeCode).ToList();
                }

                var Datas =await _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                ViewData["ApplicationMovementCounter"] = Datas.Item1;
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = Data.Item2;
                    if (Data.Item2 == 0)
                    {
                        TempData["Return_Error"] = Data.Item3;
                    }
                    ViewData["ReturnMessage"] = Data.Item3;
                  
                }
                return View(listAppBasicDetail);
            }
            catch (Exception Ex)
            {
                TempData["Return_Error"] = Ex.Message + "  " + Ex.InnerException;
                return View();
            }
        }
        public async Task<IActionResult> RaiseQueryAction(Int64 ApplicationCode)
        {
            //ValidateUser();;
            GetActionStatus(Convert.ToInt64(ApplicationCode));
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            string InternalUserName = HttpContext.Session.GetString("InternalUserName");
            string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

            AcceptOrRaiseQuery();

            var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailFormForRaiseQuery(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));

            datas.applicationBasicDetails.EOAttachment.Where(x => x.FilePath != null).ToList().
                ForEach(x =>
                {
                    if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                    x.EO_Remarks = "";

                });

            datas.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS.ToList()
                .ForEach(m =>
                {
                    if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                    if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                });



            //var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
            foreach (var item in datas.applicationBasicDetails.EOAttachment)
            {
                if (item.EO_IsValid == true)
                {
                    item.EO_IsValidAndRaiseQuery = 1;

                }
                else
                {
                    item.EO_IsValidAndRaiseQuery = 0;
                }
            }
            // Self Inspection Raise Query
            var RaiseInspectionData = await _ppUnitOfWork.RaiseQueryDetail.GetRaiseQuerySelfInspection(ApplicationCode, UserId);
            if (RaiseInspectionData.Item1 != null && RaiseInspectionData.Item1.Count > 0)
            {
                RaiseInspectionData.Item1 = RaiseInspectionData.Item1.OrderByDescending(x => x.QueryRaiseDate).ThenBy(x => x.SelfInspectionHeadId).ToList();
            }
            datas.applicationBasicDetails.RaiseQuerySelfInspection= (RaiseInspectionData.Item1 == null)?null: RaiseInspectionData.Item1.Where(x=>x.EO_IsRaisedQueryVerified==null).ToList();
            if (datas.applicationBasicDetails.RaiseQuerySelfInspection.Count > 0)
            {
                datas.applicationBasicDetails.RaiseQuerySelfInspection.ForEach(c => c.SelfInspectionAction = 1);
            }
            ViewBag.RaiseQueryInspectionData = RaiseInspectionData.Item1;
			var data1 = await _ppUnitOfWork.RaiseQueryDetail.SP_RaiseQueryApplicationdetail(ApplicationCode);
			ViewBag.RaiseQueryApplicationDetail = data1.Item1;
			return View(datas);
        }


        public async Task<IActionResult> RaiseQueryAction_Bak(Int64 ApplicationCode)
        {
            //ValidateUser();;
            GetActionStatus(Convert.ToInt64(ApplicationCode));
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            string InternalUserName = HttpContext.Session.GetString("InternalUserName");
            string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
            List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();

            AcceptOrRaiseQuery();

            var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));

            datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().
                ForEach(x =>
                {
                    if (x.FilePath != null) x.FilePath = Models.CheckFile.Encrypt(x.FilePath);
                    x.EO_Remarks = "";

                });

            datas.Item1.iN_EvaluationOfficerActionDetailsS.ToList()
                .ForEach(m =>
                {
                    if (m.FilePath != "" && m.FilePath != null) m.FilePath = Models.CheckFile.Encrypt(m.FilePath);
                    if (m.NewFilePath != null) m.NewFilePath = Models.CheckFile.Encrypt(m.NewFilePath);
                });



            //var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
            foreach (var item in datas.Item1.EOAttachment)
            {
                if (item.EO_IsValid == true)
                {
                    item.EO_IsValidAndRaiseQuery = 1;

                }
                else
                {
                    item.EO_IsValidAndRaiseQuery = 0;
                }
            }
            return View(datas.Item1);
        }
        [HttpPost]
        public async Task<IActionResult> RaiseQueryAction(FinalSubmissionViewModel objentity)
        {
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
            int ActionStageId = 0;
            //ValidateUser();; 
            ActionStageId = GetActionStatus(objentity.applicationBasicDetails.ApplicationCode);
            Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
            string InternalUserName = HttpContext.Session.GetString("InternalUserName");
            string InternalUserDesignation = HttpContext.Session.GetString("InternalUserDesignation");
            AcceptOrRaiseQuery();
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
            if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == 5)
            { 

                if (objentity.applicationBasicDetails.RaiseQuerySelfInspection != null && objentity.applicationBasicDetails.ApplicationPurposeCode == 2)
                {
                    foreach (var item in objentity.applicationBasicDetails.RaiseQuerySelfInspection)
                    {
                        if (item.SelfInspectionAction == 1)
                        {
                            item.EO_IsRaisedQuery = false;
                            item.EO_IsRaisedQueryVerified = true;
                        }
                        else
                        {
                            item.EO_IsRaisedQuery = true;
                            item.EO_IsRaisedQueryVerified = false;
                        }
                    }
                    var RaiseQueryonSelfInspection = await _internal.evaluationStageDetailNew.SP_M_SelfInspectionHead(objentity.applicationBasicDetails.ApplicationCode, 0, "", "", "", "", true, "All");


                    if (objentity.applicationBasicDetails.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionAction == 0 && x.SelfInspectionHeadId == 1))
                    {
                        if (!objentity.applicationBasicDetails.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionHeadId == 2))
                        {
                            objentity.applicationBasicDetails.RaiseQuerySelfInspection.Add(RaiseQueryonSelfInspection.Item1.Where(x => x.SelfInspectionHeadId == 2).FirstOrDefault());
                        }

                        if (!objentity.applicationBasicDetails.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionHeadId == 3))
                        {
                            objentity.applicationBasicDetails.RaiseQuerySelfInspection.Add(RaiseQueryonSelfInspection.Item1.Where(x => x.SelfInspectionHeadId == 3).FirstOrDefault());
                        }
                    
                        objentity.applicationBasicDetails.RaiseQuerySelfInspection.Where(x => x.SelfInspectionHeadId == 2 || x.SelfInspectionHeadId == 3).ToList().ForEach(y => { y.SelfInspectionAction = 0; y.EO_IsRaisedQuery = true; y.EO_IsRaisedQueryVerified = false; });
                    }
                    else if (objentity.applicationBasicDetails.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionAction == 0 && x.SelfInspectionHeadId == 2))
                    {
                        if (!objentity.applicationBasicDetails.RaiseQuerySelfInspection.Exists(x => x.SelfInspectionHeadId == 3))
                        {
                            objentity.applicationBasicDetails.RaiseQuerySelfInspection.Add(RaiseQueryonSelfInspection.Item1.Where(x => x.SelfInspectionHeadId == 3).FirstOrDefault());
                        }
                        objentity.applicationBasicDetails.RaiseQuerySelfInspection.Where(x => x.SelfInspectionHeadId == 3).ToList().ForEach(y => { y.SelfInspectionAction = 0; y.EO_IsRaisedQuery = true; y.EO_IsRaisedQueryVerified = false; });
                    }
                }
                var AppDataByAppCode = await _internal.evaluationStageDetailNew.SP_IN_GetEMailAndSMSData(objentity.applicationBasicDetails.ApplicationCode);

                if (IsSMSFired)
                {
                    objEmailBodyContant.ApplicationCode = objentity.applicationBasicDetails.ApplicationCode;
                    objEmailBodyContant.UserID = Convert.ToInt32(AppDataByAppCode.Item1.UserID);
                    objEmailBodyContant.UserEmail = AppDataByAppCode.Item1.PPUserEmail;
                    if (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.RaiseQuery)
                    {
                        objEmailBodyContant.MailCC = AppDataByAppCode.Item1.OfficeEmail;
                    }
                    objEmailBodyContant.MobileNo = AppDataByAppCode.Item1.PPUserMobile;
                    objEmailBodyContant.Name = AppDataByAppCode.Item1.PPUserName;
                    objEmailBodyContant.ApplicationNumber = AppDataByAppCode.Item1.ApplicationNumber;
                    objEmailBodyContant.ProjectName = AppDataByAppCode.Item1.ProjectName;
                }
                var userActionDetails = new IN_EvaluationOfficerActionDetails
                {
                    FromUser = InternalUserName,
                    ForwardUserName = objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ForwardUserName
                };
                var data = await _internal.raiseQuery.SP_IN_RaiseQuery(objentity.applicationBasicDetails);
                if (objentity.applicationBasicDetails.OutputID == 1)
                {
                    if (IsSMSFired &&   (objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.ActionStatus == (int)enumWFActionStatus.RaiseQuery))
                    {
                        objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationQueryRaise;
                        await _unitOfWork.mailLogRepository.SendSms(objEmailBodyContant);
                        await _unitOfWork.mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, userActionDetails);
                    }
                }

                ViewData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                TempData["Return_Success"] = objentity.applicationBasicDetails.ErrorMessage;
                ViewData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                SetSessionValue(objentity.applicationBasicDetails.OutputID, objentity.applicationBasicDetails.ErrorMessage);
            }
            else
            {
                var dataRaiseQuery = await _internal.raiseQuery.SP_IN_ApplicationMovementHistory(objentity.applicationBasicDetails, objentity.applicationBasicDetails.iN_EvaluationOfficerActionDetails.InternalUser_Id,SystemIP);
                ViewData["ReturnValue"] = objentity.applicationBasicDetails.OutputID;
                TempData["Return_Success"] = objentity.applicationBasicDetails.ErrorMessage;
                ViewData["ReturnMessage"] = objentity.applicationBasicDetails.ErrorMessage;
                SetSessionValue(objentity.applicationBasicDetails.OutputID, objentity.applicationBasicDetails.ErrorMessage);
            }

            var datas = await _internal.raiseQuery.sp_IN_ApplicationFinalSubmissionDetailForm(objentity.applicationBasicDetails.ApplicationCode, UserId, Convert.ToInt32(RoleId[0]));
            // TempData["FinalSubmissionViewModelList"] = datas;

            if (objentity.applicationBasicDetails.OutputID != 0)
            {
                return RedirectToAction("RaiseQueryIndex");
            }
            else
            {
                TempData["Return_Error"] = objentity.applicationBasicDetails.ErrorMessage;//vinita

                return View(datas);
            }
        }


        public int GetActionStatus(Int64 ApplicationCode)
        {
            int StageId = 0;
            StagewiseActions Obj = new StagewiseActions();
            List<StagewiseActions> ListAction = new List<StagewiseActions>();
            var Data = _unitOfWork.CommonRepository.GetActionStatus(ApplicationCode, "RAISEQUERY");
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

        //public string Decrypt(string cipherText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    if (cipherText != null)
        //    {
        //    byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                cs.Close();
        //            }
        //            cipherText = Encoding.Unicode.GetString(ms.ToArray());
        //        }
        //    }
        //    }
        //    return cipherText;
        //}
        //public string Encrypt(string clearText)
        //{
        //    string EncryptionKey = "JUIGFD78Y789";
        //    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(clearBytes, 0, clearBytes.Length);
        //                cs.Close();
        //            }
        //            clearText = Convert.ToBase64String(ms.ToArray());
        //        }
        //    }
        //    return clearText;
        //}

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

        public void SetSessionValue(long ReturnValue, string ReturnMessage)
        {
            HttpContext.Session.SetInt32("ReturnValue", 0);
            HttpContext.Session.SetString("ReturnMessage", "");
            HttpContext.Session.SetInt32("ReturnValue", Convert.ToInt32(ReturnValue));
            HttpContext.Session.SetString("ReturnMessage", ReturnMessage);
        }


        public async Task<IActionResult> RaiseQueryOutBox()
        {
            try
            {
                string ActionId = "5";
                string ActionName = "";
                if (ActionId == "0")
                {
                    ActionName = "Fresh Evaluation Process Application";
                }
                else if (ActionId == "1")
                {
                    ActionName = "Forward Evaluation Process Application";
                }
                else if (ActionId == "2")
                {
                    ActionName = "Return Evaluation Process Application";
                }
                else if (ActionId == "3")
                {
                    ActionName = "Approve Evaluation Process Application";
                }
                else if (ActionId == "4")
                {
                    ActionName = "Reject Evaluation Process Application";
                }
                else if (ActionId == "5")
                {
                    ActionName = "Query Response Received from PP";
                }
                ViewBag.EvaluationProcessHeader = ActionName;
                //ValidateUser();;
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                List<string> RoleId = HttpContext.Session.GetString("InternalUserRoles").Split(',').ToList();
                var Data = _internal.raiseQuery.sp_IN_ApplicationBasicDetailsForm(UserId, Convert.ToInt32(RoleId[0]), Convert.ToInt32(ActionId));
                var Datas = _internal.evaluationStageDetails.SP_IN_Get_Count_Application_MovementHistory(UserId, Convert.ToInt32(RoleId[0]), "EO");
                ViewData["ApplicationMovementCounter"] = Datas.Result.Item1;
                var ReturnMessage = HttpContext.Session.GetString("ReturnMessage");
                Int32 ReturnValue = Convert.ToInt32(HttpContext.Session.GetInt32("ReturnValue"));
                if (ReturnValue != 0)
                {
                    ViewData["ReturnValue"] = ReturnValue;
                    ViewData["ReturnMessage"] = ReturnMessage;
                    HttpContext.Session.SetInt32("ReturnValue", 0);
                    HttpContext.Session.SetString("ReturnMessage", "");
                }
                return View(Data.Result);
            }
            catch (Exception Ex)
            {

                throw;
            }
        }
    }
}
