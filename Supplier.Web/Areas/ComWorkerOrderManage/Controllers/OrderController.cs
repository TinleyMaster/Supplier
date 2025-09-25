using Newtonsoft.Json;
using Supplier.Application.ComWorkerOrderManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.ComWorkerOrderManage.Controllers
{
    [HandlerLogin]
    public class OrderController : ControllerBase
    {
        
        // GET: /ComWorkerOrderManage/Order/
        ComWorkerApp workerApp = new ComWorkerApp();

        #region 订单查询

        [HttpGet]
        public ActionResult OrderIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetComWorkerOrderList(Pagination pagination, string status, int ddlState,string startDate,string endDate,string condition)
        {
            var table = workerApp.GetComWorkerOrderList(OperatorProvider.Provider.GetCurrent().UserCode);
            var query = " 1=1 ";
            switch(ddlState)
            {
                case 0:
                    query += " AND MRP_NO LIKE '%"+ condition +"%'";
                    break;
                case 1:
                    query += " AND TW_NO LIKE '%" + condition + "%'";
                    break;
                case 2:
                    query += " AND REM LIKE '%" + condition + "%'";
                    break;
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND CLOSE_ID = '" + status + "'";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                query += " AND ML_DD >= '" + startDate + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                query += " AND ML_DD <= '" + endDate + "'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            var list = Supplier.Code.Model.ModelConvertHelper<ComWorkerOrder>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
            pagination.records = table.Rows.Count;
            var data = new
            {
                rows = list,
                total = pagination.total,
                page = pagination.page,
                records = pagination.records
            };
            return Content(data.ToJson());
        }

        [HttpGet]
        public ActionResult ExportComWorkerOrderExcel(Pagination pagination,string status, int ddlState, string startDate, string endDate, string condition)
        {
            try
            {
                var table = workerApp.GetComWorkerOrderList(OperatorProvider.Provider.GetCurrent().UserCode);
                var query = " 1=1 ";
                switch (ddlState)
                {
                    case 0:
                        query += " AND MRP_NO LIKE '%" + condition + "%'";
                        break;
                    case 1:
                        query += " AND TW_NO LIKE '%" + condition + "%'";
                        break;
                    case 2:
                        query += " AND REM LIKE '%" + condition + "%'";
                        break;
                }

                if (!string.IsNullOrEmpty(status))
                {
                    query += " AND CLOSE_ID = '" + status + "'";
                }
                
                if (!string.IsNullOrEmpty(startDate))
                {
                    query += " AND ML_DD >= '" + startDate + "'";
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    query += " AND ML_DD <= '" + endDate + "'";
                }
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 删除列 修改列
                table.Columns["ML_DD"].ColumnName = "提单日期";
                table.Columns["TW_NO"].ColumnName = "委外单号";
                table.Columns["CUS_NO"].ColumnName = "厂商编号";
                table.Columns["SNM"].ColumnName = "厂商简称";
                table.Columns["MRP_NO"].ColumnName = "成品编码";
                table.Columns["NAME"].ColumnName = "品名";
                table.Columns["REM"].ColumnName = "加工内容";
                table.Columns["WH"].ColumnName = "收货仓";
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["QTY_ML"].ColumnName = "已领量";
                table.Columns["QTY_RTN"].ColumnName = "已交量";
                table.Columns["QTY_RK"].ColumnName = "在检量";
                table.Columns["UP"].ColumnName = "单价";
                table.Columns["AMT"].ColumnName = "总价";
                table.Columns["BOS_NM"].ColumnName = "采购员";
                table.Columns["CLOSE_ID"].ColumnName = "状态";
                #endregion

                table.Columns.Remove("TW_DD");

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";

                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
            }

            return null;
        }

        #endregion

        #region 收料确认

        [HttpGet]
        public ActionResult GoodsReceiptIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetGoodsReceiptList(Pagination pagination, int ddlState, string startDate, string endDate, string condition, string status)
        {
            var table = workerApp.GetGoodsReceiptList(OperatorProvider.Provider.GetCurrent().UserCode);
            var query = " 1=1 ";
            if(!string.IsNullOrEmpty(condition))
            {
                 switch (ddlState)
                 {
                     case 0:
                         query += " AND PRD_NO = '" + condition + "'";
                         break;
                     case 1:
                         query += " AND ML_NO = '" + condition + "'";
                         break;
                     case 2:
                         query += " AND TZ_NO = '" + condition + "'";
                         break;
                 }
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                query += " AND ML_DD >= '" + startDate + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                query += " AND ML_DD <= '" + endDate + "'";
            }

            if (!string.IsNullOrEmpty(status))
            {
                query += status == "Y" ? " AND CUS_NO_ML = 'Y'" : " AND CUS_NO_ML IS NULL";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            var list = Supplier.Code.Model.ModelConvertHelper<ComWorkerOrder>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
            pagination.records = table.Rows.Count;
            var data = new
            {
                rows = list,
                total = pagination.total,
                page = pagination.page,
                records = pagination.records
            };
            return Content(data.ToJson());
        }

        /// <summary>
        /// 领料确认
        /// </summary>
        /// <param name="keyValue"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateGoodsReceipt(string AllData)
        {
            int tag = 0;
            List<ComWorkerOrder> list = JsonConvert.DeserializeObject<List<ComWorkerOrder>>(AllData);
            foreach (var item in list)
            {
                tag += workerApp.UpdateGoodsReceipt(item.ML_NO, item.ITM);
            }
            if (tag >= 0)
            {
                return Success("共 " + tag + " 行数据确认成功！");
            }
            return Error("操作失败！");
        }
        #endregion

        #region 退料申请
        [HttpGet]
        public ActionResult ReturnGoodsApplyIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AddReturnGoodsApplyForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetReturnGoodsApplyList(Pagination pagination,int ddlState,string startDate,string endDate,string condition,string status)
        {
            var table = workerApp.GetReturnGoodsApplyList(OperatorProvider.Provider.GetCurrent().UserCode);
            var query = "1=1";
            if(!string.IsNullOrEmpty(condition))
            {
                switch (ddlState)
                {
                    case 1:
                        query += " AND TW_NO='" + condition + "'";
                        break;
                    case 2:
                        query += " AND REM LIKE '%" + condition + "%'";
                        break;
                    default:
                        query += " AND PRD_NO='" + condition + "'";
                        break;
                }
            }
            
            if(!string.IsNullOrEmpty(startDate))
            {
                query += " AND TW_DD >='"+startDate+"'";
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                query += " AND TW_DD <= '" + endDate + "'";
            }

            if (!string.IsNullOrEmpty(status))
            {
                query += status == "Y" ? " AND CUS_NO_ML = 'Y'" : " AND CUS_NO_ML != 'Y'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            var list = Supplier.Code.Model.ModelConvertHelper<ComWorkerOrder>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
            pagination.records = table.Rows.Count;
            var data = new
            {
                rows = list,
                total = pagination.total,
                page = pagination.page,
                records = pagination.records
            };
            return Content(data.ToJson());
        }


        [HttpPost]
        public ActionResult InsertReturnGoodsApply(string CS_SH_DD, string CUS_NO, string TW_NO, string PRE_ITM, string QTY_KT)
        {

            var MMdd = Convert.ToDateTime(CS_SH_DD).ToString("yyMMdd");
            var CS_SH_NO = CUS_NO + MMdd + "01";//送货单号
            var table = workerApp.WhetherExistNo(CUS_NO, CS_SH_DD);//是否存在采购单号
            var tag = 0;
            if (table.Rows.Count > 0)
            {
                object printSign = table.Rows[0][1];
                object sendGoodsNo = table.Rows[0][0];
                if (Object.Equals(sendGoodsNo, DBNull.Value) || Object.Equals(sendGoodsNo, null))//不存在送货单号
                {
                    tag += workerApp.InsertReturnGoodsApply(CS_SH_DD,CS_SH_NO,TW_NO,PRE_ITM,QTY_KT,CUS_NO);
                }
                else
                {
                    string newCS_SH_NO = CUS_NO + MMdd + workerApp.GetSD(CUS_NO,table);//新的退货单号
                    if (printSign.ToString().Equals("Y"))
                    {
                        tag += workerApp.InsertReturnGoodsApply(CS_SH_DD, newCS_SH_NO, TW_NO, PRE_ITM, QTY_KT, CUS_NO);
                    }
                    else
                    {
                        int total = workerApp.WhetherUpperOrEqualZero(sendGoodsNo.ToString());//统计送货单号的数量  
                        if (total < 10)
                        {
                            tag += workerApp.InsertReturnGoodsApply(CS_SH_DD, CS_SH_NO, TW_NO, PRE_ITM, QTY_KT, CUS_NO);
                        }
                        else
                        {
                            tag += workerApp.InsertReturnGoodsApply(CS_SH_DD, newCS_SH_NO, TW_NO, PRE_ITM, QTY_KT, CUS_NO);
                        }
                    }

                }
            }
            else
            {
                tag += workerApp.InsertReturnGoodsApply(CS_SH_DD, CS_SH_NO, TW_NO, PRE_ITM, QTY_KT, CUS_NO);
            }
            if (tag >= 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        #endregion

        #region 单据打印

        [HttpGet]
        public ActionResult BillPrintIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Print(string keyValue)
        {
            List<Print> pList = new List<Print>();
            var table = workerApp.GetPrintTable(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<Print>.ConvertToModel(table).ToList();
            pList = (from l in list
                     group l by new { l.CS_SH_NO, l.NAME, l.CS_SH_DD } into g
                     select new Print
                     {
                         CS_SH_DD = g.Key.CS_SH_DD,
                         NAME = g.Key.NAME,
                         CS_SH_NO = g.Key.CS_SH_NO
                     }).ToList();
            foreach (var item in pList)
            {
                workerApp.PrintSign(OperatorProvider.Provider.GetCurrent().UserCode, item.CS_SH_NO);//修改打印标记
                item.printItems = (from l in list
                                   where l.CS_SH_NO == item.CS_SH_NO
                                   select new PrintItem
                                   {
                                       CS_REM = l.SPC,
                                       OS_NO = l.OS_NO,
                                       PRD_NAME = l.PRD_NAME,
                                       PRD_NO = l.PRD_NO,
                                       QTY_REDAY = l.QTY_REDAY,
                                       UT = l.UT,
                                       WH = l.WH
                                   }).ToList();
            }
            return View(pList);
        }

        [HttpGet]
        public ActionResult GetPrintTableHeader(Pagination pagination,string startDate,string endDate,string state)
        {
            
            DataTable table = workerApp.PrintTableHeader(startDate, endDate, state);
            if (!string.IsNullOrEmpty(OperatorProvider.Provider.GetCurrent().RoleId))
            {
                var query = "CUS_NO='" + OperatorProvider.Provider.GetCurrent().UserCode + "'";
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            }
            var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
            pagination.records = table.Rows.Count;
            var data = new
            {
                rows = list,
                total = pagination.total,
                page = pagination.page,
                records = pagination.records
            };
            return Content(data.ToJson());
        }

        [HttpGet]
        public ActionResult GetPrintTableBody(string keyValue)
        {
            var table = workerApp.GetPrintTable(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<Print>.ConvertToModel(table).ToList();
            var Items = (from l in list
                         where l.CS_SH_NO == keyValue
                         select new PrintItem
                         {
                             CS_REM = l.SPC,
                             OS_NO = l.OS_NO,
                             PRD_NAME = l.PRD_NAME,
                             PRD_NO = l.PRD_NO,
                             QTY_REDAY = l.QTY_REDAY,
                             WH = l.WH,
                             UT = l.UT
                         }).ToList();
            return Content(Items.ToJson());
        }

        #endregion
    }
}
