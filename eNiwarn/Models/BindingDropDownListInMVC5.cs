using Microsoft.AspNetCore.Mvc.Rendering;

namespace eNiwarn.Models
{
    public class BindingDropDownListInMVC5
    {
        public int ID
        {
            get;
            set;
        }
        public string Name
        {
            get;
            set;
        }
        public IEnumerable<SelectListItem> Skills
        {
            get;
            set;
        }
    }
}
