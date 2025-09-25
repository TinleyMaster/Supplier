using Newtonsoft.Json;
using Supplier.Application.PurchaseManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.ExammineManage.Controllers
{

    [HandlerLogin]
    public class ExammineController : ControllerBase
    {
        
        QualityExammineApp Quality = new QualityExammineApp();
        private static object obj = new object();

        #region 检验派单
        /// <summary>
        /// 获取检验派单列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="startDate"></param> 
        /// <param name="endDate"></param>
        /// <param name="supplier"></param>
        /// <param name="tag"></param>
        /// <returns></returns>
        public ActionResult GetExammineList(string startDate, string endDate, string supplier,string prdNo, string tag)
        {
            try
            {
                List<TF_POS> list = null;
                DataTable dt;
                if (tag.Equals("1"))
                {
                    dt = Quality.QualityCheckDetails(startDate.Trim(), endDate.Trim()).Tables[0];
                }
                else
                {
                    dt = Quality.QualityCheckAlreadyAssignDetails(startDate.Trim(), endDate.Trim()).Tables[0];
                }

                string query = "1=1 ";

                if (!string.IsNullOrEmpty(supplier))
                {
                    query += " AND (SNM LIKE '%" + supplier + "%' OR CUS_NO LIKE '%" + supplier + "%' )";
                }

                if (!string.IsNullOrEmpty(prdNo))
                {
                    query += " AND PRD_NO LIKE '%" + prdNo + "%'";
                }
                
                dt = Supplier.Code.ExtTable.GetDataFilter(dt, query);
                
                list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(dt).OrderByDescending(t=>t.CUS_NO).ToList();
                
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        /// <summary>
        /// 派单
        /// </summary>
        /// <param name="AllData"></param>
        /// <param name="tag"></param>
        /// <param name="qualityMan"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DistributeBill(string AllData,int tag,string qualityMan)
        {
            try
            {
                var list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
                Dictionary<string,int> keyValues = new Dictionary<string, int>();
                int flag = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    if (tag == 1)//未派单
                    {
                        string prdNo = list[i].CUS_NO + list[i].PRD_NO + list[i].TI_ID;
                        if (!keyValues.ContainsKey(prdNo))
                        {
                            keyValues.Add(prdNo,i);
                        }
                    }
                    else
                    {
                        flag = flag + 1;
                        Quality.QCAssign(qualityMan, list[i].TY_NO, DateTime.Now.ToString());
                    }
                }
                if (tag == 1)
                {
                    foreach (var key in keyValues)
                    {
                        #region 插入erp表头
                        int rowIndex = key.Value;
                        string subTyNo = list[rowIndex].TI_ID == "托工送检" ? "CO" : "CY";//送检类型
                        string checkType = list[rowIndex].TI_ID == "托工送检" ? "TO" : "TY";
                        object obj = Quality.GetTyNo(checkType);
                        string tyNo = Supplier.Code.Ext.GetTINo(obj, subTyNo);

                        if (Quality.WhetherEnrollERP1(list[rowIndex].TI_NO, list[rowIndex].ITM) && Quality.WhetherEnrollERP2(list[rowIndex].TI_NO, list[rowIndex].ITM))
                        {
                            Quality.QCAssignTableHead(checkType, tyNo, DateTime.Today.ToShortDateString(),
                                list[rowIndex].CUS_NO, list[rowIndex].TI_NO, DateTime.Now.ToString(), list[rowIndex].BIL_NO);
                        }
                        #endregion

                        #region 插入erp表身
                        var body = list.Where(t => t.PRD_NO == list[rowIndex].PRD_NO && t.CUS_NO == list[rowIndex].CUS_NO && t.TI_ID == list[rowIndex].TI_ID).ToList();
                        TF_POS preEntity = new TF_POS();
                        foreach (var item in body)
                        {
                            if (Quality.WhetherEnrollERP1(item.TI_NO, item.ITM) && Quality.WhetherEnrollERP2(item.TI_NO, item.ITM))
                            {
                                object objItm = Quality.WhetherExistItm(tyNo);//获取检验单号的最高ITM
                                decimal num = decimal.Parse(item.QTY);//QTY
                                decimal checkedNum = decimal.Parse(item.QTY_RTN ?? "0");//QTY_RTN 已检量
                                decimal notCheckNum = num - checkedNum;//未检量
                                string bilNo = item.BIL_NO;
                                if (bilNo.ToString().Equals("&nbsp;"))
                                    bilNo = "";
                                if (object.Equals(objItm, null))
                                {
                                    Quality.QCAssignTableBody(checkType,
                                         tyNo,
                                         1,
                                         item.PRD_NO,//PRD_NO
                                         item.PRD_NAME.Replace("'", ""),//PRD_NAME
                                         item.WH,//WH
                                         notCheckNum.ToString(),
                                         bilNo,
                                         item.TI_NO,//TI_NO
                                         item.QTY1, //QTY1
                                         item.TI_DD, //TI_DD
                                         item.ITM, //ITM
                                         item.BIL_NO,//BIL_NO
                                         qualityMan, DateTime.Now.ToString());
                                    flag++;
                                }
                                else
                                {
                                    int itm = int.Parse(objItm.ToString()) + 1;
                                    Quality.QCAssignTableBody(checkType,
                                        tyNo,
                                        itm,
                                        item.PRD_NO,//PRD_NO
                                        item.PRD_NAME.Replace("'", ""),//PRD_NAME
                                        item.WH,//WH
                                        notCheckNum.ToString(),
                                        bilNo,
                                        item.TI_NO,//TI_NO
                                        item.QTY1, //QTY1
                                        item.TI_DD, //TI_DD
                                        item.ITM, //ITM
                                        item.BIL_NO,//BIL_NO
                                        qualityMan, DateTime.Now.ToString());
                                    flag++;
                                }

                                Quality.QCAssign(item.ITM,
                                    item.TI_NO, notCheckNum,
                                    float.Parse(item.QTY1),
                                    item.BIL_NO);
                                Quality.CloseCase(item.TI_NO);
                            }
                        }
                        #endregion

                    }
                }
                return Success("派单成功！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("派单失败！");
            }
        }

        /// <summary>
        /// 获取检验员列表
        /// </summary>
        /// <returns></returns>
        public ActionResult GetQulityMan()
        {
            var dt = Quality.QualityMen();
            var list = Supplier.Code.Model.ModelConvertHelper<QualityMen>.ConvertToModel(dt).ToList();
            return Content(list.ToJson());
        }
        /// <summary>
        /// 派单统计
        /// </summary>
        /// <returns></returns>
        public ActionResult GetQualityStatistics()
        {
            DataTable dt = Quality.QualityStatistics().Tables[0];
            var list = Supplier.Code.Model.ModelConvertHelper<QualityMen>.ConvertToModel(dt).ToList();
            return Content(list.ToJson());
        }
        
        #endregion 
        
        #region 检验处理
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult ExammineIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ExammineForm()
        {
            return View();
        }

        
        [HttpGet]
        public ActionResult AccessoryTypeForm()
        {
            return View(); 
        }
        
        [HttpGet]
        public ActionResult ELeEquTypeForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SurfaceTreatmentForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult PartForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AccessoryTypePrint(string items)
        {
            List<QualityTestReport> reports = new List<QualityTestReport>();
            var Ids = items.Split(',');
            List<string> nList = new List<string>();
            for (int i = 0; i < Ids.Length; i++)
            {
                Quality.WhetherPrint(Ids[i]);
                var head = Quality.QualityCheckHeadMsg130708(Ids[i]);
                var body = Quality.QualityCheckBodyMsg130703(Ids[i]);
                var tableHead = Supplier.Code.Model.ModelConvertHelper<QualityTestReport>.ConvertToEntity(head);
                var tableBody = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(body).ToList();
                if(tableHead!=null)
                {
                    tableHead.Body = tableBody;
                }
                if (!nList.Contains(Ids[i]))
                {
                    nList.Add(Ids[i]);
                    reports.Add(tableHead);
                }
            }
            return View(reports);
        }

        [HttpGet]
        public ActionResult ELeEquTypePrint(string items)
        {
            List<QualityTestReport> reports = new List<QualityTestReport>();
            var Ids = items.Split(',');
            List<string> nList = new List<string>();
            for (int i = 0; i < Ids.Length; i++)
            {
                Quality.WhetherPrint(Ids[i]);
                var tableHead = Supplier.Code.Model.ModelConvertHelper<QualityTestReport>.ConvertToModel(Quality.QualityCheckHeadMsg130708(Ids[i])).ToList()[0];
                var tableBody = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(Quality.QualityCheckBodyMsg130703(Ids[i])).ToList();
                if (tableHead != null)
                {
                    tableHead.Body = tableBody;
                }
                if (!nList.Contains(Ids[i]))
                {
                    nList.Add(Ids[i]);
                    reports.Add(tableHead);
                }
            }
            return View(reports);
        }

        [HttpGet]
        public ActionResult SurfaceTreatmentPrint(string items)
        {
            List<QualityTestReport> reports = new List<QualityTestReport>();
            var Ids = items.Split(',');
            List<string> nList = new List<string>();
            for (int i = 0; i < Ids.Length; i++)
            {
                Quality.WhetherPrint(Ids[i]);
                var tableHead = Supplier.Code.Model.ModelConvertHelper<QualityTestReport>.ConvertToModel(Quality.QualityCheckHeadMsg130708(Ids[i])).ToList()[0];
                var tableBody = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(Quality.QualityCheckBodyMsg130703(Ids[i])).ToList();
                if (tableHead != null)
                {
                    tableHead.Body = tableBody;
                }
                if (!nList.Contains(Ids[i])) {
                    nList.Add(Ids[i]);
                    reports.Add(tableHead);
                }
            }
            return View(reports);
        }

        [HttpGet]
        public ActionResult PartPrint(string items)
        {
            List<QualityTestReport> reports = new List<QualityTestReport>();
            var Ids = items.Split(',');
            List<string> nList = new List<string>();
            for (int i = 0; i < Ids.Length; i++)
            {
                Quality.WhetherPrint(Ids[i]);
                var table = Quality.GetPartList2(Ids[i]);
                var tableHead = Supplier.Code.Model.ModelConvertHelper<QualityTestReport>.ConvertToModel(Quality.QualityCheckHeadMsg130708(Ids[i])).ToList()[0];
                var tableBody = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(Quality.QualityCheckBodyMsg130703(Ids[i])).ToList();
                var tableBody2 = Supplier.Code.Model.ModelConvertHelper<PartReport>.ConvertToModel(table).ToList();
                if (tableHead != null)
                {
                    tableHead.Body = tableBody;
                    tableHead.Body2 = tableBody2;
                }
                if (!nList.Contains(Ids[i]))
                {
                    nList.Add(Ids[i]);
                    reports.Add(tableHead);
                }
            }
            return View(reports);
        }

        public ActionResult LabelPrint(string TY_NO,string prdNo)
        {
            if (!Quality.WhetherExistNo(TY_NO))
                Quality.DeleteLabel(TY_NO);
            DataTable table = Quality.LabelPrintDetails(TY_NO, prdNo);
            string disqulifiedDescription = table.Rows[0][8].ToString();
            if (disqulifiedDescription.Length > 50)
                disqulifiedDescription = disqulifiedDescription.Substring(0, 50);
            string checkMan = string.IsNullOrEmpty(table.Rows[0][7].ToString()) ? "": table.Rows[0][7].ToString().Substring(0, table.Rows[0][7].ToString().IndexOf("2"));
            decimal disQualifiedNum = decimal.Parse(table.Rows[0][4].ToString());//不合格数
            decimal qualifiedNum = decimal.Parse(table.Rows[0][3].ToString());//合格数
            if (disQualifiedNum > 0 && qualifiedNum == 0)//全部不合格
            {
                Quality.InsertLabelPrint(TY_NO, table.Rows[0][0].ToString(), table.Rows[0][1].ToString(), table.Rows[0][2].ToString(), disQualifiedNum, "0", table.Rows[0][5].ToString(), "", checkMan, disqulifiedDescription, table.Rows[0][9].ToString(), "N");
                Session["printTag"] = "D";
            }
            if (disQualifiedNum == 0)//全部合格           
            {
                if (object.Equals(table.Rows[0][10], DBNull.Value))
                    table.Rows[0][10] = 0;
                Quality.InsertLabelPrint(TY_NO, table.Rows[0][0].ToString(), table.Rows[0][1].ToString(), table.Rows[0][2].ToString(), qualifiedNum, table.Rows[0][10].ToString(), table.Rows[0][5].ToString(), table.Rows[0][6].ToString(), checkMan, "", "", "Y");
                Session["printTag"] = "Q";
            }
            if (disQualifiedNum > 0 && qualifiedNum > 0)//部分合格部分不合格
            {
                Quality.InsertLabelPrint(TY_NO, table.Rows[0][0].ToString(), table.Rows[0][1].ToString(), table.Rows[0][2].ToString(), qualifiedNum, table.Rows[0][10].ToString(), table.Rows[0][5].ToString(), table.Rows[0][6].ToString(), checkMan, "", "", "Y");
                Quality.InsertLabelPrint(TY_NO, table.Rows[0][0].ToString(), table.Rows[0][1].ToString(), table.Rows[0][2].ToString(), disQualifiedNum, "0", table.Rows[0][5].ToString(), "", checkMan, disqulifiedDescription, table.Rows[0][9].ToString(), "N");
                Session["printTag"] = "A";
            }
            var dt = Quality.GetTagPrint(TY_NO);
            var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(dt).ToList();
            return View(list);
        }
        
        /// <summary>
        /// 检验处理列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="prdNo"></param>
        /// <param name="supplier"></param>
        /// <param name="qualityMan"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult QualityHandle(string startDate, string endDate, string prdNo, string supplier, string qualityMan, string state,string TY_NO)
        {
            
            try
            {
                string roleId = OperatorProvider.Provider.GetCurrent()?.RoleId;
                string roleName = "";
                if (!string.IsNullOrEmpty(roleId))
                {
                    roleName = new RoleApp().GetForm(roleId).F_FullName;
                }
                else
                {
                    roleName = "超级管理员";
                }
                DataTable dt = null;
                lock (obj)
                {
                    dt = Quality.QualityTestDetails(startDate, endDate);
                }
                string query = "1=1 ";
                if (roleName != "超级管理员" && roleName != "不良仓管理员" && roleName != "质检主管")
                {
                    query += "AND CHK_MAN='" + OperatorProvider.Provider.GetCurrent().UserName + "'";
                }
                if (!string.IsNullOrEmpty(prdNo))
                {
                    query += " AND PRD_NO LIKE '%" + prdNo + "%'";
                }
                if (!string.IsNullOrEmpty(supplier))
                {
                    query += " AND SNM LIKE '%" + supplier + "%'";
                }
                if (state.Equals("5"))//已入库
                {
                    query += " AND QTY_CHK=ISNULL(QTY_OK_RTN,0)+ISNULL(QTY_LOST_RTN,0) AND CHE_ID='4'";
                }
                else if (state.Equals("6")) {
                    query += " AND CHE_ID='" + state + "'";
                }
                else
                {
                    query += " AND QTY_CHK >= ISNULL(QTY_OK_RTN,0)+ISNULL(QTY_LOST_RTN,0) AND CHE_ID='" + state + "'";
                }
                if(!string.IsNullOrEmpty(TY_NO))
                {
                    query += " AND TY_NO ='"+TY_NO+"'";
                }

                dt = Supplier.Code.ExtTable.GetDataFilter(dt,query);
                
                dt.DefaultView.Sort = "SNM asc";//Order By

                return Content(Supplier.Code.Json.DataTableToJson(dt.DefaultView.ToTable()));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        /// <summary>
        /// 获取表格内容
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult SetTable(string TY_NO)
        {
            var table= Quality.CheckedReportDetails(TY_NO);
            var list = Supplier.Code.Model.ModelConvertHelper<QualityTestReport>.ConvertToModel(table).ToList();
            return Content(list.ToJson());

        }

        /// <summary>
        /// 获取检验员
        /// </summary>
        /// <param name="qualityNo"></param>
        /// <returns></returns>
        private string QualityName(string qualityNo)
        {
            string result = new UserApp().GetNameByAccount(qualityNo.Trim());
            return result;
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
        public ActionResult ExportExcel(string keyValue, string startDate, string endDate, string prdNo, string supplier, string qualityMan, string state, string TY_NO)
        {
            try
            {
                string roleId = OperatorProvider.Provider.GetCurrent().RoleId;
                string roleName = "";
                if (!string.IsNullOrEmpty(roleId))
                {
                    roleName = new RoleApp().GetForm(roleId).F_FullName;
                }
                else
                {
                    roleName = "超级管理员";
                }
                DataTable table = null;
                lock (obj)
                {
                    table = Quality.QualityTestDetails(startDate, endDate);
                }
                string query = "1=1 ";

                if (roleName != "超级管理员" && roleName != "不良仓管理员" && roleName != "质检主管")
                {
                    query += "AND CHK_MAN='" + OperatorProvider.Provider.GetCurrent().UserName + "'";
                }
                if (!string.IsNullOrEmpty(prdNo))
                {
                    query += " AND PRD_NO LIKE '%" + prdNo + "%'";
                }
                if (!string.IsNullOrEmpty(supplier))
                {
                    query += "AND SNM LIKE '%" + supplier + "%'";
                }

                if (state.Equals("5"))//已入库
                {
                    query += "AND QTY_CHK=ISNULL(QTY_OK_RTN,0)+ISNULL(QTY_LOST_RTN,0) AND CHE_ID='4'";
                }
                else if (state.Equals("6"))
                {
                    query += " AND CHE_ID='" + state + "'";
                }
                else
                {
                    query += "AND QTY_CHK>ISNULL(QTY_OK_RTN,0)+ISNULL(QTY_LOST_RTN,0) AND CHE_ID='" + state + "'";
                }

                if (!string.IsNullOrEmpty(TY_NO))
                {
                    query += "AND TY_NO ='" + TY_NO + "'";
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                table.DefaultView.Sort = "SNM asc";

                table = table.DefaultView.ToTable();

                for (int i = 0; i < table.Rows.Count; i++)
                {
                    var tag = string.IsNullOrEmpty(table.Rows[i]["CHE_ID"].ToString())?0:int.Parse(table.Rows[i]["CHE_ID"].ToString());
                    switch (tag) {
                        case 2:
                            table.Rows[i]["CHE_ID"] = "待检验";
                            break;
                        case 3:
                            table.Rows[i]["CHE_ID"] = "检验中";
                            break;
                        case 4:
                            table.Rows[i]["CHE_ID"] = state == "4"? "已检完" : "已入库";
                            break;
                        case 6:
                            table.Rows[i]["CHE_ID"] = "已退回";
                            break;
                        case 7:
                            table.Rows[i]["CHE_ID"] = "审核中";
                            break;
                    }
                }

                #region 修改列名 删除列
                table.Columns["TY_DD"].ColumnName = "单据日期";
                table.Columns["TY_NO"].ColumnName = "检验单号";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "型号*规格";
                table.Columns["QTY_CHK"].ColumnName = "数量";
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["WH"].ColumnName = "图纸号";
                table.Columns["CHK_MAN"].ColumnName = "检验员";
                table.Columns["START_TIME"].ColumnName = "派单时间";
                table.Columns["CHE_ID"].ColumnName = "状态";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["REM"].ColumnName = "备注";
                table.Columns["CHK_AREA"].ColumnName = "送检区";
                table.Columns["PRIORITY"].ColumnName = "优先级";

                table.Columns.Remove("CHK_KND");
                table.Columns.Remove("ITM");
                table.Columns.Remove("QTY_OK_RTN");
                table.Columns.Remove("QTY_LOST_RTN");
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
        
     
        [HttpPost]
        //[HandlerAjaxOnly]
        //[HandlerAuthorize]
        //[ValidateAntiForgeryToken]
        public ActionResult SubmitExammine(string keyValue,string type,string unit,string txtVol,string txtPower,string AccType)
        {
            try
            {
                string[] keyValues=keyValue.Split(',');
              //  var list = JsonConvert.DeserializeObject<List<TF_POS>>( HttpUtility.UrlDecode(AllData));
                var tag = 0;

                foreach (var key in keyValues)
                {
                    object CHK_MAN = Quality.GetChkMan(key);
                    string qcDate = CHK_MAN + DateTime.Now.ToShortDateString();
                    switch (type)
                    {
                        case "1":
                            tag += Quality.SaveAccessoryReport(key, AccType, "Y", "Y", "Y", "Y", "", "Y", "0", "Y", qcDate, "", "");
                            Quality.UpdateReportTabBody("1", "7", key);
                            break;
                        case "2":
                            tag += Quality.SaveElectricalReport(key, "Y", "Y", "Y", "Y", "Y", "Y", "Y", "Y", txtVol, txtPower,"", "Y", "Y", "Y", "Y", "Y", "", "Y", "", "Y", qcDate, "", "");
                            Quality.UpdateReportTabBody("2", "7", key);
                            break;
                        case "3":
                            tag += Quality.SaveSurfaceReport(key, "Y", "Y", "Y", "Y", "", "Y", "", "Y", qcDate, "", "");
                            Quality.UpdateReportTabBody("3", "7", key);
                            break;
                        case "4":
                            tag += Quality.SavePartReport(key, "Y", "", "Y", "", "Y", "", "Y", qcDate, "", "", unit);
                            Quality.UpdateReportTabBody("4", "7", key);
                            break;
                    }
                }
                if(tag>0)
                {
                    return Success("共"+tag+"行检批合格！");
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("操作失败");
            }
        }

        public ActionResult WhetherLead()
        {
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            if (!string.IsNullOrEmpty(RoleId))
            {
                var role = new RoleApp().GetForm(RoleId);
                if (role.F_FullName.Equals("质检主管")|| role.F_FullName.Equals("质检组长"))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetSupplier(string TY_NO)
        {
            var supplier= Quality.GetSupplier(TY_NO);
            return Json(supplier,JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAccessoryTypeList(string TY_NO)
        {
            try
            {
                var table = Quality.GetAccessoryTypeList(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetAccessoryQualityCheckHeadMsg(string TY_NO)
        {
            try
            {
                var table = Quality.QualityCheckHeadMsg130708(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetAccessoryQualityCheckBodyMsg(string TY_NO)
        {
            try
            {
                var table = Quality.QualityCheckBodyMsg130703(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetEleEquTypeList(string TY_NO)
        {
            try
            {
                var table = Quality.GetEleEquTypeList(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetSufaceTreatmentList(string TY_NO)
        {
            try
            {
                var table = Quality.GetSufaceTreatmentList(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetPartList(string TY_NO)
        {
            try
            {
                var table = Quality.GetPartList(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult GetPartList2(string TY_NO,string PRD_NO)
        {
            var sizeRange = Quality.GetSizeRange(PRD_NO);
            var table = Quality.GetPartList2(TY_NO);
            ArrayList sqlList = new ArrayList();
            if (sizeRange.Rows.Count > 0)
            {
                if (table.Rows.Count == 0)
                {
                    for (int i = 0; i < sizeRange.Rows.Count; i++)
                    {
                        string CEN_VAL = sizeRange.Rows[i]["ORI_SIZE"].ToString();
                        string UPP_LIM = sizeRange.Rows[i]["MAX_SIZE"].ToString();
                        string LOW_LIM = sizeRange.Rows[i]["ORI_SIZE"].ToString();
                        string sql = string.Concat(new String[] {
                            "INSERT INTO XY_PARTCHKREPORT130712([CHK_NO],[PRD_NO],[CEN_VAL],[UPP_LIM], [LOW_LIM]) VALUES('",
                            TY_NO,"','",
                            PRD_NO,"','",
                            string.IsNullOrEmpty(CEN_VAL)?"":CEN_VAL,"','",
                            string.IsNullOrEmpty(UPP_LIM)?"":UPP_LIM,"','",
                            string.IsNullOrEmpty(LOW_LIM)?"":LOW_LIM,"')"
                        });
                        sqlList.Add(sql);
                    }
                    
                }
                //else if(string.IsNullOrEmpty(table.Rows[0]["CEN_VAL"].ToString())) {
                //    for (int i = 0; i < sizeRange.Rows.Count; i++)
                //    {
                //        string CEN_VAL = sizeRange.Rows[i]["ORI_SIZE"].ToString();
                //        string UPP_LIM = sizeRange.Rows[i]["MAX_SIZE"].ToString();
                //        string LOW_LIM = sizeRange.Rows[i]["ORI_SIZE"].ToString();
                //        string sql = $"UPDATE XY_PARTCHKREPORT130712 SET [CEN_VAL]='{(string.IsNullOrEmpty(CEN_VAL) ? "" : CEN_VAL)}',[UPP_LIM]='{(string.IsNullOrEmpty(UPP_LIM) ? "" : UPP_LIM)}', [LOW_LIM]='{(string.IsNullOrEmpty(LOW_LIM) ? "" : LOW_LIM)}' WHERE CHK_NO='{TY_NO}' AND PRD_NO='{PRD_NO}'";
                //        sqlList.Add(sql);
                //    }
                //}
                Quality.SaveSizeRange(sqlList);
            }
            table = Quality.GetPartList2(TY_NO);
            var list = Supplier.Code.Model.ModelConvertHelper<PartReport>.ConvertToModel(table).ToList();
            return Content(list.ToJson());
            
        }

        /// <summary>
        /// 获取标签打印的内容
        /// </summary>
        /// <param name="TY_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetTagPrint(string TY_NO)
        {
            try
            {
                var table = Quality.GetTagPrint(TY_NO);
                var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                return Content(list.ToJson());
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="lblChkNo"></param>
        /// <param name="rablType"></param>
        /// <param name="rablSize"></param>
        /// <param name="rablMatQua"></param>
        /// <param name="rablApp"></param>
        /// <param name="rablPack"></param>
        /// <param name="txtDisQuaDes"></param>
        /// <param name="rablWheAcc"></param>
        /// <param name="sltDispose"></param>
        /// <param name="ddlQCDate"></param>
        /// <param name="ddlChkDate"></param>
        /// <param name="txtManDate"></param>
        /// <param name="rablAgree"></param>
        /// <param name="ITM"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveAccessoryType(string lblChkNo, string rablType, string rablSize, string rablMatQua, string rablApp, string rablPack, string txtDisQuaDes, string rablWheAcc, string sltDispose,string ddlQCDate, string ddlChkDate, string txtManDate,string rablAgree,string ITM)
        {
            int tag = 0;
            tag += Quality.SaveAccessoryReport(lblChkNo, rablType, rablSize, rablMatQua, rablApp, rablPack, txtDisQuaDes, rablWheAcc, sltDispose, "A", ddlQCDate, ddlChkDate, txtManDate);
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(RoleId);
            string state = Quality.CheckState(lblChkNo, ITM);
            if (role.F_FullName.Equals("质检组长") || role.F_FullName.Equals("质检主管"))
            {
                if (state.Equals("7"))
                {
                    if (!string.IsNullOrEmpty(ddlChkDate))
                    {
                        if (rablAgree.Equals("Y"))
                        {
                            if (!string.IsNullOrEmpty(ddlChkDate))
                            {
                                tag += Quality.CheckAgree(lblChkNo, ddlChkDate, txtManDate);
                            }
                            else
                            {
                                return Error("审核日期为空！");
                            }
                        }
                        else
                        {
                            tag += Quality.CheckNoAgree(lblChkNo);
                        }
                    }
                   
                }
                else
                {
                    if (rablWheAcc == "Y")
                    {
                        if (Quality.AcceptJudge(lblChkNo))
                            tag += QCSave("1",ddlQCDate,lblChkNo);
                        else
                        {
                            return Error("检验判定为接收时，合格数量不能为0");
                        }
                    }
                    else
                    {
                        if (Quality.NoAcceptJudge(lblChkNo))
                            tag += QCSave("1", ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为不接收时，不合格数量不能为0");
                        }
                    }
                }
            }
            else
            {
               if (rablWheAcc == "Y")
               {
                   if (Quality.AcceptJudge(lblChkNo))
                       tag += QCSave("1", ddlQCDate, lblChkNo);
                   else
                   {
                       return Error("检验判定为接收时，合格数量不能为0");
                   }
               }
               else
               {
                   if (Quality.NoAcceptJudge(lblChkNo))
                       tag += QCSave("1", ddlQCDate, lblChkNo);
                   else
                   {
                       return Error("检验判定为不接收时，不合格数量不能为0");
                   }
               }
            }
            if (tag > 0)
            {
                return Success("保存成功！");   
            }
            return Error("保存失败！");
        }


        [HttpPost]
        [HandlerAjaxOnly]
        public ActionResult SaveElectrical(string lblChkNo, string rablEleAut, string rablkModMatSpc, string rablLamWireTra, string rablWireLen, string rablCoreOfCab, string rablLamWei, string rablLamShrThi, string rablMicPlaThi, string txtVol, string txtPow,
            string rablLigOnTes, string rablLinParDegOfTig,string LAMP_BEAD,string rablAcc, string rablSur, string rablPackWhePro, 
            string txtDisQuaDes, string rablWheAcc, string sltDispose,string ddlQCDate, string ddlChkDate, string txtManDate,string ITM,
            string rablAgree)
        {
            try
            {
                int tag = 0;
                if(string.IsNullOrEmpty(txtVol)||string.IsNullOrEmpty(txtPow))
                {
                    return Error("电压和功率不能为空！");
                }
                tag += Quality.SaveElectricalReport(lblChkNo, rablEleAut, rablkModMatSpc, rablLamWireTra, rablWireLen, rablCoreOfCab, rablLamWei, rablLamShrThi,
                                rablMicPlaThi, txtVol, txtPow, LAMP_BEAD, rablLigOnTes, rablLinParDegOfTig, rablAcc, rablSur, rablPackWhePro, txtDisQuaDes, rablWheAcc,
                                sltDispose, "A", ddlQCDate, ddlChkDate, txtManDate);
                var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
                var role = new RoleApp().GetForm(RoleId);
                string state = Quality.CheckState(lblChkNo, ITM);
                if (role.F_FullName.Equals("质检组长") || role.F_FullName.Equals("质检主管"))//check headman
                {
                    if (state.Equals("7"))//checking
                    {
                        if (rablAgree.Equals("Y"))
                        {
                            if (!string.IsNullOrEmpty(ddlChkDate))
                            {
                                tag += Quality.CheckAgree(lblChkNo, ddlChkDate, txtManDate);
                            }
                            else
                            {
                                return Error("审核日期为空！");
                            }
                        }
                        else
                        {
                            tag += Quality.CheckNoAgree(lblChkNo);//has been returned
                        }
                    }
                    else
                    {
                        if (rablWheAcc == "Y")//检验判定
                        {
                            if (Quality.AcceptJudge(lblChkNo))
                                tag += QCSave("2",ddlQCDate, lblChkNo);
                            else
                            {
                                return Error("检验判定为接收时，合格数量不能为0");
                            }
                        }
                        else
                        {
                            if (Quality.NoAcceptJudge(lblChkNo))
                                tag += QCSave("2", ddlQCDate, lblChkNo);
                            else
                            {
                                return Error("检验判定为不接收时，不合格数量不能为0");
                            }
                        }
                    }
                }
                else
                {
                    if (rablWheAcc == "Y")//检验判定
                    {
                        if (Quality.AcceptJudge(lblChkNo))
                            tag += QCSave("2", ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为接收时，合格数量不能为0");
                        }
                    }
                    else
                    {
                        if (Quality.NoAcceptJudge(lblChkNo))
                            tag += QCSave("2", ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为不接收时，不合格数量不能为0");
                        }
                    }
                }
                if (tag > 0)
                {
                    return Success("保存成功！");
                }
                return Error("保存失败！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("操作失败。");
            }
        }

        [HttpPost]
        public ActionResult SaveSurfaceTreatment(string lblChkNo, string rablSurQua, string rablBloProSalFogTes, string rablTheEndTes,
            string rablPackPro, string txtDisQuaDes, string rablWheAcc, string sltDispose, string rablFinWheAcc,string ddlQCDate, string ddlChkDate, string txtManDate, string rablAgree, string ITM)
        {
            //string checkNo, string surQua, string bloproSalfogtes, string theendTes, string packPro, string disquaDes, string wheAcc, string disposeWay, string finWheacc, string qcDate, string chkDate, string manDate)
            int tag = 0;
            tag += Quality.SaveSurfaceReport(lblChkNo, rablSurQua, rablBloProSalFogTes, rablTheEndTes, rablPackPro, txtDisQuaDes, rablWheAcc, sltDispose, rablFinWheAcc, ddlQCDate, ddlChkDate, txtManDate);
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(RoleId);
            string state = Quality.CheckState(lblChkNo, ITM);
            if (role.F_FullName.Equals("质检组长") || role.F_FullName.Equals("质检主管"))//check headman
            {
                if (state.Equals("7"))//checking
                {
                    if (!string.IsNullOrEmpty(ddlChkDate)) {
                        if (rablAgree.Equals("Y"))
                        {
                            if (!string.IsNullOrEmpty(ddlChkDate))
                            {
                                tag += Quality.CheckAgree(lblChkNo, ddlChkDate, txtManDate);
                            }
                            else {
                                return Error("审核日期为空！");
                            }
                        }
                        else
                        {
                            tag += Quality.CheckNoAgree(lblChkNo);//has been returned
                        }
                    }
                }
                else
                {
                    if (rablWheAcc == "Y")//检验判定
                    {
                        if (Quality.AcceptJudge(lblChkNo))
                            tag += QCSave("3",ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为接收时，合格数量不能为0");
                        }
                    }
                    else
                    {
                        if (Quality.NoAcceptJudge(lblChkNo))
                            tag += QCSave("3", ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为不接收时，不合格数量不能为0");
                        }
                    }
                }
            }
            else
            {
                if (rablWheAcc == "Y")//检验判定
                {
                    if (Quality.AcceptJudge(lblChkNo))
                        tag += QCSave("3", ddlQCDate, lblChkNo);
                    else
                    {
                        return Error("检验判定为接收时，合格数量不能为0");
                    }
                }
                else
                {
                    if (Quality.NoAcceptJudge(lblChkNo))
                        tag += QCSave("3", ddlQCDate, lblChkNo);
                    else
                    {
                        return Error("检验判定为不接收时，不合格数量不能为0");
                    }
                }
            }
            if (tag > 0)
            {
                return Success("保存成功！");
            }
            return Error("保存失败！");
        }

        [HttpPost]
        public ActionResult SavePart(string lblChkNo, string rablAppSur, string txtAppSurDes, string rablAssRes, string txtDisQuaDes, string rablWheAcc, string sltDispose, string ddlQCDate, string ddlChkDate, string txtManDate, string rablAgree,string rablUnit,string ITM)
        {
            int tag = 0;
            tag += Quality.SavePartReport(lblChkNo, rablAppSur, txtAppSurDes, rablAssRes,txtDisQuaDes, rablWheAcc, sltDispose, "A", ddlQCDate, ddlChkDate, txtManDate, rablUnit);
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(RoleId);
            string state = Quality.CheckState(lblChkNo, ITM);
            if (role.F_FullName.Equals("质检组长") || role.F_FullName.Equals("质检主管"))//check headman
            {
                if (state.Equals("7"))//checking
                {
                    if (rablAgree.Equals("Y"))
                    {
                        if (!string.IsNullOrEmpty(ddlChkDate))
                        {
                            tag += Quality.CheckAgree(lblChkNo, ddlChkDate, txtManDate);
                        }
                        else
                        {
                            return Error("审核日期为空！");
                        }
                    }
                    else
                    {
                        tag += Quality.CheckNoAgree(lblChkNo);//has been returned
                    }
                }
                else
                {
                    if (rablWheAcc == "Y")//检验判定
                    {
                        if (Quality.AcceptJudge(lblChkNo))
                            tag += QCSave("4",ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为接收时，合格数量不能为0");
                        }
                    }
                    else
                    {
                        if (Quality.NoAcceptJudge(lblChkNo))
                            tag += QCSave("4", ddlQCDate, lblChkNo);
                        else
                        {
                            return Error("检验判定为不接收时，不合格数量不能为0");
                        }
                    }
                }
            }
            else
            {
                if (rablWheAcc == "Y")//检验判定
                {
                    if (Quality.AcceptJudge(lblChkNo))
                        tag += QCSave("4", ddlQCDate, lblChkNo);
                    else
                    {
                        return Error("检验判定为接收时，合格数量不能为0");
                    }
                }
                else
                {
                    if (Quality.NoAcceptJudge(lblChkNo))
                        tag += QCSave("4", ddlQCDate, lblChkNo);
                    else
                    {
                        return Error("检验判定为不接收时，不合格数量不能为0");
                    }
                }
            }
            if (tag > 0)
            {
                return Success("保存成功！");
            }
            return Error("保存失败！");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="ddlQCDate"></param>
        /// <returns></returns>
        private int QCSave(string type,string ddlQCDate,string lblChkNo)
        {
            if (ddlQCDate == "")
                return Quality.UpdateReportTabBody(type, "3", lblChkNo);
            else
                return Quality.UpdateReportTabBody(type, "7", lblChkNo);
        }

        [HttpPost]
        public ActionResult UpdateQty(decimal? QTY_OK, decimal? QTY_QC,decimal? QTY_CHK, string TY_NO,string ITM)
        {
            try
            {
                if (QTY_CHK < QTY_OK || QTY_CHK < QTY_QC || QTY_OK < 0 || QTY_QC < 0)
                {
                    return Error("数据有误！");
                }
                var tag = Quality.UpdateQty(QTY_OK.ToString(), QTY_QC.ToString(), TY_NO, ITM);
                if (tag > 0)
                {
                    return Success("保存成功！");
                }
                return Error("保存失败！");
            }
            catch (Exception ex)
            { 
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        [HttpPost]
        public ActionResult UpdateMultiQty(string AllData)
        {
            var tag = 0;
            var list = JsonConvert.DeserializeObject<List<TF_POS>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                tag += Quality.UpdateQty(item.QTY_OK, item.QTY_QC, item.TY_NO, item.ITM);
            }
            if (tag > 0)
            {
                return Success("保存成功！");
            }
            return Error("保存失败！");
        }

        [HttpPost]
        public ActionResult InsertPart(string checkNo, string CEN_VAL, string UPP_LIM, string LOW_LIM, string MEA_VAL1, string MEA_VAL2, string MEA_VAL3, string MEA_VAL4, string MEA_VAL5, string MEA_VAL6, string ISOVERPROOF, string ISUSE)
        {
            var tag = Quality.InsertPart(checkNo, CEN_VAL, UPP_LIM,LOW_LIM, MEA_VAL1, MEA_VAL2, MEA_VAL3, MEA_VAL4, MEA_VAL5, MEA_VAL6, ISOVERPROOF, ISUSE);
            if (tag > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult UpdatePart(string CEN_VAL, string UPP_LIM, string LOW_LIM, string MEA_VAL1, string MEA_VAL2, string MEA_VAL3, string MEA_VAL4, string MEA_VAL5, string MEA_VAL6, string ISOVERPROOF, string ISUSE, int ID)
        {
            var tag = Quality.UpdatePart(CEN_VAL, UPP_LIM, LOW_LIM, MEA_VAL1, MEA_VAL2, MEA_VAL3, MEA_VAL4, MEA_VAL5, MEA_VAL6, ISOVERPROOF, ISUSE, ID);
            if (tag > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult DeletePart(int keyValue)
        {
            var tag = Quality.DeletePart(keyValue);
            if (tag > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult ShowHistory(string checkNo,string productNo)
        {
            int tag = 0;
            if (!Quality.WhetherExistChkNo(checkNo))
            {
                DataTable sizeDT = Quality.GetSize(productNo);
                int sizeRows = sizeDT.Rows.Count;
                if (sizeRows > 0)
                {
                    DataTable lastDT = Quality.LatelyChkData(productNo, checkNo);
                    DataTable idDt = Quality.GetIDListByCheckNo(checkNo);
                    for (int i = 0; i < lastDT.Rows.Count; i++)
                    {
                        if (i == sizeRows)
                            break;
                        tag += Quality.UpdateExistSize(lastDT.Rows[i][0], lastDT.Rows[i][1], lastDT.Rows[i][2], lastDT.Rows[i][3], lastDT.Rows[i][4], lastDT.Rows[i][5], idDt.Rows[i][0].ToString(), productNo);
                    }
                }
            }
            if (tag > 0)
                return Success("操作成功");
            else
                return Error("零件检验报告中不存在物料编码为" + checkNo + "的历史记录!");
        }



        [HttpGet]
        public ActionResult WhetherGTNum(string TY_NO, string ITM)
        {
           return Content(Quality.WhetherGTNum(ITM, TY_NO).ToJson());
        }
        #endregion

        #region 入库打印

        [HttpGet]
        public ActionResult StoragePrinting()
        {
            return View();
        }

        [HttpPost]
        public ActionResult InStoragePrint(string AllData,string Warehouse)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<TF_POS> list = js.Deserialize<List<TF_POS>>(AllData);
                string checkNoList = "";
                foreach (var item in list)
                {
                    checkNoList += "'" + item.TY_NO + item.ITM + "'" + ",";
                    Quality.UpdatePrintSign(item.ITM, item.TY_NO);
                }
                DataTable table = Quality.GetPrintDetail(checkNoList, Warehouse);
                var tf_pos = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                ViewData["AllData"] = AllData;
                ViewData["Warehouse"] = Warehouse;
                return View(tf_pos);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet]
        public ActionResult GetStoragePrint(string startDate, string endDate,string store,string printSign)
        {
            var table = Quality.InStorePrint(startDate, endDate, printSign);
            if(!string.IsNullOrEmpty(store)&&store!="0")
            {
                string query = "REM LIKE '" + store + "%'";
                if (store == "1")
                {
                    query += "AND SUBSTRING(REM,1,3) NOT IN('1FC','2FC','3FC','OCC','MPC','BLC','BCC','GJC','DZC','OTC') OR REM IS NULL OR REM = ''";
                }
                table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            }

            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpPost]
        public ActionResult ExportPrint(string keyValue,string AllData, string Warehouse)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<TF_POS> list = js.Deserialize<List<TF_POS>>(AllData);
                string checkNoList = "";
                foreach (var item in list)
                {
                    checkNoList += "'" + item.TY_NO + item.ITM + "'" + ",";
                }

                DataTable table = Quality.GetPrintDetail(checkNoList, Warehouse);

                #region 修改列名 删除列
                table.Columns["TY_DD"].ColumnName = "检验日期";
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["TY_NO"].ColumnName = "检验单号‎";
                table.Columns["PRD_NO"].ColumnName = "物料编码‎";
                table.Columns["PRD_NAME"].ColumnName = "物料名称‎";
                table.Columns["TUR_PACK"].ColumnName = "周转";
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["QTY_CHK"].ColumnName = "数量";
                table.Columns["QTY_OK"].ColumnName = "合格数";
                table.Columns["QTY_QC"].ColumnName = "报废数量";
                table.Columns["QTY_LOST"].ColumnName = "不合格数";
                table.Columns["CHK_AREA"].ColumnName = "送检区";
                table.Columns["REM"].ColumnName = "仓位";
                table.Columns.Remove("ITM");
                table.Columns.Remove("UT1");
                table.Columns.Add("少数");
                table.Columns["少数"].SetOrdinal(12);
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

                new NPOIExcel().ExportPrint(table, fileName, savePath);

                return Content(savePath);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region 检验审核
        [HttpGet]
        public ActionResult ExammineCheckIndex()
        {
            return View();
        }

        /// <summary>
        /// 获取检验审核列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="supplier"></param>
        /// <param name="prdNo"></param>
        /// <param name="type"></param>
        /// <param name="chkState"></param>
        /// <returns></returns>
        public ActionResult GetExammineCheckList(string startDate, string endDate, string supplier, string prdNo, string type, string chkState)
        {
            var table = Quality.HeadManCheckTest(startDate, endDate);
            string query = "";
            if (chkState.Equals("7"))
            {
                if (!string.IsNullOrEmpty(supplier) && string.IsNullOrEmpty(prdNo))
                {
                    query = ((type == "0") ? ("SNM LIKE '%" + supplier + "%' AND CHE_ID='7'") : string.Concat(new string[]
                    {
                "SNM LIKE '%",
                supplier,
                "%' AND CHK_KND='",
                type,
                "' AND CHE_ID='7'"
                    }));
                }
                else if (!string.IsNullOrEmpty(prdNo) && string.IsNullOrEmpty(supplier))
                {
                    query = ((type == "0") ? ("PRD_NO LIKE '%" + prdNo + "%' AND CHE_ID='7'") : string.Concat(new string[]
                    {
                "PRD_NO LIKE '%",
                prdNo,
                "%' AND CHK_KND='",
                type,
                "' AND CHE_ID='7'"
                    }));
                }
                else if (string.IsNullOrEmpty(prdNo) && string.IsNullOrEmpty(supplier) && type != "0")
                {
                    query = "CHK_KND='" + type + "' AND CHE_ID='7'";
                }
                else
                {
                    query = "CHE_ID='7'";
                }
            }
            else if (!string.IsNullOrEmpty(supplier) && string.IsNullOrEmpty(prdNo))
            {
                query = ((type == "0") ? ("SNM LIKE '%" + supplier + "%' AND CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0") : string.Concat(new string[]
                {
            "SNM LIKE '%",
            supplier,
            "%' AND CHK_KND='",
            type,
            "' AND CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0"
                }));
            }
            else if (!string.IsNullOrEmpty(prdNo) && string.IsNullOrEmpty(supplier))
            {
                query = ((type == "0") ? ("PRD_NO LIKE '%" + prdNo + "%' AND CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0") : string.Concat(new string[]
                {
            "PRD_NO LIKE '%",
            prdNo,
            "%' AND CHK_KND='",
            type,
            "' AND CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0"
                }));
            }
            else if (string.IsNullOrEmpty(prdNo) && string.IsNullOrEmpty(supplier) && type != "0")
            {
                query = "CHK_KND='" + type + "' AND CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0";
            }
            else
            {
                query = "CHE_ID='4' AND QTY_CHK=QTY_LOST AND ISNULL(QTY_LOST_RTN,0)=0";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

            table.DefaultView.Sort = "SNM asc";

            var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table.DefaultView.ToTable()).ToList();
            
            return Content(list.ToJson());
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="AllData"></param>
        /// <param name="ddlChkDate"></param>
        /// <param name="rablAgree"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ExammineCheck(string AllData,string ddlChkDate,string rablAgree)
        {
            try
            {
                int tag = 0;
                if (string.IsNullOrEmpty(ddlChkDate))
                {
                    return Error("审核日期为空！");
                }
                string managerDate = "张监腾" + DateTime.Today.ToShortDateString();
                var list = JsonConvert.DeserializeObject<List<TF_POS>>(HttpUtility.UrlDecode(AllData));
                foreach (var item in list)
                {
                    if (rablAgree == "Y")
                    {
                        tag += Quality.CheckAgree(item.TY_NO, ddlChkDate, managerDate);
                    }
                    else
                    {
                        tag += Quality.CheckNoAgree(item.TY_NO);
                    }
                }
                return Success("审核成功！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("审核失败！");
            }
        }

        /// <summary>
        /// 反审
        /// </summary>
        /// <param name="AllData"></param>
        /// <param name="ddlChkDate"></param>
        /// <param name="rablAgree"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult JudgeExammineCheck(string AllData)
        {
            try
            {
                int tag = 0;
                var list = JsonConvert.DeserializeObject<List<TF_POS>>(HttpUtility.UrlDecode(AllData));
                foreach (var item in list)
                {
                    tag += Quality.ReCheck(item.TY_NO);
                }
                return Success("反审成功！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
        }

        #endregion

        #region 退货检验报告

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult ReturnGoodsReportIndex()
        {
            return View();
        }

        /// <summary>
        /// 获取退货检验报告列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="filte"></param>
        /// <param name="inputVal"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetReturnGoodsList(string startDate, string endDate, string filte, string inputVal)
        {
            var table = Quality.ReturnGoods(startDate, endDate);
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(roleId);
            string query = "";
            if(role!=null&&!string.IsNullOrEmpty(role.F_FullName))
            {
                if (role.F_FullName == "供应商")
                {
                    query += "CUS_NO='" + OperatorProvider.Provider.GetCurrent().UserCode + "' AND MAN_DATE<>''";
                }
                else if (role.F_FullName == "采购")
                {
                    query += "SAL='" + OperatorProvider.Provider.GetCurrent().UserCode + "'";
                }
                else
                {
                    query += "1=1";
                }
            }else
            {
                query += "1=1";
            }
            switch (filte)
            {
                case "1":
                    query += " AND SNM LIKE '%"+ inputVal + "%'";
                    break;
                case "2":
                    query += " AND TY_NO LIKE '%" + inputVal + "%'";
                    break;
                case "3":
                    query += " AND PRD_NO LIKE '%" + inputVal + "%'";
                    break;
                case "4":
                    query += " AND BIL_NO LIKE '%" + inputVal + "%'";
                    break;
                case "5":
                    query += " AND BUILD_BIL LIKE '%" + inputVal + "%'";
                    break;
                case "6":
                    query += " AND CGNAME LIKE '%" + inputVal + "%'";
                    break;
                default:
                    query += "";
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="keyValue"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="filte"></param>
        /// <param name="inputVal"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ExportReturnGoods(string keyValue, string startDate, string endDate, string filte, string inputVal)
        {
            try
            {
                var table = Quality.ReturnGoods(startDate, endDate);
                var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
                var role = new RoleApp().GetForm(roleId);
                string query = "";
                if (role != null && !string.IsNullOrEmpty(role.F_FullName))
                {
                    if (role.F_FullName == "供应商")
                    {
                        query += "CUS_NO='" + OperatorProvider.Provider.GetCurrent().UserCode + "' AND MAN_DATE<>''";
                    }
                    else if (role.F_FullName == "采购")
                    {
                        query += "SAL='" + OperatorProvider.Provider.GetCurrent().UserCode + "'";
                    }
                    else
                    {
                        query += "1=1";
                    }
                }
                else
                {
                    query += "1=1";
                }
                switch (filte)
                {
                    case "1":
                        query += " AND SNM LIKE '%" + inputVal + "%'";
                        break;
                    case "2":
                        query += " AND TY_NO LIKE '%" + inputVal + "%'";
                        break;
                    case "3":
                        query += " AND PRD_NO LIKE '%" + inputVal + "%'";
                        break;
                    case "4":
                        query += " AND BIL_NO LIKE '%" + inputVal + "%'";
                        break;
                    case "5":
                        query += " AND BUILD_BIL LIKE '%" + inputVal + "%'";
                        break;
                    case "6":
                        query += " AND CGNAME LIKE '%" + inputVal + "%'";
                        break;
                    default:
                        query += "";
                        break;
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                #region 修改列名 删除列
                table.Columns["SNM"].ColumnName = "厂商";
                table.Columns["TY_DD"].ColumnName = "验收日期";
                table.Columns["TY_NO"].ColumnName = "验收单号";
                table.Columns["BIL_NO"].ColumnName = "来源单号";
                table.Columns["PRD_NO"].ColumnName = "物料编码";
                table.Columns["PRD_NAME"].ColumnName = "物料名称";
                table.Columns["SPC"].ColumnName = "规格";
                table.Columns["QTY_CHK"].ColumnName = "验货数量";
                table.Columns["UT"].ColumnName = "单位";
                table.Columns["QTY_LOST"].ColumnName = "不合格数";
                table.Columns["DISQUA_DES"].ColumnName = "退货原因";
                table.Columns["BUILD_BIL"].ColumnName = "退货单号";
                table.Columns["QC_DATE"].ColumnName = "质检";
                table.Columns["CHK_DATE"].ColumnName = "审核";
                table.Columns["MAN_DATE"].ColumnName = "主管";
                table.Columns["CGNAME"].ColumnName = "采购员";

                table.Columns.Remove("CHK_KND");
                table.Columns.Remove("ITM");
                table.Columns.Remove("SAL");
                table.Columns.Remove("CUS_NO");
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

        #region 检验标准建档

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult ExammineStandardIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SizeStandardForm()
        {
            return View();
        }

        /// <summary>
        /// 获取退货检验报告列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="filte"></param>
        /// <param name="inputVal"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetExammineStandardList(Pagination pagination, string prdNo)
        {
            var table = Quality.GetAllSize();



            string query = (string.IsNullOrEmpty(prdNo) ? "" : ("PRD_NO LIKE '%" + prdNo + "%'"));
            
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

            pagination.records = table.Rows.Count;

            var list = Supplier.Code.Model.ModelConvertHelper<SizeStandard>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();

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
        /// 增加
        /// </summary>
        /// <param name="PRD_NO"></param>
        /// <param name="ORI_SIZE"></param>
        /// <param name="MAX_SIZE"></param>
        /// <param name="MIN_SIZE"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitSizeStandard(string PRD_NO, string ORI_SIZE, string MAX_SIZE, string MIN_SIZE, string ID)
        {
            try
            {
                int tag = 0;
                if (!string.IsNullOrEmpty(ID))
                {
                    tag = Quality.UpdateSizeRange(PRD_NO, ORI_SIZE, MAX_SIZE, MIN_SIZE, ID);
                }
                else {
                    tag = Quality.InsertSizeRange(PRD_NO, ORI_SIZE, MAX_SIZE, MIN_SIZE);
                }
                if (tag > 0)
                {
                    return Success("操作成功！");
                }
                return Error("操作失败！");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error(ex.Message);
            }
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
                if (Request.Files.Count < 1)
                {
                    return Error("操作失败");
                }
                string filename = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
                string virtualPath = String.Format("~/Excel/{0}", filename);
                string path = Server.MapPath(virtualPath);
                Request.Files[0].SaveAs(path);//上传文件

                if (Quality.ImportExcel(path))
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
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keyValue"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteSizeStandard(string keyValue)
        {
            var Ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < Ids.Length; i++)
            {
                tag+=Quality.DeleteSizeRange(Ids[i]);
            }
            if(tag>0)
            {
                return Success("成功删除"+tag+"行数据！");
            }
            return Error("操作失败！");
        }
        #endregion
    }
}
