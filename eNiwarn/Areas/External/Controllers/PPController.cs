using eNiwarn.Controllers;
using eNiwarn.Domain.Base;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.PP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Exchange.WebServices.Data;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using System.Reflection.Emit;


namespace eNiwarn.Areas.External.Controllers
{
    [Authorize]
    public class PPController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;
        // const string SessionUserID = "_UserID";

        public PPController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region Application Basic Details

        //[HttpPost]
        //public async Task<JsonResult> AddAppBasicDetails(string usersJson)
        //{
        //    var applicationBasicDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);

        //     _ppUnitOfWork.applicationBasicDetails.InsertAsync(applicationBasicDetails);   
        //    HttpContext.Session.SetString("SessionAppID", Convert.ToString(applicationBasicDetails.OutputID));            
        //    return Json(applicationBasicDetails);
        //}
        [HttpPost]
        public async Task<IActionResult> EditApplicationBasicDetail(int AppCode)
        {
            var data = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);

            return Json(data);
        }
        //[HttpPost]
        //public async Task<IActionResult> FinalSubmit(int AppCode)
        //{
        //    var data=  _ppUnitOfWork.finalSubmission.FinalSubmit(AppCode);
        //    return Json(data);
        //}


        [HttpPost]
        public async Task<IActionResult> AddAppBasicDetails(string usersJson)
        {
            try
            {
                var applicationBasicDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);
                //applicationBasicDetails.ApplicationCode = 0;
                if (applicationBasicDetails.ApplicationCode <= 0)
                {
                    // appli.UserID
                    var result = await _ppUnitOfWork.applicationBasicDetails.InsertAsyncs(applicationBasicDetails);
                    if (result.Item2 == 1)
                    {
                        HttpContext.Session.SetString("SessionAppID", Convert.ToString(applicationBasicDetails.OutputID));

                        return Json(applicationBasicDetails);
                    }
                    else
                    {

                        return BadRequest(result.Item3);
                    }
                }
                else
                {
                    var data = HttpContext.Session.GetString("SessionAppID");
                    if (applicationBasicDetails.ApplicationCode != null && applicationBasicDetails.ApplicationCode != 0)  // Convert.ToInt64(data))
                    {
                        var resultD = await _ppUnitOfWork.applicationBasicDetails.UpdateAsyncs(applicationBasicDetails);
                        return Json(applicationBasicDetails);
                    }
                    return BadRequest("Application Code Does Not Exists");
                }

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        //public async Task<IActionResult> AddAppBasicDetails(string usersJson)
        //{
        //    try
        //    {
        //        var applicationBasicDetails = JsonConvert.DeserializeObject<ApplicationBasicDetails>(usersJson);
        //        //applicationBasicDetails.ApplicationCode = 0;
        //        if (applicationBasicDetails.ApplicationCode <= 0)
        //        {
        //            // appli.UserID
        //            _ppUnitOfWork.applicationBasicDetails.InsertAsync(applicationBasicDetails);
        //            HttpContext.Session.SetString("SessionAppID", Convert.ToString(applicationBasicDetails.OutputID));
        //            //ViewBagFormBinding(applicationBasicDetails.OutputID);
        //            //ViewBag.AppBasicDetails = _ppUnitOfWork.applicationBasicDetails.GetAllListByUserID()
        //            return RedirectToAction("Index", "ProfileDashboard", new { area = "" });
        //        }
        //        else
        //        {
        //            var data = HttpContext.Session.GetString("SessionAppID");
        //            if (applicationBasicDetails.ApplicationCode != null && applicationBasicDetails.ApplicationCode != 0)  // Convert.ToInt64(data))
        //            {
        //                _ppUnitOfWork.applicationBasicDetails.UpdateAsync(applicationBasicDetails);

        //            }
        //            return Json(applicationBasicDetails);
        //        }


        //        // 

        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> UpdateAppBasicDetails(ApplicationBasicDetails applicationBasicDetails)
        //{
        //    try
        //    {
        //        var data = HttpContext.Session.GetString("SessionAppID");
        //        if (applicationBasicDetails.ApplicationCode == Convert.ToInt64(data))
        //        {
        //            _ppUnitOfWork.applicationBasicDetails.UpdateAsync(applicationBasicDetails);
        //            return Json(applicationBasicDetails);

        //        }
        //        return Json(applicationBasicDetails);

        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}
        #endregion

        #region Application Breakup / Water Requirement Details
        //[HttpPost]
        //public async Task<IActionResult> GetAllWateringFormList(long AppCode)
        //{
        //	var data = _unitOfWork.AdminUnitOfWork.formWaterRequirementActivity.GetAllListByAppTypeCode(AppCode);
        //	return Json(data.Result);
        //}

        //[HttpPost]
        //public async Task<IActionResult> AddAppWaterRequirementDetails(string applicationWaterRequirementDetails)
        //{
        //	try
        //	{
        //		var dataCode = HttpContext.Session.GetString("SessionAppID");
        //		var dataPersons = JsonConvert.DeserializeObject<ApplicationWaterRequirement[]>(applicationWaterRequirementDetails);

        //		long appCode = Convert.ToInt64(dataPersons[0].ApplicationCode);
        //		var data = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(appCode);

        //		if (data == null)
        //		{
        //			foreach (var item in dataPersons)
        //			{
        //				if (item.ApplicationCode != 0)
        //				{
        //					_ppUnitOfWork.applicationWaterRequirement.InsertAsync(item);
        //				}
        //			}
        //			dataPersons[0].ErrorMessage = "Record Add SuccessFully";
        //			// var FindbyNewRecord = await _ppUnitOfWork.applicationWaterRequirement.GetAllListByAppCode(appCode);
        //			return Json(dataPersons);
        //		}
        //		else
        //		{
        //			foreach (var item in dataPersons)
        //			{
        //				if (item.AppWaterRequirementID != 0 && item.ApplicationCode != 0)
        //				{
        //					_ppUnitOfWork.applicationWaterRequirement.UpdateAsync(item);
        //				}

        //			}
        //			dataPersons[0].ErrorMessage = "Record Update SuccessFully";
        //			return Json(dataPersons);
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		throw;
        //	}

        //}

        //[HttpPost]
        //public async Task<IActionResult> EditAppWaterRequirementDetails(long AppCode)
        //{

        //	var data = await _ppUnitOfWork.applicationWaterRequirement.GetAllListByAppCode(AppCode);
        //	return Json(data);
        //}


        [HttpPost]
        public async Task<IActionResult> GetAppWaterRequirementDetails(long AppCode)
        {

            var data = await _ppUnitOfWork.applicationWaterRequirement.FindAsync(AppCode);
            return Json(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddBreakupofWaterRequirement(string ApplicationWaterRequirement)
        {
            ApplicationWaterRequirements ObjApplicationWaterRequirements = new ApplicationWaterRequirements();
            try
            {
                ObjApplicationWaterRequirements = JsonConvert.DeserializeObject<ApplicationWaterRequirements>(ApplicationWaterRequirement);
                if (ObjApplicationWaterRequirements.GroundWaterRequirement[0].ApplicationCode != 0)
                {
                    ObjApplicationWaterRequirements.isActive = true;
                    ObjApplicationWaterRequirements.IsDeleted = 0;
                    ObjApplicationWaterRequirements.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                    await _ppUnitOfWork.applicationWaterRequirement.InsertAsyncs(ObjApplicationWaterRequirements);


                }
                return Json(ObjApplicationWaterRequirements);
            }
            catch (Exception ex)
            {
                ObjApplicationWaterRequirements.OutputID = 0;

                ObjApplicationWaterRequirements.ErrorMessage = ex.Message;
                return Json(ObjApplicationWaterRequirements);
            }
        }
        #endregion

        #region Application Existing De-Watering  Structure Details first part

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWaterStructureDetailsExisting(ApplicationDewateringExistingDetails applicationDewateringExistingDetails)
        {
            var Data = await _ppUnitOfWork.applicationDewateringExistingDetails.FindAsync(applicationDewateringExistingDetails.ApplicationCode);
            if (Data.ApplicationCode == 0)
            {
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationDewateringExistingDetails.ApplicationCode != 0)
                //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
                {

                    applicationDewateringExistingDetails.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                    _ppUnitOfWork.applicationDewateringExistingDetails.InsertAsync(applicationDewateringExistingDetails);

                }
            }
            else
            {
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationDewateringExistingDetails.ApplicationCode != 0)
                {

                    applicationDewateringExistingDetails.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                    _ppUnitOfWork.applicationDewateringExistingDetails.UpdateAsync(applicationDewateringExistingDetails);

                }
            }
            return Json(applicationDewateringExistingDetails);
        }

        ///Add By Narendra
        [HttpPost]
        public async Task<IActionResult> GetDeWaterStructureDetailsExisting(long AppCode)
        {
            var Data = _ppUnitOfWork.applicationDewateringExistingDetails.FindAsync(AppCode);
            return Json(Data.Result);
        }

        #endregion

        #region Application Existing De-Watering  Structure Details

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWateringStructureExisting(ApplicationDewateringExistingStructure applicationDewateringExistingStructure)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationDewateringExistingStructure.ApplicationCode != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {

                applicationDewateringExistingStructure.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                _ppUnitOfWork.applicationDewateringExistingStructure.InsertAsync(applicationDewateringExistingStructure);

            }
            return Json(applicationDewateringExistingStructure);
        }

        [HttpPost]
        ////code by me
        public async Task<IActionResult> GetAllListDeWateringStructureExisting(long AppCode)
        {
            var Data = await _ppUnitOfWork.applicationDewateringExistingStructure.GetFindAsyncByUser(AppCode);
            //ViewBag.DeWateringGroundAbstractionStructureExisting = Data.Result;
            return Json(Data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDeWaterAppExisting(long id)
        {
            if (id != 0 && id != null)
            {
                // var dataCode = HttpContext.Session.GetString("SessionAppID");
                _ppUnitOfWork.applicationDewateringExistingStructure.DeleteAsync(id);
            }
            return Json("delete succuss");
        }

        #endregion

        #region Application Proposed De-Watering  Structure Details

        [HttpPost]
        ////code by me
        public async Task<IActionResult> AddDeWateringStructureProposed(ApplicationDewateringProposedStructure applicationDewateringProposedStructure)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationDewateringProposedStructure.ApplicationCode != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {

                applicationDewateringProposedStructure.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                _ppUnitOfWork.applicationDewateringProposedStructure.InsertAsync(applicationDewateringProposedStructure);

            }
            return Json(applicationDewateringProposedStructure);
        }

        [HttpPost]

        public async Task<IActionResult> GetAllListDeWateringStructureProposed(long AppCode)
        {
            var Data = await _ppUnitOfWork.applicationDewateringProposedStructure.GetFindAsyncByUser(AppCode);
            //ViewBag.DeWateringGroundAbstractionStructureExisting = Data.Result;
            return Json(Data.Item1);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteDeWaterAppProposed(long id)
        {
            if (id != 0 && id != null)
            {
                // var dataCode = HttpContext.Session.GetString("SessionAppID");
                _ppUnitOfWork.applicationDewateringProposedStructure.DeleteAsync(id);
            }
            return Json("deleted succussfully");
        }

        #endregion

        #region Application Existing GW Structure Details
        [HttpPost]
        public async Task<IActionResult> AddAppGroundAbstractionStructureExisting(ApplicationExistingGWStructure applicationGroundAbstractionStructureExisting)
        {
            try
            {
                var dataCode = HttpContext.Session.GetString("SessionAppID");
                if (applicationGroundAbstractionStructureExisting.ApplicationCode != 0)
                {
                    applicationGroundAbstractionStructureExisting.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                    _ppUnitOfWork.applicationGroundAbstractionStructureExisting.InsertAsync(applicationGroundAbstractionStructureExisting);


                }
                return Json(applicationGroundAbstractionStructureExisting);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetListForGroundwaterAbstractionStructureExisting(long AppCode)
        {
            var Data = await _ppUnitOfWork.applicationGroundAbstractionStructureExisting.GetAllAsyncByAppCode(AppCode);
            return Json(Data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAppGroundAbstractionStructureExisting(ApplicationExistingGWStructure applicationGroundAbstractionStructureExisting)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationGroundAbstractionStructureExisting.AppExistingGWStructure_ID != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {

                applicationGroundAbstractionStructureExisting.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                applicationGroundAbstractionStructureExisting.isActive = true;
                _ppUnitOfWork.applicationGroundAbstractionStructureExisting.DeleteAsync(applicationGroundAbstractionStructureExisting.AppExistingGWStructure_ID);

            }
            return Json(applicationGroundAbstractionStructureExisting);
        }


        #endregion

        #region Application Proposed GW Structure Details

        [HttpPost]
        public async Task<IActionResult> GetListForGroundAbstractionStructureProposed(long AppCode)
        {
            var Data = await _ppUnitOfWork.applicationGroundAbstractionStructureProposed.GetAllAsyncByAppCode(AppCode);
            return Json(Data.Item1);
        }

        [HttpPost]
        public async Task<IActionResult> AddAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposed)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationGroundAbstractionStructureProposed.ApplicationCode != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {
                applicationGroundAbstractionStructureProposed.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                applicationGroundAbstractionStructureProposed.isActive = true;
                _ppUnitOfWork.applicationGroundAbstractionStructureProposed.InsertAsync(applicationGroundAbstractionStructureProposed);

            }
            return Json(applicationGroundAbstractionStructureProposed);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposed)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationGroundAbstractionStructureProposed.AppProposedGWStructureID != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {
                applicationGroundAbstractionStructureProposed.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                _ppUnitOfWork.applicationGroundAbstractionStructureProposed.DeleteAsync(applicationGroundAbstractionStructureProposed.AppProposedGWStructureID);

            }
            return Json(applicationGroundAbstractionStructureProposed);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAppGroundAbstractionStructureProposed(ApplicationProposedGWStructure applicationGroundAbstractionStructureProposedUpdate)
        {
            var dataCode = HttpContext.Session.GetString("SessionAppID");
            if (applicationGroundAbstractionStructureProposedUpdate.ApplicationCode != 0)
            //if (applicationLocation.ApplicationCode == Convert.ToInt64(dataCode) )
            {
                applicationGroundAbstractionStructureProposedUpdate.isActive = true;
                applicationGroundAbstractionStructureProposedUpdate.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                _ppUnitOfWork.applicationGroundAbstractionStructureProposed.UpdateAsync(applicationGroundAbstractionStructureProposedUpdate);

            }
            return Json(applicationGroundAbstractionStructureProposedUpdate);
        }
        #endregion

        #region Application NBC Residential Details

        [HttpPost]
        public async Task<IActionResult> AddApplicationNBCResidential(string ApplicationNBCData)
        {
            NBCData ObjNBCData = new NBCData();
            ObjNBCData = JsonConvert.DeserializeObject<NBCData>(ApplicationNBCData);
            if (ObjNBCData.NBCDataDetails[0].ApplicationCode != 0)
            {
                ObjNBCData.NBCDataDetails[0].isActive = true;
                ObjNBCData.NBCDataDetails[0].IsDeleted = false;
                ObjNBCData.NBCDataDetails[0].CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("_UserID"));
                _ppUnitOfWork.applicationNBCDetail.InsertAsync(ObjNBCData);
            }
            return Json(String.Format("'Success':'false','Error':'{0}'"));
        }

        [HttpPost]
        public async Task<IActionResult> GetApplicationNBCResidential(int ApplicationCode)
        {
            var Data = _ppUnitOfWork.applicationNBCDetail.FindAsync(ApplicationCode);
            return Json(Data.Result);
        }
        #endregion

        #region Application Attachment Details

        [HttpPost]
        public async Task<IActionResult> ApplicationAttachmentsByAppCode(string AppCode)
        {
            var Data = await _ppUnitOfWork.applicationAttachments.GetAllAsyncByAppCode(Convert.ToInt32(AppCode));
            return Json(Data.Item1);
        }
        [HttpPost]
        public IActionResult ApplicationBasicAttachmentsCheckedPDF(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader r = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
                    string fileclass = "";
                    byte buffer;

                    if (fileExtension != null && fileExtension != "")
                    {
                        buffer = r.ReadByte();
                        fileclass = buffer.ToString();
                        buffer = r.ReadByte();
                        fileclass += buffer.ToString();
                        if (fileclass == "3780")
                        {
                            return Json("true");
                            //  return true;
                        }
                    }
                }
                return Json("false");


            }
            catch (Exception)
            {
                return Json("false");
            }

        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult AppAttachment(Attachments attachment)
        {
            string decrypted;
            string filename = null;

            Boolean isFileType = false;

            isFileType = IsPdfFile(attachment);



            if (isFileType == true)
            {
                if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null)
                {
                    var data = HttpContext.Session.GetString("SessionUser");
                    var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                    var workingDirectory = Environment.CurrentDirectory;
                    decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                    //string decry = EncryptAndDecryptStaticClass.Decrypt(decrypted);
                    var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year);  //+ decrypted);
                    Directory.CreateDirectory(folderpath);

                    if (attachment.OldPath != null)
                    {

                        var checkpath = Path.Combine(workingDirectory + "\\wwwroot\\" + attachment.OldPath);

                        filename = Path.GetFileName(checkpath);
                        var filescheck1 = Path.Combine(folderpath, filename);
                        if (System.IO.File.Exists(filescheck1))
                        {
                            string TempAttachmentTypeCode = attachment.AttachmentTypeCode;
                            attachment.AttachmentTypeCode = attachment.AttachmentTypeCode.Remove(0, 9);
                            _ppUnitOfWork.applicationAttachments.DeleteAsyncWithAppCodeAndFileCode(attachment.ApplicationCode, attachment.AttachmentTypeCode);
                            attachment.AttachmentTypeCode = TempAttachmentTypeCode;
                            System.IO.File.Delete(filescheck1);
                        }
                    }

                    if (attachment.FileName != null && attachment.FileName.Length > 0)
                    {
                        string AppBasicFile = null;
                        string FileExtensionName = Path.GetExtension(attachment.FileName.FileName);
                        AppBasicFile = attachment.AttachmentTypeCode.Remove(0, 9) + FileExtensionName;

                        filename = attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
                        var filePathCheck = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year, filename);

                        var filePath = Path.Combine("UsersDocuments\\" + SessionUser.StateCode + '\\' + DateTime.Now.Year, filename);
                        using (var stream = new FileStream(filePathCheck, FileMode.Create))
                        {
                            attachment.FileName.CopyTo(stream);
                        }

                        string newPath = SessionUser.StateCode + "/" + DateTime.Now.Year + "/" + filename;
                        // attachment.

                        if (attachment.AttachmentTypeCode != "undefined")
                        {
                            attachment.AttachmentTypeCode = attachment.AttachmentTypeCode.Remove(0, 9);
                            attachment.NewFileName = filename;
                            attachment.FilePath = filePath;
                            attachment.isActive = true;
                            attachment.CreatedBy = SessionUser.UserID;
                            _ppUnitOfWork.applicationAttachments.InsertAsync(attachment);
                        }


                        return Json(newPath);
                    }
                }
            }
            return BadRequest("No file was uploaded");
            //return  JsonResult(new {message="No file uploaded",error=true});

        }

        static bool IsPdfFile(Attachments filePath)
        {
            try
            {
                if (filePath.FileName.FileName != "" && filePath.FileName.FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(filePath.FileName.FileName).ToLower();
                    System.IO.BinaryReader r = new System.IO.BinaryReader(filePath.FileName.OpenReadStream());
                    string fileclass = "";
                    byte buffer;

                    if (fileExtension != null && fileExtension != "")
                    {
                        buffer = r.ReadByte();
                        fileclass = buffer.ToString();
                        buffer = r.ReadByte();
                        fileclass += buffer.ToString();
                        if (fileclass == "3780")
                        {
                            return true;
                        }
                    }
                }

                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult AppAttachmentBasicDetails(Attachments attachment)
        {
            string decrypted;
            string filename = null;

            //Boolean isFileType = false;

            //isFileType = IsPdfFile(attachment);

            //if (isFileType)
            //{
            if (attachment.FileName.FileName != "" && attachment.FileName.FileName != null)
            {
                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var workingDirectory = Environment.CurrentDirectory;
                decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                //string decry = EncryptAndDecryptStaticClass.Decrypt(decrypted);
                var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year);  //+ decrypted);
                Directory.CreateDirectory(folderpath);

                deleteAppBasicAtt(attachment);

                if (attachment.FileName != null && attachment.FileName.Length > 0)
                {
                    string AppBasicFile = null;
                    string FileExtensionName = Path.GetExtension(attachment.FileName.FileName);

                    AppBasicFile = "OldNOCAttatchment.pdf";


                    filename = attachment.ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "__" + AppBasicFile;
                    var filePathCheck = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year, filename);

                    var filePath = Path.Combine("UsersDocuments\\" + SessionUser.StateCode + "\\" + DateTime.Now.Year, filename);
                    using (var stream = new FileStream(filePathCheck, FileMode.Create))
                    {
                        attachment.FileName.CopyTo(stream);
                    }

                    string newPath = SessionUser.StateCode + "/" + DateTime.Now.Year + "/" + filename;
                    // attachment.


                    //attachment.NewFileName = filename;
                    //attachment.FilePath = filePath;
                    //attachment.isActive = true;
                    //attachment.CreatedBy = SessionUser.UserID;
                    var databinding = _ppUnitOfWork.applicationBasicDetails.FindAsync(attachment.ApplicationCode);
                    // databinding = newPath;

                    ApplicationBasicDetails applicationBasicDetails = databinding.Result;
                    applicationBasicDetails.ExistingNOCFilePath = filePath;

                    _ppUnitOfWork.applicationBasicDetails.UpdateAsync(applicationBasicDetails);

                    return Json(newPath);
                }
            }
            else
            {
                deleteAppBasicAtt(attachment);
            }
            //	}

            return BadRequest("No file was uploaded");
        }

        private void deleteAppBasicAtt(Attachments attachment)
        {
            string decrypted;
            string filename = null;

            if (attachment.OldPath != null)
            {

                var data = HttpContext.Session.GetString("SessionUser");
                var SessionUser = JsonConvert.DeserializeObject<Users>(data);
                var workingDirectory = Environment.CurrentDirectory;
                decrypted = EncryptAndDecryptStaticClass.encrypt(Convert.ToString(SessionUser.UserID));
                //string decry = EncryptAndDecryptStaticClass.Decrypt(decrypted);
                var folderpath = Path.Combine(workingDirectory + "\\wwwroot\\UsersDocuments\\" + decrypted);
                Directory.CreateDirectory(folderpath);


                var checkpath = Path.Combine(workingDirectory + "\\wwwroot\\" + attachment.OldPath);

                filename = Path.GetFileName(checkpath);
                var filescheck1 = Path.Combine(folderpath, filename);
                if (System.IO.File.Exists(filescheck1))
                {
                    //string TempAttachmentTypeCode = attachment.AttachmentTypeCode;
                    // attachment.AttachmentTypeCode = attachment.AttachmentTypeCode.Remove(0, 9);
                    // _ppUnitOfWork.applicationAttachments.DeleteAsyncWithAppCodeAndFileCode(attachment.ApplicationCode, attachment.AttachmentTypeCode);
                    // attachment.AttachmentTypeCode = TempAttachmentTypeCode;
                    System.IO.File.Delete(filescheck1);
                }
            }
        }

        [HttpPost]
        public JsonResult ReturnJSONDataToAddAttachementRemark(string dataJsonString) //It will be fired from Jquery ajax call
        {
            List<Attachments> objAttachment = new List<Attachments>();
            objAttachment = JsonConvert.DeserializeObject<List<Attachments>>(dataJsonString);

            foreach (Attachments item in objAttachment)
            {
                _ppUnitOfWork.applicationAttachments.UpdateAsyncRemarks(item);
            }

            return Json(objAttachment, new System.Text.Json.JsonSerializerOptions());// new Newtonsoft.Json.JsonSerializerSettings());
        }



        #endregion

        #region Application final Submission
        [HttpPost]
        public async Task<IActionResult> FinalSubmissionByAppaCode(long AppCode)
        {
            var userID = HttpContext.Session.GetInt32("_UserID");
            if (AppCode != 0)
            {
                var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(AppCode, Convert.ToInt32(userID));

                return Json(data.Item1);
            }

            return BadRequest("App Code Not Found..");
        }

        public async Task<IActionResult> FinalSubmissionByAppaCodeUpdate(long AppCode)
        {
            if (AppCode != 0)
            {
                string SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                var userID = HttpContext.Session.GetInt32("_UserID");
                var data = await _ppUnitOfWork.finalSubmission.FinalSubmit(AppCode, Convert.ToInt64(userID), SystemIP);
                return Json(data.Item1);
            }

            return BadRequest("App Code Not Found..");
        }

        [HttpGet]
        public async Task<IActionResult> ViewFinalSubmissionByAppaCode(long AppCode)
        {
            try
            {
                var userID = HttpContext.Session.GetInt32("_UserID");
                if (AppCode != 0)
                {
                    var data = await _ppUnitOfWork.finalSubmission.GetAllListByApplicationCode(AppCode, Convert.ToInt32(userID));
                    if (data.Item2 == 1)
                    {
                        // ViewBag.AllList = data; 
                        ViewData["FinalSubmissionViewModelList"] = data.Item1;
                    }
                    else
                    {
                        TempData["ReturnValue"] = data.Item2;
                        TempData["ReturnMessage"] = data.Item3;
                    }
                }
                else
                {
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "App code issue";
                }

                return View();
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View();
            }
        }


        #endregion

        #region CheckApplicationEligbility

        public IActionResult Checkeligibility()
        {

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> AppEligibilityChecks(ApplicationEligibilityChecks applicationEligibility)
        {
            _ppUnitOfWork.applicationEligibilityChecks.InsertAsync(applicationEligibility);
            return Json(applicationEligibility);
        }

        #endregion

        #region Application Rate Calculation

        [HttpPost]
        public async Task<IActionResult> GetApplicationRateCalculated(string ApplicationCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Data = await _ppUnitOfWork.applicationChargeCalculation.RateCalculate(lng_AppCode);
            return Json(Data.Item1);

        }
        #endregion

        #region ChargeCalculator
        public IActionResult ChargeCalculation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AppChargeCalculation(ChargeCalculation chargeCalculation)
        {
            var chargeCalculationData = await _ppUnitOfWork.ApplicationChargeCalculator.sp_CalculateCharges(chargeCalculation);

            return Json(chargeCalculationData.Item1);
        }

        #endregion


        [HttpGet]
        public async Task<IActionResult> PPUser(long AppCode)
        {
            if (AppCode == 0)
            {
                return View();
            }
            else
            {
                //  ViewBag.AppBasicDetails = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);
                ViewData["AppBasicDetails"] = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);
                return View();

            }

        }

        public async void ViewBagFormBinding(long AppCode)
        {
            if (AppCode != 0)
            {
                ViewBag.AppBasicDetails = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);

                //var new_data = await _ppUnitOfWork.applicationBasicDetails.FindAsync(AppCode);
            }
        }

        //public async void GetByUserDataSession(long AppCode)
        //{
        //    var data = HttpContext.Session.GetString("SessionUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        var SessionUser = JsonConvert.DeserializeObject<Users>(data);
        //        ViewData["UserData"] = SessionUser;
        //    }
        //    else
        //    {
        //        var userID = HttpContext.Session.GetInt32("_UserID");               
        //    }

        //}

        //public void ViewDataSample(int id)
        //{
        //    Users vMUsers = new Users();
        //    vMUsers = _unitOfWork.UserRepository.GetUsersById(Convert.ToInt32(id));

        //    ViewData["UserData"] = new Users
        //    {
        //        UserID = vMUsers.UserID,
        //        Email = vMUsers.Email,
        //        Mobile = vMUsers.Mobile,
        //        FirstName = vMUsers.FirstName,
        //        LastName = vMUsers.LastName,
        //        LastLogin = vMUsers.LastLogin,
        //        isActive = vMUsers.isActive

        //    };
        //}

        [HttpPost]
        public async Task<IActionResult> SP_PP_ApplicationMovementHistoryValidate(string ApplicationCode)
        {
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Data = await _ppUnitOfWork.finalSubmission.SP_PP_ApplicationMovementHistoryValidate(lng_AppCode);
            return Json(Data.Item1);

        }
        [HttpPost]
        public async Task<IActionResult> sp_Pp_ApplicationFinalSubmission_For_Exemption(string ApplicationCode)
        {
            long UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Data = await _ppUnitOfWork.finalSubmission.sp_Pp_ApplicationFinalSubmission_For_Exemption(lng_AppCode, UserId);
            return Json(Data.Item1);

        }
        [HttpPost]
        public JsonResult FinalSubmission_PrevButtionClick(string ApplicationCode)
        {
            var NewUrl = "";
            long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));
            var Exemption = _ppUnitOfWork.applicationBasicDetails.GetExemptionRemrks_ByAppCode(lng_AppCode);
            if (Exemption.Result.Item2.ToUpper() == "EXEMPTED")
            {
                NewUrl = @Url.Action("AppAttachement", "AppBasicDetails", new { Area = "External", AppCode = lng_AppCode });
            }
            else
            {
                NewUrl = @Url.Action("ApplicationRateCalculated", "AppBasicDetails", new { Area = "External", AppCode = lng_AppCode });
            }
            return Json(new { result = "Redirect", url = NewUrl });

        }
    }
}