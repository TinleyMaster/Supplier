using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Supplier.Application.DispathManage;
using Supplier.Application.ProductManage;
using Supplier.Code;
using Supplier.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Mvc;
using System.Web;
using Supplier.Web.Areas.DispatchManage.Entitys;
using System.Threading.Tasks;

namespace Supplier.Web.Areas.DispatchManage.Controllers
{
    [HandlerLogin]
    public class DispathController : ControllerBase
    {
        DispathApp dispathApp = new DispathApp();
        ProductApp productApp = new ProductApp();
        
        #region 派工打印查询
        [HttpGet]
        public ActionResult PrintIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult PrintBill(string keyValue)
        {
            //Session["mlNoList"] = keyValue;
            return View();
        }

        [HttpGet]
        public ActionResult Report(string keyValue)
        {
            var Ids = keyValue.Split(',');
            for (int i = 0; i < Ids.Length; i++)
            {
                dispathApp.UpdatePrint(Ids[i]);
            }
            string page = "/ReportViews/WebForm1.aspx";
            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(page, sw, true);
                return Content(sw.ToString());
            }
        }

        [HttpGet]
        public ActionResult Print(string keyValue)
        {
            var Ids = keyValue.Split(',');
            for (int i = 0; i < Ids.Length; i++)
            {
                dispathApp.UpdatePrint(Ids[i]);
            }
            var head = dispathApp.GetDispatchPrintHead(keyValue);
            var body = dispathApp.GetDispatchPrintBody(keyValue);
            var headList = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(head);
            var bodyList = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(body).ToList();
            var theadList =  new List<Dispath>();
            foreach (var item in headList)
            {
                if (theadList.Count(t=>t.ML_NO == item.ML_NO)==0)
                {
                    var groupby1 = headList.Where(t => t.ML_NO == item.ML_NO).GroupBy(t =>new { t.MO_NO ,t.uqty});
                    double? qty = 0;
                    foreach (var g in groupby1)
                    {
                        qty += double.Parse(g.Key.uqty); 
                    }
                    if (!string.IsNullOrEmpty(item.MRP_NO))
                    {
                        var material = productApp.GetMaterialFile(item.MRP_NO);
                        if (material != null && material.Rows.Count > 0)
                        {
                            item.FILE_NAME = material.Rows[0]["FILE_NAME"].ToString();
                        }
                    }
                    item.uqty = qty.ToString();
                    var headREM = dispathApp.GetDispatchPrintHeadREM(item.ML_NO);
                    var headREMList = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(headREM);
                    var list = new List<Dispath>();
                    var groupby = bodyList.Where(t => t.ML_NO == item.ML_NO).GroupBy(t => t.PRD_NO)
                        .Select(t => new Dispath
                        {
                            PRD_NO = t.Key,
                            TFQTY = t.Sum(t1 => double.Parse((t1.TFQTY ?? "0"))).ToString(),
                            WLQTY = t.Sum(t1 => double.Parse((t1.WLQTY ?? "0"))).ToString()
                        });
                    foreach (var g in groupby)
                    {
                        var dispathList = bodyList.Where(t => t.ML_NO == item.ML_NO && t.PRD_NO == g.PRD_NO);
                        Dispath dispath = dispathList.FirstOrDefault();
                        dispath.TFQTY = (dispathList.Sum(t => Convert.ToDecimal(t.TFQTY))).ToString();//g.PTQTY;                                                                             //dispath.PTQTY = (dispathList.Sum(t => Convert.ToDecimal(t.PTQTY))).ToString();//g.PTQTY;
                        dispath.WLQTY = (dispathList.Sum(t => Convert.ToDecimal(t.WLQTY))).ToString();
                        list.Add(dispath);
                    }
                    string str = String.Empty;
                    string strREM = String.Empty;
                    List<string> moList = new List<string>();
                    for (int i = 0; i < headREMList.Count; i++)
                    {
                        var mo = headREMList[i];
                        if (!moList.Contains(mo.MO_NO))
                        {
                            moList.Add(mo.MO_NO);
                            str += mo.MO_NO + "/" + Math.Round(double.Parse(mo.QTY), 0) + "/" + mo.CUS_OS_NO + "/" + mo.WH;
                            strREM += mo.REM;
                            if (i != headREMList.Count - 1)
                            {
                                str += ";";
                                strREM += ";";
                            }
                        }
                    }
                    item.MOREM = str;
                    item.Body = list;
                    if (!string.IsNullOrEmpty(item.MO_REM)) {
                        item.MO_REM = item.MO_REM.Length > 40 ? item.MO_REM.Substring(0, 40) : item.MO_REM;
                    }
                    theadList.Add(item);
                }
            }
            return View(theadList);
        }
        
        [HttpGet]
        public ActionResult GetPrintList(string department,string CUS_OS_NO)
        {
            var table = dispathApp.GetDispatching();
            StringBuilder sb = new StringBuilder();
            sb.Append("1=1");
            if (!string.IsNullOrEmpty(department))
            {
                sb.Append(" AND NAME='" + department + "'");
            }
            if (!string.IsNullOrEmpty(CUS_OS_NO))
            {
                sb.Append(" AND CUS_OS_NO='" + CUS_OS_NO + "'");
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, sb.ToString());
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetDepartList()
        {
            var table = dispathApp.GetDisDepartment();
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 仓位查询
        [HttpGet]
        public ActionResult WarehouseQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetWarehouseQueryList(string warehouse, string startDate, string endDate, string print)
        {
            var table = dispathApp.GetWarehouse(warehouse, startDate, endDate, print);
            var list = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(table).ToList();
            return Content(list.ToJson());
        }
        
        #endregion

        #region 仓位更新
        [HttpGet]
        public ActionResult WarehouseUpdateIndex()
        {
            return View();
        }

        /// <summary>
        /// 导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UploadFile()
        {
            try
            {
                var path = Supplier.Code.FileHelper.SaveUploadFile(Request);
                if (!string.IsNullOrEmpty(path))
                {
                    DataTable table = dispathApp.ImportExcel(path);
                    return Content(Supplier.Code.Json.DataTableToJson(table));
                }
                else
                {
                    return Error("文件为空！");
                }
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult MultiUpdate(string AllData)
        {
            var list = JsonConvert.DeserializeObject<List<Dispath>>( HttpUtility.UrlDecode(AllData));

            foreach (var item in list)
            {
                if (item.status == "Y")
                {
                    string rem = item.REM.Equals("&nbsp;") ? "" : item.REM;
                    dispathApp.Execute(item.PRD_NO, item.WH, rem);
                    bool exist = dispathApp.ExistWare(item.PRD_NO, item.WH);
                    if (exist)
                    {
                        dispathApp.ExecuteWare(item.PRD_NO, item.WH, rem, 0);
                    }
                    else
                    {
                        dispathApp.ExecuteWare(item.PRD_NO, item.WH, item.REM, 1);
                    }
                    if (item.REM.Equals("&nbsp;"))
                        dispathApp.DeleteWare(item.PRD_NO, item.WH);
                    item.status = "Y";
                }
                else {
                    item.status = "N";
                }
            }
            return Content(list.ToJson());
        }


        #endregion

        #region 领料单查询
        [HttpGet]
        public ActionResult PrintQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPrintQueryList(string department)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            var table = dispathApp.GetDispatchQuery(date);
            if (!string.IsNullOrEmpty(department))
            {
                var query = "NAME='" + department + "'";
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult PrintQuery(string keyValue)
       {
            var Ids = keyValue.Split(',');
            var head = dispathApp.GetDispatchPrintHead(keyValue);
            var body = dispathApp.GetDispatchPrintBody(keyValue);
            var headList = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(head);
            var bodyList = Supplier.Code.Model.ModelConvertHelper<Dispath>.ConvertToModel(body).ToList();
            var theadList = new List<Dispath>();
            foreach (var item in headList)
            {
                if (theadList.Count(t => t.ML_NO == item.ML_NO) == 0)
                {
                    var groupby1 = headList.Where(t => t.ML_NO == item.ML_NO).GroupBy(t => new { t.MO_NO, t.uqty });
                    double? qty = 0;
                    foreach (var g in groupby1)
                    {
                        qty += double.Parse(g.Key.uqty);
                    }
                    item.uqty = qty.ToString();
                    var list = new List<Dispath>();
                    var groupby = bodyList.Where(t => t.ML_NO == item.ML_NO).GroupBy(t => t.PRD_NO)
                        .Select(t => new Dispath
                        {
                            PRD_NO = t.Key,
                            TFQTY = t.Sum(t1 => double.Parse((t1.TFQTY ?? "0"))).ToString(),
                            WLQTY = t.Sum(t1 => double.Parse((t1.WLQTY ?? "0"))).ToString()
                        });
                    foreach (var g in groupby)
                    {
                        var dispathList = bodyList.Where(t => t.ML_NO == item.ML_NO && t.PRD_NO == g.PRD_NO).ToList();
                        Dispath dispath = dispathList.FirstOrDefault();
                        dispath.TFQTY = (dispathList.Sum(t => Convert.ToDecimal(t.TFQTY))).ToString();//g.PTQTY;                                                                             //dispath.PTQTY = (dispathList.Sum(t => Convert.ToDecimal(t.PTQTY))).ToString();//g.PTQTY;
                        dispath.WLQTY = (dispathList.Sum(t => Convert.ToDecimal(t.WLQTY))).ToString();
                        dispath.MO_STR = string.Join("\n",dispathList.Select(t => t.MO_STR).ToList());
                        list.Add(dispath);
                    }
                    item.Body = list;
                    theadList.Add(item);
                }
            }
            return View(theadList);
        }

        #endregion

        #region 齐套批量发放
        [HttpGet]
        public ActionResult BatchDistributionIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetBatchDistributionList(Pagination pagination, int status, string department,
        string customer, string supplier, string cus_os_no,string qty)
        {
            try
            {
                // 获取基础数据
                DataTable table = status == 0
                    ? dispathApp.UndistributedQty()
                    : dispathApp.DistributedQty();

                // 构建过滤条件
                StringBuilder filterBuilder = new StringBuilder();

                // 部门过滤
                if (!string.IsNullOrEmpty(department))
                {
                    AppendFilterCondition(filterBuilder, $"DEP='{EscapeSqlValue(department)}'");
                }

                // 客户过滤
                if (!string.IsNullOrEmpty(customer))
                {
                    AppendFilterCondition(filterBuilder, $"CUS_NO='{EscapeSqlValue(customer)}'");
                }

                // 供应商过滤
                if (!string.IsNullOrEmpty(supplier))
                {
                    AppendFilterCondition(filterBuilder, $"SNM='{EscapeSqlValue(supplier)}'");
                }

                // 客户订单号过滤
                if (!string.IsNullOrEmpty(cus_os_no))
                {
                    AppendFilterCondition(filterBuilder, $"CUS_OS_NO='{EscapeSqlValue(cus_os_no)}'");
                }

                if (!string.IsNullOrEmpty(qty))
                {
                    string[] nums = qty.Split('-');
                    if (nums.Length > 1)
                    {
                        AppendFilterCondition(filterBuilder, $"REMAIN_QTY >= '{EscapeSqlValue(nums[0])}' AND REMAIN_QTY<='{EscapeSqlValue(nums[1])}'");
                    }
                    else {
                        AppendFilterCondition(filterBuilder, $"REMAIN_QTY >='{EscapeSqlValue(nums[0])}'");
                    }
                }

                string filterExpression = filterBuilder.ToString();

                if (!string.IsNullOrEmpty(filterExpression))
                {
                    table = Supplier.Code.ExtTable.GetDataFilter(table, filterExpression);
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
            catch (Exception ex)
            {
                return InternalServerError("获取数据时发生错误，请联系管理员");
            }
        }

        // 辅助方法：安全添加过滤条件
        private void AppendFilterCondition(StringBuilder builder, string condition)
        {
            if (builder.Length > 0)
            {
                builder.Append(" AND ");
            }
            builder.Append(condition);
        }

        // 辅助方法：转义SQL特殊字符，防止注入
        private string EscapeSqlValue(string value)
        {
            return value.Replace("'", "''");
        }

        // 自定义扩展方法：返回500错误
        private ActionResult InternalServerError(string message)
        {
            return Content(
                JsonConvert.SerializeObject(new { success = false, message }),
                "application/json",
                Encoding.UTF8
            );
        }
        
        [HttpGet]
        public ActionResult GetDistributeDepartList()
        {
            var table = dispathApp.GetDistributeDepartList();
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetBatchDistributeBody(string keyValue)
        {
            var table = dispathApp.GetBatchDistributeBody(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        #endregion
    }
}
