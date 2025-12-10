using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.Common.EAC;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;


namespace eNiwarn.Infrastructure.Interface
{
    public interface ICommonReposotory
    {
        Task<IEnumerable<M_PaymentHeads>> GetAllPaymentHeads(string Query);
        Task<IEnumerable<ApplicantType>> GetAllApplicantType();
        Task<IEnumerable<States>> GetAllStates(string Query);
        Task<IEnumerable<Districts>> GetAllDistricts(int stateCode, string Query);
        Task<IEnumerable<SubDistrictBlocks>> GetAllSubDistrictBlocks(int stateCode, int districtCode);
        Task<IEnumerable<ApplicationPurpose>> GetAllApplicationPurpose();
        Task<IEnumerable<ApplicationStatus>> GetAllApplicationStatus();
        Task<IEnumerable<ApplicationType>> GetAllApplicationTypes();
        Task<IEnumerable<ApplicationTypeCategory>> GetAllApplicationTypeCategories(int ApplicationTypeCode);
        Task<IEnumerable<AreaType>> GetAllAreaTypes();
        Task<IEnumerable<AreaTypeCategory>> GetAllAreaCategories();
        Task<IEnumerable<Blocks>> GetAllBlocks();
        Task<IEnumerable<WaterQuality>> GetAllWaterQuality();
        Task<IEnumerable<MSMEType>> GetAllMSMEType();
        Task<IEnumerable<GWUtilizationFor>> GetAllGWUtilizationFor();
        Task<IEnumerable<TypeOfAbstractionStructure>> GetAllTypeOfAbstractionStructure();
        Task<IEnumerable<LiftingDevice>> GetAllLiftingDevice();

        Task<IEnumerable<Forms>> GetAllForms();


        Task<IEnumerable<M_IncomeCategory>> GetAllIncomeCategory();
        Task<IEnumerable<M_NBCAccommodationType>> GetAllNBCAccommodationType();
        Task<IEnumerable<M_NBCBuildingType>> GetAllNBCBuildingType();
        Task<IEnumerable<NBCResidential>> GetResidentialWaterCapecity(int TotoalPopulation);
        Task<IEnumerable<Office>> GetOffice();
        Task<IEnumerable<UserRole>> GetUserRole();
        Task<IEnumerable<StagewiseActions>> GetActionStatus(long ApplicationCode, string Query);
        Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignDetailFromEO(long ApplicationCode, string Query, int InternalActionStatus, int Geology);
        Task<IEnumerable<Users_Internal>> SP_IN_GetUserAssignDetailFromEOByGeology(long ApplicationCode, string Query, int InternalActionStatus, int Geology);
        Task<IEnumerable<EAC_Decisions>> SP_GET_IN_EACDecision(string Query,long ApplicationCode);

        Task<IEnumerable<M_ChargeHead>> GetChargeHead();
        Task<(IEnumerable<Wetland>, int, string)> sp_GetWetLandArea(int DistrictCode);
        Task<(IEnumerable<M_Geology>, int, string)> SP_M_GetGeology();

        Task<(List<Domain.Entities.Common.SelfCompliance.M_AquiferType>, int, string)> GetAquiferType();
        Task<(List<Domain.Entities.Common.SelfCompliance.M_PrincipalAquifer>, int, string)> GetPrincipalAquifer();
        Task<(List<Domain.Entities.Common.SelfCompliance.M_MajorAquifer>, int, string)> GetMajorAquifer();
        Task<(List<Domain.Entities.Common.SelfCompliance.SelfComp_DueDateCondition>, int, string)> GetSelfCompDueDateCondition();
        Task<(List<Domain.Entities.Common.SelfCompliance.SelfComp_WFMOutletType>, int, string)> GetSelfCompWFMOutletType();

        Task<(List<Domain.Entities.Common.SelfCompliance.M_MonitoringType>, int, string)> GetMonitoringType();
        Task<(List<Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType>, int, string)> GetMonitoringStructureType();

        Task<(List<Blocks>, int, string)> GetAllLatitudeAndLongitude(int BlockCode);
        Task<(IList<MeetingMode>, int, string)> GetAllMeetingMode(long AppCode);

        Task<(List<NOCAP_Charge_Action>, int, string)> Get_NOCAP_Charge_Action(string SortName,string Query);
          Task<(IEnumerable<M_RechargeStructureType>, int, string)> SP_M_RechargeStructureType();
        Task<(IEnumerable<M_ComplianceStatus>, int, string)> SP_M_ComplianceStatus();  
        Task<(IEnumerable<M_Rebate_Action>, int, string)> GetListRebateAction();
        Task<(IEnumerable<EO_Action>, int, string)> GetListEOAction(long appCode);
        Task<(long, long, string, int, string)> GetOldAndNewApplicationCodeByAppCode(long AppCode);
        Task<IEnumerable<Office>> GetOfficeByState(int StateCode);
        Task<IEnumerable<Office>> GetState();
        Task<IEnumerable<Office>> GetStateList();
        Task<(IEnumerable<Comman_Action>, int, string)> SP_Comman_Action(string UseFor,string ActionType,string Query);

        Task<IEnumerable<ApplicationAdminMove>> GetApplicationAdminMoveList();
        Task<IEnumerable<UserRole>> GetUserRoleAppTransfer();

        Task<(IEnumerable<M_Schemes>,int , string)> GetAllRebatePercentageScheme();
        Task<IEnumerable<GrievanceCategory>> GetAllGrievanceCat(string Query);
        Task<IEnumerable<GrievanceSubCategory>> GetAllGrievanceSubCat(int int_GrievanceCatCode);
        Task<(List<IntegratedType>, int, string)> GetIntegratedTypes(long IntegratedTypeId); 
        Task<IEnumerable<IssueCategory>> GetAllIssueCategory();
        Task<IEnumerable<IssueCategory>> GetAllIssueCategoryForInternal();
        Task<(List<UserHelpDesk>, int, string)> GetAllIssueTracker(string Query, UserHelpDesk userHelpDesk);
        Task<IEnumerable<Blocks>> GetAllBlockGwre(int districtCode, string Query);
        Task<IEnumerable<ApplicationBasicDetails>> ATCategory_GWRE();
        Task<IEnumerable<IssueCategory>> SearchCategoryType();
        Task<IEnumerable<UserHelpDesk>> HelpDeskUser(string Query);

    }
}
