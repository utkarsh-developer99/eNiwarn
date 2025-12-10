namespace eNiwarn.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    public class ModelMessage
    {
        public string Confirm ="";

        
    }
}