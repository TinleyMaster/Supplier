using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
  public  class TF_POS
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }
        public string rownumbers { get; set; }
        /// <summary>
        /// 采购单主键
        /// </summary>
        public string OS_ID { get; set; }
        /// <summary>
        /// 采购日期
        /// </summary>
        public string OS_DD { get; set; }
        /// <summary>
        /// 确认日期
        /// </summary>
        public string AFFIRMDATE { get; set; }
        /// <summary>
        /// 送检单号
        /// </summary>
        public string TI_ID { get; set; }
        public string MO_NO { get; set; }
        public string MRP_NO { get; set; }
        /// <summary>
        /// 项次
        /// </summary>
        public string ITM { get; set; }
        /// <summary>
        /// 项次
        /// </summary>
        public string EST_ITM { get; set; }
        /// <summary>
        /// 项次
        /// </summary>
        public string EST_ITM1 { get; set; }
        public string REM1 { get; set; }
        /// <summary>
        /// 订单号(预送)
        /// </summary>
        public string OS_NO { get; set; }
        /// <summary>
        /// 入库单号
        /// </summary>
        public string TI_NO { get; set; }
        /// <summary>
        /// 检验单号
        /// </summary>
        public string TY_NO { get; set; }
        public string AlertMessage { get; set; }
        public string UPPrice { get; set; }
        public string simpleName { get; set; }
        public string hopeDate { get; set; }
        public string NAME_ENG { get; set; }
        public string WHE_ACC { get; set; }
        public string UP { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string PRD_NO { get; set; }
        /// <summary>
        /// 主供应商
        /// </summary>
        public string sup1 { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string NAME { get; set; }
        /// <summary>
        /// 厂商简称
        /// </summary>
        public string CUS { get; set; }
        /// <summary>
        /// 厂商代号
        /// </summary>
        public string CUS_NO { get; set; }
        /// <summary>
        /// 厂商简称
        /// </summary>
        public string SNM { get; set; }
        /// <summary>
        /// 实际(交付)日期
        /// </summary>
        public string EST_DD { get; set; }
        /// <summary>
        /// 派单日期
        /// </summary>
        public string START_TIME { get; set; }
        /// <summary>
        /// 副数量
        /// </summary>
        public string QTY1 { get; set; }
        /// <summary>
        /// 副单位
        /// </summary>
        public string UT1 { get; set; }
        /// <summary>
        /// 实收数量
        /// </summary>
        public string QTY_REDAY1 { get; set; }
        /// <summary>
        /// 送检区
        /// </summary>
        public string MAT_POSITION { get; set; }

        private string _spc;
        /// <summary>
        /// 规格
        /// </summary>
        public string SPC {
            get => _spc;
            set => _spc = RemoveHtmlSpecialCharacters(value);
        }
        /// <summary>
        /// 预交日期
        /// </summary>
        public string HOPE_DD { get; set; }
        /// <summary>
        /// 周转备注
        /// </summary>
        public string REM { get; set; }
        /// <summary>
        /// 检验处理-数量
        /// </summary>
        public string QTY_CHK { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string UT { get; set; }
        /// <summary>
        /// 副单位
        /// </summary>
        public string QTY { get; set; }
        /// <summary>
        /// 已送数量
        /// </summary>
        public string QTY_RK { get; set; }
        /// <summary>
        /// 抽检数量
        /// </summary>
        public string QTY_QC { get; set; }
        
        /// <summary>
        /// 合格数量
        /// </summary>
        public string QTY_OK { get; set; }
        /// <summary>
        /// 不合格数量
        /// </summary>
        public string QTY_LOST { get; set; }
        /// <summary>
        /// 未送数量
        /// </summary>
        public string SEND_QTY { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string CS_SH_NO { get; set; }
        /// <summary>
        /// 送货日期
        /// </summary>
        public string CS_SH_DD { get; set; }
        /// <summary>
        /// 收货日期
        /// </summary>
        public string TI_DD { get; set; }
        /// <summary>
        /// 实收订单号
        /// </summary>
        public string OS_NO1 { get; set; }
        /// <summary>
        /// 收货仓
        /// </summary>
        public string WH { get; set; }
        /// <summary>
        /// 货架号
        /// </summary>
        public string WARE { get; set; }
        /// <summary>
        /// 预送数量
        /// </summary>
        public string QTY_REDAY { get; set; }
        /// <summary>
        /// 箱数
        /// </summary>
        public string CARTON { get; set; }
        /// <summary>
        /// 厂商备注
        /// </summary>
        public string CS_REM { get; set; }
        /// <summary>
        /// 送货状态
        /// </summary>
        public string QTY_ID { get; set; }
        /// <summary>
        /// 超缴状态
        /// </summary>
        public string OUTSTRIP_QTY { get; set; }
        /// <summary>
        /// 采购单号
        /// </summary>
        public string BIL_NO { get; set; }

        public string QTY_RTN { get; set; }
        /// <summary>
        /// 雄义备注
        /// </summary>
        public string XY_REM { get; set; }
        /// <summary>
        /// 雄义审核
        /// </summary>
        public string TEST_ID { get; set; }
        /// <summary>
        /// 收货状态
        /// </summary>
        public string CHK_ID { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string PRD_NAME { get; set; }
        /// <summary>
        /// 验退数量
        /// </summary>
        public string BOX_QTY { get; set; }
        /// <summary>
        /// 对帐数量
        /// </summary>
        public string QTY_PAY { get; set; }
        /// <summary>
        /// 退货信息
        /// </summary>
        public string MESSAGES { get; set; }
        /// <summary>
        /// 对帐建议
        /// </summary>
        public string SUGGESTS { get; set; }
        /// <summary>
        /// 检验员
        /// </summary>
        public string CHK_MAN { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string CHE_ID { get; set; }
        /// <summary>
        /// 送检区
        /// </summary>
        public string CHK_AREA { get; set; }
        /// <summary>
        /// 检验员
        /// </summary>
        public string QC_MAN { get; set; }
        /// <summary>
        /// 优先级
        /// </summary>
        public string PRIORITY { get; set; }
        /// <summary>
        /// 单据日期
        /// </summary>
        public string TY_DD { get; set; }
        
        /// <summary>
        /// 不良原因
        /// </summary>
        public string DISQUA_DES { get; set; }

        /// <summary>
        /// 处理措施
        /// </summary>
        public string DIS_WAY { get; set; }
        /// <summary>
        /// 检验标志
        /// </summary>
        public string IS_QUA { get; set; }
        /// <summary>
        /// 打印标志
        /// </summary>
        public string PRT_ID { get; set; }
        /// <summary>
        /// 周转
        /// </summary>
        public string TUR_PACK { get; set; }
        /// <summary>
        /// 打印标记
        /// </summary>
        public string PRINT_TAG { get; set; }
        /// <summary>
        /// 打印标记
        /// </summary>
        public string PRINT_SIGN { get; set; }
        /// <summary>
        /// 退货单号
        /// </summary>
        public string BUILD_BIL { get; set; }
        /// <summary>
        /// 质检日期
        /// </summary>
        public string QC_DATE { get; set; }
        /// <summary>
        /// 主管、日期
        /// </summary>
        public string MAN_DATE { get; set; }
        /// <summary>
        /// 采购员
        /// </summary>
        public string CGNAME { get; set; }
        public string CHK_KND { get; set; }
        public string Status { get; set; }
        public string SUP1 { get; set; }
        public string TEMPNUM { get; set; }
        public string RESTNUM { get; set; }
        public string UNITTIME { get; set; }
        public string TOTALTIME { get; set; }
        public string NEED_DD { get; set; }
        public string NEW_ML_NO { get; set; }
        public string PLANQTY { get; set; }
        public string PLANTIME { get; set; }
        public string FINISHNUM { get; set; }
        public string QC_NO { get; set; }
        public string DEP { get; set; }
        public string TW_NO { get; set; }
        public string CUS_OS_NO { get; set; }
        public string TW_ML4 { get; set; }
        public string REMAIN_QTY { get; set; }
        // 过滤HTML特殊字符的辅助方法
        private string RemoveHtmlSpecialCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // 定义需要替换的HTML特殊字符映射
            var htmlSpecialChars = new Dictionary<string, string>
            {
                { "<", "" },
                { ">", "" },
                { "&", "" },
                { "\"", "" },
                { "'", "" }
            };

            // 替换特殊字符
            string result = input;
            foreach (var item in htmlSpecialChars)
            {
                result = result.Replace(item.Key, item.Value);
            }

            return result;
        }

    }
}
