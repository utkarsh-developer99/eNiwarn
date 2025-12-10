using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.ChargeRevision;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.PP.DirectPayment;
using eNiwarn.Infrastructure.Interface.PP.Renew;
using eNiwarn.Infrastructure.Interface.PP.SelfCompliance;
using eNiwarn.Infrastructure.Interface.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IPpUnitOfWork
    {
        IApplicationBasicDetails applicationBasicDetails { get; }
        IApplicationGroundAbstractionStructureExisting applicationGroundAbstractionStructureExisting { get; }
        IApplicationGroundAbstractionStructureProposed applicationGroundAbstractionStructureProposed { get; }


        IApplicationsAttachment applicationAttachments { get; }

        IApplicationDewateringExistingStructure applicationDewateringExistingStructure { get; }
        IApplicationDewateringProposedStructure applicationDewateringProposedStructure { get; }
        IApplicationDeWateringDetailsExisting applicationDewateringExistingDetails { get; }

        IApplicationNBCDetail applicationNBCDetail { get; }
        IApplicationWaterRequirement applicationWaterRequirement { get; }
        IFinalSubmission finalSubmission { get; }
        IApplicationEligibilityChecks applicationEligibilityChecks { get; }
        IApplicationChargeCalculation applicationChargeCalculation { get; }
        IRaiseQueryDetail RaiseQueryDetail { get; }
        IApplicationChargeCalculator ApplicationChargeCalculator { get; }
        IApplicationDocumentCheckList applicationDocumentCheckList { get; }
        IConstructionCompletionDetails constructionCompletionDetails { get; }
        IUploadFileMaster uploadFileMaster { get; }
        IUserNWS UserNWS { get; }
        IProjectLocation ProjectLocation { get; }
        IAppBasicDetails appBasicDetails { get; }
        IApplicationNOCAP applicationNOCAP { get; }

        ISelfComplianceDetail selfComplianceDetail { get; }
        ISelfInspection selfInspection { get; }
        OnlinePayment.IOnlinePayment onlinePayment { get; }
        IApplicationRenewChargeCalculator applicationRenewChargeCalculator { get; }
        IInvoiceJournal invoiceJournal { get; }
        IGrievance grievance { get; }
        IGrievanseResponse grievanceResponse { get; }
        IGrievanceAction grievanceAction { get; }
        IGrievanceQuery grievanceQuery { get; }
        IDirectPayment directPayment { get; }
        IDirectPaymentRequestAction directPaymentRequestAction { get; }
        IChargeRevisionRequest chargeRevisionRequest { get; }
    }
}
