using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
    /// <summary>
    /// TF_TW表实体类，对应通知单明细信息
    /// </summary>
    public class TF_TW
    {
        /// <summary>
        /// 通知单编号
        /// </summary>
        public string TW_NO { get; set; }
        public string CUS_NO { get; set; }
        public string DEP { get; set; }
        /// <summary>
        /// 行项序号
        /// </summary>
        public int ITM { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string PRD_NO { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string PRD_NAME { get; set; }

        /// <summary>
        /// 货品特征
        /// </summary>
        public string PRD_MARK { get; set; }

        /// <summary>
        /// 仓库代码
        /// </summary>
        public string WH { get; set; }

        /// <summary>
        /// 计量单位
        /// </summary>
        public string UNIT { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal? QTY { get; set; }

        /// <summary>
        /// 制造数量
        /// </summary>
        public decimal? MF_QTY { get; set; }
        
        /// <summary>
        /// 库存数量
        /// </summary>
        public decimal? INV_QTY { get; set; }
        
        /// <summary>
        /// 退货数量
        /// </summary>
        public decimal? QTY_RTN { get; set; }

        /// <summary>
        /// 未发货退货数量
        /// </summary>
        public decimal? QTY_RTN_UNSH { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BAT_NO { get; set; }

        /// <summary>
        /// 用途编号
        /// </summary>
        public string USEIN_NO { get; set; }

        /// <summary>
        /// 复制开关标识
        /// </summary>
        public decimal? CPY_SW { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string REM { get; set; }

        /// <summary>
        /// 替代物料编号
        /// </summary>
        public string PRD_NO_CHG { get; set; }

        /// <summary>
        /// 数量1
        /// </summary>
        public decimal? QTY1 { get; set; }

        /// <summary>
        /// 配方号
        /// </summary>
        public string ID_NO { get; set; }

        /// <summary>
        /// 成本金额
        /// </summary>
        public decimal? CST { get; set; }

        /// <summary>
        /// 重量编号
        /// </summary>
        public string WT_NO { get; set; }

        /// <summary>
        /// TS数量
        /// </summary>
        public decimal? QTY_TS { get; set; }

        /// <summary>
        /// 未发货TS数量
        /// </summary>
        public decimal? QTY_TS_UNSH { get; set; }

        /// <summary>
        /// TS行项序号
        /// </summary>
        public int? TS_ITM { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string CNTT_NO { get; set; }

        /// <summary>
        /// 组合标识编号
        /// </summary>
        public string COMPOSE_IDNO { get; set; }

        /// <summary>
        /// 预计行项序号
        /// </summary>
        public int? EST_ITM { get; set; }

        /// <summary>
        /// 前置行项序号
        /// </summary>
        public int? PRE_ITM { get; set; }

        /// <summary>
        /// 损耗率
        /// </summary>
        public decimal? LOS_RTO { get; set; }

        /// <summary>
        /// 标准数量
        /// </summary>
        public decimal? QTY_STD { get; set; }

        /// <summary>
        /// ZC产品标识
        /// </summary>
        public string ZC_PRD { get; set; }

        /// <summary>
        /// 预留数量
        /// </summary>
        public decimal? QTY_RSV { get; set; }

        /// <summary>
        /// 辅助预留数量
        /// </summary>
        public decimal? QTY1_RSV { get; set; }

        /// <summary>
        /// 损耗数量
        /// </summary>
        public decimal? QTY_LOST { get; set; }

        /// <summary>
        /// 辅助损耗数量
        /// </summary>
        public decimal? QTY1_LOST { get; set; }

        /// <summary>
        /// 替代比率
        /// </summary>
        public string CHG_RTO { get; set; }

        /// <summary>
        /// 标准成本
        /// </summary>
        public decimal? CST_STD { get; set; }

        /// <summary>
        /// 替代项次
        /// </summary>
        public int? CHG_ITM { get; set; }

        /// <summary>
        /// 替代系数
        /// </summary>
        public decimal? QTY_CHG_RTO { get; set; }

        /// <summary>
        /// 质检数量
        /// </summary>
        public decimal? QTY_QL { get; set; }

        /// <summary>
        /// 未发货质检数量
        /// </summary>
        public decimal? QTY_QL_UNSH { get; set; }

        /// <summary>
        /// 辅助质检数量
        /// </summary>
        public decimal? QTY1_QL { get; set; }

        /// <summary>
        /// 未发货辅助质检数量
        /// </summary>
        public decimal? QTY1_QL_UNSH { get; set; }

        /// <summary>
        /// 打磨数量
        /// </summary>
        public decimal? QTY_DM { get; set; }

        /// <summary>
        /// 未发货打磨数量
        /// </summary>
        public decimal? QTY_DM_UNSH { get; set; }

        /// <summary>
        /// 辅助打磨数量
        /// </summary>
        public decimal? QTY1_DM { get; set; }

        /// <summary>
        /// 未发货辅助打磨数量
        /// </summary>
        public decimal? QTY1_DM_UNSH { get; set; }

        /// <summary>
        /// BL数量
        /// </summary>
        public decimal? QTY_BL { get; set; }

        /// <summary>
        /// 未发货BL数量
        /// </summary>
        public decimal? QTY_BL_UNSH { get; set; }

        /// <summary>
        /// YL质检数量
        /// </summary>
        public decimal? QTY_QL_YL { get; set; }

        /// <summary>
        /// 未发货YL质检数量
        /// </summary>
        public decimal? QTY_QL_YL_UNSH { get; set; }

        /// <summary>
        /// 标准单价
        /// </summary>
        public decimal? UP_STD { get; set; }

        /// <summary>
        /// IFRS标准单价
        /// </summary>
        public decimal? UP_STD_IFRS { get; set; }

        /// <summary>
        /// 包装单位
        /// </summary>
        public string PAK_UNIT { get; set; }

        /// <summary>
        /// 包装例外标识
        /// </summary>
        public string PAK_EXC { get; set; }

        /// <summary>
        /// 净重标识
        /// </summary>
        public string PAK_NW_N { get; set; }

        /// <summary>
        /// 净重值
        /// </summary>
        public string PAK_NW { get; set; }

        /// <summary>
        /// 重量单位
        /// </summary>
        public string PAK_WEIGHT_UNIT { get; set; }

        /// <summary>
        /// 毛重标识
        /// </summary>
        public string PAK_GW_N { get; set; }

        /// <summary>
        /// 毛重值
        /// </summary>
        public string PAK_GW { get; set; }

        /// <summary>
        /// 包装尺寸
        /// </summary>
        public string PAK_MEAST { get; set; }

        /// <summary>
        /// 尺寸单位
        /// </summary>
        public string PAK_MEAST_UNIT { get; set; }

        /// <summary>
        /// CQ标志
        /// </summary>
        public string CQ_FLG { get; set; }

        /// <summary>
        /// ZZ编号
        /// </summary>
        public string ZZ_NO { get; set; }
         
        /// <summary>
        /// 子ZZ编号
        /// </summary>
        public string ZZ_NO_CHD { get; set; }

        /// <summary>
        /// 变更率基准
        /// </summary>
        public decimal? CHG_RTO_BAS { get; set; }

        /// <summary>
        /// 主行项序号
        /// </summary>
        public int? MAIN_ITM { get; set; }

        /// <summary>
        /// MLTS数量
        /// </summary>
        public decimal? QTY_MLTS { get; set; }

        /// <summary>
        /// 未发货MLTS数量
        /// </summary>
        public decimal? QTY_MLTS_UNSH { get; set; }

        /// <summary>
        /// QLTS数量
        /// </summary>
        public decimal? QTY_QLTS { get; set; }

        /// <summary>
        /// 未发货QLTS数量
        /// </summary>
        public decimal? QTY_QLTS_UNSH { get; set; }

        /// <summary>
        /// DMTS数量
        /// </summary>
        public decimal? QTY_DMTS { get; set; }

        /// <summary>
        /// 未发货DMTS数量
        /// </summary>
        public decimal? QTY_DMTS_UNSH { get; set; }
    }

}