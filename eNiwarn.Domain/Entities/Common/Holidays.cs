using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Holidays  
    {
        public DateTime Date { get; set; }
        public string HolidayDesc { get; set; }
        public int TimeSlotID { get; set; }
        public string TimeSlot { get; set; }
        public string Email_Content { get; set; }
        public string WebexLink { get; set; }
        public bool isAccepted { get; set; }
        public int EAC_ActionHistoryID_ACC { get; set; }


        //public ApplicationBasicDetails applicationBasicDetails { get; set; }
        //public List<ApplicationWaterRequirement> applicationWaterRequirements { get; set; }
        //public List<NBCDataDetail> nBCDataDetails { get; set; }
        //public List<NonNBCDataDetail> nonNBCDataDetails { get; set; }
        //public ApplicationDewateringExistingDetails dewateringExistingDetails { get; set; }
        //public List<ApplicationDewateringExistingStructure> dewateringExistingStructures { get; set; }
        //public List<ApplicationDewateringProposedStructure> dewateringProposedStructures { get; set; }
        //public List<ApplicationExistingGWStructure> applicationExistingGWStructures { get; set; }
        //public List<ApplicationProposedGWStructure> applicationProposedGWStructures { get; set; }
        //public List<Attachments> attachments { get; set; }
        //public Holidays()
        //{
        //    applicationBasicDetails = new ApplicationBasicDetails();
        //    applicationWaterRequirements = new List<ApplicationWaterRequirement>();
        //    nBCDataDetails = new List<NBCDataDetail>();
        //    nonNBCDataDetails = new List<NonNBCDataDetail>();
        //    dewateringExistingDetails = new ApplicationDewateringExistingDetails();
        //    dewateringExistingStructures = new List<ApplicationDewateringExistingStructure>();
        //    dewateringProposedStructures = new List<ApplicationDewateringProposedStructure>();
        //    applicationExistingGWStructures = new List<ApplicationExistingGWStructure>();
        //    applicationProposedGWStructures = new List<ApplicationProposedGWStructure>();
        //    attachments = new List<Attachments>();
        //}

    }
}
