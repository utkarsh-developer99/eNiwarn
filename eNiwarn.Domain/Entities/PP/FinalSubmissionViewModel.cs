using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class FinalSubmissionViewModel
    {
        public int ApplicationCode { get; set; }
        public string DecodeId { get; set; }
        public ApplicationBasicDetails applicationBasicDetails { get; set; }

        public List<ApplicationWaterRequirement> applicationWaterRequirements  { get; set; }
        public List<NBCDataDetail> nBCDataDetails { get; set; }
        public List<NonNBCDataDetail> nonNBCDataDetails { get; set; }

        public ApplicationDewateringExistingDetails dewateringExistingDetails { get; set; }
        public List<ApplicationDewateringExistingStructure> dewateringExistingStructures { get; set; }
        public List<ApplicationDewateringProposedStructure> dewateringProposedStructures { get; set; }
        public List<ApplicationExistingGWStructure> applicationExistingGWStructures { get; set; }
        public List<ApplicationProposedGWStructure> applicationProposedGWStructures { get; set; }
        public List<Attachments> attachments { get; set; }
        public ConstructionCompletionM constructionCompletionM { get; set; }
        public IFormFile FileName { get; set; }

        public FinalSubmissionViewModel()
        {
            applicationBasicDetails = new ApplicationBasicDetails();
            
            applicationWaterRequirements = new List<ApplicationWaterRequirement>();
            nBCDataDetails = new List<NBCDataDetail>();
            nonNBCDataDetails = new List<NonNBCDataDetail>();
            dewateringExistingDetails = new ApplicationDewateringExistingDetails();
            dewateringExistingStructures = new List<ApplicationDewateringExistingStructure>();
            dewateringProposedStructures = new List<ApplicationDewateringProposedStructure>();

            applicationExistingGWStructures =new List<ApplicationExistingGWStructure>();
            applicationProposedGWStructures = new List<ApplicationProposedGWStructure>();
            attachments = new List<Attachments>();
            constructionCompletionM = new ConstructionCompletionM();
        }

    }
}
