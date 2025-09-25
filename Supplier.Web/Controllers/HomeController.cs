using Supplier.Application.PurchaseManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using System.Web.Mvc;

namespace Supplier.Web.Controllers
{
    public class HomeController : Controller
    {
        OrderApp orderApp = new OrderApp();
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Default()
        {
            return View();
        }
        [HttpGet]
        public ActionResult About()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetSupplierList()
        {
            var csId = OperatorProvider.Provider.GetCurrent().UserCode;
            var unconfirmedCount = orderApp.GetWenQueRenSum(csId);
            var regretCount = orderApp.GetRegretSum(csId);
            var changesCount = orderApp.GetChangesSum(csId);
            var deliverGoodsCount = orderApp.GetDeliverGoodsSum(csId);
            var returnOfGoodsCount = orderApp.GetReturnOfGoodsSum(csId);
            var todayReconcileCount = orderApp.GetTodayReconcileSum(csId);
            return Json(new
            {
                unconfirmedCount = unconfirmedCount,
                regretCount = regretCount,
                changesCount = changesCount,
                deliverGoodsCount = deliverGoodsCount,
                returnOfGoodsCount = returnOfGoodsCount,
                todayReconcileCount = todayReconcileCount
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetOrderList()
        {
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var outCount = orderApp.GetOutCount(userId);
            var noAffirmCount = orderApp.GetNoAffirmCount(userId);
            var handlePriceCount = orderApp.GetHandlePriceCount(userId);
            var fiveDaysCount = orderApp.GetFiveDaysCount(userId);
            var hopeDeliveryNotCaseCount = orderApp.GetHopeDeliveryNotCase(userId);
            var pass48HoursCount = orderApp.GetPass48HoursCount(userId);
            var returnTodayCount = orderApp.GetReturnToday(userId);
            var todayChangeCount = orderApp.GetTodayChange(userId);
            var pass95OrdersCount = orderApp.GetPass95Orders(userId);
            return Json(new
            {
                outCount = outCount,
                noAffirmCount = noAffirmCount,
                handlePriceCount = handlePriceCount,
                fiveDaysCount = fiveDaysCount,
                hopeDeliveryNotCaseCount = hopeDeliveryNotCaseCount,
                pass48HoursCount = pass48HoursCount,
                returnTodayCount = returnTodayCount,
                todayChangeCount = todayChangeCount,
                pass95OrdersCount = pass95OrdersCount
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GeReconcileList()
        {
            var notReconcileCount = orderApp.NotReconcileCount();
            return Json(new { notReconcileCount = notReconcileCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult CheckUserRole()
        {
            int tag = 0;
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(roleId);
            if (role != null)
            {
                switch (role.F_FullName)
                {
                    case "采购":
                        tag = 1;
                        break;
                    case "供应商":
                        tag = 2;
                        break;
                    case "财务对账":
                        tag = 3;
                        break;
                    default:
                        tag = 0;
                        break;
                }
            }
            return Json(tag, JsonRequestBehavior.AllowGet);

        }
    }
}