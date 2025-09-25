using System.Web.Mvc;

namespace Supplier.Web.Areas.WorkshopPlanManage
{
    public class WorkshopPlanManageAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "WorkshopPlanManage";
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
