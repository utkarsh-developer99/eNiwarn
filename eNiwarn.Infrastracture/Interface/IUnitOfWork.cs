using eNiwarn.Domain.Entities.Security;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Infrastructure.Interface.Help;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Services;
using eNiwarn.Infrastructure.Interface.User;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface
{

    public interface IUnitOfWork
    {
        /// <summary>
        /// Session code used this httpContext Accessor
        /// </summary>
        IHttpContextAccessor HttpContextAccessor { get; }
        ICommonReposotory CommonRepository { get; }
        IUserRepository UserRepository { get; }
        ICompanyProfileRepository CompanyRepository { get; }
        IApplicationBasicDetails ApplicationBasicDetails { get; }
        IAdminUnitOfWork AdminUnitOfWork { get; }
        IUserNWS UserNWS { get; }
        IMailLogRepository mailLogRepository { get; }
        ICommonHelp commonHelp { get; }

        CustomIDataProtection customIDataProtection { get; }  

        IUserHelpDesk userHelpDesk { get; }
    }

}
