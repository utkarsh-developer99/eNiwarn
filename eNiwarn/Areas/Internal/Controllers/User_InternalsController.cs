using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Helpers;
using eNiwarn.Domain.ViewModel;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Exchange.WebServices.Data;
using Newtonsoft.Json;

namespace eNiwarn.Areas.Internal.Controllers
{
    
    public class User_InternalsController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;
        public User_InternalsController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork)
        {
            _internal = iunternal;
            _unitOfWork = unitOfWork;
        }

        // GET: User_InternalsController

        //public ActionResult ValidateUser()
        //{
        //    var data = HttpContext.Session.GetString("SessionInternalUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        Users_Internal ObjSession = new Users_Internal();
        //        ObjSession = JsonConvert.DeserializeObject<Users_Internal>(data);
        //        HttpContext.Session.SetString("InternalUserId", ObjSession.UserID.ToString());
        //        HttpContext.Session.SetString("InternalOfficeID", ObjSession.OfficeID.ToString());
        //        return View();
        //    }
        //    else
        //    {
        //        return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //    }
        //}
        public ActionResult GetAllInternalUser()
        {
            var dataObj = new List<Users_Internal>();
            try
        {
                int OfficeID = 0;
            GetState();
            //ValidateUser();
            var userID = HttpContext.Session.GetString("InternalUserId");
                OfficeID = Convert.ToInt32(HttpContext.Session.GetString("InternalOfficeID"));
            
                var Data = _internal.user_internal.GetAllAsync(OfficeID).Result;
            if (Data.Item1 == null)
            {
                    return View(dataObj);
            }
                return View(Data.Item1.ToList());
           
            }
            catch (Exception ex)
            {
                return View(dataObj);
            }
        }

        public ActionResult Create(int id, string Types)
        {
            //ValidateUser();
            try
            {
                GetOffice();
                GetRole();
                var userID = HttpContext.Session.GetString("InternalUserId");
                // ViewDataSample(Convert.ToInt32(userID));
                if (Types == "Delete")
                {
                    Users_Internal collection = new Users_Internal();
                    collection.UserID = id;
                    collection.isActive = true;
                    collection.isDeleted = false;
                    collection.Action = Types;

                    collection.CreatedBy = Convert.ToInt32(userID);
                    _internal.user_internal.InsertAsync(collection);
                    // TempData["msg"] = "<script>alert('" + collection.ErrorMessage + "');</script>";
                    TempData["msg"] = collection.ErrorMessage;
                    var Data = _internal.user_internal.GetAllAsync(0);

                    return RedirectToAction("GetAllInternalUser");
                }
                else if (id != 0)
                {
                    var Data = _internal.user_internal.FindAsync(id);
                    Data.Result.Action = Types;
                    return View(Data.Result);
                }
                return View();

            }
            catch (Exception)
            {
                return View();
            }
        }

        // POST: User_InternalsController/Create
        [HttpPost]
        public ActionResult Create(Users_Internal collection)
        {
            //ValidateUser();
            GetOffice();
            GetRole();
            var userID = HttpContext.Session.GetString("InternalUserId");
            bool RetValue = false;
            if (collection.UserID != 0 && collection.Action.ToUpper() == "UPDATE")
            {
                RetValue = true;
            }
            else
            {
                RetValue = PassWordValidate(collection.PasswordHash, collection.ConfirmPassword);
            }
            try
            {
                if (RetValue == true)
                {
                    collection.isActive = true;
                    collection.isDeleted = false;
                    collection.CreatedBy = Convert.ToInt32(userID);
                    collection.SystemIP = Convert.ToString(this.HttpContext.Connection.RemoteIpAddress);
                    collection.PasswordHash = PasswordEncode.Encoder(collection.PasswordHash);
                    _internal.user_internal.InsertAsync(collection);

                    //TempData["msg"] = "<script>alert('" + collection.ErrorMessage + "');</script>";

                    //}
                    TempData["msg"] = collection.ErrorMessage;
                    if (collection.OutputID == 1)
                    {
                        var Data = _internal.user_internal.GetAllAsync(0);
                        return RedirectToAction("GetAllInternalUser");
                    }
                    else
                    {
                        return View(collection);
                    }
                }
                else
                {
                    TempData["msg"] = "Please Enter Strongly Password !";
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }

        public void GetOffice()
        {
            Office Obj = new Office();
            List<Office> ListOffice = new List<Office>();
            var Data = _unitOfWork.CommonRepository.GetOffice();
            foreach (Office Office in Data.Result)
            {
                Obj = new Office();
                Obj.OfficeID = Office.OfficeID;
                Obj.OfficeName = Office.OfficeName;
                ListOffice.Add(Obj);
            }
            ViewBag.OfficeDataForDropDown = ListOffice;
        }
        public void GetRole()
        {
            UserRole Obj = new UserRole();
            List<UserRole> ListOffice = new List<UserRole>();
            var Data = _unitOfWork.CommonRepository.GetUserRole();
            foreach (UserRole Office in Data.Result)
            {
                Obj = new UserRole();
                Obj.RoleID = Office.RoleID;
                Obj.Role = Office.Role;
                ListOffice.Add(Obj);
            }
            ViewBag.UserRoleDataForDropDown = ListOffice;
        }

        public bool PassWordValidate(string Password, string ConfirmPassword)
        {
            bool PassLength = true;
            bool PassIsUpper = true;
            bool PassIsLower = true;
            bool PassContains = true;
            bool PassSpecialCh = false;
            bool PassMatch = true;

            //TempData["SaveMsg"] = new object[] {  PassLength, PassIsUpper, PassIsLower , PassContains , PassSpecialCh, PassSpecialCh }

            IDictionary<string, Boolean> vaildData = new Dictionary<string, Boolean>();
            if (Password.Length < 8 || Password.Length > 14)
            {
                PassLength = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassLength", PassLength));

            }

            if (!Password.Any(char.IsUpper))
            {
                PassIsUpper = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassIsUpper", PassIsUpper));
            }

            if (!Password.Any(char.IsLower))
            {
                PassIsLower = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassIsLower", PassIsLower));
            }

            if (Password.Contains(" "))
            {
                PassContains = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassContainsSpace", PassContains));
            }

            string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
            char[] specialCh2 = specialCh.ToCharArray();

            foreach (char ch in specialCh2)
            {
                if (Password.Contains(ch))
                {
                    PassSpecialCh = true;
                }

            }
            vaildData.Add(new KeyValuePair<string, Boolean>("PassSpecialCh", PassSpecialCh));
            if (Password == ConfirmPassword)
            {
                if (PassLength != false && PassIsUpper != false && PassIsLower != false && PassContains != false && PassSpecialCh != false && PassMatch != false)
                {
                    return true;
                }
            }
            else
            {
                PassMatch = false;
                vaildData.Add(new KeyValuePair<string, Boolean>("PassMatch", PassMatch));
                //TempData["msg_"] = "Password and Cinfirm Password Does not Match"; 
            }
            return false;
        }

        public void GetState()
        {
            Office Obj = new Office();
            List<Office> ListState = new List<Office>();
            var data = _unitOfWork.CommonRepository.GetState();
            foreach (Office Office in data.Result)
            {
                Obj = new Office();
                Obj.StateCode = Office.StateCode;
                Obj.StateName = Office.StateName;
                ListState.Add(Obj);
            }
            ViewBag.StateDataForDropDown = ListState;
        }

        [HttpPost]
        public async Task<IActionResult> GetAllInternalUser(FilterUsers objModel)
        {
            try
            {
                //ValidateUser();
                var userID = HttpContext.Session.GetString("InternalUserId");
                var Data = await _internal.user_internal.GetAllUserDetails(objModel.OfficeCode, objModel.StateCode);
                var office = await GetOfficeListbyState(objModel.StateCode);

                ViewBag.OfficeDataForDropDown = office.Select(o => new SelectListItem
                {
                    Value = o.OfficeID.ToString(),
                    Text = o.OfficeName
                }).ToList();

                if (Data.Item2 == 1)
                {
                    GetState();
                    objModel.ListOfUsers = Data.Item1.ToList();
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                    return View(objModel);
                }
                else
                {
                    TempData["ReturnValue"] = Data.Item2;
                    TempData["ReturnMessage"] = Data.Item3;
                    return View(objModel);
                }
            }
            catch (Exception ex)
            {
                TempData["ReturnValue"] = 0;
                TempData["ReturnMessage"] = ex.Message;
                return View(objModel);
            }
        }

        public async Task<IEnumerable<Office>> GetOfficeListbyState(int stateCode)
        {
            var offices = await _unitOfWork.CommonRepository.GetOfficeByState(stateCode);
            return offices; // Return the list of offices directly
        }
    }
}
