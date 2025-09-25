using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.Entity.PurchaseManage
{
   public class PurchaseEntity:IEntity<PurchaseEntity>
    {
        public string F_Id { get; set; }
        public string F_PurchaseNo { get; set; }
        public string F_ModeOfTransport { get; set; }
        public string F_TermsOfDelivery{ get; set; }
        public string F_ShipAddress { get; set; }
        public string F_Contact { get; set; }
        public DateTime F_PurchaseDate { get; set; }
        public DateTime F_CreateTime { get; set; }
    }
}
