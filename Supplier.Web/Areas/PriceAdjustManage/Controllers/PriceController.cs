using Newtonsoft.Json;
using Supplier.Application.PriceAdjustManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.PriceAdjustManage.Controllers
{
    [HandlerLogin]
    public class PriceController : ControllerBase
    {
        //
        // GET: /PriceAdjustManage/Price/
        #region 调价单录入
        PriceApp priceApp = new PriceApp();

        [HttpGet]
        public ActionResult ImportPriceIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult initlblNo()
        {
            var lblNo = DateTime.Now.ToString("yyyyMMdd") + Supplier.Code.Ext.SwiftNumber(priceApp.LastRecordNo(), DateTime.Now.ToString("yyyyMMdd"));
            return Json(lblNo,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UploadFile(string lblNo)
        {
            try
            {
                if (Request.Files.Count < 1)
                {
                    return Error("文件未上传");
                }
                string filename = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
                string virtualPath = String.Format("~/Excel/{0}", filename);
                string path = Server.MapPath(virtualPath);
                Request.Files[0].SaveAs(path);
                if (priceApp.ImportExcel(path, lblNo))
                {
                   return Success("操作成功！");
                }
                return Error("导入文件格式错误！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetImportPriceList(Pagination pagination, string lblNo)
        {
            var table= priceApp.ImportAhjustData(lblNo);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
            var data = new
            {
                rows = list,
                total = pagination.total,
                page = pagination.page,
                records = pagination.records
            };
            return Content(data.ToJson());
        }
        #endregion

        #region 调价单审核
        [HttpGet]
        public ActionResult CheckPriceIndex()
        {
            return View(); 
        }

        [HttpGet]
        public ActionResult GetCheckPriceList(Pagination pagination, string startDate,string endDate, string conValue,bool isAll,int tag,string CWCHKE_ID,string CHANGE_ID,string buyer)
        {
            var table = priceApp.AjustPriceNotCheck(startDate,endDate);
            StringBuilder builder = new StringBuilder();
            builder.AppendFormat("START_DATE >='{0}' AND START_DATE <= '{1}'", startDate,endDate);
            string query = "";
            switch (tag)
            {
                case 0:
                    query = (isAll ? "" : ("AND  BUYER='" + buyer + "'"));
                    break;
                case 1:
                    query = (isAll ? ("AND  CHANGE_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                    {
                        "AND  CHANGE_NO LIKE '",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 2:
                    query = (isAll ? ("AND  CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                    {
                        "AND  CWCHKE_ID='",
                        conValue,
                        "' AND  BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 3:
                    query = (isAll ? ("AND  CHANGE_ID=" + conValue) : string.Concat(new string[]
                    {
                        "AND  CHANGE_ID=",
                        conValue,
                        " AND  BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 4:
                    query = (isAll ? ("AND  PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                    {
                        " PRD_NO LIKE '%",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 5:
                    query = (isAll ? null : ("AND  BUYER = '" + buyer + "'"));
                    break;
                case 6:
                    query = " AND  BUYER LIKE '%" + conValue + "%'";
                    break;
            }
            if (!string.IsNullOrEmpty(CWCHKE_ID))
            {
                query += " AND  CWCHKE_ID='" + CWCHKE_ID + "'";
            }
            if (!string.IsNullOrEmpty(CHANGE_ID))
            {
                query += " AND  CHANGE_ID='" + CHANGE_ID + "'";
            }
            builder.Append(query);
            table = Supplier.Code.ExtTable.GetDataFilter(table, builder.ToString());
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult PassPriceForm(string AllData, int tag, bool isAll, string startDate, string endDate, string conValue, string CWCHKE_ID, string CHANGE_ID, string buyer)
        {
            var num = 0;
            if (isAll)
            {
                var table = priceApp.AjustPriceNotCheck(startDate,endDate);
                StringBuilder builder = new StringBuilder();
                builder.AppendFormat("START_DATE >='{0}' AND START_DATE <= '{1}'", startDate, endDate);
                string query = "";
                switch (tag)
                {
                    case 0:
                        query = (isAll ? "" : ("AND  BUYER='" + buyer + "'"));
                        break;
                    case 1:
                        query = (isAll ? ("AND  CHANGE_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        "AND  CHANGE_NO LIKE '",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 2:
                        query = (isAll ? ("AND  CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                        {
                        "AND  CWCHKE_ID='",
                        conValue,
                        "' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 3:
                        query = (isAll ? ("AND  CHANGE_ID=" + conValue) : string.Concat(new string[]
                        {
                        "AND  CHANGE_ID=",
                        conValue,
                        " AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 4:
                        query = (isAll ? ("AND  PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        " PRD_NO LIKE '%",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 5:
                        query = (isAll ? null : ("AND  BUYER = '" + buyer + "'"));
                        break;
                    case 6:
                        query = " AND  BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                if (!string.IsNullOrEmpty(CWCHKE_ID))
                {
                    query += " AND  CWCHKE_ID='" + CWCHKE_ID + "'";
                }
                if (!string.IsNullOrEmpty(CHANGE_ID))
                {
                    query += " AND  CHANGE_ID='" + CHANGE_ID + "'";
                }
                builder.Append(query);
                table = Supplier.Code.ExtTable.GetDataFilter(table, builder.ToString());
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    num += priceApp.CheckAjustPrice(table.Rows[i][0].ToString(), "T", "", "F");
                }
            }
            else
            {
                string[] list = HttpUtility.UrlDecode(AllData).Split(',');
                foreach (var item in list)
                {
                    num += priceApp.CheckAjustPrice(item, "T", "", "F");
                }
            }
            return Success("共" + num + "行记录通过！");
        }

        [HttpPost]
        public ActionResult NotPassPriceForm(string AllData, string reson, int tag, bool isAll, string startDate, string endDate, string conValue, string CWCHKE_ID, string CHANGE_ID, string buyer)
        {
            var num = 0;
            if (isAll)
            {
                var table = priceApp.AjustPriceNotCheck(startDate,endDate);
                StringBuilder builder = new StringBuilder();
                builder.AppendFormat("START_DATE >='{0}' AND START_DATE <= '{1}'", startDate, endDate);
                string query = "";
                switch (tag)
                {
                    case 0:
                        query = (isAll ? "" : ("AND  BUYER='" + buyer + "'"));
                        break;
                    case 1:
                        query = (isAll ? ("AND  CHANGE_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        "AND  CHANGE_NO LIKE '",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 2:
                        query = (isAll ? ("AND  CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                        {
                        "AND  CWCHKE_ID='",
                        conValue,
                        "' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 3:
                        query = (isAll ? ("AND  CHANGE_ID=" + conValue) : string.Concat(new string[]
                        {
                        "AND  CHANGE_ID=",
                        conValue,
                        " AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 4:
                        query = (isAll ? ("AND  PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        " PRD_NO LIKE '%",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 5:
                        query = (isAll ? null : ("AND  BUYER = '" + buyer + "'"));
                        break;
                    case 6:
                        query = " AND  BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                if (!string.IsNullOrEmpty(CWCHKE_ID))
                {
                    query += " AND  CWCHKE_ID='" + CWCHKE_ID + "'";
                }
                if (!string.IsNullOrEmpty(CHANGE_ID))
                {
                    query += " AND  CHANGE_ID='" + CHANGE_ID + "'";
                }
                builder.Append(query);
                table = Supplier.Code.ExtTable.GetDataFilter(table, builder.ToString());
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    num += priceApp.CheckAjustPrice(table.Rows[i][0].ToString(),"N", reson, "N");
                }
            }
            else
            {
                string[] list = HttpUtility.UrlDecode(AllData).Split(',');
                foreach (var item in list)
                {
                    num += priceApp.CheckAjustPrice(item, "N", reson, "N");
                }
            }
            return Success("共" + num + "行记录不通过！");
        }

        [HttpPost]
        public ActionResult DeletePriceAdjust(string keyValue)
        {
            var Ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < Ids.Length; i++)
            {
                tag += priceApp.DeleteAjustPrice(Ids[i]);
            }
            if (tag > 0)
            {
                return Success("成功删除" + tag + "行数据！");
            }
            return Error("操作失败！");
        }

        [HttpGet]
        public ActionResult ExportExcel(string keyValue, string startDate, string endDate, string conValue, bool isAll, int tag, string CWCHKE_ID, string CHANGE_ID, string buyer)
        {
            try
            {
                var query = "";
                var dt = priceApp.AjustPriceNotCheck(startDate,endDate);
                StringBuilder builder = new StringBuilder();
                builder.AppendFormat("START_DATE >='{0}' AND START_DATE <= '{1}'", startDate, endDate);
                switch (tag)
                {
                    case 0:
                        query = (isAll ? "" : ("AND  BUYER='" + buyer + "'"));
                        break;
                    case 1:
                        query = (isAll ? ("AND  CHANGE_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        "AND  CHANGE_NO LIKE '",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 2:
                        query = (isAll ? ("AND  CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                        {
                        "AND  CWCHKE_ID='",
                        conValue,
                        "' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 3:
                        query = (isAll ? ("AND  CHANGE_ID=" + conValue) : string.Concat(new string[]
                        {
                        "AND  CHANGE_ID=",
                        conValue,
                        " AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 4:
                        query = (isAll ? ("AND  PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        " PRD_NO LIKE '%",
                        conValue,
                        "%' AND  BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 5:
                        query = (isAll ? null : ("AND  BUYER = '" + buyer + "'"));
                        break;
                    case 6:
                        query = " AND  BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                if (!string.IsNullOrEmpty(CWCHKE_ID))
                {
                    query += " AND  CWCHKE_ID='" + CWCHKE_ID + "'";
                }
                if (!string.IsNullOrEmpty(CHANGE_ID))
                {
                    query += " AND  CHANGE_ID='" + CHANGE_ID + "'";
                }
                builder.Append(query);
                dt = Supplier.Code.ExtTable.GetDataFilter(dt, builder.ToString());
                #region 修改列名 删除列
                dt.Columns["CUR_ID"].ColumnName = "币别";
                dt.Columns["CHANGE_ID"].ColumnName = "种类";
                dt.Columns["CHANGE_NO"].ColumnName = "调价单号";
                dt.Columns["BUYER"].ColumnName = "采购员";
                dt.Columns["PRD_NO"].ColumnName = "物料编码";
                dt.Columns["NAME"].ColumnName = "物料名称";
                dt.Columns["SPC"].ColumnName = "规格";
                dt.Columns["OLD_CUS"].ColumnName = "原厂商";
                dt.Columns["NEW_CUS"].ColumnName = "新厂商";
                dt.Columns["OLD_UP"].ColumnName = "原单价";
                dt.Columns["NEW_UP"].ColumnName = "新单价";
                dt.Columns["OLD_TAX"].ColumnName = "原税率";
                dt.Columns["NEW_TAX"].ColumnName = "新税率";
                dt.Columns["START_DATE"].ColumnName = "调价日期";
                dt.Columns["RTO_TAX_OLD"].ColumnName = "原厂商税率";
                dt.Columns["RTO_TAX_NEW"].ColumnName = "新厂商税率";
                dt.Columns["CWCHKE_ID"].ColumnName = "是否审核";
                dt.Columns["MDJUP"].ColumnName = "最低启用价";
                dt.Columns["MTDJUP"].ColumnName = "最近截止价";
                dt.Columns["SUP1_MDJUP"].ColumnName = "主供应商价";
                dt.Columns["REM"].ColumnName = "备注";
                dt.Columns["COUNTNUM"].ColumnName = "记录数";
                dt.Columns["NOT_REASON"].ColumnName = "不通过理由";

                if (dt.Columns["ID"] != null) dt.Columns.Remove("ID");
                if(dt.Columns["SUP1"] != null) dt.Columns.Remove("SUP1");
                if (dt.Columns["DATASENT_ID"] != null) dt.Columns.Remove("DATASENT_ID");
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

                new NPOIExcel().Export(dt, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 调价考核
        [HttpGet]
        public ActionResult ExaminePriceIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ExchangeRateForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetExaminePriceList(Pagination pagination, string startDate, string endDate, string conValue,int tag)
        {
            var query = "";
            var table = priceApp.CheckTestDetail(startDate, endDate);
            switch (tag)
            {
                case 0:
                    query = "TEST_FIN='F'";
                    break;
                case 1:
                    query = "CTNO LIKE '" + conValue + "%'";
                    break;
                case 2:
                    query = "TEST_FIN='" + conValue + "'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        /// 修改汇率
        /// </summary>
        /// <param name="TAX"></param>
        /// <param name="CUR_ID"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitTaxForm(decimal TAX,string CUR_ID)
        {
            int tag = priceApp.UpdateTax(TAX,CUR_ID);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        /// <summary>
        /// 制表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Tabulation()
        {
            priceApp.UpdateCheckTestDetail();
            #region 
            var table = priceApp.InitCheckTest01();
            var table02 = priceApp.InitCheckTest02();
            int total=priceApp.Tabulation(table,table02);
            #endregion
            priceApp.SuccessMakeTable();
            priceApp.UpdateCheckTestPrice();
            return Success("新录入 " + total + " 行记录");
        }

        [HttpPost]
        public ActionResult CheckTest()
        {
            int tag =  priceApp.CheckTest();
            if(tag>0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpGet]
        public ActionResult ExportExaminePriceExcel(string keyValue, string startDate, string endDate, string conValue, int tag)
        {
            try
            {
                var query = "";
                var table = priceApp.CheckTestDetail(startDate, endDate);
                switch (tag)
                {
                    case 0:
                        query = "TEST_FIN='F'";
                        break;
                    case 1:
                        query = "CTNO LIKE '" + conValue + "%'";
                        break;
                    case 2:
                        query = "TEST_FIN='" + conValue + "'";
                        break;
                }
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
                #region 修改列名 删除列
                table.Columns["CTNO"].ColumnName = "考核单号" ;
                table.Columns["CUR_ID"].ColumnName = "币别";
                table.Columns["TAX"].ColumnName = "汇率";
                table.Columns["CHANGE_ID"].ColumnName = "种类";
                table.Columns["CHANGE_NO"].ColumnName = "调价单号";
                table.Columns["BUYER"].ColumnName = "采购员";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["OLD_CUS"].ColumnName = "原厂商";
                table.Columns["NEW_CUS"].ColumnName = "新厂商";
                table.Columns["OLD_UP"].ColumnName = "原单价";
                table.Columns["NEW_UP"].ColumnName = "新单价";
                table.Columns["OLD_TAX"].ColumnName = "原税率" ;
                table.Columns["NEW_TAX"].ColumnName = "新税率" ;
                table.Columns["START_NO"].ColumnName = "备　　注" ;
                table.Columns["START_DATE"].ColumnName = "开始日期" ;
                table.Columns["OS_DD"].ColumnName = "采购日期";
                table.Columns["OS_NO"].ColumnName = "采购单号";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["QTY1"].ColumnName = "副数量";
                table.Columns["UP"].ColumnName = "单价";
                table.Columns["UP_QTY1"].ColumnName = "副单价";
                table.Columns["QTY_PS"].ColumnName = "已交数量";
                table.Columns["EST_DD"].ColumnName = "交期" ;
                table.Columns["MPS_DD"].ColumnName = "最大交货日";
                table.Columns["SUP1"].ColumnName = "主供应商";
                table.Columns["TQTY"].ColumnName = "数量级";
                table.Columns["DJUP"].ColumnName = "主供应商价";
                table.Columns["MDJUP"].ColumnName = "最低单价";
                table.Columns["LLDATA"].ColumnName = "考核理论值";
                table.Columns["PRDATA"].ColumnName = "考核实际值";
                table.Columns["TEST_FIN"].ColumnName = "考核否";
                table.Columns.Remove("CT_ID");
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


                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 考核统计
        [HttpGet]
        public ActionResult StatisticsIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetStatisticsList(Pagination pagination, string conValue, int tag)
        {
            var query = "";
            var table = priceApp.CTStatistics();
            switch (tag)
            {
                case 1:
                    query = "CTNO LIKE '" + conValue + "%'";
                    break;
                case 2:
                    query = "BUYER LIKE '%" + conValue + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult ExportStatisticsExcel(string keyValue, string startDate, string endDate, string conValue, int tag)
        {
            try
            {
                var query = "";
                var table = priceApp.CTStatistics();
                switch (tag)
                {
                    case 1:
                        query = "CTNO LIKE '" + conValue + "%'";
                        break;
                    case 2:
                        query = "BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
                #region 修改列名 删除列
                table.Columns["CTNO"  ].ColumnName = "考核单号" ;
                table.Columns["BUYER" ].ColumnName = "采购员" ;
                table.Columns["PRDATA"].ColumnName = "考核实际值小计";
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

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 考核查询
        [HttpGet]
        public ActionResult ExammineQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetExammineQueryList(Pagination pagination, string startDate, string endDate, string conValue, int tag)
        {
            var query = ""; bool isAll=true; string buyer="";
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if(role!=null&&role.F_FullName.Equals("采购员"))
            {
                isAll = false;
                buyer = OperatorProvider.Provider.GetCurrent().UserCode;
            }
            var table = priceApp.CheckTestDetail(startDate, endDate);
            switch (tag)
            {
                case 0:
                    query = (isAll ? "TEST_FIN='T'" : ("TEST_FIN='T' AND BUYER='" + buyer + "'"));
                    break;
                case 1:
                    query = (isAll ? ("TEST_FIN='T' AND CTNO LIKE '" + conValue + "%'") : string.Concat(new string[]
                    {
                        "TEST_FIN='T' AND CTNO LIKE '",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                    })); ;
                    break;
                case 2:
                    query = "TEST_FIN='T' AND BUYER LIKE '%" + conValue + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult ExportExammineQueryExcel(string keyValue, string startDate, string endDate, string conValue, int tag)
        {
            try
            {
                var query = ""; bool isAll = true; string buyer = "";
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                if (role != null && role.F_FullName.Equals("采购员"))
                {
                    isAll = false;
                    buyer = OperatorProvider.Provider.GetCurrent().UserCode;
                }
                var table = priceApp.CheckTestDetail(startDate, endDate);
                switch (tag)
                {
                    case 0:
                        query = (isAll ? "TEST_FIN='T'" : ("TEST_FIN='T' AND BUYER='" + buyer + "'"));
                        break;
                    case 1:
                        query = (isAll ? ("TEST_FIN='T' AND CTNO LIKE '" + conValue + "%'") : string.Concat(new string[]
                        {
                        "TEST_FIN='T' AND CTNO LIKE '",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                        })); ;
                        break;
                    case 2:
                        query = "TEST_FIN='T' AND BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
                #region 修改列名 删除列
                table.Columns["CTNO"].ColumnName = "考核单号" ;
                table.Columns["CUR_ID"].ColumnName = "币别";
                table.Columns["TAX"].ColumnName = "汇率";
                table.Columns["CHANGE_ID"].ColumnName = "种类";
                table.Columns["CHANGE_NO"].ColumnName = "调价单号";
                table.Columns["BUYER"].ColumnName = "采购员";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["OLD_CUS"].ColumnName = "原厂商";
                table.Columns["NEW_CUS"].ColumnName = "新厂商";
                table.Columns["OLD_UP"].ColumnName = "原单价";
                table.Columns["NEW_UP"].ColumnName = "新单价";
                table.Columns["OLD_TAX"].ColumnName = "原税率";
                table.Columns["NEW_TAX"].ColumnName = "新税率"    ;
                table.Columns["START_DATE"].ColumnName = "开始日期" ;
                table.Columns["OS_DD"].ColumnName = "采购日期" ;
                table.Columns["OS_NO"].ColumnName = "采购单号";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["QTY1"].ColumnName = "副数量";
                table.Columns["UP"].ColumnName = "单价";
                table.Columns["UP_QTY1"].ColumnName = "副单价";
                table.Columns["QTY_PS"].ColumnName = "已交数量";
                table.Columns["EST_DD"].ColumnName = "交期" ;
                table.Columns["MPS_DD"].ColumnName = "最大交货日";
                table.Columns["SUP1"].ColumnName = "主供应商";
                table.Columns["TQTY"].ColumnName = "数量级";
                table.Columns["DJUP"].ColumnName = "主供应商价";
                table.Columns["MDJUP"].ColumnName = "最低单价"  ;
                table.Columns["PRDATA"].ColumnName = "考核值";

                table.Columns.Remove("CT_ID");
                table.Columns.Remove("START_NO");
                table.Columns.Remove("LLDATA");
                table.Columns.Remove("TEST_FIN");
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


                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 编码替换
        [HttpGet]
        public ActionResult ReplaceIndex()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadReplaceFile()
        {
            try
            {
                if (Request.Files.Count < 1)
                {
                    return Error("文件未上传");
                }
                string filename = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
                string virtualPath = String.Format("~/Excel/{0}", filename);
                string path = Server.MapPath(virtualPath);
                Request.Files[0].SaveAs(path);
                if (priceApp.ImportReplaceExcel(path))
                {
                    if (priceApp.ReplaceNewPrdNo() > 0) {

                        return Success("操作成功！");
                    }
                    return Error("操作失败！");
                }
                return Error("导入文件格式错误！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        #endregion

        #region 调价单查询
        [HttpGet]
        public ActionResult PriceIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPriceList(Pagination pagination, string startDate, string endDate, string conValue, int tag, string CWCHKE_ID, string CHANGE_ID)
        {
            var query = ""; bool isAll = true; string buyer = "";
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            var table = priceApp.AjustPriceNotCheck(startDate, endDate);
            if (role != null && role.F_FullName.Equals("超级管理员"))
            {
                isAll = true; buyer = "";
            }
            switch (tag)
            {
                case 0:
                    query = (isAll ? "1=1 " : ("BUYER='" + buyer + "'"));
                    break;
                case 1:
                    query = (isAll ? ("CHANGE_NO LIKE '" + conValue + "%'") : string.Concat(new string[]
                    {
                        "CHANGE_NO LIKE '",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 2:
                    query = (isAll ? ("CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                    {
                        "CWCHKE_ID='",
                        conValue,
                        "' AND BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 3:
                    query = (isAll ? ("CHANGE_ID=" + conValue) : string.Concat(new string[]
                    {
                        "CHANGE_ID=",
                        conValue,
                        " AND BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 4:
                    query = (isAll ? ("PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                    {
                        "PRD_NO LIKE '%",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                    }));
                    break;
                case 5:
                    query = (isAll ? null : ("BUYER = '" + buyer + "'"));
                    break;
                case 6:
                    query = "BUYER LIKE '%" + conValue + "%'";
                    break;
            }
            if (!string.IsNullOrEmpty(CWCHKE_ID))
            {
                query += "AND CWCHKE_ID='" + CWCHKE_ID + "'";
            }
            if (!string.IsNullOrEmpty(CHANGE_ID))
            {
                query += "AND CHANGE_ID=" + CHANGE_ID + "'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Price>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult ExportPriceQueryExcel(string keyValue, string startDate, string endDate, string conValue,int tag, string CWCHKE_ID, string CHANGE_ID)
        {
            try
            {
                var query = ""; bool isAll = true; string buyer = "";
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                var table = priceApp.AjustPriceNotCheck(startDate, endDate);
                if (role != null && role.F_FullName.Equals("超级管理员"))
                {
                    isAll = true; buyer = "";
                }
                switch (tag)
                {
                    case 0:
                        query = (isAll ? "1=1 " : ("BUYER='" + buyer + "'"));
                        break;
                    case 1:
                        query = (isAll ? ("CHANGE_NO LIKE '" + conValue + "%'") : string.Concat(new string[]
                        {
                        "CHANGE_NO LIKE '",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 2:
                        query = (isAll ? ("CWCHKE_ID='" + conValue + "'") : string.Concat(new string[]
                        {
                        "CWCHKE_ID='",
                        conValue,
                        "' AND BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 3:
                        query = (isAll ? ("CHANGE_ID=" + conValue) : string.Concat(new string[]
                        {
                        "CHANGE_ID=",
                        conValue,
                        " AND BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 4:
                        query = (isAll ? ("PRD_NO LIKE '%" + conValue + "%'") : string.Concat(new string[]
                        {
                        "PRD_NO LIKE '%",
                        conValue,
                        "%' AND BUYER='",
                        buyer,
                        "'"
                        }));
                        break;
                    case 5:
                        query = (isAll ? null : ("BUYER = '" + buyer + "'"));
                        break;
                    case 6:
                        query = "BUYER LIKE '%" + conValue + "%'";
                        break;
                }
                if (!string.IsNullOrEmpty(CWCHKE_ID))
                {
                    query += "AND CWCHKE_ID='" + CWCHKE_ID + "'";
                }
                if (!string.IsNullOrEmpty(CHANGE_ID))
                {
                    query += "AND CHANGE_ID=" + CHANGE_ID + "'";
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["CUR_ID"].ColumnName = "币别";
                table.Columns["CHANGE_ID"].ColumnName = "种类";
                table.Columns["CHANGE_NO"].ColumnName = "调价单号";
                table.Columns["BUYER"].ColumnName = "采购员";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["OLD_CUS"].ColumnName = "原厂商";
                table.Columns["NEW_CUS"].ColumnName = "新厂商";
                table.Columns["OLD_UP"].ColumnName = "原单价";
                table.Columns["NEW_UP"].ColumnName = "新单价";
                table.Columns["OLD_TAX"].ColumnName = "原税率";
                table.Columns["NEW_TAX"].ColumnName = "新税率";
                table.Columns["START_DATE"].ColumnName = "调价日期";
                table.Columns["RTO_TAX_OLD"].ColumnName = "原厂商税率";
                table.Columns["RTO_TAX_NEW"].ColumnName = "新厂商税率";
                table.Columns["CWCHKE_ID"].ColumnName = "是否审核";
                table.Columns["MDJUP"].ColumnName = "最低启用价";
                table.Columns["MTDJUP"].ColumnName = "最近截止价";
                table.Columns["SUP1_MDJUP"].ColumnName = "主供应商价";
                table.Columns["REM"].ColumnName = "备注";
                table.Columns["COUNTNUM"].ColumnName = "记录数";
                table.Columns["NOT_REASON"].ColumnName = "不通过理由";

                table.Columns.Remove("ID");
                table.Columns.Remove("DATASENT_ID");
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


                //设置新建文件路径及名称
                string savePath = path + fileName;

                new NPOIExcel().Export(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 降价统计
        [HttpGet]
        public ActionResult CutPriceStatisticsIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DropPriceItems(string startDate,string endDate)
        {
            var table = priceApp.DropPriceItems(startDate,endDate);
            return Content(table);
        }

        [HttpGet]
        public ActionResult GetPriceStatisticsList(string startDate, string endDate)
        {
            var table = priceApp.OrderDropSum(startDate, endDate);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        #endregion
    }
}
