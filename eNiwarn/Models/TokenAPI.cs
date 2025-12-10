namespace eNiwarn.Models
{
    public class TokenAPI
    {
		public string TokenAPIUrl { get; set; }
		public string grant_type { get; set; }
		public string username { get; set; }
		public string password { get; set; }
		public string Scope { get; set; }
		public string client_id { get; set; }
		public string client_secret { get; set; } 
	}
}
