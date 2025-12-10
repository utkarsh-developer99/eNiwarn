using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class EvaluationStageValidate:CommonDateByOn
    {
        public int IN_Is_EvaluationStageDetails_ID { get; set; }
        public int AppTypeCode { get; set; }
        public string AppTypeDesc { get; set; }
        public int AppPurposeCode { get; set; }
        public string AppPurposeDesc { get; set; }
        public bool IsMSME { get; set; }
        public bool IsAreaType { get; set; }
        public bool IsAreaTypeCategory { get; set; }
        public bool Is_RechargeProposed { get; set; }
        public bool Is_isSiteFallsInSpecialArea { get; set; }
        public bool Is_ChemicalQualityGW { get; set; }
        public bool Is_Hydrogeology { get; set; }
        public bool Is_isSiteFallsInSensitiveArea { get; set; }
        public bool Is_isMeasureToRechargeProposed { get; set; }
        public bool Is_isExploitationOfAquifersRecommended { get; set; }
        public bool Is_isProposedAbstractionHasNegativeImpact { get; set; }

    }
}
