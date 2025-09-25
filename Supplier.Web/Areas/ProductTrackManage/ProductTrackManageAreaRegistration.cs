using System.Web.Mvc;

namespace Supplier.Web.Areas.ProductTrackManage
{
    public class ProductTrackManageAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ProductTrackManage";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ProductTrackManage_default",
                "ProductTrackManage/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}