using System.Web;
using System.Web.Mvc;

namespace short_url_ni_allen_220
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
