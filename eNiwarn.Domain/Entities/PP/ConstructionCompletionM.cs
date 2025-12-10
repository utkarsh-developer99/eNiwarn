using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.WebPages;

namespace eNiwarn.Domain.Entities.PP
{

    public class ConstructionCompletionM
    {
        public Int64 ApplicationCode { get; set; }
        public string GWCONSTRUCTION { get; set; }
        public string NOCTAKEN { get; set; }
        public string NOCNO { get; set; }
        public DateTime VALIDUPTO { get; set; }
        public int QUANTUM { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)] 
        public DateTime STARTDCONSTRUCTION { get; set; } 
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)] 
        public DateTime DATEOFCOMPLETION { get; set; }
        public String COMPLETIONCERTIFICATE { get; set; }
        public String NOCCERTIFICATE { get; set; }
        public IFormFile COMPLETIONCERTIFICATE_FileName { get; set; }
        public IFormFile NOCCERTIFICATE_FileName { get; set; }
        public string CompletionCertificateFilePath { get; set; }


    }
   
}
