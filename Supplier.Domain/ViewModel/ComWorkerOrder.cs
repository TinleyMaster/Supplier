using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class ComWorkerOrder
    {
        #region 订单查询
        public string TW_DD { get; set; }
        public string ML_DD { get; set; }
        public string TW_NO { get; set; }
        public string CUS_NO { get; set; }
        public string SNM { get; set; }
        public string NAME { get; set; }
        public string MRP_NO { get; set; }
        public string SPC { get; set; }
        public string REM { get; set; }
        public string WH { get; set; }
        public string UT { get; set; }
        public string QTY { get; set; }
        public string QTY_ML { get; set; }
        public string UP { get; set; }
        public string AMT { get; set; }
        public string BOS_NM { get; set; }
        public string CLOSE_ID { get; set; }
        #endregion

        #region 收料确认
        public string ML_NO { get; set; }
        public string ITM { get; set; }
        public string TZ_NO { get; set; }
        public string PRD_NO { get; set; }
        public string QTY_RTN { get; set; }
        public string QTY_STD { get; set; }
        public string QTY1 { get; set; }
        public string CUS_NO_ML { get; set; }
        #endregion

        #region 退料申请
        public string PRE_ITM { get; set; }
        public string QTY_RK { get; set; }
        public string QTY_RTN1 { get; set; }
        public string QTY_PS { get; set; }
        public string QTY_TL { get; set; }
        public string QTY_RSV { get; set; }
        public string QTY_KT { get; set; }
        public string QTY_KT1 { get; set; }

        #endregion
    }
}
