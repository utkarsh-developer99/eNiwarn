using eNiwarn.Domain.Entities.ApiLayer;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using eNiwarn.Infrastructure.Interface.ApiLayer;
using System.Security.Cryptography;
using Microsoft.CodeAnalysis;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace eNiwarn.Areas.ApiLayer
{
    [Route("api/[controller]")]
    [ApiController]
    public class NSWSController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApiUnitOfWork _apiUnitOfWork;
        // const string SessionUserID = "_UserID";

        public NSWSController(IUnitOfWork unitOfWork, IApiUnitOfWork apiUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _apiUnitOfWork = apiUnitOfWork;
        }


        // GET: api/<NSWSController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        /*// GET api/<NSWSController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<NSWSController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        } */

        string strControllerName = "NSWSController";
        string strActionName = "Register";

        [HttpPost]
        public IActionResult Register([FromBody] UserNsws objUserNsws)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

            NSWSUser obj_NSWSUser = new NSWSUser();

            SSOAuthentication obj_SSOAuthentication = null;

            HttpResponseMessage response = null;

            HttpResponseMessage message = null;

            string data = string.Empty;
            string encodedPath;

            try
            {
                if (objUserNsws.InvestorSwsId == "")
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Investor SWS Id should not be empty");
                }
                else
                {
                    if (ValidationUtility.ValidateSWSId(objUserNsws.InvestorSwsId))
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, "Investor SWS Id should be correct");
                    }
                }

                if (!(objUserNsws.ApprovalId == appSettings.Value.LicenseIdIND || objUserNsws.ApprovalId == appSettings.Value.LicenseIdINF || objUserNsws.ApprovalId == appSettings.Value.LicenseIdMIN || objUserNsws.ApprovalId == appSettings.Value.LicenseIdBWS))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "ApprovalId does not match");
                }

                if (objUserNsws.InvestorReqId == "" || string.IsNullOrEmpty(objUserNsws.InvestorReqId))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Investor Req Id should not be empty");
                }

                if (objUserNsws.ProjectId == "")
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Project Id should not be empty");
                }

                if (objUserNsws.UserFirstName == "" || string.IsNullOrEmpty(objUserNsws.UserFirstName))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "User First Name should not be empty");
                }

                if (objUserNsws.UserLastName == "" || string.IsNullOrEmpty(objUserNsws.UserLastName))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "User Last Name should not be empty");
                }

                if (objUserNsws.CompanyName == "" || string.IsNullOrEmpty(objUserNsws.CompanyName))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Name should not be empty");
                }

                if (objUserNsws.CompanyEmailId == "" || string.IsNullOrEmpty(objUserNsws.CompanyEmailId))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Email Id should not be empty");
                }

                if (objUserNsws.CompanyMobileNumber == "" || string.IsNullOrEmpty(objUserNsws.CompanyMobileNumber))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Mobile Number should not be empty");
                }

                if (objUserNsws.CompanyPanNumber == "" || string.IsNullOrEmpty(objUserNsws.CompanyPanNumber))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Pan Number should not be empty");
                }

                if (objUserNsws.CompanyGstNumber == "" || string.IsNullOrEmpty(objUserNsws.CompanyGstNumber))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Gst Number should not be empty");
                }

                if (objUserNsws.CompanyAddress == "" || string.IsNullOrEmpty(objUserNsws.CompanyAddress))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Address should not be empty");
                }

                if (objUserNsws.CompanyStateId == 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company State Id should not be empty");
                }

                if (objUserNsws.CompanyDistrictId == 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company District Id should not be empty");
                }

                if (objUserNsws.CompanyPinCode == 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Pin Code should not be empty");
                }

                obj_NSWSUser.InvestorSwsId = objUserNsws.InvestorSwsId;//User
                obj_NSWSUser.ApprovalId = objUserNsws.ApprovalId;
                obj_NSWSUser.InvestorReqId = objUserNsws.InvestorReqId;
                obj_NSWSUser.ProjectId = objUserNsws.ProjectId;
                obj_NSWSUser.UserFirstName = objUserNsws.UserFirstName;
                obj_NSWSUser.UserLastName = objUserNsws.UserLastName;
                obj_NSWSUser.CompanyName = objUserNsws.CompanyName;
                obj_NSWSUser.CompanyEmailId = objUserNsws.CompanyEmailId;
                obj_NSWSUser.CompanyMobileNumber = objUserNsws.CompanyMobileNumber;
                obj_NSWSUser.CompanyPanNumber = objUserNsws.CompanyPanNumber;
                obj_NSWSUser.CompanyGstNumber = objUserNsws.CompanyGstNumber;
                obj_NSWSUser.CompanyAddress = objUserNsws.CompanyAddress;
                obj_NSWSUser.CompanyStateId = objUserNsws.CompanyStateId;
                obj_NSWSUser.CompanyDistrictId = objUserNsws.CompanyDistrictId;
                obj_NSWSUser.CompanyPinCode = objUserNsws.CompanyPinCode;

                _apiUnitOfWork.formNsws.InsertData(obj_NSWSUser);



                if (obj_NSWSUser.OutputID == 1)
                {
                    try
                    {
                        _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "Data Insert Sucessfully", "No Error");

                        message = AccessToken(obj_NSWSUser, APIUrls.newauthTokenPPEURL, ref obj_SSOAuthentication);

                        _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "AccessToken API Sucessfully", "No Error");

                        if (message.StatusCode == HttpStatusCode.OK)
                        {
                            _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "AccessToken Status Code Ok", "No Error");

                            try
                            {
                                message = RedirectAPI(obj_SSOAuthentication.AccessToken, obj_NSWSUser.InvestorSwsId.ToString(), obj_NSWSUser.UserFirstName, obj_NSWSUser.ApprovalId, obj_NSWSUser.CompanyStateId, obj_NSWSUser.ProjectId, obj_NSWSUser.InvestorReqId);

                                _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "RedirectAPI Sucessfully", "No Error");

                                if (message.IsSuccessStatusCode)
                                {
                                    _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "RedirectAPI Status Code Ok", "No Error");
                                    //return StatusCode(Convert.ToInt16(message.StatusCode), message.StatusCode);
                                    var investorSwsId = obj_NSWSUser.InvestorSwsId.ToString();
                                    var approvalId = obj_NSWSUser.ApprovalId.ToString();
                                    var investorReqId = obj_NSWSUser.InvestorReqId.ToString();
                                    var projectId = obj_NSWSUser.ProjectId.ToString();

                                    var redirectionURL = $"https://cgwa.mowr.gov.in/eniwaran/ProfileDashboard/NSWSUser?InvestorSwsId={investorSwsId}&InvestorReqId={investorReqId}&ProjectId={projectId}&ApprovalId={approvalId}";

                                    int questionMarkIndex = redirectionURL.IndexOf('?');

                                    // Extract the substring after the '?' character
                                    string queryString = redirectionURL.Substring(questionMarkIndex + 1);

                                    encodedPath = Encrypt(queryString);

                                    var finalURL = $"https://cgwa.mowr.gov.in/eniwaran/ProfileDashboard/NSWSUser?{encodedPath}";


                                    //data = "{'statusCode':'200', 'responseMessage':'Success', 'InvestorSwsId':'{investorSwsId}', 'redirectionURL':'http://164.100.190.162/ProfileDashboard/NSWSUser'}";

                                    data = $"{{'statusCode':'200', 'responseMessage':'Success', 'redirectionURL':'{finalURL}'}}";

                                    //return StatusCode(200, data);
                                }
                            }
                            catch (Exception ex)
                            {
                                _apiUnitOfWork.formNsws.InsertDataLog("Catch Block", "RedirectAPI api Error", ex.Message);
                            }
                        }
                        else
                        {
                            _apiUnitOfWork.formNsws.InsertDataLog("Try Block", "AccessToken Status Code Not Ok", message.StatusCode.ToString());
                            //return StatusCode(Convert.ToInt16(message.StatusCode), message.StatusCode);

                            data = "{'statusCode':'403', 'responseMessage':'Failure', 'redirectionURL':''}";

                            return StatusCode(403, data);
                        }
                    }
                    catch (Exception ex)
                    {
                        _apiUnitOfWork.formNsws.InsertDataLog("Catch Block", "newauthTokenPPEURL api Error", ex.Message);

                        string errorMessage = $"An unexpected error occurred: {ex.Message + " | " + (ex.InnerException == null ? "NA" : ex.InnerException.ToString())}";
                        message = new HttpResponseMessage(HttpStatusCode.InternalServerError);
                        message.Content = new StringContent(errorMessage, Encoding.UTF8, "application/json");

                        data = "{'statusCode':'403', 'responseMessage':'Failure', 'redirectionURL':''}";

                        return StatusCode(403, data);
                        //return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
                        // StatusCode(Convert.ToInt16(message.StatusCode), message.StatusCode);
                    }

                }
                else
                {
                    _apiUnitOfWork.formNsws.InsertDataLog("Else Block", "User Already Exist", "No Error");

                    var investorSwsId = obj_NSWSUser.InvestorSwsId.ToString();
                    var approvalId = obj_NSWSUser.ApprovalId.ToString();
                    var investorReqId = obj_NSWSUser.InvestorReqId.ToString();
                    var projectId = obj_NSWSUser.ProjectId.ToString();

                    var redirectionURL = $"https://cgwa.mowr.gov.in/eniwaran/ProfileDashboard/NSWSUser?InvestorSwsId={investorSwsId}&InvestorReqId={investorReqId}&ProjectId={projectId}&ApprovalId={approvalId}";

                    int questionMarkIndex = redirectionURL.IndexOf('?');

                    // Extract the substring after the '?' character
                    string queryString = redirectionURL.Substring(questionMarkIndex + 1);

                    encodedPath = Encrypt(queryString);

                    var finalURL = $"https://cgwa.mowr.gov.in/eniwaran/ProfileDashboard/NSWSUser?{encodedPath}";

                    //data = "{'statusCode':'200', 'responseMessage':'Success', 'InvestorSwsId':'{investorSwsId}', 'redirectionURL':'http://164.100.190.162/ProfileDashboard/Index'}";

                    data = $"{{'statusCode':'200', 'responseMessage':'Success', 'redirectionURL':'{finalURL}'}}";

                    // data = "{'statusCode':'200', 'responseMessage':'Success', 'redirectionURL':'http://164.100.190.162/ProfileDashboard/Index'}";

                    //  return StatusCode(200, data);
                    //return StatusCode(Convert.ToInt16(obj_NSWSUser.OutputID), "Record Already Exist");
                }

                //data = "{'statusCode':'200', 'responseMessage':'Success', 'redirectionURL':'http://164.100.190.162/ProfileDashboard/Index'}";

                return StatusCode(200, data);
            }
            catch
            {
                return StatusCode(StatusCodes.Status403Forbidden, "");
            }

            #region test
            //	var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

            //ActionTrail(obj_NSWSUser, obj_NSWSUser.ExternalUserName.ToString() + "," + obj_NSWSUser.ExternalUserEmailID + ", Yes, PING API Called");
            // HttpResponseMessage response = null;



            //try
            //{

            //    if (obj_NSWSUser.InvestorSwsId == "")
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User - Investor SWS Id should not be empty.-" + obj_NSWSUser.InvestorSWSId);
            //        //response = Request.CreateResponse(HttpStatusCode.BadRequest, "Investor SWS Id should not be empty");                    
            //        //return response;

            //        return StatusCode(400, "Investor SWS Id should not be empty");
            //    }
            //    else
            //    {
            //        if (ValidationUtility.ValidateSWSId(obj_NSWSUser.InvestorSWSId))
            //        {
            //            //ActionTrail(obj_NSWSUser, "External User -Investor SWS Id should be correct.-" + obj_NSWSUser.InvestorSWSId);
            //            /* response = Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, "Investor SWS Id should be correct");
            //             return response;*/

            //            return StatusCode(400, "Investor SWS Id should be correct");
            //        }
            //    }


            //    if (!(obj_NSWSUser.ApprovalId == appSettings.Value.LicenseIdIND || obj_NSWSUser.ApprovalId == appSettings.Value.LicenseIdINF || obj_NSWSUser.ApprovalId == appSettings.Value.LicenseIdMIN))
            //    {
            //        //ActionTrail(obj_NSWSUser, "ApprovalId-" + obj_NSWSUser.ApprovalId);
            //        /*response = Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, "ApprovalId does not match/");
            //        return response;*/
            //        return StatusCode(400, "ApprovalId does not match");

            //    }


            //    if (string.IsNullOrEmpty(obj_NSWSUser.UserFirstName))
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -External User First Name required.-" + obj_NSWSUser.ExternalUserFirstName);
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "External User First Name required");
            //        return response;*/
            //        return StatusCode(400, "External User First Name required");
            //    }

            //    //obj_NSWSUser.ExternalUserName = obj_NSWSUser.InvestorSWSId;

            //    if (string.IsNullOrEmpty(obj_NSWSUser.CompanyEmailId))
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -External User EmailID required.-" + obj_NSWSUser.ExternalUserEmailID);
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "External User EmailID required");
            //        return response;*/
            //        return StatusCode(400, "External User EmailID required");
            //    }

            //    /*if (obj_NSWSUser.ExternalUserMobileNumberISD != "91")
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -External User Mobile Number ISD must be 91.-" + obj_NSWSUser.ExternalUserMobileNumberISD);
            //        //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "External User Mobile Number ISD must be 91");
            //        //return response;
            //        return StatusCode(400, "External User Mobile Number ISD must be 91");
            //    }*/

            //    if (string.IsNullOrEmpty(obj_NSWSUser.CompanyMobileNumber))
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -External User Mobile Number  required.-" + obj_NSWSUser.ExternalUserMobileNumber);
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "External User Mobile Number  required");
            //        return response;*/
            //        return StatusCode(400, "External User Mobile Number  required");
            //    }

            //    if (string.IsNullOrEmpty(obj_NSWSUser.CompanyAddress))
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -AddressLine1  required.-" + obj_NSWSUser.AddressLine1);
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "AddressLine1  required");
            //        return response;*/
            //        return StatusCode(400, "AddressLine1  required");
            //    }

            //    if (obj_NSWSUser.CompanyStateId == 0)
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -State Code  required.-" + obj_NSWSUser.StateCode.ToString());
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "State Code required");
            //        return response;*/
            //        return StatusCode(400, "State Code required");
            //    }

            //    if (obj_NSWSUser.CompanyDistrictId == 0)
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -District Code  required.-" + obj_NSWSUser.DistrictCode.ToString());
            //        /*response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "District Code required");
            //        return response;*/
            //        return StatusCode(400, "District Code required");
            //    }

            //    /*if (string.IsNullOrEmpty(obj_NSWSUser.IDProofUniqueNo))
            //    {
            //        //ActionTrail(obj_NSWSUser, "External User -ID Proof Unique No required.-" + obj_NSWSUser.IDProofUniqueNo.ToString());
            //        //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.BadRequest, "ID Proof Unique No required");
            //        //return response;
            //        return StatusCode(400, "ID Proof Unique No required");
            //    }*/





            //    SSOAuthentication obj_SSOAuthentication = null;


            //var abc   = obj_NSWSUser.InvestorSwsId;

            //    /*NOCAP.BLL.UserManagement.ExternalUser obj_externalUser = new NOCAP.BLL.UserManagement.ExternalUser();
            //    obj_externalUser.InvestorSWSId = obj_NSWSUser.InvestorSWSId;
            //    obj_externalUser.ExternalUserTitleCode = obj_NSWSUser.ExternalUserTitleCode;
            //    obj_externalUser.ExternalUserFirstName = obj_NSWSUser.ExternalUserFirstName;
            //    obj_externalUser.ExternalUserName = obj_NSWSUser.ExternalUserName;

            //    obj_externalUser.ExternalUserEmailID = obj_NSWSUser.ExternalUserEmailID;

            //    obj_externalUser.ExternalUserMobileNumberISD = obj_NSWSUser.ExternalUserMobileNumberISD;
            //    obj_externalUser.ExternalUserMobileNumber = obj_NSWSUser.ExternalUserMobileNumber;
            //    obj_externalUser.AddressLine1 = obj_NSWSUser.AddressLine1;
            //    obj_externalUser.StateCode = obj_NSWSUser.StateCode;
            //    obj_externalUser.DistrictCode = obj_NSWSUser.DistrictCode;
            //    obj_externalUser.IDProofUniqueNo = obj_NSWSUser.IDProofUniqueNo;               
            //    obj_externalUser.PwdHash = NOCAPExternalUtility.GenerateSHA512String(obj_NSWSUser.InvestorSWSId.ToString() + obj_NSWSUser.ExternalUserName);
            //    switch (obj_NSWSUser.ExternalUserActive)
            //    {
            //        case "Y":
            //            obj_externalUser.ExternalUserActive = NOCAP.BLL.UserManagement.ExternalUser.ExternalUserActiveYesNo.Yes;
            //            break;
            //        case "N":
            //            obj_externalUser.ExternalUserActive = NOCAP.BLL.UserManagement.ExternalUser.ExternalUserActiveYesNo.No;
            //            break;
            //        default:
            //            obj_externalUser.ExternalUserActive = NOCAP.BLL.UserManagement.ExternalUser.ExternalUserActiveYesNo.No;
            //            break;
            //    }*/

            //    HttpResponseMessage message;
            //    try
            //    {
            //        message = AccessToken(obj_NSWSUser, APIUrls.newauthTokenPPEURL, ref obj_SSOAuthentication);

            //        if (message.StatusCode == HttpStatusCode.OK)
            //        {
            //            message = RedirectAPI(obj_SSOAuthentication.AccessToken, obj_NSWSUser.InvestorSWSId.ToString(), obj_NSWSUser.ExternalUserName, obj_NSWSUser.ApprovalId);
            //            return StatusCode(Convert.ToInt16(message.StatusCode), "Ok");
            //        }
            //        else
            //        {
            //            return StatusCode(Convert.ToInt16(message.StatusCode), message.StatusCode);
            //        }
            //    }
            //    catch (Exception ex)
            //    {

            //        string errorMessage = $"An unexpected error occurred: {ex.Message + " | " + (ex.InnerException == null ? "NA" : ex.InnerException.ToString())}";
            //        message = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            //        message.Content = new StringContent(errorMessage, Encoding.UTF8, "application/json");

            //        return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
            //        // StatusCode(Convert.ToInt16(message.StatusCode), message.StatusCode);
            //    }


            //    // AccessToken(obj_NSWSUser, APIUrls.authTokenPPEURL, ref obj_SSOAuthentication);




            //    // NOCAP.BLL.UserManagement.ExternalUser obj_ExternalUser = new NOCAP.BLL.UserManagement.ExternalUser(obj_NSWSUser.InvestorSWSId);

            //    /*

            //    #region User Exists in NOCAP
            //    if (obj_ExternalUser.InvestorSWSId != "")       
            //    {
            //        HttpResponseMessage message = AccessToken(obj_NSWSUser, APIUrls.authTokenPPEURL, ref obj_SSOAuthentication);
            //        if (message.StatusCode == HttpStatusCode.OK)
            //        {
            //            ActionTrail(obj_NSWSUser, "Existing user-" + "AccessToken-" + obj_SSOAuthentication.AccessToken);
            //            message = RedirectAPI(obj_SSOAuthentication.AccessToken, obj_externalUser.InvestorSWSId.ToString(), obj_externalUser.ExternalUserName, obj_NSWSUser.ApprovalId);
            //            if (message.IsSuccessStatusCode)
            //            {
            //                ActionTrail(obj_NSWSUser, "Existing user-" + "Redirectional url reponse is OK");

            //                if (obj_externalUser.AddSWSUser() > 0)
            //                {
            //                    ActionTrail(obj_NSWSUser, obj_externalUser.CustumMessage);
            //                    // response = Request.CreateResponse<string>(System.Net.HttpStatusCode.OK, obj_externalUser.CustumMessage);
            //                    return StatusCode(StatusCodes.Status200OK, obj_externalUser.CustumMessage);
            //                }
            //                else
            //                {
            //                    ActionTrail(obj_NSWSUser, obj_externalUser.CustumMessage);
            //                    if (obj_externalUser.CustumMessage == "Error in executing SQL")
            //                    {
            //                        //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.InternalServerError, obj_externalUser.CustumMessage);
            //                        return StatusCode(StatusCodes.Status500InternalServerError, obj_externalUser.CustumMessage);
            //                    }
            //                    else
            //                    {
            //                        //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.OK, obj_externalUser.CustumMessage);
            //                        return StatusCode(StatusCodes.Status200OK, obj_externalUser.CustumMessage);
            //                    }

            //                }
            //            }
            //            else
            //            {
            //                ActionTrail(obj_NSWSUser, "Existing user-" + "Redirectional url reponse is not OK");
            //                ActionTrail(obj_NSWSUser, Convert.ToString(message));

            //                response = Request.CreateResponse<string>(message.StatusCode, message.ReasonPhrase);                           

            //            }

            //        }

            //        else
            //        {
            //            ActionTrail(obj_NSWSUser, "Existing user-" + "AccessToken-" + message.ReasonPhrase);

            //            response = Request.CreateResponse<string>(message.StatusCode, message.ReasonPhrase);

            //        }
            //    }
            //    #endregion

            //    #region User does not Exists in NOCAP 
            //    else
            //    {
            //        NOCAP.BLL.UserManagement.ExternalUser obj_ExternalUserlist = new NOCAP.BLL.UserManagement.ExternalUser();
            //        obj_ExternalUserlist.GetAll();
            //        NOCAP.BLL.UserManagement.ExternalUser[] arr_ExternalUser = obj_ExternalUserlist.ExternalUserCollection;
            //        NOCAP.BLL.UserManagement.ExternalUser[] arr_ExternalUser2 = arr_ExternalUser.Where(a => a.ExternalUserMobileNumber == obj_NSWSUser.ExternalUserMobileNumber).ToArray();
            //        if (arr_ExternalUser2.Length > 0)
            //        {
            //            ActionTrail(obj_NSWSUser, "Non-existing user-" + "User exists with mobile nnumber " + obj_NSWSUser.ExternalUserMobileNumber);
            //            //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.Conflict, "User exists with mobile nnumber " + obj_NSWSUser.ExternalUserMobileNumber);
            //            return StatusCode(StatusCodes.Status409Conflict, "User exists with mobile nnumber " + obj_NSWSUser.ExternalUserMobileNumber);
            //        }
            //        else
            //        {

            //            HttpResponseMessage message = AccessToken(obj_NSWSUser, APIUrls.authTokenPPEURL, ref obj_SSOAuthentication);
            //            //new
            //            ActionTrail(obj_NSWSUser, "Non-existing user-" + Convert.ToString(message));
            //            //
            //            if (message.StatusCode == HttpStatusCode.OK)
            //            {
            //                ActionTrail(obj_NSWSUser, "Non-existing user-" + "AccessToken-" + obj_SSOAuthentication.AccessToken);
            //                if (obj_externalUser.AddSWSUser() == 1)
            //                {
            //                    ActionTrail(obj_NSWSUser, "Non-existing user-" + obj_externalUser.CustumMessage);
            //                    if (RedirectAPI(obj_SSOAuthentication.AccessToken, obj_externalUser.InvestorSWSId.ToString(), obj_externalUser.ExternalUserName, obj_NSWSUser.ApprovalId).IsSuccessStatusCode)
            //                    {
            //                        ActionTrail(obj_NSWSUser, "Non-existing user-" + "Redirectional url reponse is OK");
            //                    }
            //                    else { ActionTrail(obj_NSWSUser, "Non-existing user-" + "Redirectional url reponse is not OK"); }
            //                }
            //                else
            //                {
            //                    ActionTrail(obj_NSWSUser, "Non-existing user-" + obj_externalUser.CustumMessage);
            //                    //response = Request.CreateResponse<string>(System.Net.HttpStatusCode.Conflict, obj_externalUser.CustumMessage);
            //                    return StatusCode(StatusCodes.Status409Conflict, obj_externalUser.CustumMessage);
            //                }
            //            }
            //            else 
            //            { 
            //                ActionTrail(obj_NSWSUser, "Non-existing user-" + "AccessToken-" + message.ReasonPhrase); 
            //            }

            //        }
            //    }
            //    #endregion

            //    */


            //    //return StatusCode(Convert.ToInt16(message.StatusCode), message);

            //    // return message;
            //}
            //catch (Exception ex)
            //{
            //    //ActionTrail(obj_NSWSUser, ex.Message);
            //    // return Request.CreateResponse<string>(HttpStatusCode.Forbidden, ex.Message);
            //    return StatusCode(StatusCodes.Status403Forbidden, ex.Message);

            //}
            #endregion

        }

        private HttpResponseMessage AccessToken(NSWSUser obj_NSWSUser, string URL, ref SSOAuthentication ref_SSOAuthentication)
        {
            HttpResponseMessage messge = null;
            try
            {
                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(URL);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                //  client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                Dictionary<string, string> openWith = new Dictionary<string, string>();
                openWith.Add("client_id", appSettings.Value.ClientId);
                openWith.Add("client_secret", appSettings.Value.ClientSecret);
                openWith.Add("grant_type", appSettings.Value.GrantType);
                openWith.Add("username", appSettings.Value.Username);
                openWith.Add("password", appSettings.Value.Password);
                FormUrlEncodedContent content = new FormUrlEncodedContent(openWith);
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                // System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13;
                messge = client.PostAsync(URL, content).Result;
                if (messge != null)
                {
                    if (messge.IsSuccessStatusCode)
                    {
                        string result = messge.Content.ReadAsStringAsync().Result;
                        ref_SSOAuthentication = JsonConvert.DeserializeObject<SSOAuthentication>(result);
                    }
                    else
                    {
                        string errorResponse = messge.Content.ReadAsStringAsync().Result;
                        ref_SSOAuthentication = null;
                    }
                }
            }

            catch (AggregateException ex)
            {
                // Extract and log the specific error details
                var innerException = ex.InnerException;
                while (innerException != null && innerException is AggregateException)
                {
                    innerException = innerException.InnerException;
                }

                string errorMessage = innerException?.Message ?? "An error occurred while sending the request.";

                messge = new HttpResponseMessage(HttpStatusCode.InternalServerError);
                messge.Content = new StringContent(errorMessage, Encoding.UTF8, "application/json");
            }
            catch (Exception ex)
            {
                string errorMessage = $"An unexpected error occurred: {ex.Message + " | " + (ex.InnerException == null ? "NA" : ex.InnerException.ToString())}";
                messge = new HttpResponseMessage(HttpStatusCode.InternalServerError);
                messge.Content = new StringContent(errorMessage, Encoding.UTF8, "application/json");
            }
            return messge;
        }

        private HttpResponseMessage RedirectAPI(string accessToken, string swsId, string userName, string licenseId, int stateId, string projectId, string investorReqId)
        {
            var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();

            HttpResponseMessage tokenResponse = null;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string redirectionUrl = appSettings.Value.redirectionUrl.ToString() + HttpUtility.UrlEncode(HttpContext.Current.Server.HtmlEncode(NOCAPExternalUtility.Encrypt(userName)));
                string redirectionUrl = appSettings.Value.redirectionUrl.ToString() + HttpUtility.UrlEncode(NOCAPExternalUtility.Encrypt(userName));
                //string stateId = string.Empty;
                HttpClient client = APIUtility.Method_Headers(accessToken, APIUrls.newredirectionPPEURL);

                //this input data
                //  string registerUserJson = APIUtility.stringToJson(ConfigurationManager.AppSettings["DepartmentId"], ConfigurationManager.AppSettings["LicenseIdIND"], redirectionUrl, swsId, stateId);

                string registerUserJson = APIUtility.stringToJsonForRedirect(appSettings.Value.DepartmentId, licenseId, redirectionUrl, stateId.ToString(), swsId, appSettings.Value.ministryId, projectId, investorReqId);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, Uri.EscapeUriString(client.BaseAddress.ToString()));
                request.Content = new StringContent(registerUserJson, Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                tokenResponse = client.PostAsync(Uri.EscapeUriString(client.BaseAddress.ToString()), request.Content).Result;

                //NSWSUser g = new NSWSUser();
                //g.InvestorSwsId = swsId;

                string result = tokenResponse.Content.ReadAsStringAsync().Result;
                // ActionTrail(g, result);
                return tokenResponse;
            }
            catch (HttpRequestException ex)
            {
                return tokenResponse;
            }
        }

        public string Decrypt(string cipherText)
        {
            string EncryptionKey = "JUIGFD78Y789";
            if (cipherText != null)
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            return cipherText;
        }

        public string Encrypt(string clearText)
        {
            string EncryptionKey = "JUIGFD78Y789";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        //private void ActionTrail(NSWSUser obj_NSWSUser, string CustumMessage)
        //{
        //NOCAP.BLL.UserManagement.ExternalUser obj_externalUser = new NOCAP.BLL.UserManagement.ExternalUser(obj_NSWSUser.InvestorSWSId, 0);
        //NOCAP.BLL.UserManagement.NSWSActionTrail obj_NSWSActionTrail = new NOCAP.BLL.UserManagement.NSWSActionTrail();
        //obj_NSWSActionTrail.UserCode = !string.IsNullOrEmpty(obj_externalUser.ExternalUserCode.ToString()) ? Convert.ToInt64(obj_externalUser.ExternalUserCode) : (Int64?)null;
        //obj_NSWSActionTrail.InvestorSWSId = obj_NSWSUser.InvestorSWSId;
        //// obj_NSWSActionTrail.IP_Address = GetIp();
        //obj_NSWSActionTrail.IP_Address = "1.1";
        //obj_NSWSActionTrail.ActionPerformed = strControllerName + "-" + strActionName;
        //obj_NSWSActionTrail.Status = CustumMessage;
        //if (obj_NSWSActionTrail != null)
        //    obj_NSWSActionTrail.Add();
        //}

        /*  private string GetIp()
          {
              string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
              if (string.IsNullOrEmpty(ip))
              {
                  ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
              }
              return ip;
          } */





    }

}
