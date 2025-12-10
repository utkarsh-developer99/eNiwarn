using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Infrastructure.Interface.Admin.Form;

namespace eNiwarn.Infrastructure.Interface.Admin
{
    public interface IAdminUnitOfWork
    {
        IFormApplicationBasicDetails formApplicationBasicDetails { get; }
        IFormLocationDetails formLocationDetails { get; }
        IFormWaterRequirementOfDetails formWaterRequirementOfDetails { get; }
        IFormBreakupOfWaterRequirement   formBreakupOfWaterRequirementOfDetails { get; }    
        IFormGroundwaterAbstractionStructureExisting formGroundWaterAbstractionStructureExisting { get; }
        IFormGroundwaterAbstractionStructureProposed formGroundWaterAbstractionStructureProposed { get; }         
        IFormAttachments formAttachments { get; }
        IFormApplicantType formApplicantType { get; }
        IFormApplicationPurpose formApplicationPurpose { get; }
        IFormApplicationStatus formApplicationStatus { get; }
        IFormApplicationType formApplicationType { get; }
        IFormApplicationTypeCategory formApplicationTypeCategory { get; }
        IFormAreaType formAreaType { get; }
        IFormAreaTypeCategory formAreaTypeCategory { get; }
        IFormFormDetail formFormDetail { get; }
        IFormGWRequirement formGWRequirement { get; }
        IFormLiftingDevice formLiftingDevice { get; }
        IFormMSMEType formMSMEType { get; }
        IFormQuantum formQuantum { get; }
        IFormTypeOfAbstractionStructure formTypeOfAbstractionStructure { get; }
        IFormWaterAvailability formWaterAvailability { get; }
        IFormWaterQuality formWaterQuality { get; }
        IFormWaterRequirementActivity formWaterRequirementActivity { get; }
        IFormWaterRequirementCategory formWaterRequirementCategory { get; }

        //IFormFormDetail formFormDetail { get; }
        //IFormFormDetail formFormDetail { get; }

        IFormOfficeType formOfficeType { get; }
        IFormApplicationSubType formApplicationSubType { get; }

        IFormOffice formOffice { get; }
        IFormEvaluationStageValidate formEvaluationStageValidate { get; }
        IFormRegionalOffice formRegionalOffice { get; }
        IFormApplicationLink formApplicationLink { get; }
        IFormMappingRoleApplicationLink formMappingRoleApplicationLink { get; }
        IFormApplicationCharge formApplicationCharge { get; }
        IFormInst_Governments formInst_Governments { get; }
        IFormInst_Ministry formInst_Ministry { get; }
        IFormInst_Departments formInst_Departments { get; } 
        IFormInst_Office_Organization formInst_Office_Organization { get; }
        IFormEAC formEAC { get; }
        IFormAquiferType formAquiferType { get; }
        IFormMajorAquifer formMajorAquifer { get; }
        IFormPrincipalAquifer formPrincipalAquifer { get; }
        IFormMonitoringType formMonitoringType { get; }
        IFormMonitoringStructureType formMonitoringStructureType { get; }
        IFormRenewal_Quantum_Conditions formRenewal_Quantum_Conditions { get; }
        IFormM_Attachement formM_Attachement { get; }
        IApplicationFinalSubmission_onError formfinalSubmission_OnError { get; }
        IPendingChargeVerification formpendingChargeVerification {  get; }
        IExternalUser formExternalUser { get; }		
        IApplicationAssign formapplicationAssign { get; }
        IInvoiceGenerate_Automatic formInvoiceGenerate_Automatic { get; }
    }
}
