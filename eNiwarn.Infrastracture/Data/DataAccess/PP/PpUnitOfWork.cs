using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.PP.Renew;
using eNiwarn.Infrastructure.Interface.PP.SelfCompliance;
using eNiwarn.Infrastructure.Interface.PP.OnlinePayment;
using eNiwarn.Infrastructure.Interface.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Infrastructure.Interface.Grievance;

using eNiwarn.Domain.Entities.Grievance;
using eNiwarn.Infrastructure.Data.DataAccess.Grievance;
using eNiwarn.Infrastructure.Interface.ChargeRevision;
namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class PpUnitOfWork : IPpUnitOfWork
    {
        public PpUnitOfWork(
            IApplicationBasicDetails _applicationBasicDetails
            , IApplicationGroundAbstractionStructureExisting _applicationGroundAbstractionStructureExisting
            , IApplicationGroundAbstractionStructureProposed _applicationGroundAbstractionStructureProposed

            , IApplicationsAttachment _applicationAttachments

            , IApplicationDewateringExistingStructure _applicationDewateringExistingStructure
            , IApplicationDewateringProposedStructure _applicationDewateringProposedStructure
            , IApplicationNBCDetail _applicationNBCDetail
            , IApplicationDeWateringDetailsExisting _applicationDeWateringDetailsExisting
            , IApplicationWaterRequirement _applicationWaterRequirement
            , IFinalSubmission _finalSubmission
             , IApplicationEligibilityChecks _applicationEligibilityChecks
             , IApplicationChargeCalculation _applicationChargeCalculation
             , IRaiseQueryDetail _raiseQueryDetail
             , IApplicationChargeCalculator _applicationChargeCalculater
             , IApplicationDocumentCheckList _applicationDocumentCheckList
            , IConstructionCompletionDetails _constructionCompletionDetails
            , IUploadFileMaster _uploadFileMaster
            , IUserNWS userNWS
            , IProjectLocation _projectLocationDetail
            , IAppBasicDetails _appBasicDetails

            , IApplicationNOCAP _applicationNOCAP
            , ISelfComplianceDetail _selfComplianceDetail
            , ISelfInspection _selfInspection
            , IOnlinePayment _onlinePayment
             , eNiwarn.Infrastructure.Interface.PP.DirectPayment.IDirectPayment _directPayment
               , eNiwarn.Infrastructure.Interface.PP.DirectPayment.IDirectPaymentRequestAction _directPaymentRequestAction
            , IApplicationRenewChargeCalculator _applicationRenewChargeCalculator
            , IInvoiceJournal _invoiceJournal
             , IGrievance _grievance
   , IGrievanseResponse _grievanseResponse
, IGrievanceAction _grievanceAction
   , IGrievanceQuery _grievanceQuery
            , IChargeRevisionRequest _chargeRevisionRequest
            // , IGrievanceAttachment _grievanceAttachment
            )
        {
            applicationBasicDetails = _applicationBasicDetails;
            applicationGroundAbstractionStructureExisting = _applicationGroundAbstractionStructureExisting;
            applicationGroundAbstractionStructureProposed = _applicationGroundAbstractionStructureProposed;
            applicationAttachments = _applicationAttachments;

            applicationDewateringExistingStructure = _applicationDewateringExistingStructure;
            applicationDewateringProposedStructure = _applicationDewateringProposedStructure;
            applicationNBCDetail = _applicationNBCDetail;
            applicationDewateringExistingDetails = _applicationDeWateringDetailsExisting;
            applicationWaterRequirement = _applicationWaterRequirement;
            finalSubmission = _finalSubmission;
            applicationEligibilityChecks = _applicationEligibilityChecks;
            applicationChargeCalculation = _applicationChargeCalculation;
            RaiseQueryDetail = _raiseQueryDetail;
            ApplicationChargeCalculator = _applicationChargeCalculater;
            applicationDocumentCheckList = _applicationDocumentCheckList;
            constructionCompletionDetails = _constructionCompletionDetails;
            uploadFileMaster = _uploadFileMaster;
            UserNWS = userNWS;
            ProjectLocation = _projectLocationDetail;
            appBasicDetails = _appBasicDetails;
            applicationNOCAP = _applicationNOCAP;
            selfComplianceDetail = _selfComplianceDetail;
            selfInspection = _selfInspection;
            onlinePayment = _onlinePayment;
            directPayment = _directPayment;
            directPaymentRequestAction = _directPaymentRequestAction;
            applicationRenewChargeCalculator = _applicationRenewChargeCalculator;
            invoiceJournal = _invoiceJournal;
            //grievanceAttachment = _grievanceAttachment;
            grievance = _grievance;
            grievanceResponse = _grievanseResponse;
            grievanceAction = _grievanceAction;
            grievanceQuery = _grievanceQuery;
            chargeRevisionRequest = _chargeRevisionRequest;


        }

        public IApplicationBasicDetails applicationBasicDetails { get; }

        public IApplicationGroundAbstractionStructureExisting applicationGroundAbstractionStructureExisting { get; }

        public IApplicationGroundAbstractionStructureProposed applicationGroundAbstractionStructureProposed { get; }




        public IApplicationsAttachment applicationAttachments { get; }

        public IApplicationDewateringExistingStructure applicationDewateringExistingStructure { get; }

        public IApplicationDewateringProposedStructure applicationDewateringProposedStructure { get; }
        public IApplicationNBCDetail applicationNBCDetail { get; }

        public IApplicationDeWateringDetailsExisting applicationDewateringExistingDetails { get; }

        public IApplicationWaterRequirement applicationWaterRequirement { get; }
        public IFinalSubmission finalSubmission { get; }
        public IApplicationEligibilityChecks applicationEligibilityChecks { get; }
        public IApplicationChargeCalculation applicationChargeCalculation { get; }
        public IRaiseQueryDetail RaiseQueryDetail { get; }
        public IApplicationChargeCalculator ApplicationChargeCalculator { get; }
        public IApplicationDocumentCheckList applicationDocumentCheckList { get; }
        public IConstructionCompletionDetails constructionCompletionDetails { get; }
        public IUploadFileMaster uploadFileMaster { get; }
        public IUserNWS UserNWS { get; }
        public IProjectLocation ProjectLocation { get; }
        public IAppBasicDetails appBasicDetails { get; }
        public IApplicationNOCAP applicationNOCAP { get; }
        public ISelfComplianceDetail selfComplianceDetail { get; }
        public ISelfInspection selfInspection { get; }
        public IOnlinePayment onlinePayment { get; }
        public eNiwarn.Infrastructure.Interface.PP.DirectPayment.IDirectPayment directPayment { get; }
        public eNiwarn.Infrastructure.Interface.PP.DirectPayment.IDirectPaymentRequestAction directPaymentRequestAction { get; }
        public IApplicationRenewChargeCalculator applicationRenewChargeCalculator { get; }

        public IInvoiceJournal invoiceJournal { get; }
        
        public IGrievance grievance { get; }
        public IGrievanseResponse grievanceResponse { get; }
        public IGrievanceQuery grievanceQuery { get; }
        public IGrievanceAction grievanceAction { get; }
        public IChargeRevisionRequest chargeRevisionRequest { get; }
    }
}
