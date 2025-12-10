using eNiwarn.Infrastructure.Data.DataAccess.Admin.Form;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin
{
    public class AdminUnitOfWork : IAdminUnitOfWork
    {
        public AdminUnitOfWork
            (
            IFormApplicationBasicDetails _formApplicationBasicDetails,
            IFormLocationDetails _formLocationDetails,
            IFormAttachments _formAttachments,
            IFormBreakupOfWaterRequirement _formBreakupOfWaterRequirement,
            IFormGroundwaterAbstractionStructureExisting _formGroundwaterAbstractionStructureExisting,
            IFormGroundwaterAbstractionStructureProposed _formGroundwaterAbstractionStructureProposed,
            IFormWaterRequirementOfDetails _formWaterRequirementOfDetails,
            IFormFormDetail _formFormDetail,
            IFormApplicantType _formApplicantType,
            IFormApplicationPurpose _formApplicationPurpose,
            IFormApplicationStatus _formApplicationStatus,
            IFormApplicationType _formApplicationType,
            IFormApplicationTypeCategory _formApplicationTypeCategory,
            IFormAreaType _formAreaType,
            IFormAreaTypeCategory _formAreaTypeCategory,
            IFormGWRequirement _formGWRequirement,
            IFormLiftingDevice _formLiftingDevice,
            IFormMSMEType _formMSMEType,
            IFormQuantum _formQuantum,
            IFormTypeOfAbstractionStructure _formTypeOfAbstractionStructure,
            IFormWaterAvailability _formWaterAvailability,
            IFormWaterQuality _formWaterQuality,
            IFormWaterRequirementActivity _formWaterRequirementActivity,
            IFormWaterRequirementCategory _formWaterRequirementCategory,
            IFormOfficeType _formOfficeType,
            IFormApplicationSubType _formApplicationSubType,
            IFormOffice _formOffice,
            IFormEvaluationStageValidate _EvaluationStageValidate,
             IFormRegionalOffice _formRegionalOffice,
              IFormApplicationLink _formApplicationLink,
             IFormMappingRoleApplicationLink _formMapping_Role_ApplicationLink,
              IFormApplicationCharge _formApplicationCharge,
            IFormInst_Governments _formInst_Governments,
            IFormInst_Ministry _formInst_Ministry,
            IFormInst_Departments _formInst_Departments,
            IFormInst_Office_Organization _formInst_Office_Organization,
            IFormEAC _formEAC,
            IFormAquiferType _formAquiferType,
            IFormMajorAquifer _formMajorAquifer,
            IFormPrincipalAquifer _formPrincipalAquifer,
            IFormMonitoringType _formMonitoringType,
            IFormMonitoringStructureType _formMonitoringStructureType,
            IFormM_Attachement _formM_Attachement,
               IFormRenewal_Quantum_Conditions _formRenewal_Quantum_Conditions,
               IApplicationFinalSubmission_onError _formfinalSubmission_OnError,
               IPendingChargeVerification _formpendingChargeVerification,
               IExternalUser _formExternalUser,
               IApplicationAssign _formapplicationassign,
             IInvoiceGenerate_Automatic _formaInvoiceGenerate_Automatic

            )
        {
            formApplicationBasicDetails = _formApplicationBasicDetails;
            formLocationDetails = _formLocationDetails;
            formAttachments = _formAttachments;
            formBreakupOfWaterRequirementOfDetails = _formBreakupOfWaterRequirement;
            formGroundWaterAbstractionStructureExisting = _formGroundwaterAbstractionStructureExisting;
            formGroundWaterAbstractionStructureProposed = _formGroundwaterAbstractionStructureProposed;
            formWaterRequirementOfDetails = _formWaterRequirementOfDetails;
            formFormDetail = _formFormDetail;
            formApplicantType = _formApplicantType;
            formApplicationPurpose = _formApplicationPurpose;
            formApplicationStatus = _formApplicationStatus;
            formApplicationType = _formApplicationType;
            formApplicationTypeCategory = _formApplicationTypeCategory;
            formAreaType = _formAreaType;
            formAreaTypeCategory = _formAreaTypeCategory;
            formGWRequirement = _formGWRequirement;
            formLiftingDevice = _formLiftingDevice;
            formMSMEType = _formMSMEType;
            formQuantum = _formQuantum;
            formTypeOfAbstractionStructure = _formTypeOfAbstractionStructure;
            formWaterAvailability = _formWaterAvailability;
            formWaterQuality = _formWaterQuality;
            formWaterRequirementActivity = _formWaterRequirementActivity;
            formWaterRequirementCategory = _formWaterRequirementCategory;
            formOfficeType = _formOfficeType;
            formApplicationSubType = _formApplicationSubType;
            formOffice = _formOffice;
            formEvaluationStageValidate = _EvaluationStageValidate;
            formRegionalOffice = _formRegionalOffice;
            formApplicationLink = _formApplicationLink;
            formMappingRoleApplicationLink = _formMapping_Role_ApplicationLink;
            formApplicationCharge = _formApplicationCharge;
            formInst_Governments = _formInst_Governments;
            formInst_Ministry = _formInst_Ministry;
            formInst_Departments = _formInst_Departments;
            formInst_Office_Organization = _formInst_Office_Organization;
            formEAC = _formEAC;
            formAquiferType = _formAquiferType;
            formMajorAquifer = _formMajorAquifer;
            formPrincipalAquifer = _formPrincipalAquifer;
            formMonitoringType = _formMonitoringType;
            formMonitoringStructureType = _formMonitoringStructureType;
            formM_Attachement = _formM_Attachement;
            formRenewal_Quantum_Conditions = _formRenewal_Quantum_Conditions;
            formfinalSubmission_OnError = _formfinalSubmission_OnError;
            formpendingChargeVerification=_formpendingChargeVerification;
            formExternalUser = _formExternalUser;
			formapplicationAssign = _formapplicationassign;
            formInvoiceGenerate_Automatic = _formaInvoiceGenerate_Automatic;
        }

        public IFormApplicationBasicDetails formApplicationBasicDetails { get; }

        public IFormLocationDetails formLocationDetails { get; }

        public IFormWaterRequirementOfDetails formWaterRequirementOfDetails { get; }

        public IFormBreakupOfWaterRequirement formBreakupOfWaterRequirementOfDetails { get; }

        public IFormGroundwaterAbstractionStructureExisting formGroundWaterAbstractionStructureExisting { get; }

        public IFormGroundwaterAbstractionStructureProposed formGroundWaterAbstractionStructureProposed { get; }

        public IFormAttachments formAttachments { get; }
        public IFormFormDetail formFormDetail { get; }

        public IFormApplicantType formApplicantType { get; }

        public IFormApplicationPurpose formApplicationPurpose { get; }

        public IFormApplicationStatus formApplicationStatus { get; }

        public IFormApplicationType formApplicationType { get; }

        public IFormApplicationTypeCategory formApplicationTypeCategory { get; }

        public IFormAreaType formAreaType { get; }

        public IFormAreaTypeCategory formAreaTypeCategory { get; }

        public IFormGWRequirement formGWRequirement { get; }

        public IFormLiftingDevice formLiftingDevice { get; }

        public IFormMSMEType formMSMEType { get; }

        public IFormQuantum formQuantum { get; }

        public IFormTypeOfAbstractionStructure formTypeOfAbstractionStructure { get; }

        public IFormWaterAvailability formWaterAvailability { get; }

        public IFormWaterQuality formWaterQuality { get; }

        public IFormWaterRequirementActivity formWaterRequirementActivity { get; }

        public IFormWaterRequirementCategory formWaterRequirementCategory { get; }

        public IFormOfficeType formOfficeType { get; }

        public IFormApplicationSubType formApplicationSubType { get; }

        public IFormOffice formOffice { get; }

        public IFormEvaluationStageValidate formEvaluationStageValidate { get; }

        public IFormRegionalOffice formRegionalOffice { get; }
        public IFormApplicationLink formApplicationLink { get; }
        public IFormMappingRoleApplicationLink formMappingRoleApplicationLink { get; }
        public IFormApplicationCharge formApplicationCharge { get; }
        public IFormInst_Governments formInst_Governments { get; }
        public IFormInst_Ministry formInst_Ministry { get; }
        public IFormInst_Departments formInst_Departments { get; }
        public IFormInst_Office_Organization formInst_Office_Organization { get; }
        public IFormEAC formEAC { get; }
        public IFormAquiferType formAquiferType { get; }
        public IFormMajorAquifer formMajorAquifer { get; }
        public IFormPrincipalAquifer formPrincipalAquifer { get; }
        public IFormMonitoringType formMonitoringType { get; }
        public IFormMonitoringStructureType formMonitoringStructureType { get; }
        public IFormM_Attachement formM_Attachement { get; }
        public IFormRenewal_Quantum_Conditions formRenewal_Quantum_Conditions { get; }
        public IApplicationFinalSubmission_onError formfinalSubmission_OnError { get; }
        public IPendingChargeVerification formpendingChargeVerification { get; }
        public IExternalUser formExternalUser { get; }
        public IApplicationAssign formapplicationAssign { get; }
        public IInvoiceGenerate_Automatic formInvoiceGenerate_Automatic { get; }

    }
}
