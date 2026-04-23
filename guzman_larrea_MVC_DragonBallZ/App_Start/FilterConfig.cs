using System.Web;
using System.Web.Mvc;

namespace guzman_larrea_MVC_DragonBallZ
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
