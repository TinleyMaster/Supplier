using Supplier.Application.ReconciliationManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Code.Excel;
using Supplier.Domain.ViewModel;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Supplier.Web.Areas.ReconciliationManage.Controllers
{
    [HandlerLogin]
    public class SupplierController : ControllerBase
    {
        ReconciliationApp reconcApp = new ReconciliationApp();
        public static object obj = new object();

        #region 标准模板图示

        [HttpGet]
        public ActionResult DefaultIndex()
        {
            return View();
        }

        #endregion

        #region 对账申请
        [HttpGet]
        public ActionResult ReconciliationApplyIndex()
        {
            return View();
        }

        /// <summary>
        /// 导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UploadFile(string ddlYear, string ddlMonth, string txtMan)
        {
            try
            {
                lock (obj)
                {
                    var path = Supplier.Code.FileHelper.SaveUploadFile(Request);
                    if (!string.IsNullOrEmpty(path))
                    {
                        if (reconcApp.ImportExcel(path, ddlYear, ddlMonth, txtMan))
                        {
                            return Success("操作成功！");
                        }
                        return Error("数据导入失败！");
                    }
                    else
                    {
                        return Error("文件为空！");
                    }
                }
            }  
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }
        #endregion

        #region 供应商对账查询

        [HttpGet]
        public ActionResult ReconcQueryIndex()
        {
            return View();
        }
        

        [HttpGet]
        public ActionResult ReconcQueryDetailIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult UploadInvoiceForm()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult GetReconcQueryList(Pagination pagination)
        {
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var table = reconcApp.ReconcileDtInfo(OperatorProvider.Provider.GetCurrent().UserCode);
            pagination.records = table.Rows.Count;
            var list = Supplier.Code.Model.ModelConvertHelper<Reconciliation>.ConvertToModel(table).ToList();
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
        public ActionResult GetSupplierQueryList(Pagination pagination)
        {
            var roleId = OperatorProvider.Provider.GetCurrent().RoleId;
            var table = reconcApp.ReconcileDtInfo(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetReconcQueryDetailList(string keyValue)
        {
            var table = reconcApp.ReconcilePreviewInfo(keyValue);
            
            var list = Supplier.Code.Model.ModelConvertHelper<Reconciliation>.ConvertToModel(table).ToList();
                                                                                                                                                                    
            return Content(list.ToJson());
        }

        [HttpGet]
        public ActionResult GetReconcQueryHeadList(string keyValue)
        {
            var table = reconcApp.ReconcilePreviewHeadInfo(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult WhetherSupplier(string keyValue)
        {
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if(role!=null&&role.F_FullName=="供应商")
            {
                return Json(true,JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExportReconciExcel(string keyValue)
        {
            DataTable dtHead = reconcApp.ReconcilePreviewHeadInfo(keyValue);

            DataTable dtBody= reconcApp.ReconcilePreviewInfo(keyValue);
            
            string path = HttpContext.Server.MapPath("/Excel/");

            var fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";


            string savePath = path + fileName;
            if (dtBody.Columns["ID"] != null)
            {
                dtBody.Columns.Remove("ID");
            }
            dtBody.Columns["CS_SH_DD"].ColumnName = "送货日期";
            dtBody.Columns["CS_SH_NO"].ColumnName = "送货单号";
            dtBody.Columns["XY_PO_NO"].ColumnName = "客户单号";
            dtBody.Columns["XY_PRD_NO"].ColumnName = "物料编码";
            dtBody.Columns["XY_PRD_NAME"].ColumnName = "物料名称";
            dtBody.Columns["CS_QTY"].ColumnName = "数量";
            dtBody.Columns["CS_UP"].ColumnName = "单价";
            dtBody.Columns["CS_AMT"].ColumnName = "金额";
            dtBody.Columns["AFFIRM_AMT"].ColumnName = "确认金额";
            dtBody.Columns["CS_REMARK"].ColumnName = "备注";
            new NPOIExcel().ExportReconciliation(dtHead,dtBody, fileName, savePath);

            return Content(savePath);

        }

        [HttpPost]
        public ActionResult SaveUploadTicketFile(string cs_sq_no)
        {
            string path = "";
            if (Request.Files.Count > 0)
            {
                string ticketNo = string.Empty;
                Supplier.Code.FileHelper.CreateTicketFolder(cs_sq_no);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    string virtualPath = String.Format("~/File/Ticket/{0}/{1}", cs_sq_no, file.FileName);
                    path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                    file.SaveAs(path);
                    ticketNo += Path.GetFileNameWithoutExtension(file.FileName);
                    if (i != Request.Files.Count - 1)
                    {
                        ticketNo += ",";
                    }
                }
                var tag = reconcApp.UploadTicket(cs_sq_no, ticketNo);
                if (tag > 0)
                {
                    return Success("操作成功！");
                }
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public void DownloadTicket(string keyValue)
        {
            string sourFilePath = Server.MapPath("~/File/Ticket/" + keyValue);
            string rarFilePath = sourFilePath + ".rar";
            Supplier.Code.FileHelper.PackFiles(rarFilePath, sourFilePath);
            Supplier.Code.FileHelper.ResponseFile(Request, Response, keyValue + ".rar", rarFilePath, 5120000);
            Supplier.Code.FileHelper.DeleteFile(rarFilePath);
        }

        [HttpPost]
        public void DownloadTickets(string keyValue)
        {
            string rarFilePath = "";
            string fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
            string[] ids = keyValue.Split(',');
            rarFilePath = Server.MapPath("~/File/Ticket/" + fileName);
            Directory.CreateDirectory(rarFilePath);
            foreach (var id in ids)
            {
                string sourFilePath = Server.MapPath("~/File/Ticket/" + id);
                if(Directory.Exists(sourFilePath))
                {
                    string[] sourFileList = Directory.GetFiles(sourFilePath);
                    string destinationFilePath = rarFilePath + "/" + id;
                    Directory.CreateDirectory(destinationFilePath);
                    foreach (var item in sourFileList)
                    {
                        FileInfo file = new FileInfo(item);
                        Supplier.Code.FileHelper.CopyFolder(sourFilePath, destinationFilePath);
                    }
                }
            }
            Supplier.Code.FileHelper.CompressFolder(rarFilePath, rarFilePath+".rar");
            Supplier.Code.FileHelper.ResponseFile(Request, Response, fileName + ".rar", rarFilePath + ".rar", 5120000);
            Supplier.Code.FileHelper.DeleteFile(rarFilePath);
        }

        #endregion

        #region 对账确认

        [HttpGet]
        public ActionResult ReconciConfirmIndex()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult ReconcConfirmDetailIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetReconciConfirmList()
        {
            var table = reconcApp.ReconcileAffirmInfo(OperatorProvider.Provider.GetCurrent().UserCode);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetReconcConfirmDetailList(string keyValue)
        {
            var table = reconcApp.ReconcileAffirmDetailInfo(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        [HttpGet]
        public ActionResult GetReconciHeadList(string keyValue)
        {
            var table = reconcApp.ReconcilePreviewHeadInfo(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpPost]
        public ActionResult UpdateRemark(string id, string CS_REMARK)
        {
            var lastRemark = ""; var tag = 0;
             var oldRemark = reconcApp.GetOneReconciliation(id);
            if (!string.IsNullOrEmpty(CS_REMARK))
            {
                if (!object.Equals(oldRemark, DBNull.Value))
                {
                    lastRemark = oldRemark.ToString()+ "|";
                }
                string totalRemark = lastRemark + CS_REMARK;
                tag = reconcApp.UpdateRemark(totalRemark,id);
            }
            if (tag > 0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult AgainAffirm(string reconcileNo)
        {
            var tag = reconcApp.AgainAffirm(reconcileNo);
            if(tag>0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult SupplierConfirm(string reconcileNo, string reconcileName)
        {
            var tag = reconcApp.Affirm(reconcileNo, reconcileName);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        
        #endregion

    }
}
