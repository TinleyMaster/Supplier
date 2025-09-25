using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
       
    public class MF_ML
    {
        [Column("MLID")]
        public string MLID { get; set; }

        [Column("ML_NO")]
        public string ML_NO { get; set; }

        [Column("ML_DD")]
        public DateTime? ML_DD { get; set; }

        [Column("BIL_ID")]
        public string BIL_ID { get; set; }

        [Column("BIL_NO")]
        public string BIL_NO { get; set; }

        [Column("ML_ID")]
        public string ML_ID { get; set; }

        [Column("FIX_CST")]
        public string FIX_CST { get; set; }

        [Column("BAT_NO")]
        public string BAT_NO { get; set; }

        [Column("MO_NO")]
        public string MO_NO { get; set; }

        [Column("MRP_NO")]
        public string MRP_NO { get; set; }

        [Column("PRD_NAME")]
        public string PRD_NAME { get; set; }

        [Column("PRD_MARK")]
        public string PRD_MARK { get; set; }

        [Column("UNIT")]
        public string UNIT { get; set; }

        [Column("WH_MTL")]
        public string WH_MTL { get; set; }

        [Column("QTY")]
        public decimal? QTY { get; set; }

        [Column("QTY1")]
        public decimal? QTY1 { get; set; }

        [Column("VOH_ID")]
        public string VOH_ID { get; set; }

        [Column("VOH_NO")]
        public string VOH_NO { get; set; }

        [Column("USR_NO")]
        public string USR_NO { get; set; }

        [Column("DEP")]
        public string DEP { get; set; }

        [Column("REM")]
        public string REM { get; set; }

        [Column("CUS_NO")]
        public string CUS_NO { get; set; }

        [Column("TZ_NO")]
        public string TZ_NO { get; set; }

        [Column("CPY_SW")]
        public string CPY_SW { get; set; }

        [Column("FT_ID")]
        public string FT_ID { get; set; }

        [Column("USR")]
        public string USR { get; set; }

        [Column("CHK_MAN")]
        public string CHK_MAN { get; set; }

        [Column("PRT_SW")]
        public string PRT_SW { get; set; }

        [Column("CLS_DATE")]
        public DateTime? CLS_DATE { get; set; }

        [Column("ID_NO")]
        public string ID_NO { get; set; }

        [Column("LM_NO")]
        public string LM_NO { get; set; }

        [Column("BIL_TYPE")]
        public string BIL_TYPE { get; set; }

        [Column("CNTT_NO")]
        public string CNTT_NO { get; set; }

        [Column("MOB_ID")]
        public string MOB_ID { get; set; }

        [Column("LOCK_MAN")]
        public string LOCK_MAN { get; set; }

        [Column("LOCK_DATE")]
        public DateTime? LOCK_DATE { get; set; }

        [Column("FJ_NUM")]
        public int? FJ_NUM { get; set; }

        [Column("SYS_DATE")]
        public DateTime? SYS_DATE { get; set; }

        [Column("MM_NO")]
        public string MM_NO { get; set; }

        [Column("CAS_NO")]
        public string CAS_NO { get; set; }

        [Column("TASK_ID")]
        public string TASK_ID { get; set; }

        [Column("CUS_OS_NO")]
        public string CUS_OS_NO { get; set; }

        [Column("PRT_USR")]
        public string PRT_USR { get; set; }

        [Column("QL_ID")]
        public string QlIQL_IDd { get; set; }

        [Column("QL_NO")]
        public string QL_NO { get; set; }

        [Column("MC_NO")]
        public string MC_NO { get; set; }

        [Column("VOH_ID_MC")]
        public string VOH_ID_MC { get; set; }

        [Column("QL_TYPE")]
        public string QL_TYPE { get; set; }

        [Column("IDX_NO")]
        public int? IDX_NO { get; set; }

        [Column("TAX_ID")]
        public string TAX_ID { get; set; }

        [Column("CUR_ID")]
        public string CUR_ID { get; set; }

        [Column("EXC_RTO")]
        public decimal? EXC_RTO { get; set; }

        [Column("AMT")]
        public decimal? AMT { get; set; }

        [Column("AMTN_NET")]
        public decimal? AMTN_NET { get; set; }

        [Column("TAX")]
        public decimal? TAX { get; set; }

        [Column("EP_ID")]
        public string EP_ID { get; set; }

        [Column("EP_NO")]
        public string EP_NO { get; set; }

        [Column("VOH_ID_EP")]
        public string VOH_ID_EP { get; set; }

        [Column("YL_ID")]
        public string YL_ID { get; set; }

        [Column("TAX_RTO")]
        public decimal? TAX_RTO { get; set; }

        [Column("MM_ID")]
        public string MM_ID { get; set; }

        [Column("MM_ITM")]
        public string MM_ITM { get; set; }

        [Column("CANCEL_ID")]
        public string CANCEL_ID { get; set; }

        [Column("FIX_CST1")]
        public string FIX_CST1 { get; set; }

        [Column("CUR_ID_IFRS")]
        public string CUR_ID_IFRS { get; set; }

        [Column("EXC_RTO_IFRS")]
        public string EXC_RTO_IFRS { get; set; }

        [Column("PRT_DATE")]
        public DateTime? PRT_DATE { get; set; }

        [Column("SG_ID1")]
        public string SG_ID1 { get; set; }

        [Column("BIL_COMP")]
        public string BIL_COMP { get; set; }

        [Column("MODIFY_DD")]
        public DateTime? MODIFY_DD { get; set; }

        [Column("MODIFY_MAN")]
        public string MODIFY_MAN { get; set; }

        [Column("SCAN_ID")]
        public string SCAN_ID { get; set; }

        [Column("SCAN_USR")]
        public string SCAN_USR { get; set; }

        [Column("SCAN_DATE")]
        public DateTime? SCAN_DATE { get; set; }

        [Column("BIL_TYPE_EP")]
        public string BIL_TYPE_EP { get; set; }

        [Column("WMS_ID")]
        public string WMS_ID { get; set; }

        [Column("APP_NAME_DATA")]
        public string APP_NAME_DATA { get; set; }

        [Column("AVG_NO")]
        public string AVG_NO { get; set; }

        [Column("CLUDE")]
        public string CLUDE { get; set; }

        [Column("BILS_ID")]
        public string BILS_ID { get; set; }

        [Column("BILS_NO")]
        public string BILS_NO { get; set; }

        [Column("VOH_NO1_BS")]
        public string VOH_NO1_BS { get; set; }
    }
   

}