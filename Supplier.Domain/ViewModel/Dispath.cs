using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class Dispath
    {
        #region 派工查询打印
        public string ML_NO { get; set; }
        public string MO_NO { get; set; }
        public string MRP_NO { get; set; }
        public string NAME_ENG { get; set; }
        public string PRD_NAME    { get; set; }
        public string ID_NO { get; set; }
        public string QTY   { get; set; }
        public string UT    { get; set; }
        public string SANAME{ get; set; }
        public string SO_NO { get; set; }
        public string NAME  { get; set; }
        public string WH   { get; set; }
        public string CUS_OS_NO   { get; set; }
        public string CUS_OS_NO1 { get; set; }
        public string REM   { get; set; }
        public string MO_REM   { get; set; }
        public string PRODUCTDATE { get; set; }
        public string GROUPNO     { get; set; }
        public string uqty  { get; set; }
        public string ZZGS  { get; set; }
        public string BZGS  { get; set; }
        public string used_time   { get; set; }
        public string SPC   { get; set; }
        public string BOM_PROCESS { get; set; }
        public string TFQTY { get; set; }
        public string PTQTY { get; set; }
        public string WLQTY { get; set; }
        public string NEED_DD { get; set; }
        public string MOREM { get; set; }
        public string VALID_DD { get; set; }
        public string FILE_NAME { get; set; }
        #endregion

        #region 仓位查询
        public string PRT_SW { get; set; }
        public string WARE { get; set; }
        public string ML_DD { get; set; }
        #endregion

        #region 仓位更新
        public string PRD_NO { get; set; }
        public string status { get; set; }
        #endregion

        #region 列表
        public List<Dispath> Body { get; set; }
        #endregion

        #region 领料单查询
        public string MO_STR { get; set; }
        #endregion

    }
}
