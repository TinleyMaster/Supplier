using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{

    /// <summary>
    /// MF_TW表实体类
    /// </summary>
    public class MF_TW
    {
        /// <summary>
        /// 通知单编号
        /// </summary>
        public string TW_NO { get; set; }

        /// <summary>
        /// 通知单日期
        /// </summary>
        public DateTime? TW_DD { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BAT_NO { get; set; }

        /// <summary>
        /// 单据ID
        /// </summary>
        public string BIL_ID { get; set; }

        /// <summary>
        /// 单据号
        /// </summary>
        public string BIL_NO { get; set; }

        /// <summary>
        /// VOH_ID字段
        /// </summary>
        public string VOH_ID { get; set; }

        /// <summary>
        /// VOH编号
        /// </summary>
        public string VOH_NO { get; set; }

        /// <summary>
        /// 发送方式
        /// </summary>
        public string SEND_MTH { get; set; }

        /// <summary>
        /// 发送仓库
        /// </summary>
        public string SEND_WH { get; set; }

        /// <summary>
        /// 预计日期
        /// </summary>
        public DateTime? EST_DD { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUS_NO { get; set; }

        /// <summary>
        /// 销售员编号
        /// </summary>
        public string SAL_NO { get; set; }

        /// <summary>
        /// 部门
        /// </summary>
        public string DEP { get; set; }

        /// <summary>
        /// 货币ID
        /// </summary>
        public string CUR_ID { get; set; }

        /// <summary>
        /// 汇率
        /// </summary>
        public decimal? EXC_RTO { get; set; }

        /// <summary>
        /// 关闭标识
        /// </summary>
        public string CLOSE_ID { get; set; }

        /// <summary>
        /// 税种ID
        /// </summary>
        public string TAX_ID { get; set; }

        /// <summary>
        /// 发票号
        /// </summary>
        public string INV_NO { get; set; }

        /// <summary>
        /// 报表编号
        /// </summary>
        public string RP_NO { get; set; }

        /// <summary>
        /// 净金额
        /// </summary>
        public decimal? AMTN_NET { get; set; }

        /// <summary>
        /// 税额
        /// </summary>
        public decimal? TAX { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal? AMT { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string REM { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string ADR { get; set; }

        /// <summary>
        /// 生产单号
        /// </summary>
        public string MO_NO { get; set; }

        /// <summary>
        /// ZC编号
        /// </summary>
        public string ZC_NO { get; set; }

        /// <summary>
        /// MRP编号
        /// </summary>
        public string MRP_NO { get; set; }

        /// <summary>
        /// 产品标记
        /// </summary>
        public string PRD_MARK { get; set; }

        /// <summary>
        /// 仓库
        /// </summary>
        public string WH { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string UNIT { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal? QTY { get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        public decimal? UP { get; set; }

        /// <summary>
        /// 退货数量
        /// </summary>
        public decimal? QTY_RTN { get; set; }

        /// <summary>
        /// 未发货退货数量
        /// </summary>
        public decimal? QTY_RTN_UNSH { get; set; }

        /// <summary>
        /// 损耗数量
        /// </summary>
        public decimal? QTY_LOST { get; set; }

        /// <summary>
        /// 未发货损耗数量
        /// </summary>
        public decimal? QTY_LOST_UNSH { get; set; }

        /// <summary>
        /// ML数量
        /// </summary>
        public decimal? QTY_ML { get; set; }

        /// <summary>
        /// 未发货ML数量
        /// </summary>
        public decimal? QTY_ML_UNSH { get; set; }

        /// <summary>
        /// 内部金额
        /// </summary>
        public decimal? AMT_INT { get; set; }

        /// <summary>
        /// 内部净金额
        /// </summary>
        public decimal? AMTN_NET_INT { get; set; }

        /// <summary>
        /// 内部税额
        /// </summary>
        public decimal? TAX_INT { get; set; }

        /// <summary>
        /// ML编号
        /// </summary>
        public string ML_NO { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string CONTRACT { get; set; }

        /// <summary>
        /// 复制开关
        /// </summary>
        public decimal? CPY_SW { get; set; }

        /// <summary>
        /// 客户上方
        /// </summary>
        public string CUS_UP { get; set; }

        /// <summary>
        /// 客户下方
        /// </summary>
        public string CUS_DOWN { get; set; }

        /// <summary>
        /// ML确认标志
        /// </summary>
        public string ML_OK { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public string USR { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string CHK_MAN { get; set; }

        /// <summary>
        /// 打印开关
        /// </summary>
        public string PRT_SW { get; set; }

        /// <summary>
        /// 入库数量
        /// </summary>
        public decimal? QTY_RK { get; set; }

        /// <summary>
        /// 未发货入库数量
        /// </summary>
        public decimal? QTY_RK_UNSH { get; set; }

        /// <summary>
        /// ZC行项
        /// </summary>
        public string ZC_ITM { get; set; }

        /// <summary>
        /// 完成日期
        /// </summary>
        public DateTime? FIN_DD { get; set; }

        /// <summary>
        /// 检查ID
        /// </summary>
        public string CHK_ID { get; set; }

        /// <summary>
        /// 移动ID
        /// </summary>
        public string MV_ID { get; set; }

        /// <summary>
        /// 处理数量
        /// </summary>
        public decimal? QTY_PRC { get; set; }

        /// <summary>
        /// 移动数量
        /// </summary>
        public decimal? QTY_MV { get; set; }

        /// <summary>
        /// 未发货移动数量
        /// </summary>
        public decimal? QTY_MV_UNSH { get; set; }

        /// <summary>
        /// 检查数量
        /// </summary>
        public decimal? QTY_CHK { get; set; }

        /// <summary>
        /// 未发货检查数量
        /// </summary>
        public decimal? QTY_CHK_UNSH { get; set; }

        /// <summary>
        /// 上方ZC编号
        /// </summary>
        public string ZC_NO_UP { get; set; }

        /// <summary>
        /// 下方ZC编号
        /// </summary>
        public string ZC_NO_DN { get; set; }

        /// <summary>
        /// 仓库数量
        /// </summary>
        public decimal? QTY_WH { get; set; }

        /// <summary>
        /// 结账日期
        /// </summary>
        public DateTime? CLS_DATE { get; set; }

        /// <summary>
        /// ID编号
        /// </summary>
        public string ID_NO { get; set; }

        /// <summary>
        /// 成本
        /// </summary>
        public decimal? CST { get; set; }

        /// <summary>
        /// 重量编号
        /// </summary>
        public string WT_NO { get; set; }

        /// <summary>
        /// 质检标志
        /// </summary>
        public string QC_YN { get; set; }

        /// <summary>
        /// MM_CURML字段
        /// </summary>
        public string MM_CURML { get; set; }

        /// <summary>
        /// 销售单号
        /// </summary>
        public string SO_NO { get; set; }

        /// <summary>
        /// 预计行项
        /// </summary>
        public int? EST_ITM { get; set; }

        /// <summary>
        /// 数量1
        /// </summary>
        public decimal? QTY1 { get; set; }

        /// <summary>
        /// TS_ID字段
        /// </summary>
        public string TS_ID { get; set; }

        /// <summary>
        /// 是否首次
        /// </summary>
        public string ISFIRST { get; set; }

        /// <summary>
        /// 投产数量
        /// </summary>
        public decimal? QTY_TC { get; set; }

        /// <summary>
        /// 未发货投产数量
        /// </summary>
        public decimal? QTY_TC_UNSH { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        public decimal? RTO_TAX { get; set; }

        /// <summary>
        /// 单价1
        /// </summary>
        public decimal? UP1 { get; set; }

        /// <summary>
        /// 单据类型
        /// </summary>
        public string BIL_TYPE { get; set; }

        /// <summary>
        /// CNTT编号
        /// </summary>
        public string CNTT_NO { get; set; }

        /// <summary>
        /// MOB_ID字段
        /// </summary>
        public string MOB_ID { get; set; }

        /// <summary>
        /// 锁定人
        /// </summary>
        public string LOCK_MAN { get; set; }

        /// <summary>
        /// 锁定日期
        /// </summary>
        public DateTime? LOCK_DATE { get; set; }

        /// <summary>
        /// 附件数量
        /// </summary>
        public string FJ_NUM { get; set; }

        /// <summary>
        /// 系统日期
        /// </summary>
        public DateTime? SYS_DATE { get; set; }

        /// <summary>
        /// CAS编号
        /// </summary>
        public string CAS_NO { get; set; }

        /// <summary>
        /// 任务ID
        /// </summary>
        public string TASK_ID { get; set; }

        /// <summary>
        /// 旧ID
        /// </summary>
        public string OLD_ID { get; set; }

        /// <summary>
        /// 事理数量
        /// </summary>
        public decimal? QTY_SL { get; set; }

        /// <summary>
        /// 未发货事理数量
        /// </summary>
        public decimal? QTY_SL_UNSH { get; set; }

        /// <summary>
        /// SCM用户
        /// </summary>
        public string SCM_USR { get; set; }

        /// <summary>
        /// SCM日期
        /// </summary>
        public DateTime? SCM_DD { get; set; }

        /// <summary>
        /// 客户OS编号
        /// </summary>
        public string CUS_OS_NO { get; set; }

        /// <summary>
        /// 打印用户
        /// </summary>
        public string PRT_USR { get; set; }

        /// <summary>
        /// 质检数量
        /// </summary>
        public decimal? QTY_QL { get; set; }

        /// <summary>
        /// 未发货质检数量
        /// </summary>
        public decimal? QTY_QL_UNSH { get; set; }

        /// <summary>
        /// QL_ID字段
        /// </summary>
        public string QL_ID { get; set; }

        /// <summary>
        /// Q2_ID字段
        /// </summary>
        public string Q2_ID { get; set; }

        /// <summary>
        /// Q3_ID字段
        /// </summary>
        public string Q3_ID { get; set; }

        /// <summary>
        /// 冻结数量
        /// </summary>
        public decimal? QTY_DZ { get; set; }

        /// <summary>
        /// ISSVS字段
        /// </summary>
        public string ISSVS { get; set; }

        /// <summary>
        /// 打印次数
        /// </summary>
        public string PRT_NUM { get; set; }

        /// <summary>
        /// ML_BY_MM字段
        /// </summary>
        public string ML_BY_MM { get; set; }

        /// <summary>
        /// 打磨数量
        /// </summary>
        public decimal? QTY_DM { get; set; }

        /// <summary>
        /// 未发货打磨数量
        /// </summary>
        public decimal? QTY_DM_UNSH { get; set; }

        /// <summary>
        /// 控制标志
        /// </summary>
        public string CONTROL { get; set; }

        /// <summary>
        /// 付款日期
        /// </summary>
        public DateTime? PAY_DD { get; set; }

        /// <summary>
        /// 审核日期
        /// </summary>
        public DateTime? CHK_DD { get; set; }

        /// <summary>
        /// 付款方式
        /// </summary>
        public string PAY_MTH { get; set; }

        /// <summary>
        /// 付款天数
        /// </summary>
        public int? PAY_DAYS { get; set; }

        /// <summary>
        /// 审核天数
        /// </summary>
        public int? CHK_DAYS { get; set; }

        /// <summary>
        /// 利息天数
        /// </summary>
        public int? INT_DAYS { get; set; }

        /// <summary>
        /// 付款备注
        /// </summary>
        public string PAY_REM { get; set; }

        /// <summary>
        /// 结账备注
        /// </summary>
        public string CLS_REM { get; set; }

        /// <summary>
        /// ZC备注
        /// </summary>
        public string ZC_REM { get; set; }

        /// <summary>
        /// PO确认标志
        /// </summary>
        public string PO_OK { get; set; }

        /// <summary>
        /// CF_ID字段
        /// </summary>
        public string CF_ID { get; set; }

        /// <summary>
        /// ZT_ID字段
        /// </summary>
        public string ZT_ID { get; set; }

        /// <summary>
        /// ZT日期
        /// </summary>
        public DateTime? ZT_DD { get; set; }

        /// <summary>
        /// CV_ID字段
        /// </summary>
        public string CV_ID { get; set; }

        /// <summary>
        /// 未发货冻结数量
        /// </summary>
        public decimal? QTY_DZ_UNSH { get; set; }

        /// <summary>
        /// 取消ID
        /// </summary>
        public string CANCEL_ID { get; set; }

        /// <summary>
        /// FQSK比率
        /// </summary>
        public decimal? RTO_FQSK { get; set; }

        /// <summary>
        /// FQSK日期标志
        /// </summary>
        public string DATEFLAG_FQSK { get; set; }

        /// <summary>
        /// FQSK日期
        /// </summary>
        public DateTime? DATE_FQSK { get; set; }

        /// <summary>
        /// FQSK数量
        /// </summary>
        public string QS_FQSK { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? STA_DD { get; set; }

        /// <summary>
        /// 免费ID
        /// </summary>
        public string FREE_ID { get; set; }

        /// <summary>
        /// 打印日期
        /// </summary>
        public DateTime? PRT_DATE { get; set; }

        /// <summary>
        /// 发票单据ID
        /// </summary>
        public string INV_BIL_ID { get; set; }

        /// <summary>
        /// 发票单据号
        /// </summary>
        public string INV_BIL_NO { get; set; }

        /// <summary>
        /// SG_ID1字段
        /// </summary>
        public string SG_ID1 { get; set; }

        /// <summary>
        /// 折扣次数
        /// </summary>
        public int? DIS_CNT { get; set; }

        /// <summary>
        /// 折扣金额
        /// </summary>
        public decimal? AMT_DIS_CNT { get; set; }

        /// <summary>
        /// 修改日期
        /// </summary>
        public DateTime? MODIFY_DD { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string MODIFY_MAN { get; set; }

        /// <summary>
        /// 供应商产品编号
        /// </summary>
        public string SUP_PRD_NO { get; set; }

        /// <summary>
        /// 供应商产品标记
        /// </summary>
        public string SUP_PRD_MARK { get; set; }

        /// <summary>
        /// 生产损耗数量（SZC）
        /// </summary>
        public decimal? QTY_LOST_SZC { get; set; }

        /// <summary>
        /// 生产损耗数量（ZC）
        /// </summary>
        public decimal? QTY_LOST_ZC { get; set; }

        /// <summary>
        /// 未发货生产损耗数量（SZC）
        /// </summary>
        public decimal? QTY_LOST_SZC_UNSH { get; set; }

        /// <summary>
        /// 未发货生产损耗数量（ZC）
        /// </summary>
        public decimal? QTY_LOST_ZC_UNSH { get; set; }

        /// <summary>
        /// 销售订单客户编号
        /// </summary>
        public string CUS_NO_SO { get; set; }

        /// <summary>
        /// 账ID
        /// </summary>
        public string ZHANG_ID { get; set; }

        /// <summary>
        /// 退回ID
        /// </summary>
        public string BACK_ID { get; set; }

        /// <summary>
        /// 报表编号1
        /// </summary>
        public string RP_NO1 { get; set; }

        /// <summary>
        /// 销售订单ID
        /// </summary>
        public string SO_ID { get; set; }

        /// <summary>
        /// 重工标志
        /// </summary>
        public string UP_ZG_FLAG { get; set; }

        /// <summary>
        /// 未确认ID
        /// </summary>
        public string UNCFM_ID { get; set; }

        /// <summary>
        /// 未确认备注
        /// </summary>
        public string UNCFM_REM { get; set; }

        /// <summary>
        /// 未确认用户
        /// </summary>
        public string UNCFM_USR { get; set; }

        /// <summary>
        /// 未确认日期
        /// </summary>
        public DateTime? UNCFM_DATE { get; set; }

        /// <summary>
        /// HS_ID字段
        /// </summary>
        public string HS_ID { get; set; }

        /// <summary>
        /// TW单价
        /// </summary>
        public decimal? UP_TW { get; set; }

        /// <summary>
        /// 是否匹配单据
        /// </summary>
        public string ISMATCHBIL { get; set; }

        /// <summary>
        /// 数量1退货数量
        /// </summary>
        public decimal? QTY1_RTN { get; set; }

        /// <summary>
        /// 数量1未发货退货数量
        /// </summary>
        public decimal? QTY1_RTN_UNSH { get; set; }

        /// <summary>
        /// 数量1损耗数量
        /// </summary>
        public decimal? QTY1_LOST { get; set; }

        /// <summary>
        /// 数量1未发货损耗数量
        /// </summary>
        public decimal? QTY1_LOST_UNSH { get; set; }

        /// <summary>
        /// 数量1入库数量
        /// </summary>
        public decimal? QTY1_RK { get; set; }

        /// <summary>
        /// 数量1未发货入库数量
        /// </summary>
        public decimal? QTY1_RK_UNSH { get; set; }

        /// <summary>
        /// 数量1检查数量
        /// </summary>
        public decimal? QTY1_CHK { get; set; }

        /// <summary>
        /// 数量1未发货检查数量
        /// </summary>
        public decimal? QTY1_CHK_UNSH { get; set; }

        /// <summary>
        /// 数量1投产数量
        /// </summary>
        public decimal? QTY1_TC { get; set; }

        /// <summary>
        /// 数量1未发货投产数量
        /// </summary>
        public decimal? QTY1_TC_UNSH { get; set; }

        /// <summary>
        /// CF日期
        /// </summary>
        public DateTime? CF_DD { get; set; }

        /// <summary>
        /// 附加生产单号
        /// </summary>
        public string MO_NO_ADD { get; set; }

        /// <summary>
        /// 发货行项
        /// </summary>
        public string FH_ITM { get; set; }

        /// <summary>
        /// 应用名称数据
        /// </summary>
        public string APP_NAME_DATA { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public string GETUP_FROM { get; set; }

        /// <summary>
        /// 质检ML标志
        /// </summary>
        public string QCMLFLAG { get; set; }

        /// <summary>
        /// 单据行项
        /// </summary>
        public string BIL_ITM { get; set; }

        /// <summary>
        /// 行计数
        /// </summary>
        public string ROWCNT { get; set; }

        /// <summary>
        /// VOH_NO1_BS字段
        /// </summary>
        public string VOH_NO1_BS { get; set; }
    }

}