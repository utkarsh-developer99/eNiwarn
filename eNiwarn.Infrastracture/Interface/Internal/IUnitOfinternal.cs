using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Security;
using eNiwarn.Infrastructure.Data.DataAccess.Internal;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.UserAndRole;
using eNiwarn.Infrastructure.Interface.Internal.ApplicationLife;
using eNiwarn.Infrastructure.Interface.Internal.EACDetails;
using eNiwarn.Infrastructure.Interface.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Interface.Internal.HOD_RD_Approval;
using eNiwarn.Infrastructure.Interface.Internal.RaiseQuery;
using eNiwarn.Infrastructure.Interface.Internal.ReccommendationStage;
using eNiwarn.Infrastructure.Interface.Internal.SiteInspection;
using eNiwarn.Infrastructure.Interface.Internal.UaerAndRole;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Interface.WorkDelegation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace eNiwarn.Infrastructure.Interface.Internal
{
    public interface IUnitOfinternal
    {
        IUser_internal user_internal { get; }
        IRaiseQuery raiseQuery { get; }
        IHOD_RD_Approval hodRdApproval { get; }
        IReccommendationStage reccommendationStage { get; }
        IEACNew EACNew { get; }
        IEvaluationStageDetails evaluationStageDetails { get; }
        IEvaluationStageDetailNew evaluationStageDetailNew { get; }
        IOrgDashboard orgDashboard { get; }
        CustomIDataProtection customIDataProtection { get; }
        IRenewableNOCAPPayment renewableCapPayment { get; }
        I_EO_illegal_Quantum i_EO_Illegal_Quantum { get; }
        ISiteInspection siteInspection { get; }
        INOCAPPendingCharge nOCAPPendingCharge { get; }
        IWorkDelegation WorkDelegation { get; }
        IApplicationLife ApplicationLife { get; }
		IApplicationInvoiceAdjustAmount applicationInvoiceAdjustAmount { get; }
        IRecommendationForQuantumChange recommendationForQuantumChange { get; }
    }
}
