using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Security;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.UserAndRole;
using eNiwarn.Infrastructure.Interface.Internal;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class UnitOfinternal : IUnitOfinternal
    {
        public UnitOfinternal(IUser_internal _user_Internal, IEvaluationStageDetails _evaluationStageDetails, IRaiseQuery _raiseQuery, IHOD_RD_Approval _hOD_RD_Approval,
              IEACNew _eACNew, IEvaluationStageDetails _sp_SubmitEACDecision, ISiteInspection _siteInspection,
             IReccommendationStage _reccommendationStage, IEvaluationStageDetailNew _evaluationStageDetailNew, CustomIDataProtection _customIDataProtection, IOrgDashboard _orgDashboard, IRenewableNOCAPPayment _renewableCapPayment, I_EO_illegal_Quantum _EO_Illegal_Quantum, INOCAPPendingCharge _nOCAPPendingCharge,IWorkDelegation _workDelegation,IApplicationLife _applicationLife,
             IApplicationInvoiceAdjustAmount _applicationInvoiceAdjustAmount,IRecommendationForQuantumChange _recommendationForQuantumChange
             )
        {
            user_internal = _user_Internal;
            evaluationStageDetails = _evaluationStageDetails;
            raiseQuery = _raiseQuery;
            hodRdApproval = _hOD_RD_Approval;
            EACNew = _eACNew;
            reccommendationStage = _reccommendationStage;
            evaluationStageDetailNew = _evaluationStageDetailNew;
            customIDataProtection = _customIDataProtection;
            orgDashboard = _orgDashboard;
            renewableCapPayment = _renewableCapPayment;
            i_EO_Illegal_Quantum = _EO_Illegal_Quantum;
              siteInspection = _siteInspection;
            nOCAPPendingCharge = _nOCAPPendingCharge;
            WorkDelegation = _workDelegation;
            ApplicationLife= _applicationLife;
            applicationInvoiceAdjustAmount = _applicationInvoiceAdjustAmount;
            recommendationForQuantumChange = _recommendationForQuantumChange;
        }
        public IUser_internal user_internal { get; }

        public IEvaluationStageDetails evaluationStageDetails { get; }
        public IRaiseQuery raiseQuery { get; }
        public IHOD_RD_Approval hodRdApproval { get; }
        public IEACNew EACNew { get; }
        public IReccommendationStage reccommendationStage { get; }
        public IEvaluationStageDetailNew evaluationStageDetailNew { get; }
        public IOrgDashboard orgDashboard { get; }
        public CustomIDataProtection customIDataProtection { get; }
        public IRenewableNOCAPPayment renewableCapPayment { get; }
        public I_EO_illegal_Quantum i_EO_Illegal_Quantum { get; }

        public ISiteInspection siteInspection { get; }
        public INOCAPPendingCharge nOCAPPendingCharge { get; }
        public IWorkDelegation WorkDelegation { get; }
        public IApplicationLife ApplicationLife { get; }
        public IApplicationInvoiceAdjustAmount applicationInvoiceAdjustAmount { get; }
        public IRecommendationForQuantumChange recommendationForQuantumChange { get; }

    }

}
