using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.Entity.PurchaseManage
{
   public class PurchaseDetailEntity : IEntity<PurchaseDetailEntity>
    {
        //F_Id, F_PurchaseId, F_ItemNumber , F_Description, F_Manufacturer, F_Quantity, F_Price, F_ShipDate, F_Total
        public string F_Id { get; set; }
        public string F_PurchaseId { get; set; }
        public string F_ItemNumber { get; set; }
        public string F_ProductName { get; set; }
        public string F_Manufacturer { get; set; }
        public decimal? F_Quantity { get; set; }
        public decimal? F_Price { get; set; }
        public string F_Unit { get; set; }
        public DateTime? F_ShipDate { get; set; }
        public decimal?  F_Total { get; set; }
        public decimal? F_Extension { get; set; }
    }
}
