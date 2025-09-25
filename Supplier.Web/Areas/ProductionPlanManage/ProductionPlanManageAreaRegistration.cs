using System.Web.Mvc;

namespace Supplier.Web.Areas.ProductPlanManageManage
{
    public class ProductionPlanManageAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ProductionPlanManage";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                this.AreaName + "_Default",
                this.AreaName + "/{controller}/{action}/{id}",
                new { area = this.AreaName, controller = "Home", action = "Index", id = UrlParameter.Optional },
                new string[] { "Supplier.Web.Areas." + this.AreaName + ".Controllers" }
            );
        }
    }
}
