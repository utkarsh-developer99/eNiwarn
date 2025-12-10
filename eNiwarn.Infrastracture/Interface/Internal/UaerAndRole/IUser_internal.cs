using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.Internal.UaerAndRole
{
    public interface IUser_internal
    {
        Task<(IEnumerable<Users_Internal>,int,string)> GetAllAsync(int OfficeID);
        Task<Users_Internal> FindAsync(long id);

        Task<(Users_Internal,int ,string)> GetInternalUsersById(string email, string mobile, char flag);
        Task<( int, string)> UpdateForUserBySMS(Users_Internal users_Internal);

		Task<(int, string)> UpdateForUserByEmail(Users_Internal users_Internal);

		Task<(int, string)> UpdateForUserPassword(Users_Internal users_Internal);

		Task<(int, string)> UpdateInternalUserPassword(Users_Internal users_Internal);
		void InsertAsync(Users_Internal entity);
        //void DeleteAsync(Users_Internal entityToDelete);
        void UpdateAsync(Users_Internal entityToUpdate);
        public Task<(IEnumerable<eNiwarn.Domain.Entities.Internal.UsersAndRole.Users_Internal>, int, string)> GetAllUserDetails(int OfficeID, int StateCode);
		Task<(IEnumerable<Users_Internal>, int, string)> GetAllUserInternal(int OfficeID,int RoleID);

        Task<(IEnumerable<Users_Internal>, int, string)> GetAllUserInternalForToUser(int OfficeID, int RoleID);
    }
}
