using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class Reconciliation
    {
        #region 供应商对账查询
        public string cs_sq_no { get; set; }
        public string cs_sq_dd  { get; set; }
        public string cs_squsr  { get; set; }
        public string cs_no      { get; set; }
        public string snm { get; set; }
        public string mf_year  { get; set; }
        public string mf_month   { get; set; }
        public string xy_dz_id{ get; set; }
        public string cs_dz_id{ get; set; }
        public string xy_dzusr     { get; set; }
        public string cs_affirmUser{ get; set; }
        public string affirm_time   { get; set; }
        #endregion
        #region 对账单详细信息
        public string CS_SH_DD { get; set; }
        public string CS_SH_NO { get; set; }
        public string XY_PO_NO { get; set; }
        public string XY_PRD_NO { get; set; }
        public string XY_PRD_NAME { get; set; }
        public string CS_QTY { get; set; }
        public string CS_UP { get; set; }
        public string CS_AMT { get; set; }
        public string AFFIRM_AMT { get; set; }
        public string CS_REMARK { get; set; }
        #endregion
        #region 财务对账
        public string CS_SQ_NO { get; set; }
        public string IS_NewAddData { get; set; }
        #endregion
        #region 对账确认
        public string id { get; set; }
        public string bill_no { get; set; }
        #endregion
        public string rem { get; set; }
    }
}
