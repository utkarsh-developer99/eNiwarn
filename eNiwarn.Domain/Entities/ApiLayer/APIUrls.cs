using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ApiLayer
{
    public class APIUrls
    {                  
        public static string PullClarificationResponsePPEURL = "https://ppe-api.nsws.gov.in/nsws_clarification/getqueryResponse";
             
        public static string RaiseClarificationPPEURL = "https://ppe-api.nsws.gov.in/nsws_clarification/postLicenseQuery";       

        public static string authTokenPPEURL = "https://api.nsws.gov.in/gateway/auth/authenticate";
        public static string redirectionPPEURL = "https://api.nsws.gov.in/gateway/form-builder/caf/redirection";
        public static string LicensePushPPEURL = "https://api.nsws.gov.in/nsws_license/pushLincenceDetails";
        public static string LicenseStatusPPEURL = "https://api.nsws.gov.in/nsws_license/postLicenseStatus";
        public static string PushDocumentPPEURL = "https://api.nsws.gov.in/nsws_document/pushDocument";

        public static string newauthTokenPPEURL = "https://sso-uat-nsws.investindia.gov.in/auth/realms/madhyam/protocol/openid-connect/token";
        public static string newredirectionPPEURL = "https://uat-nsws.investindia.gov.in/gateway/form-builder/caf/redirection";
                                                     

    }
}
