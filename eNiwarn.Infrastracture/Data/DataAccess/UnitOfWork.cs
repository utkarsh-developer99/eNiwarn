using eNiwarn.Domain.Entities.Security;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.ApiLayer;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.ApiLayer;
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

namespace eNiwarn.Infrastructure.Data.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(
            IHttpContextAccessor httpContextAccessor,
            ICommonReposotory commonRepository,
            IUserRepository userRepository,
            ICompanyProfileRepository companyRepository,
            IApplicationBasicDetails _applicationBasicDetails,

            IAdminUnitOfWork adminUnitOfWork,
                 IApiUnitOfWork apiUnitOfWork,
                  IUserNWS userNWS,
                  IMailLogRepository _mailLogRepository,
                  CustomIDataProtection _customIDataProtection,
                   ICommonHelp _commonHelp,
                   IUserHelpDesk _userHelpDesk
            )
        {
            HttpContextAccessor = httpContextAccessor;
            CommonRepository = commonRepository;
            UserRepository = userRepository;
            CompanyRepository = companyRepository;
            ApplicationBasicDetails = _applicationBasicDetails;
            AdminUnitOfWork = adminUnitOfWork;
            ApiUnitOfWork = apiUnitOfWork;
            UserNWS = userNWS;
            mailLogRepository = _mailLogRepository;
            customIDataProtection = _customIDataProtection;
            commonHelp = _commonHelp;
            userHelpDesk = _userHelpDesk;

        }
        public IHttpContextAccessor HttpContextAccessor { get; }
        public ICommonReposotory CommonRepository { get; }

        public IUserRepository UserRepository { get; }

        public ICompanyProfileRepository CompanyRepository { get; }

        public IAdminUnitOfWork AdminUnitOfWork { get; }

        public IApplicationBasicDetails ApplicationBasicDetails { get; }
        public IApiUnitOfWork ApiUnitOfWork { get; }
        public IUserNWS UserNWS { get; }
        public IMailLogRepository mailLogRepository { get; }
        public CustomIDataProtection customIDataProtection { get; }

        public ICommonHelp commonHelp { get; }

        //public CustomIDataProtection customIDataProtection { get; }
        public IUserHelpDesk userHelpDesk { get; }
    }
}
