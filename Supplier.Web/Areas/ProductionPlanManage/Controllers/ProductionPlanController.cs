using Supplier.Application.ProductionPlanManage;
using Supplier.Application.SystemManage;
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

namespace Supplier.Web.Areas.ProductionPlanManage.Controllers
{
    [HandlerLogin]
    public class ProductionPlanController : ControllerBase
    {
        //
        // GET: /ProductionPlanManage/ProductionPlan/
        ProductionPlanApp planApp = new ProductionPlanApp();

        #region 生产计划配置
        /// <summary>
        /// 生产计划配置
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult PlanningConfigIndex()
        {
            return View();
        }

        /// <summary>
        /// 增加
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ProPlanConfForm()
        {
            return View();
        }

        [HttpGet]
        [HandlerAjaxOnly]
        public ActionResult GetTreeJson()
        {
            var table=planApp.BindParentPriority();
            var treeList = new List<TreeViewModel>();
            foreach (DataRow item in table.Rows)
            {
                TreeViewModel tree = new TreeViewModel();
                tree.id = item[0].ToString();
                tree.text = item[0].ToString();
                tree.value = item[1].ToString();
                tree.parentId = "0";
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = true;
                tree.showcheck = true;
                treeList.Add(tree);
                BindTreeChild(table, tree, treeList);
            }
            return Content(treeList.TreeViewJson());
        }

        private void BindTreeChild(DataTable dt, TreeViewModel parent, List<TreeViewModel> treeList)
        {
            foreach (DataRowView dataRowView in new DataView(planApp.BindPriority())
            {
                RowFilter = "BILL_PRI=" + parent.value
            })
            {
                string text = dataRowView[1].ToString();
                string text2 = DateTime.Parse(dataRowView[2].ToString()).ToShortDateString();
                TreeViewModel treeNode = new TreeViewModel();
                // treeNode.ToolTip = "型号 | 交期\n" + text + " | " + text2;
                treeNode.id = Guid.NewGuid().ToString();
                treeNode.text = text + " | " + text2;
                treeNode.value = dataRowView[0].ToString();
                treeNode.showcheck = true;
                treeNode.cascadecheck = false;
                treeNode.parentId = parent.id;
                if (dataRowView[5].Equals("Y"))
                {
                   // parentTn.Checked = true;
                    //treeNode.Checked = true;
                }
                if (dataRowView[6].Equals("Y"))
                {
                    parent.isexpand = true;
                   // treeNode.Checked = true;
                }
                treeList.Add(treeNode);
            }
        }

        /// <summary>
        /// 生产计划配置列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetProductionPlanList(string customer, string prdNo, string engNo, string startDate, string endDate)
        {
            var table = planApp.ProPlanConfigureData();
            var query = "1=1 ";
            if(!string.IsNullOrEmpty(customer))
            {
                query += " AND SNM = '" + customer + "'";
            }
            if (!string.IsNullOrEmpty(prdNo))
            {
                query += " AND PRD_NO LIKE '%" + prdNo + "%'";
            }
            if (!string.IsNullOrEmpty(engNo))
            {
                query += " AND NAME_ENG LIKE '%" + engNo + "%'";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                query += " AND EST_DD >= '" + startDate.Trim() + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                query += " AND EST_DD <= '" + endDate.Trim() + "'";
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            
            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table).ToList();
            
            return Content(list.ToJson());
        }

        [HttpPost]
        public ActionResult SumbitProPlanProForm(ProductionPlan plan)
        {
            plan.BILL_PRI = (planApp.GetLastPriId()+1).ToString();
            plan.FIRST_ID = "1";
            var tag = planApp.AddProductionPlan(plan.PRI_NO, plan.CUS_OS_NO,plan.BOM_NO,plan.PRD_NO,plan.SO_QTY,plan.PLAN_DD,plan.BILL_PRI,plan.FIRST_ID);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult DeleteNodeForm(string keyValue)
        {
            string[] ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                tag = planApp.DeletePlanConfig(ids[i]);
            }
            return Success("已删除" + tag + "条记录");

        }

        //[HttpPost]
        //public ActionResult DeleteProPlanProForm(string keyValue)
        //{
        //    string[] ids = keyValue.Split(',');
        //    var tag = 0;
        //    for (int i = 0; i < ids.Length; i++)
        //    {
        //        var id = ids[i];
        //        tag = planApp.DeletePlanConfig(ids[i]);
        //    }
        //    return Success("已删除" + tag + "条记录");
           
        //}

        [HttpPost]
        public ActionResult DeleteProPlanData()
        {
            planApp.DeleteLastData();
            return Success("删除成功！");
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
                    if(planApp.ImportExcel(path))
                    {
                        return Success("操作成功！");
                    }
                    return Error("数据导入失败！");
                }
                else
                {
                    return Error("文件上传失败！");
                }
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        #endregion

        #region 生产计划查询
        [HttpGet]
        public ActionResult PlanningQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPlanningQueryList(Pagination pagination,string tag, string startDate, string endDate, string prdNo)
        {
            var table = planApp.GetProductionPlanData(tag,startDate,endDate,prdNo);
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

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="keyValue"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="prdNo"></param>
        /// <param name="supplier"></param>
        /// <param name="qualityMan"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ExportExcel(string keyValue, string tag, string startDate, string endDate, string prdNo)
        {
            try
            {
                var table = planApp.GetProductionPlanData(tag, startDate, endDate, prdNo);

                table.Columns.Add("news_id_str", Type.GetType("System.String"));

                for (int i = 0; i < table.Rows.Count; i++)
                {
                    DataRow row = table.Rows[i];
                    switch (row["news_id"].ToIntOrNull()) {
                        case null:
                            table.Rows[i]["news_id_str"] = "";
                            break;
                        case 0:
                            table.Rows[i]["news_id_str"] = "待料中";
                            break;
                        case 1:
                            table.Rows[i]["news_id_str"] = row["status"].ToInt()==1? "已回货" : "已生产";
                            break;
                        case 2:
                            table.Rows[i]["news_id_str"] = "生产中";
                            break;
                        case 4:
                            table.Rows[i]["news_id_str"] = "已出货";
                            break;
                        default:
                            table.Rows[i]["news_id_str"] = "可生产";
                            break;
                    }
                }

                #region 修改列名 删除列
                table.Columns["pri_id"].ColumnName = "计划单项次";
                table.Columns["jh_no"].ColumnName = "计划单号";
                table.Columns["cus_os_no"].ColumnName = "客户订单";
                table.Columns["bom_no"].ColumnName = "配方号";
                table.Columns["itm"].ColumnName = "项次";
                table.Columns["prd_no"].ColumnName = "物料编码";
                table.Columns["prd_name"].ColumnName = "物料名称";
                table.Columns["name_eng"].ColumnName = "型号";
                table.Columns["snm"].ColumnName = "表面要求";
                table.Columns["qty"].ColumnName = "单位用量";
                table.Columns["los_rto"].ColumnName = "损耗率";
                table.Columns["ut"].ColumnName = "单位";
                table.Columns["need_qty"].ColumnName = "需求量";
                table.Columns["sqty"].ColumnName = "仓存量";
                table.Columns["prd_no_chg"].ColumnName = "替代品";
                table.Columns["plan_dd"].ColumnName = "开工日期";
                table.Columns["end_dd"].ColumnName = "完工日期";
                table.Columns["need_days"].ColumnName = "前置天数";
                table.Columns["need_dd"].ColumnName = "需求提前期";
                table.Columns["news_id_str"].ColumnName = "提　示";

                table.Columns["mo_no"].ColumnName = "单号";
                table.Columns["pro_qty"].ColumnName = "生产量";
                table.Columns["qty_ml"].ColumnName = "已发量";
                table.Columns["qty_fin"].ColumnName = "已交量";
                table.Columns["qty_rk"].ColumnName = "在检量";

                table.Columns["est_dd"].ColumnName = "交期";
                table.Columns["name"].ColumnName = "生产部门";
                table.Columns["new_ml_no"].ColumnName = "领料单";
                table.Columns["cg_name"].ColumnName = "采购员";
                table.Columns.Remove("news_id");
                table.Columns.Remove("status");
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
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        #endregion

        #region 采购欠料表
        [HttpGet]
        public ActionResult PurchaseShortageIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPurchaseShortageList(Pagination pagination,string condition, string selectValue, string startDate, string endDate, string yearWeek, string weekFirstDay, string weekLastDay)
        {
            var table = planApp.LackOfDetail();
            var userName = OperatorProvider.Provider.GetCurrent().UserName;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            string b = Supplier.Code.Ext.WeekOfYear(DateTime.Parse(DateTime.Today.ToShortDateString())).ToString();
            string a = string.Empty;
            if (!string.IsNullOrEmpty(yearWeek))
            {
                a = yearWeek.Substring(4, (yearWeek.Length == 5) ? 1 : 2);
            }
            var query = " 1=1 ";

            #region 筛选条件
            if (!string.IsNullOrEmpty(selectValue))
            {
                switch (selectValue)
                {
                    case "0":
                        if(!string.IsNullOrEmpty(condition))
                        {
                            query += " AND PRD_NO LIKE '%" + condition + "%'";
                            if (!string.IsNullOrEmpty(yearWeek))
                            {
                                query += (a == b) ? " AND NEED_DATE <= '" + weekLastDay + "'" : " AND NEED_DATE>='" + weekFirstDay + "' AND NEED_DATE<='" + weekLastDay + "'";
                            }
                        }
                        break;
                    case "1":
                        if (!string.IsNullOrEmpty(condition))
                        {
                            query += " AND NAME LIKE '%" + condition + "%'";
                        }
                        break;
                    case "2":
                        if (!string.IsNullOrEmpty(condition))
                        {
                            query += " AND SNM LIKE '%" + condition + "%'";
                        }
                        break;
                    case "3":
                        if (!string.IsNullOrEmpty(startDate))
                        {
                            query += " AND NEED_DATE>='" + startDate + "'";
                        }
                        if (!string.IsNullOrEmpty(endDate))
                        {
                            query += " AND NEED_DATE<='" + endDate + "'";
                        }
                        break;
                }
            }

            if (role!=null&&role.F_FullName.Equals("采购"))
            {
                query += " AND NAME='" + userName + "'";
            }
            #endregion
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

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

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="keyValue"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="prdNo"></param>
        /// <param name="supplier"></param>
        /// <param name="qualityMan"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ExportPurchaseShortageExcel(string keyValue, string condition, string selectValue, string startDate, string endDate, string yearWeek, string weekFirstDay, string weekLastDay)
        {
            try
            {
                var table = planApp.LackOfDetail();
                var loginId = OperatorProvider.Provider.GetCurrent().UserCode;
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                string b = Supplier.Code.Ext.WeekOfYear(DateTime.Parse(DateTime.Today.ToShortDateString())).ToString();
                string a = string.Empty;
                if (!string.IsNullOrEmpty(yearWeek))
                {
                    a = yearWeek.Substring(4, (yearWeek.Length == 5) ? 1 : 2);
                }
                var query = " 1=1 ";

                #region 筛选条件
                if (!string.IsNullOrEmpty(selectValue))
                {
                    switch (selectValue)
                    {
                        case "0":
                            if (!string.IsNullOrEmpty(condition))
                            {
                                query += " AND PRD_NO LIKE '%" + condition + "%'";
                                if (!string.IsNullOrEmpty(yearWeek))
                                {
                                    query += (a == b) ? " AND NEED_DATE <= '" + weekLastDay + "'" : " AND NEED_DATE>='" + weekFirstDay + "' AND NEED_DATE<='" + weekLastDay + "'";
                                }
                            }
                            break;
                        case "1":
                            if (!string.IsNullOrEmpty(condition))
                            {
                                query += " AND NAME LIKE '%" + condition + "%'";
                            }
                            break;
                        case "2":
                            if (!string.IsNullOrEmpty(condition))
                            {
                                query += " AND SNM LIKE '%" + condition + "%'";
                            }
                            break;
                        case "3":
                            if (!string.IsNullOrEmpty(startDate))
                            {
                                query += " AND NEED_DATE>='" + startDate + "'";
                            }
                            if (!string.IsNullOrEmpty(endDate))
                            {
                                query += " AND NEED_DATE<='" + endDate + "'";
                            }
                            break;
                    }
                }

                if (role != null && role.F_FullName.Equals("采购") && !(selectValue == "1" && !string.IsNullOrEmpty(condition)))
                {
                    query += " AND NAME='" + loginId + "'";
                    if (selectValue == "0")
                    {
                        query += " OR NAME IS NULL ";
                    }
                }
                #endregion
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["prd_no"].ColumnName = "物料编码";
                table.Columns["prd_name"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["NEED_QTY"].ColumnName = "需求量";
                table.Columns["NEED_DATE"].ColumnName = "需求日";
                table.Columns["MO_NO"].ColumnName = "单号";
                table.Columns["ITM"].ColumnName = "项次";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["SO_CLASS"].ColumnName = "累计应交量";
                table.Columns["QTY_PS"].ColumnName = "已交数量";
                table.Columns["QTY_RK"].ColumnName = "在检量";
                table.Columns["EST_DD"].ColumnName = "交　期";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["NAME"].ColumnName = "采购员";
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

        #region 采购回货周计划
        [HttpGet]
        public ActionResult PurchaseReturnGoodsIndex()
        {
            return View();
        }
        [HttpGet]
        public ActionResult initWeek()
        {
            var table = planApp.GetWeekPlan();
            int count = table.Rows.Count;
            List<string> list = new List<string>();
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if(!list.Contains(table.Rows[i][1].ToString()))
                {
                    list.Add(table.Rows[i][1].ToString());
                }
                
            }
            return Content(list.ToJson());
        }

        [HttpGet]
        public ActionResult GetPurchaseWeekPlanList(Pagination pagination, string sltYear, string sltWeek, string sltCondition, string txtCondition)
        {
            var table = planApp.GetWeekPlan();
            var query = "";
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            string roleFilter = " 1=1";
            if (role != null && role.F_FullName.Equals("采购"))
            {
                roleFilter = "(NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR NAME IS NULL)";
            }
            switch (sltCondition)
            {
                case "0":
                    query = "YEARS=" + sltYear + " AND WEEKS=" + sltWeek + " AND " + roleFilter;
                    break;
                case "1":
                    query = "SNM LIKE '%" + txtCondition + "%' AND" + roleFilter;
                    break;
                case "2":
                    query = "NAME LIKE '%" + txtCondition + "%' OR NAME IS NULL";
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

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
        public ActionResult ExportPurchaseWeekPlanExcel(string keyValue, string sltYear, string sltWeek, string sltCondition, string txtCondition)
        {
            try
            {
                var table = planApp.GetWeekPlan();
                var query = "";
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                string roleFilter = " 1=1";
                if (role != null && role.F_FullName.Equals("采购"))
                {
                    roleFilter = "(NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR NAME IS NULL)";
                }
                switch (sltCondition)
                {
                    case "0":
                        query = "YEARS=" + sltYear + " AND WEEKS=" + sltWeek + " AND " + roleFilter;
                        break;
                    case "1":
                        query = "SNM LIKE '%" + txtCondition + "%' AND" + roleFilter;
                        break;
                    case "2":
                        query = "NAME LIKE '%" + txtCondition + "%' OR NAME IS NULL";
                        break;
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["YEARS"].ColumnName = "年";
                table.Columns["WEEKS"].ColumnName = "周";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["CS_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["QTY_ON_WAY"].ColumnName = "在途量";
                table.Columns["NEED_SQTY"].ColumnName = "需求量";
                table.Columns["PLAN_DD"].ColumnName = "需求日期";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["NAME"].ColumnName = "采购员";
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

        #region 托工回货周计划
        [HttpGet]
        public ActionResult CommissionWorkPlanIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetEntrustWeekPlanList(Pagination pagination,string sltYear,string sltWeek,string  sltCondition,string txtCondition)
        {
            var table = planApp.EntrustWeekPlan();
            var query = "";
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            string roleFilter = " 1=1";
            if (role != null&&role.F_FullName.Equals("采购"))
            {
                roleFilter = "(NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR SNM LIKE 'XX%')";
            }
            switch (sltCondition)
            {
                case "0":
                    query = "YEARS=" + sltYear+ " AND WEEKS=" + sltWeek + " AND " + roleFilter;
                    break;
                case "1":
                    query = "SNM LIKE '%" + txtCondition + "%' AND" + roleFilter;
                    break;
                case "2":
                    query = "NAME LIKE '%" + txtCondition + "%' AND" + roleFilter;
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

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
        public ActionResult ExportEntrustWeekPlanExcel(string keyValue, string sltYear, string sltWeek, string sltCondition, string txtCondition)
        {
            try
            {
                var table = planApp.EntrustWeekPlan();
                var query = "";
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                string roleFilter = " 1=1";
                if (role != null && role.F_FullName.Equals("采购"))
                {
                    roleFilter = "(NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR SNM LIKE 'XX%')";
                }
                switch (sltCondition)
                {
                    case "0":
                        query = "YEARS=" + sltYear + " AND WEEKS=" + sltWeek + " AND " + roleFilter;
                        break;
                    case "1":
                        query = "SNM LIKE '%" + txtCondition + "%' AND" + roleFilter;
                        break;
                    case "2":
                        query = "NAME LIKE '%" + txtCondition + "%' AND" + roleFilter;
                        break;
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["YEARS"].ColumnName = "年";
                table.Columns["WEEKS"].ColumnName = "周";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["CS_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["QTY_ON_WAY"].ColumnName = "在制量";
                table.Columns["NEED_SQTY"].ColumnName = "需求量";
                table.Columns["PLAN_DD"].ColumnName = "需求日期";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["NAME"].ColumnName = "采购员";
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

        #region 托工欠料表
        [HttpGet]
        public ActionResult CommissionWorkIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetCommissionWorkList(Pagination pagination, string condition, string selectValue, string startDate, string endDate, string yearWeek)
        {
            var table = planApp.EntrustDetail();
            var query = "";
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            string roleFilter = "AND 1=1";

            if (role != null && role.F_FullName.Equals("采购"))
            {
                roleFilter = " AND (NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR CUS_NO LIKE 'XX%')";
            }

            switch (condition)
            {
                case "0":
                    query = (yearWeek == "" ? "PRD_NO LIKE '%" + condition + "%'" : "PRD_NO LIKE '%" + condition + "%' AND NEED_DATE>='" + startDate + "' AND NEED_DATE<='" + endDate + "'" + roleFilter);
                    break;
                case "1":
                    query = "SNM LIKE '%" + condition + "%' AND" + roleFilter;
                    break;
                case "2":
                    query = "NAME LIKE '%" + condition + "%' AND" + roleFilter;
                    break;
                case "3":
                    query = "NEED_DATE>='" + startDate + "' AND NEED_DATE<='" + endDate + "'" + roleFilter;
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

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
        public ActionResult ExportEntrustExcel(string keyValue, string condition, string selectValue, string startDate, string endDate, string yearWeek)
        {
            try
            {
                var table = planApp.EntrustDetail();
                var query = "";
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                string roleFilter = "AND 1=1";

                if (role != null && role.F_FullName.Equals("采购"))
                {
                    roleFilter = " AND (NAME='" + OperatorProvider.Provider.GetCurrent().UserName + "' OR CUS_NO LIKE 'XX%')";
                }

                switch (condition)
                {
                    case "0":
                        query = (yearWeek == "" ? "PRD_NO LIKE '%" + condition + "%'" : "PRD_NO LIKE '%" + condition + "%' AND NEED_DATE>='" + startDate + "' AND NEED_DATE<='" + endDate + "'" + roleFilter);
                        break;
                    case "1":
                        query = "SNM LIKE '%" + condition + "%' AND" + roleFilter;
                        break;
                    case "2":
                        query = "NAME LIKE '%" + condition + "%' AND" + roleFilter;
                        break;
                    case "3":
                        query = "NEED_DATE>='" + startDate + "' AND NEED_DATE<='" + endDate + "'" + roleFilter;
                        break;
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["NEED_QTY"].ColumnName = "需求量";
                table.Columns["NEED_DATE"].ColumnName = "需求日";
                table.Columns["MO_NO"].ColumnName = "单号";
                table.Columns["S_QTY"].ColumnName = "累计需求量";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["QTY_RTN"].ColumnName = "已交量";
                table.Columns["CF_ID"].ColumnName = "发放标记";
                table.Columns["TW_ML4"].ColumnName = "领料单号";
                table.Columns["CUS_NO"].ColumnName = "供应商代号";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["NAME"].ColumnName = "采购员";

                table.Columns.Remove("PRD_NO");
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

        #region 车间任务明细
        [HttpGet]
        public ActionResult WorkshopTaskIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetWorkShopTaskList(string condition, string hint, int selectValue, string startDate, string endDate)
        {
            var table = planApp.WorkshopData();
            table = table.DefaultView.ToTable();
            condition = condition.Trim().Replace(",", "").ToUpper();
            var query = "1=1";
            if (!string.IsNullOrEmpty(hint))
            {
                switch (hint)
                {
                    case "待料中":
                        hint = "0";
                        break;
                    case "生产中":
                        hint = "2";
                        break;
                    case "可生产":
                        hint = "3";
                        break;
                    case "已出货":
                        hint = "4";
                        break;
                    default:
                        break;
                }
            }
            switch (selectValue)
            {
                case 0:
                    if (string.IsNullOrEmpty(startDate) && string.IsNullOrEmpty(endDate) && string.IsNullOrEmpty(condition))
                    {
                        query = null;
                    }
                    else
                    {
                        query = ((string.IsNullOrEmpty(startDate) && string.IsNullOrEmpty(endDate)) ? ("DEP LIKE '" + condition + "%'") : string.Concat(new string[]
                        {
                             "DEP LIKE '",
                             condition,
                             "%' AND PLAN_DD>='",
                             startDate,
                             "' AND PLAN_DD<='",
                             endDate,
                             "'"
                        }));
                    }
                    //if(!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                    //{
                    //    query += " AND PLAN_DD>='"+ startDate.Trim() + "' AND PLAN_DD<='"+ endDate.Trim() + "'";
                    //}
                    //if(!string.IsNullOrEmpty(condition))
                    //{
                    //    query += " AND DEP LIKE '" + condition + "%'";
                    //}
                    break;
                case 1:
                    query = (string.IsNullOrEmpty(condition) ? null : ("PRD_NO='" + condition + "'"));
                    break;
                case 2:
                    query = (string.IsNullOrEmpty(hint) ? null : ("NEWS_ID='" + hint + "'"));
                    break;
                case 3:
                    query = ((string.IsNullOrEmpty(condition) || string.IsNullOrEmpty(hint)) ? null : ("DEP LIKE '" + condition + "%' AND NEWS_ID='" + hint + "'"));
                    break;
                case 4:
                    if (!string.IsNullOrEmpty(condition))
                    {
                        switch (condition)
                        {
                            case "托外":
                                condition = "1";
                                break;
                            case "自制":
                                condition = "2";
                                break;
                            case "外购":
                                condition = "5";
                                break;
                            default:
                                break;
                        }
                    }
                    query = (string.IsNullOrEmpty(condition) ? null : ("TW_ID='" + condition + "'"));
                    break;
                case 5:
                    query = ((string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate)) ? null : string.Concat(new string[]
                    {
                         "PLAN_DD>='",
                         startDate.Trim(),
                         "' AND PLAN_DD<='",
                         endDate.Trim(),
                         "'"
                    }));
                    break;
                case 6:
                    query = ((string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate)) ? null : string.Concat(new string[]
                    {
                          "NEED_DATE>='",
                          startDate.Trim(),
                          "' AND NEED_DATE<='",
                          endDate.Trim(),
                          "'"
                    }));
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

            var list = Supplier.Code.Json.DataTableToJson(table);

            return Content(list);
        }

        [HttpGet]
        public ActionResult ExportWorkShopTaskExcel(string keyValue, string condition, string hint, int selectValue, string startDate, string endDate)
        {
            try
            {
                var table = planApp.WorkshopData();
                var query = "";
                switch (selectValue)
                {
                    case 0:
                        query = ((string.IsNullOrEmpty(startDate) && string.IsNullOrEmpty(endDate)) ? ("DEP LIKE '" + condition + "%'") : string.Concat(new string[]
                        {
                         "DEP LIKE '",
                         condition,
                         "%' AND PLAN_DD>='",
                         startDate.Trim(),
                         "' AND PLAN_DD<='",
                         endDate.Trim(),
                         "'"
                        }));
                        break;
                    case 1:
                        query = (string.IsNullOrEmpty(condition) ? null : ("PRD_NO='" + condition + "'"));
                        break;
                    case 2:
                        query = (string.IsNullOrEmpty(hint) ? null : ("NEWS_ID=" + hint));
                        break;
                    case 3:
                        query = ((string.IsNullOrEmpty(condition) || string.IsNullOrEmpty(hint)) ? null : ("DEP LIKE '" + condition + "%' AND NEWS_ID=" + hint));
                        break;
                    case 4:
                        query = (string.IsNullOrEmpty(condition) ? null : ("TW_ID='" + condition + "'"));
                        break;
                    case 5:
                        query = ((string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate)) ? null : string.Concat(new string[]
                        {
                         "PLAN_DD>='",
                         startDate.Trim(),
                         "' AND PLAN_DD<='",
                         endDate.Trim(),
                         "'"
                        }));
                        break;
                    case 6:
                        query = ((string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate)) ? null : string.Concat(new string[]
                        {
                          "NEED_DATE>='",
                          startDate.Trim(),
                          "' AND NEED_DATE<='",
                          endDate.Trim(),
                          "'"
                        }));
                        break;
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["DEP"].ColumnName = "部门";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["NEED_SQTY"].ColumnName = "总需求量";
                table.Columns["NEED_QTY"].ColumnName = "净需求量";
                table.Columns["SQTY"].ColumnName = "仓存量";
                table.Columns["PLAN_DD"].ColumnName = "开工日期";
                table.Columns["NEED_DATE"].ColumnName = "需求日";
                table.Columns["NEWS_ID"].ColumnName = "提示";
                table.Columns["TW_ID"].ColumnName = "加工方式";
                table.Columns["SUF"].ColumnName = "表面要求";
                table.Columns["CUS_NAME"].ColumnName = "主供应商";
                table.Columns["MO_NO"].ColumnName = "单号";
                table.Columns["QTY"].ColumnName = "数量";
                table.Columns["QTY_FIN"].ColumnName = "已交量";
                table.Columns["QTY_RK"].ColumnName = "在检量";
                table.Columns["EST_DD"].ColumnName = "交期";
                table.Columns["SNM"].ColumnName = "加工车间";
                table.Columns["CF_ID"].ColumnName = "生产状态";
                table.Columns["NAME"].ColumnName = "采购员";
                table.Columns["NEW_ML_NO"].ColumnName = "领料单";

                table.Columns.Remove("EST_ITM");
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

        #region 数据统计

        [HttpGet]
        public ActionResult DataStatisticIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetDataStatisticList(string ddlState, string Searchwhere, string startDate, string endDate,string type)
        {
            var table = planApp.GetDataStatisticReportList(ddlState,Searchwhere, startDate, endDate);

            var list = Supplier.Code.Model.ModelConvertHelper<ProductionPlan>.ConvertToModel(table);

            return Content(list.ToJson());
        }

        [HttpGet]
        public ActionResult ExportDataStatisticExcel(string keyValue, string ddlState, string Searchwhere, string startDate, string endDate)
        {
            try
            {
                var table = planApp.GetDataStatisticReportList(ddlState, Searchwhere, startDate, endDate);

                #region 修改列名 删除列
                table.Columns.Remove("CUS_NO");
                table.Columns.Remove("SNM");
                table.Columns["C_DATES"].ColumnName = "统计日期";
                table.Columns["NAME"].ColumnName = "种类";
                table.Columns["TW_ID"].ColumnName = "加工方式";
                table.Columns["TOTAL"].ColumnName = "需求项";
                table.Columns["TERMS"].ColumnName = "准时项";
                table.Columns.Add("准时率");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                   table.Rows[i][table.Columns.Count-1] = Math.Round((table.Rows[i]["准时项"].ToDouble() / table.Rows[i]["需求项"].ToDouble())*100, 2) + "%"; 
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
    }
}
