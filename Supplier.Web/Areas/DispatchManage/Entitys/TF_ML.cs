using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
    /// <summary>
    /// TF_ML表实体类
    /// </summary>
    public class TF_ML
    {
        /// <summary>
        /// MLID字段
        /// </summary>
        public string MLID { get; set; }

        /// <summary>
        /// ML_NO字段
        /// </summary>
        public string ML_NO { get; set; }

        /// <summary>
        /// ITM字段
        /// </summary>
        public int? ITM { get; set; }

        /// <summary>
        /// ML_DD字段（日期时间）
        /// </summary>
        public DateTime? ML_DD { get; set; }

        /// <summary>
        /// ML_ID字段
        /// </summary>
        public string ML_ID { get; set; }

        /// <summary>
        /// PRD_NO字段（产品编号）
        /// </summary>
        public string PRD_NO { get; set; }

        /// <summary>
        /// PRD_NAME字段（产品名称）
        /// </summary>
        public string PRD_NAME { get; set; }

        /// <summary>
        /// PRD_MARK字段（产品标记）
        /// </summary>
        public string PRD_MARK { get; set; }

        /// <summary>
        /// UNIT字段（单位）
        /// </summary>
        public string UNIT { get; set; }

        /// <summary>
        /// QTY字段（数量）
        /// </summary>
        public decimal? QTY { get; set; }

        /// <summary>
        /// QTY1字段（数量1）
        /// </summary>
        public decimal? QTY1 { get; set; }

        /// <summary>
        /// WH字段（仓库）
        /// </summary>
        public string WH { get; set; }

        /// <summary>
        /// CST字段（成本）
        /// </summary>
        public decimal? CST { get; set; }

        /// <summary>
        /// REM字段（备注）
        /// </summary>
        public string REM { get; set; }

        /// <summary>
        /// BAT_NO字段（批次号）
        /// </summary>
        public string BAT_NO { get; set; }

        /// <summary>
        /// MO_NO字段（生产单号）
        /// </summary>
        public string MO_NO { get; set; }

        /// <summary>
        /// TZ_NO字段
        /// </summary>
        public string TZ_NO { get; set; }

        /// <summary>
        /// BIL_ID字段（单据ID）
        /// </summary>
        public string BIL_ID { get; set; }

        /// <summary>
        /// BIL_NO字段（单据号）
        /// </summary>
        public string BIL_NO { get; set; }

        /// <summary>
        /// BIL_ITM字段（单据行项）
        /// </summary>
        public string BIL_ITM { get; set; }

        /// <summary>
        /// ZC_NO字段
        /// </summary>
        public string ZC_NO { get; set; }

        /// <summary>
        /// CPY_SW字段
        /// </summary>
        public decimal? CPY_SW { get; set; }

        /// <summary>
        /// CST_STD字段（标准成本）
        /// </summary>
        public decimal? CST_STD { get; set; }

        /// <summary>
        /// PRD_NO_CHG字段（产品编号变更）
        /// </summary>
        public string PRD_NO_CHG { get; set; }

        /// <summary>
        /// ID_NO字段
        /// </summary>
        public string ID_NO { get; set; }

        /// <summary>
        /// PRD_NO_MO字段
        /// </summary>
        public string PRD_NO_MO { get; set; }

        /// <summary>
        /// QTY_LM字段（数量限制）
        /// </summary>
        public string QTY_LM { get; set; }

        /// <summary>
        /// QTY_DIFF字段（数量差异）
        /// </summary>
        public string QTY_DIFF { get; set; }

        /// <summary>
        /// CNTT_NO字段
        /// </summary>
        public string CNTT_NO { get; set; }

        /// <summary>
        /// COMPOSE_IDNO字段
        /// </summary>
        public string COMPOSE_IDNO { get; set; }

        /// <summary>
        /// PRE_ITM字段（前置行项）
        /// </summary>
        public int? PRE_ITM { get; set; }

        /// <summary>
        /// EST_ITM字段
        /// </summary>
        public int? EST_ITM { get; set; }

        /// <summary>
        /// USEIN_NO字段
        /// </summary>
        public string USEIN_NO { get; set; }

        /// <summary>
        /// LOS_RTO字段（损耗率）
        /// </summary>
        public decimal? LOS_RTO { get; set; }

        /// <summary>
        /// QTY_STD字段（标准数量）
        /// </summary>
        public decimal? QTY_STD { get; set; }

        /// <summary>
        /// ZC_PRD字段
        /// </summary>
        public string ZC_PRD { get; set; }

        /// <summary>
        /// 本次未领量
        /// </summary>
        public decimal? QTY_LEFT { get; set; }

        /// <summary>
        /// 替代比率
        /// </summary>
        public string CHG_RTO { get; set; }

        /// <summary>
        /// 替代项次
        /// </summary>
        public string CHG_ITM { get; set; }

        /// <summary>
        /// 替代系数
        /// </summary>
        public decimal? QTY_CHG_RTO { get; set; }

        /// <summary>
        /// 在线仓库
        /// </summary>
        public string WH_LC { get; set; }

        /// <summary>
        /// 超发数量
        /// </summary>
        public decimal? QTY_OVER { get; set; }

        /// <summary>
        /// 以包装单位发料
        /// </summary>
        public string PK_ID { get; set; }

        /// <summary>
        /// 在线领用量
        /// </summary>
        public decimal? QTY_LC { get; set; }

        /// <summary>
        /// RK_DD字段（入库日期）
        /// </summary>
        public DateTime? RK_DD { get; set; }

        /// <summary>
        /// QL_TYPE字段
        /// </summary>
        public string QL_TYPE { get; set; }

        /// <summary>
        /// QTY_ST字段
        /// </summary>
        public decimal? QTY_ST { get; set; }

        /// <summary>
        /// VALID_DD字段（有效日期）
        /// </summary>
        public DateTime? VALID_DD { get; set; }

        /// <summary>
        /// DEP_RK字段
        /// </summary>
        public string DEP_RK { get; set; }

        /// <summary>
        /// PW_ITM字段
        /// </summary>
        public string PW_ITM { get; set; }

        /// <summary>
        /// CST_ML字段（ML成本）
        /// </summary>
        public decimal? CST_ML { get; set; }

        /// <summary>
        /// CST_MAN字段（人工成本）
        /// </summary>
        public decimal? CST_MAN { get; set; }

        /// <summary>
        /// CST_MAK字段（制造费用）
        /// </summary>
        public decimal? CST_MAK { get; set; }

        /// <summary>
        /// CST_PRD字段（产品成本）
        /// </summary>
        public decimal? CST_PRD { get; set; }

        /// <summary>
        /// CST_OUT字段（出库成本）
        /// </summary>
        public decimal? CST_OUT { get; set; }

        /// <summary>
        /// CST_STD_ML字段（ML标准成本）
        /// </summary>
        public decimal? CST_STD_ML { get; set; }

        /// <summary>
        /// CST_SMAN字段
        /// </summary>
        public decimal? CST_SMAN { get; set; }

        /// <summary>
        /// CST_SMAK字段
        /// </summary>
        public decimal? CST_SMAK { get; set; }

        /// <summary>
        /// CST_SPRD字段
        /// </summary>
        public decimal? CST_SPRD { get; set; }

        /// <summary>
        /// CST_SOUT字段
        /// </summary>
        public decimal? CST_SOUT { get; set; }

        /// <summary>
        /// QTY_QL_GG字段
        /// </summary>
        public string QTY_QL_GG { get; set; }

        /// <summary>
        /// 申请单标识
        /// </summary>
        public string QL_ID { get; set; }

        /// <summary>
        /// 申请单号
        /// </summary>
        public string QL_NO { get; set; }

        /// <summary>
        /// 申请单项次
        /// </summary>
        public string QL_ITM { get; set; }

        /// <summary>
        /// 单位成本(主单位)
        /// </summary>
        public string UP_MAIN { get; set; }

        /// <summary>
        /// 领料套数
        /// </summary>
        public decimal? QTY_ML { get; set; }

        /// <summary>
        /// 套数单位
        /// </summary>
        public string UNIT_H { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public decimal? QTY_WH { get; set; }

        /// <summary>
        /// 领料套数(副)
        /// </summary>
        public decimal? QTY1_ML { get; set; }

        /// <summary>
        /// 应发量
        /// </summary>
        public decimal? QTY_RSV { get; set; }

        /// <summary>
        /// 应损耗量
        /// </summary>
        public decimal? QTY_LOST { get; set; }

        /// <summary>
        /// 已发量
        /// </summary>
        public decimal? QTY_RTN { get; set; }

        /// <summary>
        /// QC_FLAG字段（质检标志）
        /// </summary>
        public string QC_FLAG { get; set; }

        /// <summary>
        /// 成本别(1.变动成本、2.固定成本)
        /// </summary>
        public decimal? FIX_CST1 { get; set; }

        /// <summary>
        /// 单位标准成本
        /// </summary>
        public decimal? UP_STD { get; set; }

        /// <summary>
        /// CST_IFRS字段（IFRS成本）
        /// </summary>
        public decimal? CST_IFRS { get; set; }

        /// <summary>
        /// CST_ML_IFRS字段
        /// </summary>
        public decimal? CST_ML_IFRS { get; set; }

        /// <summary>
        /// CST_MAN_IFRS字段
        /// </summary>
        public decimal? CST_MAN_IFRS { get; set; }

        /// <summary>
        /// CST_MAK_IFRS字段
        /// </summary>
        public decimal? CST_MAK_IFRS { get; set; }

        /// <summary>
        /// CST_PRD_IFRS字段
        /// </summary>
        public decimal? CST_PRD_IFRS { get; set; }

        /// <summary>
        /// CST_OUT_IFRS字段
        /// </summary>
        public decimal? CST_OUT_IFRS { get; set; }

        /// <summary>
        /// CST_STD_IFRS字段
        /// </summary>
        public decimal? CST_STD_IFRS { get; set; }

        /// <summary>
        /// CST_STD_ML_IFRS字段
        /// </summary>
        public decimal? CST_STD_ML_IFRS { get; set; }

        /// <summary>
        /// CST_SMAN_IFRS字段
        /// </summary>
        public decimal? CST_SMAN_IFRS { get; set; }

        /// <summary>
        /// CST_SMAK_IFRS字段
        /// </summary>
        public decimal? CST_SMAK_IFRS { get; set; }

        /// <summary>
        /// CST_SPRD_IFRS字段
        /// </summary>
        public decimal? CST_SPRD_IFRS { get; set; }

        /// <summary>
        /// CST_SOUT_IFRS字段
        /// </summary>
        public decimal? CST_SOUT_IFRS { get; set; }

        /// <summary>
        /// UP_MAIN_IFRS字段
        /// </summary>
        public decimal? UP_MAIN_IFRS { get; set; }

        /// <summary>
        /// UP_STD_IFRS字段
        /// </summary>
        public decimal? UP_STD_IFRS { get; set; }

        /// <summary>
        /// UP_MAIN_BX字段
        /// </summary>
        public string UP_MAIN_BX { get; set; }

        /// <summary>
        /// CST_BX字段
        /// </summary>
        public string CST_BX { get; set; }

        /// <summary>
        /// CST_ML_BX字段
        /// </summary>
        public string CST_ML_BX { get; set; }

        /// <summary>
        /// CST_MAN_BX字段
        /// </summary>
        public string CST_MAN_BX { get; set; }

        /// <summary>
        /// CST_MAK_BX字段
        /// </summary>
        public string CST_MAK_BX { get; set; }

        /// <summary>
        /// CST_PRD_BX字段
        /// </summary>
        public string CST_PRD_BX { get; set; }

        /// <summary>
        /// CST_OUT_BX字段
        /// </summary>
        public string CST_OUT_BX { get; set; }

        /// <summary>
        /// UP_MAIN_IFRS_BX字段
        /// </summary>
        public string UP_MAIN_IFRS_BX { get; set; }

        /// <summary>
        /// CST_IFRS_BX字段
        /// </summary>
        public string CST_IFRS_BX { get; set; }

        /// <summary>
        /// CST_ML_IFRS_BX字段
        /// </summary>
        public string CST_ML_IFRS_BX { get; set; }

        /// <summary>
        /// CST_MAN_IFRS_BX字段
        /// </summary>
        public string CST_MAN_IFRS_BX { get; set; }

        /// <summary>
        /// CST_MAK_IFRS_BX字段
        /// </summary>
        public string CST_MAK_IFRS_BX { get; set; }

        /// <summary>
        /// CST_PRD_IFRS_BX字段
        /// </summary>
        public string CST_PRD_IFRS_BX { get; set; }

        /// <summary>
        /// CST_OUT_IFRS_BX字段
        /// </summary>
        public string CST_OUT_IFRS_BX { get; set; }

        /// <summary>
        /// PAK_UNIT字段（包装单位）
        /// </summary>
        public string PAK_UNIT { get; set; }

        /// <summary>
        /// PAK_EXC字段
        /// </summary>
        public string PAK_EXC { get; set; }

        /// <summary>
        /// PAK_NW_N字段
        /// </summary>
        public string PAK_NW_N { get; set; }

        /// <summary>
        /// PAK_NW字段（净重）
        /// </summary>
        public string PAK_NW { get; set; }

        /// <summary>
        /// PAK_WEIGHT_UNIT字段（重量单位）
        /// </summary>
        public string PAK_WEIGHT_UNIT { get; set; }

        /// <summary>
        /// PAK_GW_N字段
        /// </summary>
        public string PAK_GW_N { get; set; }

        /// <summary>
        /// PAK_GW字段（毛重）
        /// </summary>
        public string PAK_GW { get; set; }

        /// <summary>
        /// PAK_MEAST字段（尺寸）
        /// </summary>
        public string PAK_MEAST { get; set; }

        /// <summary>
        /// PAK_MEAST_UNIT字段（尺寸单位）
        /// </summary>
        public string PAK_MEAST_UNIT { get; set; }

        /// <summary>
        /// QTY1_WH字段
        /// </summary>
        public string QTY1_WH { get; set; }

        /// <summary>
        /// 生产日期
        /// </summary>
        public string SC_DD { get; set; }

        /// <summary>
        /// 派工单ID
        /// </summary>
        public string PG_ID { get; set; }

        /// <summary>
        /// 派工单号
        /// </summary>
        public string PG_NO { get; set; }

        /// <summary>
        /// 派工项次
        /// </summary>
        public string PG_ITM { get; set; }

        /// <summary>
        /// ZL_LEVEL字段
        /// </summary>
        public string ZL_LEVEL { get; set; }

        /// <summary>
        /// JTS字段
        /// </summary>
        public string JTS { get; set; }

        /// <summary>
        /// SB_NO字段
        /// </summary>
        public string SB_NO { get; set; }

        /// <summary>
        /// 扫描用户
        /// </summary>
        public string SCAN_USR { get; set; }

        /// <summary>
        /// 扫描日期
        /// </summary>
        public DateTime? SCAN_DATE { get; set; }

        /// <summary>
        /// 不足量管制
        /// </summary>
        public string CHK_XZL { get; set; }

        /// <summary>
        /// CHG_FLAG字段（变更标志）
        /// </summary>
        public string CHG_FLAG { get; set; }

        /// <summary>
        /// 储位代号
        /// </summary>
        public string CHUW { get; set; }

        /// <summary>
        /// CHG_RTO_BAS字段
        /// </summary>
        public decimal? CHG_RTO_BAS { get; set; }

        /// <summary>
        /// CRK_BIL_ID字段
        /// </summary>
        public string CRK_BIL_ID { get; set; }

        /// <summary>
        /// CRK_BIL_NO字段
        /// </summary>
        public string CRK_BIL_NO { get; set; }

        /// <summary>
        /// CRK_BIL_ITM字段
        /// </summary>
        public string CRK_BIL_ITM { get; set; }

        /// <summary>
        /// JS_NO字段
        /// </summary>
        public string JS_NO { get; set; }

        /// <summary>
        /// FLAG_CST字段（成本标志）
        /// </summary>
        public string FLAG_CST { get; set; }

        /// <summary>
        /// LST_IND字段
        /// </summary>
        public string LST_IND { get; set; }
    }
}