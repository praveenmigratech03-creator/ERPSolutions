using System.Collections.Generic;

namespace ERPSolutions.Models
{
    public class SidebarMenuItem
    {
        public int Id { get; set; }
        public string MainMenu { get; set; }
        public string SubMenuItem { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Permission { get; set; }
        public string Icon { get; set; }
    }


}
