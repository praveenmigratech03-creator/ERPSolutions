using ERPSolutions.Models;
using System.Collections.Generic;

namespace ERPSolutions.Services
{
    public interface ISidebarMenuService
    {
        List<SidebarMenuItem> GetSidebarMenu(string claim);
    }
}
