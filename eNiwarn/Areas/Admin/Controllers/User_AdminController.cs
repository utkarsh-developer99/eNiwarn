using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Helpers;
using Newtonsoft.Json;
using System.Web.Mvc;


namespace eNiwarn.Areas.Admin.Controllers
{

    public class User_AdminController : BaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;

        public User_AdminController(IUnitOfinternal @internal, IUnitOfWork unitOfWork)
        {
            _internal = @internal;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> GetAllUserAdmin(int OfficeID)
        {
            var dataObj = new List<Users_Internal>();
            try
            {
                GetState();
                var Data = _internal.user_internal.GetAllAsync(OfficeID).Result;
                if (Data.Item1 == null)
                {
                    return View(dataObj);
                }
                ViewBag.OfficeID = OfficeID;
                var filteredData = OfficeID == 0
                    ? Data.Item1.ToList()
                    : Data.Item1.Where(user => user.OfficeID == OfficeID).ToList();

                return View(filteredData);

            }
            catch (Exception ex)
            {
                return View(dataObj);
            }
        }

        public IActionResult AdminCreate(int id, string Types)
        {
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

                    return RedirectToAction("GetAllUserAdmin");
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
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> AdminCreate(Users_Internal collection)
        {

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
                        return RedirectToAction("GetAllUserAdmin");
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

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetAllUserAdmin(FilterUsers objModel)
        {
            try
            {

                var userID = HttpContext.Session.GetString("InternalUserId");
                var Data = await _internal.user_internal.GetAllUserDetails(objModel.OfficeCode, objModel.StateCode);
                var office = await GetOfficeListbyStateAdmin(objModel.StateCode);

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

        public async Task<IEnumerable<Office>> GetOfficeListbyStateAdmin(int stateCode)
        {
            var offices = await _unitOfWork.CommonRepository.GetOfficeByState(stateCode);
            return offices; // Return the list of offices directly
        }
    }
}
