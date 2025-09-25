using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Supplier.Application.ProductionPlanManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.WorkshopPlanManage.Controllers
{
    [HandlerLogin]
    public class ProductController : ControllerBase
    {
        ProductionPlanApp PlanApp = new ProductionPlanApp();

        #region 生产部时间配置
        [HttpGet]
        public ActionResult ProductConfigIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetProductConfigList(string depart,string date)
        {
            var table = PlanApp.TimeConData(depart,date);
            return Content(table.DataTableToJson());
        }

        [HttpPost]
        public ActionResult SaveProduct(string AllData,string date,string human,string time)
        {
            int tag = 0;
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                string newBill = item.DEP + DateTime.Parse(date).ToString("yyMMdd");
                if (PlanApp.IsExistBillNo(newBill))
                {
                    tag += PlanApp.UpdateTimeDate(newBill, human,time);
                }
                else {
                    tag += PlanApp.InsertTimeData(newBill, item.DEP,date,human, time);
                }
            }
            if(tag>0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult PriousDayProduct(string AllData, string date, string human, string time)
        {
            int tag = 0;
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                string newBill = item.DEP + DateTime.Parse(date).ToString("yyMMdd");
                DataTable table = PlanApp.PreviousData(item.DEP,date);
                if (PlanApp.IsExistBillNo(newBill))
                {
                    if(table.Rows.Count>0)
                    {
                        tag += PlanApp.UpdateTimeDate(newBill, table.Rows[0][0].ToString(), table.Rows[0][1].ToString());
                    }
                }
                else
                {
                    if (table.Rows.Count > 0)
                    {
                        tag += PlanApp.InsertTimeData(newBill, item.DEP, date, table.Rows[0][0].ToString(), table.Rows[0][1].ToString());
                    }
                }
            }

            if (tag > 0)
            {
                return Success("共 " + tag + " 行数据操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult DeleteTimeConData(string keyValue)
        {
            var Ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < Ids.Length; i++)
            {
                tag += PlanApp.DeleteTimeConData(Ids[i]);
            }
            if (tag > 0)
            {
                return Success("成功删除" + tag + "行数据！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult UploadFile()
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

                if (PlanApp.ImportWorkshopExcel(path))
                {
                    if(PlanApp.UpdateWeight()>0)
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

        [HttpPost]
        public ActionResult UploadFileBOM()
        {
            try
            {
                if (Request.Files.Count < 1)
                {
                    return Error("文件未上传");
                }
                var Account = OperatorProvider.Provider.GetCurrent().UserName +"_"+ OperatorProvider.Provider.GetCurrent().LoginIPAddress + "_";
                string filename = Account + ".xls";
                string virtualPath = String.Format("~/BOMTIME/{0}", filename);
                string path = Server.MapPath(virtualPath);
                Request.Files[0].SaveAs(path);

                if (PlanApp.ImportWorkshopExcel(path))
                {
                    if (PlanApp.UpdateBomTime() > 0)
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

        
        #endregion

        #region 车间计划配置
        [HttpGet]
        public ActionResult WorkshopPlanConfigIndex()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult EditWorkPlanForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult CheackEditRole()
        {
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if (role!=null&&role.F_FullName.Contains("车间组长")) {
                return Json(true,JsonRequestBehavior.AllowGet);
            }
            return Json(false,JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetWorkShopPlanConfigList(string ddlState, string ddlLine, string ddlDepartment,string txtNo,string txtNum,string txtDate,string sidx, string sord)
       {
            DataTable table = null; 
            if (ddlState == "N")
            {
                if(!string.IsNullOrEmpty(ddlLine))
                {
                    table = PlanApp.WorkshopNotPlan(ddlDepartment, ddlLine.Substring(0, 4));
                }
            }
            else if (ddlState == "Y")
            {
                if (!string.IsNullOrEmpty(txtNo))
                {
                    string sql = string.Format("(MO_NO LIKE '{0}%' OR MRP_NO LIKE '{0}%' OR NAME_ENG LIKE '{0}%') AND PLANQTY<>ISNULL(FINISHNUM,0)", txtNo.Trim().ToUpper());
                    table = WorkedPlan(null, ddlDepartment, false);
                    DataView dataView = table.DefaultView;
                    dataView.RowFilter = string.Format("(MO_NO LIKE '{0}%' OR MRP_NO LIKE '{0}%' OR NAME_ENG LIKE '{0}%') AND PLANQTY<>ISNULL(FINISHNUM,0)", txtNo.Trim().ToUpper());
                    table = dataView.ToTable();
                }
                else {
                    table = WorkedPlan(txtDate, ddlDepartment, false);
                }
               
            }
            else {
                table = WorkedPlan(txtDate, ddlDepartment, true);
            }
            if (!string.IsNullOrEmpty(sidx)&&!string.IsNullOrEmpty(sord))
            {
                table.DefaultView.Sort = sidx+" "+ sord;
                table = table.DefaultView.ToTable();
            }
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table).ToList();
            return Content(list.ToJson());
        }
        
        private DataTable WorkedPlan(string date, string dep, bool tag)
        {
            DataTable table = PlanApp.WorkedPlan();
            var query = "";
            if (OperatorProvider.Provider.GetCurrent().UserCode.StartsWith("00"))
            {
                if (string.IsNullOrEmpty(date))
                {
                    query = (tag ?
                        ("PLANQTY=FINISHNUM AND DEP LIKE '" + OperatorProvider.Provider.GetCurrent().UserCode + "%'") :
                        ("PLANQTY<>ISNULL(FINISHNUM,0) AND DEP LIKE '" + OperatorProvider.Provider.GetCurrent().UserCode + "%'"));
                }
                else
                {
                    query = (tag ? string.Concat(new string[]
                    {
                        "PLANQTY=FINISHNUM AND PRODUCTDATE='",
                        date,
                        "' AND DEP LIKE '",
                        OperatorProvider.Provider.GetCurrent().UserCode,
                        "%'"
                        }) : string.Concat(new string[]
                        {
                        "PLANQTY<>ISNULL(FINISHNUM,0) AND PRODUCTDATE='",
                        date,
                        "' AND DEP LIKE '",
                        OperatorProvider.Provider.GetCurrent().UserCode,
                        "%'"
                        }));
                }
            }
            else if (string.IsNullOrEmpty(date))
            {
                query = (tag ? ("PLANQTY=FINISHNUM AND DEP LIKE '" + dep + "%'") : ("PLANQTY<>ISNULL(FINISHNUM,0) AND DEP LIKE '" + dep + "%'"));
            }
            else
            {
                query = (tag ? string.Concat(new string[]
                {
                    "PLANQTY=FINISHNUM AND PRODUCTDATE='",
                    date,
                    "' AND DEP LIKE '",
                    dep,
                    "%'"
                }) : string.Concat(new string[]
                {
                    "PLANQTY<>ISNULL(FINISHNUM,0) AND PRODUCTDATE='",
                    date,
                    "' AND DEP LIKE '",
                    dep,
                    "%'"
                }));
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            return table;
        }

        [HttpGet]
        public ActionResult GetProduceLineList(string ddlDepartment, string txtDate)
        {
            DataTable table = PlanApp.ProduceLine(ddlDepartment, txtDate);
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if (role != null && role.F_FullName.Contains("车间组长"))
            {
                var query = "GROUPNO LIKE '" + OperatorProvider.Provider.GetCurrent().UserCode + "%'";
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            }
            return Content(table.ToJson());
        }
        
        [HttpGet]
        public ActionResult GetStatisticsDataList(string txtDate)
        {
            DataTable table = PlanApp.ProduceStatisticsData(txtDate);
            return Content(table.ToJson());
        }

        [HttpGet]
        public ActionResult GetProduceStatisticsDataList(string date)
        {
            var table = PlanApp.ProduceStatisticsData(date);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        /// <summary>
        /// 排产
        /// </summary>
        /// <param name="AllData"></param>
        /// <param name="txtDate"></param>
        /// <param name="ddlLine"></param>
        /// <param name="txtNum"></param>
        /// <param name="ddlState"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SchemeWorkshopProduct(string AllData,DateTime txtDate,string ddlLine,string txtNum,string ddlState)
        {
            var tag = 0;
            DateTime today = DateTime.Parse(DateTime.Today.ToString("yyyy-MM-dd"));
            if (txtDate < today)
            {
                return Error("生产日期不能小于今天.");
            }
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                if (string.IsNullOrEmpty(txtNum))
                {
                    if (ddlState.Equals("N"))
                    {
                        tag += PlanApp.InsertPlanData(ddlLine, txtDate.ToString("yyyy-MM-dd"), decimal.Parse(item.QTY ?? "0") - decimal.Parse(item.QTY_FIN ?? "0") - decimal.Parse(item.PLANNUM ?? "0"), item.MO_NO);
                    }
                    else {
                        tag += PlanApp.UpdateGroup(item.ID,txtDate.ToString("yyyy-MM-dd"), ddlLine);
                    }
                }
                else {
                    decimal proNum = decimal.Parse(txtNum);
                    decimal diff = decimal.Parse(item.QTY ?? "0") - decimal.Parse(item.QTY_FIN ?? "0") - decimal.Parse(item.PLANNUM ?? "0");
                    if (proNum <= diff)
                    {
                        tag += ddlState.Equals("N") ? PlanApp.InsertPlanData(ddlLine, txtDate.ToString("yyyy-MM-dd"), proNum, item.MO_NO)
                            : PlanApp.UpdateGroup(item.ID, txtDate.ToString("yyyy-MM-dd"), ddlLine);
                    }
                    else
                    {
                        return Error("计划数量超出未排产数量！");
                    }
                }
            }
            if(tag>0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult SubmitNumRemark(string ID,string DEP,string MO_NO,string MRP_NO,string NAME_ENG, string NAME, string FINISHNUM, 
            string PLANQTY, string COUNT1, string LONG, string BOXES, string WIDTH, string GROSSWEIGHT, string HIGH, string NETWEIGHT,
            string CUS_OS_NO, string QTY, string QTY_FIN, string PLANNUM, string ACTUALLYMAN, string unusualStopReason, string unusualStopTime,string REMARK)
        {
            var tag = 0; var num=0;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if (role != null && role.F_FullName.Contains("车间组长")) num += int.Parse(FINISHNUM);
            else num+=int.Parse(PLANQTY);
            if (role != null && role.F_FullName.Contains("车间组长"))
            {
                string date = DateTime.Today.ToString("yyMMdd");
                string groupNo = DEP;
                if (groupNo.Length == 3)
                    groupNo = DEP + "00";
                else if (groupNo.Length == 4)
                    groupNo = DEP + "0";
                string initNo = groupNo + date + "01";
                string today = "";
                today = DateTime.Today.ToString("yyyy-MM-dd");
                DataTable table = PlanApp.IsExistNo(today, DEP);
                int count = table.Rows.Count;

                if (count > 0)
                {
                    object printSign = table.Rows[0][1];
                    object no = table.Rows[0][0];
                    if (Object.Equals(no, DBNull.Value) || Object.Equals(no, null))
                    {
                        tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Trim().Replace("'", ""), ACTUALLYMAN, 0, initNo, COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
                    }
                    else
                    {
                        string newNo = groupNo + date + GetSD(DEP);

                        if (printSign.ToString().Equals("Y"))
                        {
                            tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Trim().Replace("'", ""), ACTUALLYMAN, 0, newNo, COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
                        }
                        else
                        {
                            int total = PlanApp.WhetherUpperOrEqualZero(no.ToString());
                            if (total < 10)
                            {
                                tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Trim().Replace("'", ""), ACTUALLYMAN, 0, no.ToString(), COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
                            }
                            else
                            {
                                tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Trim().Replace("'", ""), ACTUALLYMAN, 0, newNo, COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
                            }
                        }
                    }
                }
                else
                {
                    tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Replace("'", ""), ACTUALLYMAN, 0, initNo, COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
                }
            }
            else {
                tag += PlanApp.UpdateNumRemark(ID, num, DEP, MO_NO, FINISHNUM, unusualStopReason, unusualStopTime, REMARK.Replace("'", ""), ACTUALLYMAN, 1, "", COUNT1, LONG,
                WIDTH, HIGH, BOXES, GROSSWEIGHT, NETWEIGHT, CUS_OS_NO);
            }

            if (tag > 0)
            {
                return Success("修改成功！");
            }
            return Error("修改失败！");
        }

        string GetSD(string DEP)
        {
            string date = "";
            date = DateTime.Today.ToString("yyyy-MM-dd");
            DataTable table = PlanApp.IsExistNo(date, DEP.Trim());
            if (table.Rows.Count > 0)
            {
                object no = table.Rows[0][0];
                if (no != null)
                {
                    int lastTwo = int.Parse(no.ToString().Remove(0, 11));
                    int result = 0;
                    if (lastTwo < 9)
                    {
                        result = lastTwo + 1;
                        return "0" + result;
                    }
                    if (lastTwo == 9)
                        return "10";
                    if (lastTwo > 9)
                    {
                        result = lastTwo + 1;
                        return result.ToString();
                    }
                }
            }
            return string.Empty;
        }


        [HttpPost]
        public ActionResult CancelWorkshopProduct(string AllData,string txtCancelReason)
        {
            var tag = 0;
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list) {
                tag += PlanApp.CancelProduce(item.ID,string.IsNullOrEmpty(item.FINISHNUM)?"0": item.FINISHNUM, txtCancelReason, item.MO_NO);
            }
            return Success("共有 " + tag + " 行记录撤消成功！");
        }

        [HttpPost]
        public ActionResult DeleteWorkshopProduct(string AllData)
        {
            var tag = 0;
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                if (string.IsNullOrEmpty(item.FINISHNUM)||double.Parse(item.FINISHNUM)<=0)
                {
                    tag += PlanApp.DeleteData(item.ID);
                }
            }
            return Success("共有 " + tag + " 行记录删除成功！");
        } 
        
        [HttpGet]
        public ActionResult ExportWorkshopProductExcel(string keyValue, string ddlState, string ddlLine, string ddlDepartment, string txtNo, string txtNum, string txtDate)
        {
            try
            {
                DataTable table = null;
                if (ddlState == "N")
                {
                    if (!string.IsNullOrEmpty(ddlLine))
                    {
                        table = PlanApp.WorkshopNotPlan(ddlDepartment, ddlLine.Substring(0, 4));
                        table.Columns.Remove("PRODUCTDATE");
                        table.Columns.Remove("HUMAN");
                        table.Columns.Remove("RESTNUM");
                        table.Columns.Remove("PLANQTY");
                        table.Columns.Remove("PLANTIME");
                        table.Columns.Remove("FINISHNUM");
                        table.Columns.Remove("REMARK");
                        table.Columns.Remove("ACTUALLYMan");
                        table.Columns.Remove("COUNT1");
                    }
                }
                else if (ddlState == "Y")
                {
                    if (!string.IsNullOrEmpty(txtNo))
                    {
                        table = WorkedPlan(null, ddlDepartment, true);
                        table = Supplier.Code.ExtTable.GetDataFilter(table, "(MO_NO LIKE '{0}%' OR MRP_NO LIKE '{0}%' OR NAME_ENG LIKE '{0}%') AND PLANQTY<>ISNULL(FINISHNUM,0)");
                    }
                    else
                    {
                        table = WorkedPlan(txtDate, ddlDepartment, false);
                    }
                    table.Columns.Remove("CUS_OS_NO");
                    table.Columns.Remove("ACTUALLYMan");
                    table.Columns.Remove("COUNT1");
                    table.Columns.Remove("TOTALTIME");
                    table.Columns.Remove("MF_MO_REM");
                    table.Columns.Remove("QTY_FIN");
                    table.Columns.Remove("PLANNUM");
                    table.Columns.Remove("RESTNUM");
                    table.Columns.Remove("FINISHNUM");
                }
                else
                {
                    table = WorkedPlan(txtDate, ddlDepartment, false);
                    table.Columns.Remove("CUS_OS_NO");
                    table.Columns.Remove("ACTUALLYMan");
                    table.Columns.Remove("COUNT1");
                    table.Columns.Remove("TOTALTIME");
                    table.Columns.Remove("MF_MO_REM");
                    table.Columns.Remove("QTY_FIN");
                    table.Columns.Remove("PLANNUM");
                    table.Columns.Remove("RESTNUM");
                    table.Columns.Remove("FINISHNUM");
                }
                table.Columns.Remove("LONG");
                table.Columns.Remove("WIDTH");
                table.Columns.Remove("HIGH");
                #region 修改列名 删除列

                if (table.Columns["PRODUCTDATE"]!=null)
                {
                    table.Columns["PRODUCTDATE"].ColumnName = "生产日期";
                }
                if (table.Columns["HUMAN"] != null)
                {
                    table.Columns["HUMAN"].ColumnName = "人数";
                }
                if (table.Columns["RESTNUM"] != null)
                {
                    table.Columns["RESTNUM"].ColumnName = "待生产数";
                }
                if (table.Columns["PLANQTY"] != null)
                {
                    table.Columns["PLANQTY"].ColumnName = "计划数量";
                }
                if (table.Columns["PLANTIME"] != null)
                {
                    table.Columns["PLANTIME"].ColumnName = "计划工时";
                }
                if (table.Columns["FINISHNUM"] != null)
                {
                    table.Columns["FINISHNUM"].ColumnName = "已完工量";
                }
                if (table.Columns["REMARK"] != null)
                {
                    table.Columns["REMARK"].ColumnName = "备注";
                }
                if (table.Columns["ACTUALLYMan"] != null)
                {
                    table.Columns["ACTUALLYMan"].ColumnName = "实际人数";
                }
                if (table.Columns["LONG"] != null)
                {
                    table.Columns["LONG"].ColumnName = "长";
                }
                if (table.Columns["WIDTH"] != null)
                {
                    table.Columns["WIDTH"].ColumnName = "宽";
                }
                if (table.Columns["HIGH"] != null)
                {
                    table.Columns["HIGH"].ColumnName = "高";
                }
                if (table.Columns["COUNT1"] != null)
                {
                    table.Columns["COUNT1"].ColumnName = "每箱数量";
                }
                if (table.Columns["QTY_FIN"] != null)
                {
                    table.Columns["QTY_FIN"].ColumnName = "已缴库量";
                }
                if (table.Columns["PLANNUM"] != null)
                {
                    table.Columns["PLANNUM"].ColumnName = "已排产量";
                }
                if (table.Columns["TOTALTIME"] != null)
                {
                    table.Columns["TOTALTIME"].ColumnName = "总工时(H)";
                }
                if (table.Columns["MF_MO_REM"] != null)
                {
                    table.Columns["MF_MO_REM"].ColumnName = "计划备注";
                }
                if (table.Columns["CUS_OS_NO"] != null)
                {
                    table.Columns["CUS_OS_NO"].ColumnName = "客户订单";
                }
                table.Columns["DEP"].ColumnName="组别" ;
                table.Columns["MO_NO"].ColumnName="制令单号";
                table.Columns["MRP_NO"].ColumnName= "成品编码";
                table.Columns["NAME_ENG"].ColumnName = "产品型号";
                table.Columns["NAME"].ColumnName="中文名称";
                table.Columns["QTY"].ColumnName="订单数" ;
                table.Columns["UNITTIME"].ColumnName = "标准工时(H)";
                table.Columns["NEED_DD"].ColumnName= "需求 日期"  ;
                table.Columns["NEW_ML_NO"].ColumnName = "领料单号"   ;
                table.Columns.Remove("ID");
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);
                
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

        #region 生产日报表
        [HttpGet]
        public ActionResult ProductionDayReportIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetProduceDailyReportList(Pagination pagination, string depart,string line, string date)
        {
            var table = PlanApp.ProduceDailyReport(depart, date);
            if (!string.IsNullOrEmpty(line))
            {
                table = Supplier.Code.ExtTable.GetDataFilter(table, "GROUPNO LIKE '" + line + "%'");
            }
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult ExportProduceDailyReportExcel(string keyValue, string depart, string line, string date)
        {
            try
            {
                var table = PlanApp.ProduceDailyReport(depart, date);
                if (!string.IsNullOrEmpty(line))
                {
                    table = Supplier.Code.ExtTable.GetDataFilter(table, "GROUPNO LIKE '" + line + "%'");
                }

                #region 修改列名 删除列
                table.Columns["PRODUCEDATE"].ColumnName = "生产日期";
                table.Columns["GROUPNO"].ColumnName = "线别" ;
                table.Columns["MRP_NO"].ColumnName = "成品编码";
                table.Columns["MONO"].ColumnName = "制令单号"   ;
                table.Columns["NAME_ENG"].ColumnName = "产品型号";
                table.Columns["PLANNUM"].ColumnName = "计划数量"   ;
                table.Columns["PLANTIME"].ColumnName = "计划工时(h)";
                table.Columns["ACTUALLYNUM"].ColumnName = "实际数量"   ;
                table.Columns["ACTTIME"].ColumnName = "实际工时(h)";
                table.Columns["PRO_RTO"].ColumnName = "生产效率(%)";
                table.Columns["ACTUALLYMAN"].ColumnName = "实际人数"  ;
                table.Columns["UNUSUALSTOPTIME"].ColumnName = "异常时间(h)";
                table.Columns["UNUSUALSTOPREASON"].ColumnName = "异常原因"   ;
                table.Columns["REMARK"].ColumnName = "备注";
                table.Columns.Remove("ID");
                table.Columns.Remove("BIL_ID");
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);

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

        #region 产品入库单打印
        [HttpGet]
        public ActionResult ProductPrintIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetProductPrintList(Pagination pagination, string startDate, string endDate, string tag, string proType)
        {
            var table = PlanApp.ProducePrint(OperatorProvider.Provider.GetCurrent().UserCode,startDate,endDate,tag,proType);
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult ProductPrint(string keyValue, string proType)
        {
            string page = "";
            var Ids = keyValue.Split(',');
            for (int i = 0; i < Ids.Length; i++)
            {
                PlanApp.PrintTag(Ids[i], proType);
            }
            if (proType == "1")
            {
                page = "/ReportViews/FinishPrint.aspx";
            }
            else {
                page = "/ReportViews/MidFinishPrint.aspx";
            }
            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(page, sw, true);
                return Content(sw.ToString());
            }
            
        }

        [HttpGet]
        public ActionResult PartiallyPreparedProductPrint(string keyValue, string proType)
        {
            var table = PlanApp.PartiallyPreparedProductBill(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table);
            var noList = (from l in list
                          group l by new { l.REGOODNO, l.GROUPNO, l.PRODUCEDATE } into g
                          select new ProductionPlan
                          {
                              PRODUCEDATE = g.Key.PRODUCEDATE,
                              GROUPNO = g.Key.GROUPNO,
                              REGOODNO = g.Key.REGOODNO
                          }).ToList();
            foreach (var item in noList)
            {
                item.PrintItems = (from l in list
                                   where l.REGOODNO == item.REGOODNO
                                   select l).ToList();
                PlanApp.PrintTag(item.REGOODNO, proType);
            }
            return View(noList);
        }

        [HttpGet]
        public ActionResult FinishedProductPrint(string keyValue,string proType)
        {
            var table = PlanApp.FinishedProductBill(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table);
            var noList = (from l in list
                     group l by new { l.REGOODNO, l.GROUPNO, l.PRODUCEDATE } into g
                     select new ProductionPlan
                     {
                         PRODUCEDATE = g.Key.PRODUCEDATE,
                         GROUPNO = g.Key.GROUPNO,
                         REGOODNO = g.Key.REGOODNO
                     }).ToList();
            foreach (var item in noList)
            {
                item.PrintItems = (from l in list
                                  where l.REGOODNO == item.REGOODNO
                                  select l).ToList();

                PlanApp.PrintTag(item.REGOODNO, proType);
            }
            return View(noList);
        }

        [HttpGet]
        public ActionResult ExportFinishExcel(string keyValue, string proType)
        {
            try
            {
                DataTable table = null;

                if (proType == "1")
                {
                    table = PlanApp.FinishedProductBill(keyValue);
                    table.Columns.Add("外箱尺寸", Type.GetType("System.String")).SetOrdinal(8);
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(table.Rows[i]["LONG"].ToString()) &&
                            !string.IsNullOrEmpty(table.Rows[i]["WIDTH"].ToString())
                            && !string.IsNullOrEmpty(table.Rows[i]["HIGH"].ToString()))
                        {
                            table.Rows[i]["外箱尺寸"] = table.Rows[i]["LONG"].ToString() + "×"
                                + table.Rows[i]["WIDTH"].ToString() + "×" + table.Rows[i]["HIGH"].ToString();
                        }
                    }
                    table.Columns["NAME_ENG"].ColumnName = "产品型号或名称";
                    table.Columns["ACTUALLYNUM"].ColumnName = "入库数量";
                    table.Columns["COUNT1"].ColumnName = "每箱数量";
                    table.Columns["PCSNUM"].ColumnName = "箱数";
                    table.Columns["GROWEI"].ColumnName = "毛重";
                    table.Columns["NETWEI"].ColumnName = "净重";
                    table.Columns["CUS_OS_NO"].ColumnName = "PO#";
                    table.Columns.Remove("LONG");
                    table.Columns.Remove("WIDTH");
                    table.Columns.Remove("HIGH");
                }
                else {
                    table = PlanApp.PartiallyPreparedProductBill(keyValue);
                    table.Columns["MONO"].SetOrdinal(0);
                    table.Columns.Add("产品型号/规格/加工内容", Type.GetType("System.String")).SetOrdinal(3);
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        table.Rows[i]["产品型号/规格/加工内容"] = table.Rows[i]["NAME_ENG"].ToString() + "/"
                                + table.Rows[i]["SPC"].ToString() + "/" + table.Rows[i]["REM"].ToString();
                    }
                    table.Columns["NAME"].ColumnName = "产品名称‎";
                    table.Columns["ACTUALLYNUM"].ColumnName = "数量‎";
                    table.Columns["SGENO"].ColumnName = "库位‎"; 
                    table.Columns.Remove("NAME_ENG");
                    table.Columns.Remove("SPC");
                    table.Columns.Remove("REM");
                }
                
                #region 修改列名 删除列
                table.Columns["PRODUCEDATE"].ColumnName = "入库日期";
                table.Columns["GROUPNO"].ColumnName = "生产单位";
                table.Columns["REGOODNO"].ColumnName = "NO";
                table.Columns["MRP_NO"].ColumnName = "物料编码";
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["MONO"].ColumnName = "制令单号";
                table.Columns.Remove("ID");
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                string fileName = Supplier.Code.FileHelper.InitFileName("");

                string savePath = path + fileName;

                if (proType == "1")
                {
                    new NPOIExcel().ExportFinishPrint(table, "成品入库单", fileName, savePath);
                }
                else {
                    new NPOIExcel().ExportPartialPrint(table, "产品入库单", fileName, savePath);
                }

                return Content(savePath);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }
        #endregion

        #region 菲律宾物料交接表
        public ActionResult TLPProductPrintIndex()
        {
            return View();
        }

        public ActionResult TLPProductPrint(string keyValue)
        {
            var table = PlanApp.TLPProductBill(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table);
            var noList = (from l in list
                          group l by new { l.PONO } into g
                          select new ProductionPlan
                          {
                              PONO = g.Key.PONO,
                              GROUPNO = list[0].GROUPNO,
                              PRODUCEDATE = list[0].PRODUCEDATE
                          }).ToList();
            foreach (var item in noList)
            {
                item.PrintItems = (from l in list
                                   where l.PONO == item.PONO
                                   select l).ToList();

                PlanApp.TLPPrintTag(item.PONO);
            }
            return View(noList);
        }

        [HttpPost]
        public ActionResult UpdateTLPRemark(string AllData)
        {
            var list = JsonConvert.DeserializeObject<List<ProductionPlan>>(HttpUtility.UrlDecode(AllData));
            if (PlanApp.UpdateTLPRemark(list)>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpGet]
        public ActionResult GetTLPProductPrintList(Pagination pagination,string poNo, string startDate, string endDate, string tag)
        {
            var table = PlanApp.TLPProducePrint(startDate, endDate);
            if (!string.IsNullOrEmpty(poNo))
            {
                table = Supplier.Code.ExtTable.GetDataFilter(table, " PONO LIKE '" + poNo + "%'");
            }
            if (!string.IsNullOrEmpty(tag))
            {
                table = Supplier.Code.ExtTable.GetDataFilter(table, tag=="N"? " TLPPRINTTAG ='N' OR TLPPRINTTAG IS NULL OR TLPPRINTTAG='' " : " TLPPRINTTAG='Y'");
            }
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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

        public ActionResult ExportTLPExcel(string keyValue)
        {
            // 1. 复用打印页面的数据查询逻辑
            var dataList = GetPrintData(keyValue);

            // 2. 创建Excel工作簿（.xlsx格式）
            IWorkbook workbook = new XSSFWorkbook();

            // 3. 为每个PONO生成一个工作表
            foreach (var model in dataList)
            {
                ISheet sheet = workbook.CreateSheet($"交接表_{model.PONO}");

                // 4. 构建表格内容
                int rowIndex = SetTitleStyle(sheet, model);
                rowIndex = SetHeaderStyle(sheet, rowIndex);
                rowIndex = FillDataRows(sheet, model, rowIndex);
                SetFooterStyle(sheet, rowIndex);
                AdjustColumnWidth(sheet);
            }
            string path = HttpContext.Server.MapPath("/Excel/");

            string fileName = Supplier.Code.FileHelper.InitFileName("");

            string savePath = path + fileName;
            // 5. 输出Excel文件
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            var buf = stream.ToArray();
            //保存为Excel文件
            //创建文件
            using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
            {
                fs.Write(buf, 0, buf.Length);
                fs.Flush();
            }
            return Content(savePath);
        }

        /// <summary>
        /// 获取打印数据（复用TLPProductPrint的逻辑）
        /// </summary>
        private List<ProductionPlan> GetPrintData(string keyValue)
        {
            var table = PlanApp.TLPProductBill(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table);
            var noList = (from l in list
                          group l by new { l.PONO } into g
                          select new ProductionPlan
                          {
                              PONO = g.Key.PONO,
                              GROUPNO = list.FirstOrDefault()?.GROUPNO ?? "",
                              PRODUCEDATE = list.FirstOrDefault()?.PRODUCEDATE ?? "",
                              PrintItems = list.Where(l => l.PONO == g.Key.PONO).ToList()
                          }).ToList();

            // 执行打印标记（与打印页面保持一致）
            foreach (var item in noList)
            {
                PlanApp.TLPPrintTag(item.PONO);
            }

            return noList;
        }

        #region Excel样式与内容构建方法

        /// <summary>
        /// 设置标题部分（公司名称、表格标题、生产单位和日期）
        /// </summary>
        private int SetTitleStyle(ISheet sheet, ProductionPlan model)
        {
            int rowIndex = 0;

            // 1. 公司名称
            IRow companyRow = sheet.CreateRow(rowIndex++);
            ICell companyCell = companyRow.CreateCell(0);
            companyCell.SetCellValue("广州雄义精密五金有限公司");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 15));
            companyCell.CellStyle = GetTitleCellStyle(sheet.Workbook);

            // 2. 表格标题
            IRow titleRow = sheet.CreateRow(rowIndex++);
            ICell titleCell = titleRow.CreateCell(0);
            titleCell.SetCellValue("菲律宾物料交接表");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(1, 1, 0, 15));
            titleCell.CellStyle = GetTitleCellStyle(sheet.Workbook);

            // 3. 生产单位和入库日期
            IRow infoRow = sheet.CreateRow(rowIndex++);
            infoRow.CreateCell(0).SetCellValue("生产单位：");
            infoRow.CreateCell(1).SetCellValue(model.GROUPNO);
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(2, 2, 2, 10));

            infoRow.CreateCell(11).SetCellValue("入库日期：");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(2, 2, 11, 12));
            infoRow.CreateCell(13).SetCellValue(
                !string.IsNullOrEmpty(model.PRODUCEDATE)
                    ? DateTime.Parse(model.PRODUCEDATE).ToString("yyyy-MM-dd")
                    : ""
            );
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(2, 2, 13, 15));

            // 设置信息行样式
            ICellStyle infoStyle = GetInfoCellStyle(sheet.Workbook);
            for (int i = 0; i <= 15; i++)
            {
                if (infoRow.GetCell(i) == null) infoRow.CreateCell(i);
                infoRow.Cells[i].CellStyle = infoStyle;
            }
            infoRow.Cells[11].CellStyle.Alignment = HorizontalAlignment.Right;
            infoRow.Cells[12].CellStyle.Alignment = HorizontalAlignment.Center;

            return rowIndex;
        }

        /// <summary>
        /// 设置表头样式
        /// </summary>
        private int SetHeaderStyle(ISheet sheet, int rowIndex)
        {
            IRow headerRow = sheet.CreateRow(rowIndex++);
            string[] headers = {
                "物料编码", "产品型号或名称", "规格", "单位", "入库数量",
                "每箱数量", "箱数", "毛重", "净重", "长", "宽", "高",
                "制令单号", "PO#", "流水号", "外铁框编号"
            };

            ICellStyle headerStyle = GetHeaderCellStyle(sheet.Workbook);
            for (int i = 0; i < headers.Length; i++)
            {
                ICell cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            return rowIndex;
        }

        /// <summary>
        /// 填充数据行
        /// </summary>
        private int FillDataRows(ISheet sheet, ProductionPlan model, int rowIndex)
        {
            ICellStyle dataStyle = GetDataCellStyle(sheet.Workbook);

            foreach (var item in model.PrintItems)
            {
                IRow dataRow = sheet.CreateRow(rowIndex++);

                // 按顺序填充16列数据
                dataRow.CreateCell(0).SetCellValue(item.MRP_NO);
                dataRow.CreateCell(1).SetCellValue(item.NAME_ENG);
                dataRow.CreateCell(2).SetCellValue(item.SPC);
                dataRow.CreateCell(3).SetCellValue(item.UT);
                dataRow.CreateCell(4).SetCellValue(item.ACTUALLYNUM.ToString());
                dataRow.CreateCell(5).SetCellValue(item.COUNT1.ToString());
                dataRow.CreateCell(6).SetCellValue(item.PCSNUM.ToString());
                dataRow.CreateCell(7).SetCellValue(item.GROWEI.ToString());
                dataRow.CreateCell(8).SetCellValue(item.NETWEI.ToString());
                dataRow.CreateCell(9).SetCellValue(item.LONG.ToString());
                dataRow.CreateCell(10).SetCellValue(item.WIDTH.ToString());
                dataRow.CreateCell(11).SetCellValue(item.HIGH.ToString());
                dataRow.CreateCell(12).SetCellValue(item.MONO);
                dataRow.CreateCell(13).SetCellValue(item.PONO);

                // 流水号取后8位
                dataRow.CreateCell(14).SetCellValue(
                    !string.IsNullOrEmpty(item.REGOODNO) && item.REGOODNO.Length >= 8
                        ? item.REGOODNO.Substring(item.REGOODNO.Length - 8)
                        : item.REGOODNO ?? ""
                );

                dataRow.CreateCell(15).SetCellValue(item.REMARK);

                // 应用样式
                foreach (var cell in dataRow.Cells)
                {
                    cell.CellStyle = dataStyle;
                }
            }

            return rowIndex;
        }

        /// <summary>
        /// 设置页脚（制单、QC、仓库签字区域）
        /// </summary>
        private void SetFooterStyle(ISheet sheet, int rowIndex)
        {
            IRow footerRow = sheet.CreateRow(rowIndex);
            ICellStyle footerStyle = GetFooterCellStyle(sheet.Workbook);

            footerRow.CreateCell(0).SetCellValue("制单：");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(rowIndex, rowIndex, 1, 3));

            footerRow.CreateCell(4).SetCellValue("QC：");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(rowIndex, rowIndex, 5, 12));

            footerRow.CreateCell(13).SetCellValue("仓库：");
            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(rowIndex, rowIndex, 14, 15));

            // 填充空单元格并应用样式
            for (int i = 0; i < 16; i++)
            {
                if (footerRow.GetCell(i) == null)
                {
                    footerRow.CreateCell(i);
                }
                footerRow.Cells[i].CellStyle = footerStyle;
            }
        }

        /// <summary>
        /// 调整列宽
        /// </summary>
        private void AdjustColumnWidth(ISheet sheet)
        {
            sheet.SetColumnWidth(0, 12 * 256);  // 物料编码
            sheet.SetColumnWidth(1, 18 * 256);  // 产品型号或名称
            sheet.SetColumnWidth(2, 12 * 256);  // 规格
            sheet.SetColumnWidth(3, 6 * 256);   // 单位
            sheet.SetColumnWidth(4, 8 * 256);   // 入库数量
            sheet.SetColumnWidth(5, 8 * 256);   // 每箱数量
            sheet.SetColumnWidth(6, 6 * 256);   // 箱数
            sheet.SetColumnWidth(7, 6 * 256);   // 毛重
            sheet.SetColumnWidth(8, 6 * 256);   // 净重
            sheet.SetColumnWidth(9, 6 * 256);   // 长
            sheet.SetColumnWidth(10, 6 * 256);  // 宽
            sheet.SetColumnWidth(11, 6 * 256);  // 高
            sheet.SetColumnWidth(12, 12 * 256); // 制令单号
            sheet.SetColumnWidth(13, 12 * 256); // PO#
            sheet.SetColumnWidth(14, 10 * 256); // 流水号
            sheet.SetColumnWidth(15, 12 * 256); // 外铁框编号
        }

        #endregion

        #region 样式定义方法

        private ICellStyle GetTitleCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            IFont font = workbook.CreateFont();
            font.FontName = "SimHei";
            font.FontHeightInPoints = 18;
            font.Boldweight = (short)FontBoldWeight.Normal;
            style.SetFont(font);
            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            return style;
        }

        private ICellStyle GetInfoCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            IFont font = workbook.CreateFont();
            font.FontName = "SimHei";
            font.FontHeightInPoints = 13;
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            return style;
        }

        private ICellStyle GetHeaderCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            style.BorderTop = BorderStyle.Thin;
            style.BorderBottom = BorderStyle.Thin;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;

            IFont font = workbook.CreateFont();
            font.FontName = "SimHei";
            font.FontHeightInPoints = 13;
            style.SetFont(font);

            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            return style;
        }

        private ICellStyle GetDataCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            style.BorderTop = BorderStyle.Thin;
            style.BorderBottom = BorderStyle.Thin;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;

            IFont font = workbook.CreateFont();
            font.FontName = "SimHei";
            font.FontHeightInPoints = 13;
            style.SetFont(font);

            style.VerticalAlignment = VerticalAlignment.Center;
            return style;
        }

        private ICellStyle GetFooterCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            style.BorderTop = BorderStyle.Thin;
            style.BorderBottom = BorderStyle.Thin;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;

            IFont font = workbook.CreateFont();
            font.FontName = "SimHei";
            font.FontHeightInPoints = 13;
            style.SetFont(font);

            style.VerticalAlignment = VerticalAlignment.Center;
            return style;
        }

        #endregion

        #endregion
    }
}
