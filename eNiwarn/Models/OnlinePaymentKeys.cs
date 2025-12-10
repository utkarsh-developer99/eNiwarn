namespace eNiwarn.Models
{
    public class OnlinePaymentKeys
    {
        public string DepartmentCode { get; set; }
        public string InstallationId { get; set; }
        public string CurrencyCode { get; set; }
        public string PAOCode { get; set; }
        public string DDOCode { get; set; }
       // public string OrderContent { get; set; }
        public string BharatkoshAPIUrl { get; set; }
        public string BharatkoshPaymentUrl { get; set; }
     
        public string BharatkoshPublicKey { get; set; }
        public string eNiwaranDOCSigPrivateKey { get; set; }
        public OnlinePaymentKeys() // Add this constructor
        {
            DepartmentCode = "";
            InstallationId = "";
            CurrencyCode = "";
            PAOCode = "";
            DDOCode = "";
           // OrderContent = "";
            BharatkoshAPIUrl = "";
            BharatkoshPaymentUrl = "";
       
            BharatkoshPublicKey = "";
            eNiwaranDOCSigPrivateKey = "";
        }
    }
}
