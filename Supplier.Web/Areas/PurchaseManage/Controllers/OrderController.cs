using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using Supplier.Application.PurchaseManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;

namespace Supplier.Web.Areas.PurchaseManage.Controllers
{
    [HandlerLogin]
    public class OrderController : ControllerBase
    {
        OrderApp orderApp = new OrderApp();


        #region 订单确认

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult OrderConfirmIndex()
        {
            return View();
        }


        /// <summary>
        /// 订单确认列表
        /// </summary>
        /// <param name="ddlState"></param>
        /// <param name="txtStartDate"></param>
        /// <param name="txtEndDate"></param>
        /// <param name="txtJiaoStart"></param>
        /// <param name="txtJiaoEnd"></param>
        /// <param name="txtOSDD"></param>
        /// <param name="txtPRDNO"></param>
        /// <returns></returns>
        public ActionResult GetOrderComfirmList(int? ddlState, string txtStartDate = "", string txtEndDate = "",
            string txtJiaoStart = "", string txtJiaoEnd = "", string txtOSDD = "", string txtPRDNO = "",string txtWare="")
        {
            var userCode = OperatorProvider.Provider.GetCurrent().UserCode;
            DataTable table = null;
            if (ddlState == null)//默认情况的查询
            {
                ddlState = 0;
            }
            switch (ddlState)
            {
                case 0:
                    table = orderApp.GetNoAffirmData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 1:
                    table = orderApp.GetAlreadyAffirmData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 2:
                    table = orderApp.ExecuteStateData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 3:
                    table = orderApp.NotCloseACase(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 4:
                    table = orderApp.AlreadyCloseACase(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
            }
            if(!string.IsNullOrEmpty(txtWare))
            {
                var query = " WARE LIKE '%" + txtWare + "%'";
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            }
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }


        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="AllData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Confirm(string AllData)
        {
            int tag = 0;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(System.Web.HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                tag = orderApp.OrdersAffirm(OperatorProvider.Provider.GetCurrent().UserCode, item.OS_NO, item.ITM);
            }
            if (tag >= 0)
            {
                return Success("共 " + tag + " 行数据确认成功！");
            }
            return Error("操作失败！");
        }

        /// <summary>
        /// 提交厂商意见
        /// </summary>
        /// <param name="OS_NO"></param>
        /// <param name="ITM"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult EditSuggest(string OS_NO, string ITM, string Suggest)
        {
            try
            {
                var tag = 0;
                string oldSuggest = string.Empty;
                oldSuggest = orderApp.GetSuggestion(OS_NO, ITM);
                if (!string.IsNullOrEmpty(oldSuggest))
                {
                    Suggest = (oldSuggest + "|" + Suggest).Length > 100 ? Suggest.Substring(0, 100) : oldSuggest + "|" + Suggest;

                }
                tag = orderApp.UpdateSuggestion(Suggest, OS_NO, ITM);
                if (tag >= 0)
                {
                    return Success("操作成功！");
                }
                return Error("操作失败！");
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        [HttpGet]
        public ActionResult ExportOrder(string keyValue, int? ddlState, string txtStartDate, string txtEndDate, string txtJiaoStart, string txtJiaoEnd, string txtOSDD, string txtPRDNO)
         {
            var userCode = OperatorProvider.Provider.GetCurrent().UserCode;
            DataTable table = null;
            ddlState = ddlState == null ? 0 : ddlState;
            switch (ddlState)
            {
                case 0:
                    table = orderApp.GetNoAffirmData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 1:
                    table = orderApp.GetAlreadyAffirmData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 2:
                    table = orderApp.ExecuteStateData(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 3:
                    table = orderApp.NotCloseACase(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;
                case 4:
                    table = orderApp.AlreadyCloseACase(userCode, txtStartDate, txtEndDate, txtJiaoStart, txtJiaoEnd, txtOSDD.Trim().Replace("'", ""), txtPRDNO.Trim().Replace("'", ""));
                    break;

            }
            table.Columns.Add("状态").SetOrdinal(14);
            for (int i = 0; i < table.Rows.Count; i++)
            {
                table.Rows[i]["QTY"] = Math.Round(double.Parse(table.Rows[i]["QTY"].ToString()),0);
                switch (ddlState)
                {
                    case  0:
                    table.Rows[i]["状态"] = "未确认";
                        break;
                    case 1:
                        table.Rows[i]["状态"] = "已确认";
                        break;
                    case 2:
                        table.Rows[i]["状态"] = "执行中";
                        break;
                    case 3:
                        table.Rows[i]["状态"] = "未结案";
                        break;
                    case 4:
                        table.Rows[i]["状态"] = "已结案";
                        break;
                }
            }

            #region 列名处理
            table.Columns["OS_DD"].ColumnName = "单据日期";
            table.Columns["OS_NO"].ColumnName = "采购单号";
            table.Columns["PRD_NO"].ColumnName = "物料编码";
            table.Columns["PRD_NAME"].ColumnName = "物料名称";
            table.Columns["NAME_ENG"].ColumnName = "型号";
            table.Columns["SPC"].ColumnName = "规格";
            table.Columns["QTY"].ColumnName = "采购数量";
            table.Columns["UT"].ColumnName = "单位";
            table.Columns["TOTALWEIGHT"].ColumnName = "铝材重量（KG）";
            table.Columns["UP"].ColumnName = "单价";
            table.Columns["AMT"].ColumnName = "金额";
            table.Columns["EST_DD"].ColumnName = "交期";
            table.Columns["WH"].ColumnName = "收货仓";
            table.Columns["REM"].ColumnName = "备注";
            table.Columns["AFFIRMDATE"].ColumnName = "厂商接单日期";
            table.Columns["OrdersRem"].ColumnName = "订单备注";
            table.Columns["snm"].ColumnName = "表面颜色";
            table.Columns["suggest"].ColumnName = "厂商反馈信息";

            if (ddlState != 1)
            {
                if (table.Columns["AFFIRMDATE"] != null)
                {
                    table.Columns["AFFIRMDATE"].ColumnName = "厂商接单日期";
                }
                if (table.Columns["REM"] != null)
                {
                    table.Columns["REM"].ColumnName = "备注";
                }
                if (table.Columns["YiSongNo"] != null)
                {
                    table.Columns["YiSongNo"].ColumnName = "已送数量";
                }
                if (table.Columns["YiJieNo"] != null)
                {
                    table.Columns["YiJieNo"].ColumnName = "已接数量";
                }
                if (table.Columns["PanTuiNo"] != null)
                {
                    table.Columns["PanTuiNo"].ColumnName = "判退数量";
                }
                if (table.Columns["WeiSongNo"] != null)
                {
                    table.Columns["WeiSongNo"].ColumnName = "未送数量";
                }
                if (table.Columns["ZaiJianNo"] != null)
                {
                    table.Columns["ZaiJianNo"].ColumnName = "在检数量";
                }
                if (table.Columns["EQTY"] != null)
                {
                    table.Columns["EQTY"].ColumnName = "早交数量";
                }
                if (table.Columns["MNDATE"] != null)
                {
                    table.Columns["MNDATE"].ColumnName = "最大早交天数";
                }
                if (table.Columns["LQTY"] != null)
                {
                    table.Columns["LQTY"].ColumnName = "迟交数量";
                }
                if (table.Columns["MXDATE"] != null)
                {
                    table.Columns["MXDATE"].ColumnName = "最大迟交天数";
                }
                if (table.Columns["yield"] != null)
                {
                    table.Columns["yield"].ColumnName = "合格率";
                }
            }
            else {
                if (table.Columns["YiSongNo"] != null)
                {
                    table.Columns.Remove("YiSongNo");
                }
                if (table.Columns["YiJieNo"] != null)
                {
                    table.Columns.Remove("YiJieNo");
                }
                if (table.Columns["PanTuiNo"] != null)
                {
                    table.Columns.Remove("PanTuiNo");
                }
                if (table.Columns["WeiSongNo"] != null)
                {
                    table.Columns.Remove("WeiSongNo");
                }
                if (table.Columns["ZaiJianNo"] != null)
                {
                    table.Columns.Remove("ZaiJianNo");
                }
                if (table.Columns["EQTY"] != null)
                {
                    table.Columns.Remove("EQTY");
                }
                if (table.Columns["MNDATE"] != null)
                {
                    table.Columns.Remove("MNDATE");
                }
                if (table.Columns["LQTY"] != null)
                {
                    table.Columns.Remove("LQTY");
                }
                if (table.Columns["MXDATE"] != null)
                {
                    table.Columns.Remove("MXDATE");
                }
                if (table.Columns["yield"] != null)
                {
                    table.Columns.Remove("yield");
                }
            }
            
            if (table.Columns["est_itm"] != null)
            {
                table.Columns.Remove("est_itm");; 
            }
            if (table.Columns["SCM_DD"] != null)
            {
                table.Columns.Remove("SCM_DD");
            }
            if (table.Columns["DIS_CNT"] != null)
            {
                table.Columns.Remove("DIS_CNT");
            }
            if (table.Columns["ITM"] != null)
            {
                table.Columns.Remove("ITM");
            }
            if (table.Columns["QTY1"] != null)
            {
                table.Columns.Remove("QTY1");
            }
            if (table.Columns["WARE"] != null)
            {
                table.Columns.Remove("WARE");
            }
            #endregion
            string path = HttpContext.Server.MapPath("/Excel/");

            string fileName = "";

            if (!string.IsNullOrEmpty(keyValue))
            {
                fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + keyValue;
            }
            else
            {
                fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
            }

            string savePath = path + fileName;

            new NPOIExcel().ExportPurchase(table, fileName, savePath);

            return Content(savePath);
        }


        #endregion

        #region 订单反确认

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult RegretConfirmIndex()
        {
            return View();
        }

        /// <summary>
        /// 反确认列表
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRegretConfirmList()
        {
            var UserCode = OperatorProvider.Provider.GetCurrent().UserCode;
            DataTable table = orderApp.RegretOrderInfo(UserCode);
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }

        /// <summary>
        /// 订单反确认
        /// </summary>
        /// <param name="AllData"></param>
        /// <returns></returns>
        /// +
        public ActionResult RegretConfirm(string AllData)
        {
            int tag = 0;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            foreach (var item in list)
            {
                tag = orderApp.RegretOrder(item.OS_NO, item.ITM);
            }
            if (tag >= 0)
            {
                return Success("共 " + tag + " 行数据已确认！");
            }
            return Error("操作失败！");
        }

        #endregion
        
        #region 订单变更信息页
        [HttpGet]
        public ActionResult BuyInfoChangeIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetBuyInfoChangeList(string startDate,string endDate)
        {
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            DataTable table = null;
            if(role!=null)
            {
                if(role.F_FullName.Equals("采购"))
                {
                    table = orderApp.OrderChangeTodayDetails(userId, startDate, endDate);
                }else if (role.F_FullName.Equals("供应商"))
                {
                    table = orderApp.OrderChangeDetails(userId, startDate, endDate);
                }
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetBuyInfoEndList(string startDate, string endDate)
        {
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            DataTable table = null;
            if (role != null)
            {
                if (role.F_FullName.Equals("采购"))
                {
                    table = orderApp.OrderTerminationTodayDetails(userId, startDate, endDate);
                }
                else if (role.F_FullName.Equals("供应商"))
                {
                    table = orderApp.OrderTerminationDetails(userId, startDate, endDate);
                }
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        #endregion

        #region 退货详细信息表
        [HttpGet]
        public ActionResult ReturnGoodsIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetCheckReturnList(string startDate, string endDate)
        {
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            DataTable table = null;
            if (role != null)
            {
                if (role.F_FullName.Equals("采购"))
                {
                    table = orderApp.AcceptanceReturnedTodayDetails(userId, startDate, endDate);
                }
                else if (role.F_FullName.Equals("供应商"))
                {
                    table = orderApp.AcceptanceReturnedDetails(userId, startDate, endDate);
                }
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetStockReturnList(string startDate, string endDate)
        {
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            DataTable table = null;
            if (role != null)
            {
                if (role.F_FullName.Equals("采购"))
                {
                    table = orderApp.OutwardReturnedTodayDetails(userId, startDate, endDate);
                }
                else if (role.F_FullName.Equals("供应商"))
                {
                    table = orderApp.OutwardReturnedDetails(userId, startDate, endDate);
                }
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        #endregion

        #region 今天需送货明细表
        [HttpGet]
        public ActionResult GoodsInfoCountIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetGoodsOfCountList()
        {
            var table = orderApp.DeliveryInfoDetail(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult ExportExcel(string keyValue)
        {
            try
            {
                var table = orderApp.DeliveryInfoDetail(OperatorProvider.Provider.GetCurrent().UserCode);
                #region 修改列名 删除列
                table.Columns["os_dd"].ColumnName="单据日期";
                table.Columns["cus_no"].ColumnName="厂商代号";
                table.Columns["os_no"].ColumnName="采购单号";
                table.Columns["prd_no"].ColumnName="物料编码";
                table.Columns["prd_name"].ColumnName="物料名称";
                table.Columns["name_eng"].ColumnName="型号";
                table.Columns["spc"].ColumnName="规格";
                table.Columns["qty"].ColumnName="采购数量";
                table.Columns["ut"].ColumnName="单位";
                table.Columns["est_dd"].ColumnName="交期";
                table.Columns["wh"].ColumnName="收货仓";
                table.Columns["rem"].ColumnName="备注";
                table.Columns["YiSongQty"].ColumnName="已送数量" ;
                table.Columns["ZaiJianQty"].ColumnName="在检数量";
                table.Columns["YiJieShouQty"].ColumnName = "已接收数量";
                table.Columns["PanTuiQty"].ColumnName="判退数量";
                table.Columns["WeiSongQty"].ColumnName="未送数量";
                table.Columns["IsLater"].ColumnName="是否货迟";
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);

                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 当前厂商未确认明细表
        [HttpGet]
        public ActionResult NotAffirmIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetNotAffirmList()
        {
            var table = orderApp.NotAffirmDetails(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 当前需处理单价
        [HttpGet]
        public ActionResult NowPriceDetailsIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetNowPriceDetailList()
        {
            var table = orderApp.CurrentPriceDetails(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 未来5天需要交货明细表
        [HttpGet]
        public ActionResult NextFiveDaysIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetNextFiveDaysList()
        {
            var table = orderApp.NextFiveDaysDetails(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult ExportFiveDaysExcel(string keyValue)
        {
            try
            {
                var table = orderApp.NextFiveDaysDetails(OperatorProvider.Provider.GetCurrent().UserCode);
                #region 修改列名 删除列
                table.Columns["OS_DD"].ColumnName = "单据日期";
                table.Columns["SNM"].ColumnName = "厂商简称";
                table.Columns["OS_NO"].ColumnName = "采购单号" ;
                table.Columns["PRD_NO"].ColumnName = "物料编码" ;
                table.Columns["PRD_NAME"].ColumnName = "物料名称" ;
                table.Columns["NAME_ENG"].ColumnName = "型号";
                table.Columns["SPC"].ColumnName = "规格" ;
                table.Columns["QTY"].ColumnName = "采购数量" ;
                table.Columns["UT"].ColumnName = "单位" ;
                table.Columns["EST_DD"].ColumnName = "交期";
                table.Columns["hopeDate"].ColumnName = "期望交期" ;
                table.Columns["YiSongNo"].ColumnName = "已送数量";
                table.Columns["ZaiJianNo"].ColumnName = "在检数量";
                table.Columns["YiJieNo"].ColumnName = "已接数量" ;
                table.Columns["PanTuiNo"].ColumnName = "判退数量";
                table.Columns["WeiSongNo"].ColumnName = "未送数量";
                table.Columns["UP"].ColumnName = "单价" ;
                table.Columns["WH"].ColumnName = "收货仓" ;
                table.Columns["BIL_NO"].ColumnName = "分析单号" ;
                table.Columns["isout"].ColumnName = "外发否";
                table.Columns["isAffirm"].ColumnName = "确认否";
                table.Columns["SUGGEST"].ColumnName = "厂商反馈信息";
                                                    
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);

                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 期望交期已过期未结案明细表
        [HttpGet]
        public ActionResult HopeDateIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetHopeDateList()
        {
            var table = orderApp.DeliveryNotCase(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult ExportHopeDateExcel(string keyValue)
        {
            try
            {
                var table = orderApp.DeliveryNotCase(OperatorProvider.Provider.GetCurrent().UserCode);
                #region 修改列名 删除列
                table.Columns["OS_DD"].ColumnName = "单据日期";
                table.Columns["SNM"].ColumnName = "厂商简称" ;
                table.Columns["OS_NO"].ColumnName = "采购单号" ;
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["NAME_ENG"].ColumnName = "型号";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["QTY"].ColumnName = "采购数量" ;
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["EST_DD"].ColumnName = "交期";
                table.Columns["hopeDate"].ColumnName = "期望交期";
                table.Columns["YiSongNo"].ColumnName = "已送数量";
                table.Columns["ZaiJianNo"].ColumnName = "在检数量";
                table.Columns["YiJieNo"].ColumnName = "已接数量" ;
                table.Columns["PanTuiNo"].ColumnName = "判退数量";
                table.Columns["WeiSongNo"].ColumnName = "未送数量";
                table.Columns["UP"].ColumnName = "单价" ;
                table.Columns["WH"].ColumnName = "收货仓";
                table.Columns["BIL_NO"].ColumnName = "分析单号";
                table.Columns["isout"].ColumnName = "外发否";
                table.Columns["isAffirm"].ColumnName = "确认否";
                table.Columns["SUGGEST"].ColumnName = "厂商反馈信息";

                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);

                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 已超48小时未转单进货检验单明细表
        [HttpGet]
        public ActionResult Pass48HoursIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPass48HoursList()
        {
            var table = orderApp.Pass48HoursDetails(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult ExportPass48HoursExcel(string keyValue)
        {
            try
            {
                var table = orderApp.Pass48HoursDetails(OperatorProvider.Provider.GetCurrent().UserCode);
                #region 修改列名 删除列
                table.Columns["TY_DD"].ColumnName = "单据日期";
                table.Columns["TY_NO"].ColumnName = "检验单号";
                table.Columns["BIL_NO"].ColumnName = "来源单号";
                table.Columns["SNM"].ColumnName = "厂商简称";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["NAME_ENG"].ColumnName = "型号";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["QTY_CHK"].ColumnName = "验货数量";
                table.Columns["QTY_OK_RTN"].ColumnName = "已转合格量";
                table.Columns["MM_NO"].ColumnName = "合格转单据";
                table.Columns["QTY_LOST_RTN"].ColumnName = "已转不合格量";
                table.Columns["BUILD_BIL"].ColumnName = "不合格转单据";
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);

                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 已交数量超过95%的未结案订单明细表
        [HttpGet]
        public ActionResult Pass95NotCaseIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPass95NotCaseList()
        {
            var table = orderApp.Pass95NotCaseDetails(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult ExportPass95NotCaseExcel(string keyValue)
        {
            try
            {
                var table = orderApp.Pass95NotCaseDetails(OperatorProvider.Provider.GetCurrent().UserCode);

                #region 修改列名 删除列
                table.Columns["os_dd"].ColumnName = "单据日期";
                table.Columns["os_no"].ColumnName = "采购单号";
                table.Columns["snm"].ColumnName = "厂商简称";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格" ;
                table.Columns["QTY"].ColumnName = "采购数量";
                table.Columns["YiJieNo"].ColumnName = "已交数量";
                table.Columns["UT"].ColumnName = "单位" ;
                table.Columns["EST_DD"].ColumnName = "交期";
                table.Columns["WH"].ColumnName = "收货仓";
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);
                
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion
        

    }
}
