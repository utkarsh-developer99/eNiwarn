using Dapper;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Data;
using System.Reflection.Emit;

namespace eNiwarn.Areas.External.Controllers
{
    public class ProjectLocationController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPpUnitOfWork _ppUnitOfWork;

        public ProjectLocationController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ppUnitOfWork = ppUnitOfWork;

        }
        public async Task<IActionResult> AppProjectLocation(string AppCode)
        {
            try
            {
                long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(AppCode));

                var userID = _unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"));               
                await GetAllState();
                GetWetLandArea();
                var data = await _ppUnitOfWork.ProjectLocation.GetAppProjectLocationDetails(lng_AppCode);
                data.Item1.DecodeId = AppCode;
                ViewData["AppBasicDetails"] = data.Item1;
                ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(lng_AppCode);
                if (data.Item2 == 1)
                {
                    await GetAllDistrict(data.Item1.states.StateCode, "GWRE");
                    await GetAllSubDistrictBlocks(data.Item1.states.StateCode, data.Item1.districts.DistrictCode);
                    
                    return View(data.Item1);
                }
                else
                {
                    TempData["ReturnValue"] = data.Item2;
                    TempData["ReturnMessage"] = data.Item3;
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
        public async Task<IActionResult> AppProjectLocation(string SaveDraft, ApplicationBasicDetails objABD)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            int userID = Convert.ToInt32(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
            objABD.ApplicationCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(objABD.DecodeId));
            try
            {
                if (objABD.ApplicationCode != 0)  // Convert.ToInt64(data))
                {
                    applicationBasicDetails = await _ppUnitOfWork.applicationBasicDetails.FindAsync(objABD.ApplicationCode);
                    var NBCData = await _ppUnitOfWork.applicationBasicDetails.SP_PP_DeleteNBC(objABD.ApplicationCode);
                    if (NBCData.Item1 == 1)
                    {

                        applicationBasicDetails.DecodeId = _unitOfWork.customIDataProtection.Decode(applicationBasicDetails.ApplicationCode.ToString());
                        var NewUrl = "";

                        ViewData["AppBasicDetails"] = applicationBasicDetails;
                        ViewData["LinkActiveClass"] = await _ppUnitOfWork.applicationBasicDetails.GetFormLinkActiveClass(objABD.ApplicationCode);                    
                        if (applicationBasicDetails.OutputID != 0)
                        {
                            if (SaveDraft != "Save")
                            {
                                if (applicationBasicDetails.applicationType.AppTypeCode == 5)
                                {
                                    return RedirectToAction("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = objABD.DecodeId });
                                }
                                else
                                {
                                if (applicationBasicDetails.DrinkingDomesticUse == true)
                                {
                                    if (applicationBasicDetails.applicationType.AppTypeCode != 1)
                                    {
                                        return RedirectToAction("AppNBCDetails", "AppBasicDetails", new { Area = "External", AppCode = objABD.DecodeId });
                                    }
                                    else
                                    {
                                        return RedirectToAction("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = objABD.DecodeId });
                                    }

                                }
                                else
                                {
                                    return RedirectToAction("BreakupWaterRequirements", "AppBasicDetails", new { Area = "External", AppCode = objABD.DecodeId });

                                }
                            }
                            }
                            else
                            {

                                return View(applicationBasicDetails);
                            }
                        }
                        else
                        {
                            TempData["ReturnValue"] = 0;
                            TempData["ReturnMessage"] = applicationBasicDetails.ErrorMessage;
                            return View(applicationBasicDetails);
                        }
                    }
                    else
                    {
                        TempData["ReturnValue"] = NBCData.Item1;
                        TempData["ReturnMessage"] = NBCData.Item2;
                    }
                }
                else
                {
                  
                    TempData["ReturnValue"] = 0;
                    TempData["ReturnMessage"] = "Application Code Does Not Exists";
                    return View();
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
         

        public async Task GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("GWRE");
            ViewBag.State = data;
        }



        public async Task<ActionResult> GetAllDistrict(int stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts(stateCode, "GWRE");
            ViewBag.Disticts = data;
            return Json(data);
        }

        public async Task<ActionResult> GetAllSubDistrictBlocks(int stateCode, int DistrictCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks(stateCode, DistrictCode);
            ViewBag.SubDisticts = data;
            return Json(data);
        }

        public void GetWetLandArea()
        {
            List<CommonChar> CommonChar = new List<CommonChar>
                {
                    new CommonChar { Name = "YES", Value = "Y"},
                    new CommonChar { Name = "NO", Value = "N"}
                };

            ViewBag.WetLandArea = CommonChar;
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
