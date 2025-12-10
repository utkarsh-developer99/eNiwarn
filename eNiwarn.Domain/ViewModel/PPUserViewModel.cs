using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.ViewModel
{
    public class PPUserViewModel
    {
        public ApplicationBasicDetails ApplicationBasicDetails { get; set; }
                 
        public ApplicationProposedGWStructure ApplicationProposedGWStructure { get; set;}
      
        public ApplicationExistingGWStructure ApplicationExistingGWStructure { get; set; }  
        public Attachments Attachment { get; set; }


    }
}
