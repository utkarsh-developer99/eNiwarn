using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;

namespace eNiwarn.Domain.Interface.IDataAccess
{
	public interface IUserRepository
	{
        Task<(IEnumerable<Users>, int, string)>GetAllUser();
		Task<(Users, int, string)> GetUsersById(long? id);
		Task<(Users, int, string)> GetUsersById(string email, string mobile, string panCardNo, char flag);
        Task<(long,int, string)> InsertUsers(Users customer);
        Task<(int, string)> UpdateUsers(Users customer);
        Task<(Users, int, string)> GetUsersByBothEMP(Users customer);
        Task<(int, string)> UpdateByOTPEmail(Users customer);
        Task<(int, string)> UpdateByOTPSMS(Users customer);
        Task<(int, string)> UpdateBycreatePassword(Users customer);
		Task<(int, string)> UpdateExternalUserPassword(Users customer);
		Task<(long,int, string)> FullDetalsUpdateUsers(Users users);
		Task<(Users,int,string)> checkLogin(string userName, string password, char flag);

		//void DeleteUsers(int? id);
		//  Task<(Users, int, string)>  checkLogin(string userName, string password, char flag);

		Task<(Users_Internal, string)> checkInternalUserLogin(string Email, string password, char flag, string SystemIP);
		Task<(int, string)> UpdateEmailAndMobileByUser(string Email, string OldEmail, string Mobile, string OldMobile, string SystemIP, char flag, string EMAILOTP);
		Task<(int, string)> UpdateEmailAndMobileByUser1(string Email, string OldEmail, string Mobile, string OldMobile, string SystemIP, char flag, long UserID);
        Task<(int, string)> FeedBackCreate(UserFeedback userFeedback, string UserMessage,string capture);

    }
}
