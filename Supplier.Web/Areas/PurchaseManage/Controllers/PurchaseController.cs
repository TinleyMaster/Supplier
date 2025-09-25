using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Supplier.Application.PurchaseManage;
using Supplier.Code;
using Supplier.Domain.ViewModel;
using Newtonsoft.Json;
using Supplier.Application.SystemManage;
using System.Diagnostics;
using Supplier.Code.Excel;

namespace Supplier.Web.Areas.PurchaseManage.Controllers
{
    [HandlerLogin]
    public class PurchaseController : ControllerBase
    {
        public static object obj = new object();

        PurchaseApp PurchaseApp = new PurchaseApp();

        #region 采购确认
        [HttpGet]
        [HandlerAuthorize]
        public ActionResult ConfirmIndex()
        {
            return View();
        }

        /// <summary>
        /// 采购确认列表
        /// </summary>
        /// <param name="ddlState"></param>
        /// <param name="txtIDStart"></param>
        /// <param name="txtIDEnd"></param>
        /// <param name="txtDateStart"></param>
        /// <param name="txtDateEnd"></param>
        /// <param name="txtName"></param>
        /// <param name="txtAnalysis"></param>
        /// <param name="txtTitcks"></param>
        /// <param name="ddlDays"></param>
        /// <returns></returns>
        public ActionResult GetSQLList(int? ddlState, string txtIDStart, string txtIDEnd, string txtDateStart, string txtDateEnd, string txtName, string txtAnalysis, string txtTitcks, string ddlDays)
        {
            DataTable table = null;
            var userName = OperatorProvider.Provider.GetCurrent().UserCode;
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(roleId);
            
            if (ddlState == null)//默认情况的查询
            {
                ddlState = 0;
                ddlDays = "0";
            }
            if (role.F_FullName.Equals("采购"))
            {
                if (ddlState == 0)//未外发
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.AFFIRMSTAFF IS NULL AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1 AND (SAL='CG00' OR SAL='" + userName + "'))");
                }
                else if (ddlState == 1)//审核中
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.TAGS='T' AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1 AND (SAL='CG00' OR SAL='" + userName + "'))");
                }
                else
                {//已外发
                    SqlParameter[] parameter = {
                    new SqlParameter("@ddlDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtStartDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtEndDate",SqlDbType.VarChar,10),
                    new SqlParameter("@Searchwhere",SqlDbType.VarChar,10),
                    new SqlParameter("@txtSearch",SqlDbType.VarChar,20),
                    new SqlParameter("@LogUser",SqlDbType.VarChar,10),
                };
                    parameter[0].Value = string.IsNullOrEmpty(txtIDStart) ? "B.OS_DD" : "A.EST_DD";
                    parameter[1].Value = string.IsNullOrEmpty(txtIDStart) ? (string.IsNullOrEmpty(txtDateStart) ? DateTime.Today.Year + "-01-01" : txtDateStart) : txtIDStart;
                    parameter[2].Value = string.IsNullOrEmpty(txtIDEnd) ? (string.IsNullOrEmpty(txtDateEnd) ? DateTime.Today.Year + "-12-31" : txtDateEnd) : txtIDEnd;
                    parameter[3].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ? "B.OS_NO" : "B.BIL_NO") : "B.CUS_NO";
                    parameter[4].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ?
                        txtTitcks : txtAnalysis) : txtName;
                    parameter[5].Value = userName;
                    table = PurchaseApp.GetSQLList("pos_PurchaseAffirm_AlreadyOut", parameter);
                }
            }
            else
            {

                if (ddlState == 0)//未外发
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.AFFIRMSTAFF IS NULL AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1)");
                }
                else if (ddlState == 1)//审核中
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.TAGS='T' AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1)");
                }
                else
                {//已外发
                    SqlParameter[] parameter = {
                new SqlParameter("@ddlDate",SqlDbType.VarChar,10),
                new SqlParameter("@txtStartDate",SqlDbType.VarChar,10),
                new SqlParameter("@txtEndDate",SqlDbType.VarChar,10),
                new SqlParameter("@Searchwhere",SqlDbType.VarChar,10),
                new SqlParameter("@txtSearch",SqlDbType.VarChar,20),
                new SqlParameter("@LogUser",SqlDbType.VarChar,10),
            };
                    parameter[0].Value = string.IsNullOrEmpty(txtIDStart) ? "B.OS_DD" : "A.EST_DD";
                    parameter[1].Value = string.IsNullOrEmpty(txtIDStart) ? (string.IsNullOrEmpty(txtDateStart) ? DateTime.Today.Year + "-01-01" : txtDateStart) : txtIDStart;
                    parameter[2].Value = string.IsNullOrEmpty(txtIDEnd) ? (string.IsNullOrEmpty(txtDateEnd) ? DateTime.Today.Year + "-12-31" : txtDateEnd) : txtIDEnd;
                    parameter[3].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ? "B.OS_NO" : "B.BIL_NO") : "B.CUS_NO";
                    parameter[4].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ?
                        txtTitcks : txtAnalysis) : txtName;
                    parameter[5].Value = userName;
                    table = PurchaseApp.GetSQLList("pos_PurchaseAffirm_AlreadyOut", parameter);
                }
            }
            
            var list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();

            return Content(list.ToJson());
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="keyValue"></param>
        /// <param name="ddlState"></param>
        /// <param name="txtIDStart"></param>
        /// <param name="txtIDEnd"></param>
        /// <param name="txtDateStart"></param>
        /// <param name="txtDateEnd"></param>
        /// <param name="txtName"></param>
        /// <param name="txtAnalysis"></param>
        /// <param name="txtTitcks"></param>
        /// <param name="ddlDays"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ExportExcel(string keyValue, int? ddlState, string txtIDStart, string txtIDEnd, string txtDateStart, string txtDateEnd, string txtName, string txtAnalysis, string txtTitcks, string ddlDays)
        {
            DataTable table = null;
            var userName = OperatorProvider.Provider.GetCurrent().UserCode;
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var role = new RoleApp().GetForm(roleId);
            if (ddlState == null)//默认情况的查询
            {
                ddlState = 0;
                ddlDays = "0";
            }
            if (role.F_FullName.Equals("采购"))
            {
                if (ddlState == 0)//未外发
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.AFFIRMSTAFF IS NULL AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1 AND (SAL='CG00' OR SAL='" + userName + "'))");
                }
                else if (ddlState == 1)//审核中
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.TAGS='T' AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1 AND (SAL='CG00' OR SAL='" + userName + "'))");
                }
                else
                {//已外发
                    SqlParameter[] parameter = {
                    new SqlParameter("@ddlDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtStartDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtEndDate",SqlDbType.VarChar,10),
                    new SqlParameter("@Searchwhere",SqlDbType.VarChar,10),
                    new SqlParameter("@txtSearch",SqlDbType.VarChar,20),
                    new SqlParameter("@LogUser",SqlDbType.VarChar,10),
            };
                    parameter[0].Value = string.IsNullOrEmpty(txtIDStart) ? "B.OS_DD" : "A.EST_DD";
                    parameter[1].Value = string.IsNullOrEmpty(txtIDStart) ? (string.IsNullOrEmpty(txtDateStart) ? DateTime.Today.Year + "-01-01" : txtDateStart) : txtIDStart;
                    parameter[2].Value = string.IsNullOrEmpty(txtIDEnd) ? (string.IsNullOrEmpty(txtDateEnd) ? DateTime.Today.Year + "-12-31" : txtDateEnd) : txtIDEnd;
                    parameter[3].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ? "B.OS_NO" : "B.BIL_NO") : "B.CUS_NO";
                    parameter[4].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ?
                        txtTitcks : txtAnalysis) : txtName;
                    parameter[5].Value = userName;
                    table = PurchaseApp.GetSQLList("pos_PurchaseAffirm_AlreadyOut", parameter);
                }
            }
            else
            {

                if (ddlState == 0)//未外发
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.AFFIRMSTAFF IS NULL AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1)");
                }
                else if (ddlState == 1)//审核中
                {
                    table = PurchaseApp.GetNoOutDays(userName, ddlDays, txtIDStart, txtIDEnd, txtDateStart, txtDateEnd, txtName, txtTitcks, txtAnalysis, " AND E.TAGS='T' AND B.CUS_NO IN (SELECT CUS_NO FROM CUST WHERE OBJ_ID<>1)");
                }
                else
                {//已外发
                    SqlParameter[] parameter = {
                    new SqlParameter("@ddlDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtStartDate",SqlDbType.VarChar,10),
                    new SqlParameter("@txtEndDate",SqlDbType.VarChar,10),
                    new SqlParameter("@Searchwhere",SqlDbType.VarChar,10),
                    new SqlParameter("@txtSearch",SqlDbType.VarChar,20),
                    new SqlParameter("@LogUser",SqlDbType.VarChar,10)
                 };
                    parameter[0].Value = string.IsNullOrEmpty(txtIDStart) ? "B.OS_DD" : "A.EST_DD";
                    parameter[1].Value = string.IsNullOrEmpty(txtIDStart) ? (string.IsNullOrEmpty(txtDateStart) ? DateTime.Today.Year + "-01-01" : txtDateStart) : txtIDStart;
                    parameter[2].Value = string.IsNullOrEmpty(txtIDEnd) ? (string.IsNullOrEmpty(txtDateEnd) ? DateTime.Today.Year + "-12-31" : txtDateEnd) : txtIDEnd;
                    parameter[3].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ? "B.OS_NO" : "B.BIL_NO") : "B.CUS_NO";
                    parameter[4].Value = string.IsNullOrEmpty(txtName) ? (string.IsNullOrEmpty(txtAnalysis) ?
                        txtTitcks : txtAnalysis) : txtName;
                    parameter[5].Value = userName;
                    table = PurchaseApp.GetSQLList("pos_PurchaseAffirm_AlreadyOut", parameter);
                }
            }
            #region 列名处理
            table.Columns["OS_DD"].ColumnName="单据日期";
            table.Columns["CUS_NO"].ColumnName="厂商代号";
            table.Columns["SNM"].ColumnName="厂商简称";
            table.Columns["OS_NO"].ColumnName="采购单号";
            table.Columns["ITM"].ColumnName="项次";
            table.Columns["PRD_NO"].ColumnName="物料编码";
            table.Columns["PRD_NAME"].ColumnName="物料名称" ;
            table.Columns["NAME_ENG"].ColumnName="型号";
            table.Columns["SPC"].ColumnName="规格";
            table.Columns["QTY"].ColumnName="采购数量";
            table.Columns["UT"].ColumnName="单位";
            table.Columns["up"].ColumnName="单价";
            table.Columns["UPPrice"].ColumnName="定价政策";
            table.Columns["AlertMessage"].ColumnName="警示";
            table.Columns["EST_DD"].ColumnName="交期";
            table.Columns["hopeDate"].ColumnName="期望交期";
            table.Columns["WH"].ColumnName="收货仓";
            table.Columns["YiSongNo"].ColumnName="已送数量";
            table.Columns["WeiSongNo"].ColumnName="未送数量";
            table.Columns["ZaiJianNo"].ColumnName="在检数量";
            table.Columns["YiJieNo"].ColumnName="已接数量";
            table.Columns["PanTuiNo"].ColumnName="判退数量";
            table.Columns["IsAffirm"].ColumnName="是否确认";
            table.Columns["BIL_NO"].ColumnName="分析单号";
            table.Columns["rem"].ColumnName="订单备注";
            table.Columns["simpleName"].ColumnName="表面颜色";
            table.Columns["sup1"].ColumnName="主供应商";
            table.Columns["suggest"].ColumnName="厂商反馈信息";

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

        /// <summary>
        /// 采购确认
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCheckPurchaseList()
        {
            var userName = OperatorProvider.Provider.GetCurrent().UserName;
            DataTable table = PurchaseApp.GetNoOutDays(userName, "0", "", "", "", "", "", "", "", " AND E.TAGS='T'");
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }

        /// <summary>
        /// 外发
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult OutGoing(string AllData)
        {
            var userName = OperatorProvider.Provider.GetCurrent().UserName;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            for (int i = 0; i < list.Count; i++)
             {
                lock (obj) {

                    ArrayList array = new ArrayList();
                    if (!PurchaseApp.ExistTF_POS_Z(list[i].OS_NO, list[i].ITM))
                    {
                        string str = $"INSERT INTO TF_POS_Z(OS_ID,OS_NO,ITM,BBH) VALUES('PO','{list[i].OS_NO}','{list[i].ITM}',NULL);";
                        array.Add(str);
                    }
                    string sql = "UPDATE tf_pos_z SET affirmstaff='" + userName + "',tags='Y' WHERE OS_NO='" + list[i].OS_NO + "' AND ITM='" + list[i].ITM + "' AND tags IS NULL";
                    string sql1 = PurchaseApp.GetUpdateSql(userName, list[i].OS_NO, list[i].PRD_NO, "");
                    array.Add(sql);
                    array.Add(sql1);
                    PurchaseApp.OutGoing(array);
                    //if ( <= 0)
                    //{
                    //    return Error("操作失败！");
                    //}
                }
            }
            return Success("操作成功！");
        }


        /// <summary>
        /// 执行
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Execute(string AllData, string hopeDays, bool chkOut)
        {
            int tag = 0;
            Hashtable csIdHt = new Hashtable();
            string csId = string.Empty;
            var userName = OperatorProvider.Provider.GetCurrent().UserName;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            foreach (var item in list)
            {
                if (!PurchaseApp.ExistTF_POS_Z(item.OS_NO, item.ITM))
                {
                    string str = $"INSERT INTO TF_POS_Z(OS_ID,OS_NO,ITM,BBH) VALUES('PO','{item.OS_NO}','{item.ITM}',NULL);";
                    PurchaseApp.ExcuteSql(str);
                }
                if (chkOut)
                {
                    tag = PurchaseApp.Execute(hopeDays, userName, item.OS_NO, item.ITM, item.PRD_NO);
                }
                else
                {
                    tag = PurchaseApp.Execute(hopeDays, item.OS_NO, item.ITM);
                }
                if (PurchaseApp.IsOutgoingEmail(item.OS_NO, item.PRD_NO) > 0)
                {
                    csId = item.sup1;
                    if (!csIdHt.Contains(csId))
                    {
                        csIdHt.Add(csId, csId);
                        PurchaseApp.SendPurchaseEmail(csId);
                    }
                }
            }
            if (tag >= 0)
            {
                return Success("执行成功！");
            }
            return Error("操作失败！");
        }

        /// <summary>
        /// 下载模板
        /// </summary>
        /// <param name="keyValue"></param>
        [HttpPost]
        public void DownloadPurchase(string keyValue)
        {
            try
            {
                string filename = Server.UrlDecode(keyValue);
                string filepath = Path.Combine(Server.MapPath("/File/Temp/"), keyValue);
                if (FileDownHelper.FileExists(filepath))
                {
                    FileDownHelper.DownLoadold(filepath, filename);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 采购审核
        [HttpGet]
        [HandlerAuthorize]
        public ActionResult CheckPurchaseIndex()
        {
            return View();
        }

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult CheckPurchaseForm()
        {
            return View();
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CheckPurchase(string AllData)
        {
            int tag = 0;
            Hashtable csIdHt = new Hashtable();
            string csId = string.Empty;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            foreach (var item in list)
            {
                tag = PurchaseApp.CheckData(item.OS_NO, item.ITM);

                if (tag > 0)
                {
                    csId = item.sup1;
                    if (!csIdHt.Contains(csId))
                    {
                        csIdHt.Add(csId, csId);
                        PurchaseApp.SendPurchaseEmail(csId);
                    }
                }
            }
            if (tag >= 0)
            {
                return Success("审核成功！");
            }
            return Error("操作失败！");
        }
        #endregion
        
        #region 主厂商设置

        [HttpGet]
        [HandlerAuthorize]
        public ActionResult SettingSupplierIndex()
        {
            return View();
        }

        /// <summary>
        /// 获取原供应商
        /// </summary>
        /// <param name="PRD_NO">物料编码</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetOldSupplier(string PRD_NO)
        {
            var table = PurchaseApp.GetOldSupplier(PRD_NO);
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }
        /// <summary>
        /// 保存新供应商
        /// </summary>
        /// <param name="prdNo">物料编码</param>
        /// <param name="newSupplier">新供应商名</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveNewSupplier(string prdNo, string newSupplier)
        {
            try
            {

                bool tag = PurchaseApp.ExistSupplier(newSupplier);
                if(tag)
                {
                    if(PurchaseApp.UpdateNewSupplier(prdNo,newSupplier)>0)
                    {
                        return Success("操作成功！");
                    }
                    return Error("操作失败！");
                }
                return Error("供应商不存在！");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// 撤销主供应商
        /// </summary>
        /// <param name="prdNo">物料编码</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelSupplier(string prdNo)
        {
            try
            {
                if (PurchaseApp.UpdateNewSupplier(prdNo, "") > 0)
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
                    var table = PurchaseApp.ImportExcel(path);
                    table.Columns[0].ColumnName = "PRD_NO";
                    table.Columns[1].ColumnName = "SUP1";
                    table.Columns.Add("ID", typeof(string));
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        table.Rows[i]["ID"] = i;
                    }
                    var list = Supplier.Code.Json.DataTableToJson(table);
                    return Content(list);
                }
                else {
                    return Error("文件上传失败！");
                }
                
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult MultiSave(string AllData)
        {
           var list = JsonConvert.DeserializeObject<List<TF_POS>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in list)
            {
                var tag = PurchaseApp.UpdateNewSupplier(item.PRD_NO,item.SUP1);
                item.Status = tag.ToString();
            }
            return Content(list.ToJson());
        }
        #endregion

        #region 厂商更改
        public ActionResult UpdateSuplier()
        {
            return View();
        }

        public ActionResult GetOldSNM(string OrderNO)
        {
            var oldNo = PurchaseApp.GetFirmNo(OrderNO);
            var oldSNM = PurchaseApp.GetFirmName(OrderNO);
            return Json(new { oldNo, oldSNM }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetOrderDetail(string OrderNO)
        {
            var table = PurchaseApp.FirmDetails(OrderNO);
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }

        public ActionResult ChangeSupplier(string newSupplier,string oldSupplier,string orderNo) {
            if (newSupplier.Trim().Length > 0)
            {
                if (!newSupplier.Trim().ToUpper().Equals(oldSupplier))
                {
                    if (PurchaseApp.IsExistFirmNo(newSupplier.ToUpper()))
                    {
                        if (PurchaseApp.IsAlreadyCase(orderNo))
                        {
                            if (PurchaseApp.IsAlreadyCheck(orderNo))
                            {
                                int tag = PurchaseApp.ChangeFirmNo(orderNo, oldSupplier, newSupplier.ToUpper(), OperatorProvider.Provider.GetCurrent().UserCode);
                                if (tag > 0)
                                {
                                    return Success("确认成功");
                                }
                                else {
                                    return Error("确认失败");
                                }
                            }
                            else
                            {
                                return Error("已产生验收记录，无法修改此厂商");
                            }
                        }
                        else
                        {
                            return Error("此单已经结案，无法修改此厂商");
                        }
                    }
                    else
                    {
                        return Error("无此厂商");
                    }
                }
                else
                {
                    return Error("新厂商代号不允许与旧厂商代号相同");
                }
            }
            return Error("新厂商代号不能为空");
        }
        #endregion

    }
}
