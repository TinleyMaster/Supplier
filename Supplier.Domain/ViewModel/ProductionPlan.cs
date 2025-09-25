using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class ProductionPlan
    {
        #region 生产计划配置
        public string ID { get; set; }
        public string OS_DD { get; set; }
        public string SNM { get; set; }
        public string OS_NO { get; set; }
        public string PRI_NO { get; set; }
        public string CUS_OS_NO { get; set; }
        public string BOM_NO { get; set; }
        public string PRD_NO { get; set; }
        public string SO_QTY { get; set; }
        public string PLAN_DD { get; set; }
        public string OK_DD { get; set; }
        public string BILL_PRI { get; set; }
        public string FIRST_ID { get; set; }
        public string status { get; set; }
        public string NAME_ENG { get; set; }
        public string AIROF { get; set; }
        public string CLS_MP_ID { get; set; }
        public string SQTY { get; set; }
        #endregion
        #region 生产计划查询
        public string jh_no         { get; set; }
        public string cus_os_no     { get; set; }
        public string bom_no        { get; set; }
        public string itm           { get; set; }
        public string prd_no        { get; set; }
        public string prd_name      { get; set; }
        public string name_eng      { get; set; }
        public string snm           { get; set; }
        public string qty           { get; set; }
        public string los_rto       { get; set; }
        public string ut            { get; set; }
        public string need_qty      { get; set; }
        public string sqty          { get; set; }
        public string prd_no_chg     { get; set;}
        public string plan_dd       { get; set; }
        public string end_dd        { get; set; }
        public string need_days     { get; set; }
        public string need_dd       { get; set; }
        public string news_id       { get; set; }
        public string mo_no { get; set; }
        public string pro_qty { get; set; }
        public string qty_ml { get; set; }
        public string qty_fin { get; set;}
        public string qty_rk { get; set; }
        public string est_dd { get; set; }
        public string name   { get; set; }
        public string new_ml_no { get; set; }
        public string cg_name { get; set; }
        #endregion
        #region 采购欠料表
        public string SPC { get; set; }
        public string NEED_QTY { get; set; }
        public string NEED_DATE { get; set; }
        public string MO_NO { get; set; }
        public string ITM { get; set; }
        public string QTY { get; set; }
        public string SO_CLASS { get; set; }
        public string QTY_PS { get; set; }
        public string QTY_RK { get; set; }
        public string EST_DD { get; set; }
        public string NAME { get; set; }
        #endregion
        #region 采购回货周计划
        public string YEARS { get; set; }
        public string WEEKS { get; set; }
        public string CS_NAME { get; set; }
        public string QTY_ON_WAY { get; set; }
        public string NEED_SQTY { get; set; }
        #endregion
        #region 托工欠料表
        public string PRD_NAME { get; set; }
        public string S_QTY { get; set; }
        public string QTY_RTN { get; set; }
        public string CF_ID { get; set; }
        public string TW_ML4 { get; set; }
        public string CUS_NO { get; set; }
        #endregion
        #region 车间任务明细
        public string DEP { get; set; }
        public string NEWS_ID { get; set; }
        public string TW_ID { get; set; }
        public string SUF { get; set; }
        public string CUS_NAME { get; set; }
        public string QTY_FIN { get; set; }
        public string NEW_ML_NO { get; set; }

        #endregion
        #region 数据统计
        public string C_DATES { get; set; }
        public string TOTAL { get; set; }
        public string TERMS { get; set; }
        #endregion
        #region 生产部时间计划配置
        public string BILLNO { get; set; }
        public string PRODUCTDATE { get; set; }
        public string HUMAN { get; set; }
        public string WORKTIME { get; set; }
        #endregion
        #region 车间计划配置
        public string MRP_NO     { get; set; }
        public string PLANNUM    { get; set; }
        public string RESTNUM    { get; set; }
        public string UNITTIME   { get; set; }
        public string TOTALTIME  { get; set; }
        public string NEED_DD    { get; set; }
        public string PLANQTY    { get; set; }
        public string PLANTIME   { get; set; }
        public string FINISHNUM  { get; set; }
        public string REMARK     { get; set; }
        public string ACTUALLYMan { get; set; }
        public string MF_MO_REM  { get; set; }
        public string COUNT1     { get; set; }
        public string LONG       { get; set; }
        public string WIDTH      { get; set; }
        public string HIGH       { get; set; }
        #endregion
        #region 生产日报表
        public string PRODUCEDATE     { get; set; }
        public string GROUPNO         { get; set; }
        public string MONO            { get; set; }
        public string ACTUALLYNUM     { get; set; }
        public string ACTTIME         { get; set; }
        public string PRO_RTO         { get; set; }
        public string ACTUALLYMAN     { get; set; }
        public string UNUSUALSTOPTIME { get; set; }
        public string UNUSUALSTOPREASON{ get; set; }
        #endregion
        #region 产品入库单打印
        public string REGOODNO { get; set; }
        public string PRINTTAG { get; set; }
        public string PCSNUM { get; set; }
        public string GROWEI { get; set; }
        public string NETWEI { get; set; }
        public string UT { get; set; }
        public string REM { get; set; }
        public string SGENO { get; set; }
        public string FHNO { get; set; }
        #endregion
        public string TLPPRINTTAG { get; set; }
        public string PONO { get; set; }
        public List<ProductionPlan> PrintItems { get; set; }
    }

}        