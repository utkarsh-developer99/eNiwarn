using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EvaluationProcess
{
    public class EvaluationStageDetail : CommonDateByOn
    {
        public long IN_EvaluationStageDetails_ID { get; set; }

        public long ApplicationCode { get; set; }
        
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal RechargeProposed { get; set; }
        
        public char? isSiteFallsInSpecialArea   { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int Geology  { get; set; }
        public bool IsQuantumChange { get; set; }
       
        public int EAC_DecisionCode { get; set; }
        public string GeologyName  { get; set; }
        public string? ChemicalQualityGW  { get; set; }
        public string? Hydrogeology { get; set; }
        public char? isSiteFallsInSensitiveArea { get; set; }
        public char? isMeasureToRechargeProposed { get; set; }
        public string? MeasureToRechargeProposedRemarks { get; set; }
        public char? isExploitationOfAquifersRecommended { get; set; }
        public string? ExploitationOfAquifersRecommendedRemarks { get; set; }
        public char? isProposedAbstractionHasNegativeImpact { get; set; }
        public string? ProposedAbstractionHasNegativeImpactRemarks { get; set; }
        public string QuantumChangeRemarks { get; set; }
        public int? MovementHistryCount { get; set; }


    }
}
