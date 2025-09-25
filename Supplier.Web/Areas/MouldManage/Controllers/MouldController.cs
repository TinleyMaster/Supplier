using Newtonsoft.Json;
using Supplier.Application.MouldManage;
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

namespace Supplier.Web.Areas.MouldManage.Controllers
{
    [HandlerLogin]
    public class MouldController : ControllerBase
    {

        // GET: /MouldManage/Mould/
        public static object obj = new object();
        MouldApp mouldApp = new MouldApp();

        #region 模具资料建档
        [HttpGet]
        public ActionResult MouldDataIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult UpdateMouldForm()
        {
            return View();
        }

        
        [HttpGet]
        public ActionResult MouldDetailIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetMouldDataList(Pagination pagination, int ddlState,string condition, string startDate,string endDate,bool report)
        {
            var query = " 1=1";
            var table = mouldApp.MouldDetails(startDate,endDate, report);
            switch (ddlState)
            {
                case 0:
                    query += null;
                    break;
                case 1:
                    query += " AND CONTRACTNO LIKE '%" + condition + "%'";
                    break;
                case 2:
                    query += " AND Supplier LIKE '%" + condition + "%'";
                    break;
                case 3:
                    query += " AND BALANCE<=0";
                    break;
                case 4:
                    query += " AND BALANCE>0";
                    break;
                case 5:
                    query += " AND ADVSUM>0";
                    break;
                case 6:
                    query += " AND PRD_NO LIKE '%" + condition + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            var list = Supplier.Code.Model.ModelConvertHelper<Mould>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult GetMouldDetailList(string keyValue,string startDate, string endDate)
        {
            var query = "MOULDID='" + keyValue + "'";
            var table = mouldApp.MouldDetails(startDate, endDate, false);
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        [HttpPost]
        public ActionResult DeleteMould(string AllData)
        {
            var tag = 0;
            var table = JsonConvert.DeserializeObject<List<Mould>>(HttpUtility.UrlDecode(AllData));
            foreach (var item in table)
            {
                tag+=mouldApp.Delete(item.CONTRACTNO);
            }
            if(tag>0)

            {
                return Success("操作成功！");
            }

            return Error("模具已付款，无法删除");
        }

        [HttpPost]
        public ActionResult SubmitEditMouldForm(string MOULDID, string MOULDCS, string CONTRACTNO, string ADDRESS, string CUSTOMER, string PRD_NO,
            string NAME, string ENG, string MOULDTYPE, string NUM, string  COST, string ANTRUM, string STARTDATE, string CYCLE, string FINISHDATE,
            string SUPDATE, string REVIEWDATE, string SAMPLEDATE, string SAMPLEOK, string MOULDOK, string MOULDSIZE, double EXCHANGERATE, string REMARK,
            string ADVBUYERPAY, string LIFETIMESUM,string ADDUPNUM, string LASTDATE,string ISVALID, string ISRETURNFEE, string PAYTYPE,string startDate,string endDate)
        {

            lock (obj) {
                try
                {
                    if (MOULDCS.IndexOf('(') != -1)
                        MOULDCS = MOULDCS.Substring(MOULDCS.IndexOf('(') + 1, 6);
                    if (ADDRESS.IndexOf('(') != -1)
                        ADDRESS = ADDRESS.Substring(ADDRESS.IndexOf('(') + 1, 6);
                    string IMG = "", DWG = "", AFFANNEX = "", CONTRACTANNEX = ""; var tag = 0;
                    if (Request.Files.Count > 0)
                    {
                        Supplier.Code.FileHelper.CreateMouldAnnexFolder(MOULDID);

                        if (Request.Files["IMG"] != null && !string.IsNullOrEmpty(Request.Files["IMG"].FileName))
                        {
                            var file = Request.Files["IMG"];
                            string virtualPath = String.Format("~/File/MouldAnnex/{0}/{1}", MOULDID, file.FileName);
                            IMG = file.FileName;
                            string path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                            file.SaveAs(path);
                        }
                        if (Request.Files["AFFANNEX"] != null && !string.IsNullOrEmpty(Request.Files["AFFANNEX"].FileName))
                        {
                            var file = Request.Files["AFFANNEX"];
                            string virtualPath = String.Format("~/File/MouldAnnex/{0}/{1}", MOULDID, file.FileName);
                            AFFANNEX = file.FileName;
                            string path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                            file.SaveAs(path);
                        }
                        if (Request.Files["CONTRACTANNEX"] != null && !string.IsNullOrEmpty(Request.Files["CONTRACTANNEX"].FileName))
                        {
                            var file = Request.Files["CONTRACTANNEX"];
                            string virtualPath = String.Format("~/File/MouldAnnex/{0}/{1}", MOULDID, file.FileName);
                            CONTRACTANNEX = file.FileName;
                            string path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                            file.SaveAs(path);
                        }
                        if (Request.Files["DWG"] != null && !string.IsNullOrEmpty(Request.Files["DWG"].FileName))
                        {
                            var file = Request.Files["DWG"];
                            string virtualPath = String.Format("~/File/MouldAnnex/{0}/{1}", MOULDID, file.FileName);
                            DWG = file.FileName;
                            string path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                            file.SaveAs(path);
                        }
                    }
                    if (mouldApp.WhetherChangeAdd(MOULDID, ADDRESS))
                    {
                        string oldAddress = mouldApp.OldMouldAdd(MOULDID).ToString();
                        string totalAddress = string.Empty;
                        if (mouldApp.FirstUpdate(MOULDID))
                        {
                            string newAddress = mouldApp.NewMouldAdd(MOULDID).ToString();
                            totalAddress = newAddress + "→" + ADDRESS;
                        }
                        else
                        {
                            totalAddress = oldAddress + "→" + ADDRESS;
                        }
                        tag += mouldApp.UpdateData(MOULDID, oldAddress, OperatorProvider.Provider.GetCurrent().UserCode, totalAddress);
                    }
                    tag += mouldApp.UpdateMould(CONTRACTNO, MOULDCS, ADDRESS, CUSTOMER, MOULDTYPE, PRD_NO, NAME, ENG, NUM, COST, ANTRUM, STARTDATE, CYCLE, FINISHDATE,
                       SUPDATE, REVIEWDATE, SAMPLEDATE, SAMPLEOK, MOULDOK, MOULDSIZE, LIFETIMESUM, ADDUPNUM, LASTDATE, REMARK, ISVALID,
                       ISRETURNFEE, ADVBUYERPAY, EXCHANGERATE / 100, IMG, DWG, AFFANNEX, CONTRACTANNEX, PAYTYPE, MOULDID);
                    return Success("操作成功！");
                }
                catch (Exception ex)
                {
                    new ErrorLogApp().SubmitForm(ex);
                    return Error("未修改成功！");
                }
            }
        }

        [HttpGet]
        public ActionResult Export(string keyValue,int ddlState, string condition, string startDate, string endDate)
        {
            var query = " 1=1";

            var table = mouldApp.MouldDetails(startDate, endDate, false);

            switch (ddlState)
            {
                case 0:
                    query += null;
                    break;
                case 1:
                    query += " AND CONTRACTNO LIKE '%" + condition + "%'";
                    break;
                case 2:
                    query += " AND Supplier LIKE '%" + condition + "%'";
                    break;
                case 3:
                    query += " AND BALANCE<=0";
                    break;
                case 4:
                    query += " AND BALANCE>0";
                    break;
                case 5:
                    query += " AND ADVSUM>0";
                    break;
                case 6:
                    query += " AND PRD_NO LIKE '%" + condition + "%'";
                    break;
            }

            table = Supplier.Code.ExtTable.GetDataFilter(table, query);

            foreach (DataRow row in table.Rows)
            {
                var ISVALID = "";
                switch (row["ISVALID"].ToString())
                {
                    case "1":
                        ISVALID = "正在使用";
                        break;

                    case "2":
                        ISVALID = "暂停使用";
                        break;

                    case "3":
                        ISVALID = "已废弃";
                        break;
                }
                row["ISVALID"] = ISVALID;
                row["ISRETURNFEE"] = (row["ISRETURNFEE"].ToString() == "Y") ? "是" : "否" ;
                row["PAYTYPE"] = (row["PAYTYPE"].ToString() == "Z") ? "自投" : "客户投";
                row["CONTRACTISCONFIRM"] = (row["CONTRACTISCONFIRM"].ToString() == "Y") ? "已确认" : "未确认"; 
            }

            #region 编辑列名
            table.Columns["MOULDID"].ColumnName = "模具编号";
            table.Columns["CONTRACTNO"].ColumnName ="合约编号";
            table.Columns["MOULDCS"].ColumnName = "开模供应商";
            table.Columns["ADDRESS"].ColumnName = "模具所在地";
            table.Columns["CUSTOMER" ].ColumnName ="客户";
            table.Columns["PRD_NO" ].ColumnName = "物料编码";
            table.Columns["NAME"].ColumnName = "产品名称";
            table.Columns["ENG"].ColumnName ="产品型号";
            table.Columns["MOULDTYPE"].ColumnName ="模具类型";
            table.Columns["NUM"].ColumnName ="数量";
            table.Columns["COST"].ColumnName = "模具费";
            table.Columns["ANTRUM" ].ColumnName = "模/腔";
            table.Columns["STARTDATE"].ColumnName ="开模日期";
            table.Columns["CYCLE"].ColumnName ="开模周期";
            table.Columns["FINISHDATE"].ColumnName ="要求完成日期"; 
            table.Columns["SUPDATE"].ColumnName = "厂商回签日期";        
            table.Columns["REVIEWDATE"].ColumnName ="评审日期";
            table.Columns["SAMPLEDATE"].ColumnName ="首次送样日期"; 
            table.Columns["SAMPLEOK" ].ColumnName ="样件确认日期";
            table.Columns["MOULDOK"].ColumnName = "模具确认日期";        
            table.Columns["MOULDSIZE"].ColumnName ="模具尺寸";
            table.Columns["LIFETIMESUM"].ColumnName ="模具寿命数量";                        
            table.Columns["SQTY"].ColumnName = "累计交货数量";               
            table.Columns["MOS_DD" ].ColumnName = "最后一次下单时间" ;                            
            table.Columns["REMARK" ].ColumnName = "备　　注" ;                            
            table.Columns["ISVALID"].ColumnName = "状态";
            table.Columns["ISRETURNFEE"].ColumnName ="是否退模具费用" ;                          
            table.Columns["ADVBUYERPAY"].ColumnName ="需预付款" ;
            table.Columns["EXCHANGERATE"].ColumnName = "税率"; 
            table.Columns["PAYTYPE"].ColumnName = "付款方式";
            table.Columns["CONTRACTISCONFIRM"].ColumnName = "合约是否确认";
            table.Columns["CONFIRMUSER"].ColumnName ="确认人" ;
            table.Columns["CONFIRMDATE"].ColumnName ="确认日期" ;
            table.Columns["CHANGERECORD"].ColumnName = "模具所在地更改记录";
            table.Columns["ADVPAY"].ColumnName = "预付款日期";
            table.Columns["ADVSUM"].ColumnName = "预付款";
            table.Columns["PAYDATE"].ColumnName = "付款日期";
            table.Columns["PAYSUM"].ColumnName = "付款金额";

            table.Columns.Remove("ISRETURNALREADYFEE");
            table.Columns.Remove("IMG");
            table.Columns.Remove("AFFANNEX");
            table.Columns.Remove("CONTRACTANNEX");
            table.Columns.Remove("BALANCE");
            table.Columns.Remove("INVOICE");
            table.Columns.Remove("COLLFEE");
            table.Columns.Remove("PAYREMARK");
            table.Columns.Remove("INVOICESUM");
            #endregion

            string path = HttpContext.Server.MapPath("/Excel/");

            string fileName = Supplier.Code.FileHelper.InitFileName(keyValue);
            
            string savePath = path + fileName;

            new NPOIExcel().Export(table, fileName, savePath);

            return Content(savePath);
        }

        [HttpPost]
        public void DownloadMould(string keyValue)
        {
            string sourFilePath = Server.MapPath("~/File/MouldAnnex/" + keyValue);
            string rarFilePath = sourFilePath + ".rar";
            Supplier.Code.FileHelper.PackFiles(rarFilePath,sourFilePath);
            Supplier.Code.FileHelper.ResponseFile(Request, Response, keyValue+".rar", rarFilePath, 5120000);
            Supplier.Code.FileHelper.DeleteFile(rarFilePath);
        }
        
        #endregion

        #region 模具账款登记
        [HttpGet]
        public ActionResult MouldAccountsIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult MouldAccountForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetMouldAccountsList(Pagination pagination,int ddlState, string condition, string startDate, string endDate)
        {
            var query = "";
            var table = mouldApp.MouldDetails(startDate, endDate, false);
            switch (ddlState)
            {
                case 0:
                    query = null;
                    break;
                case 1:
                    query = "CONTRACTNO LIKE '%" + condition.Trim() + "%'";
                    break;
                case 2:
                    query = "Supplier LIKE '%" + condition.Trim() + "%'";
                    break;
                case 3:
                    query = "BALANCE<=0";
                    break;
                case 4:
                    query = "BALANCE>0";
                    break;
                case 5:
                    query = "ADVSUM>0";
                    break;
                case 6:
                    query = "PRD_NO LIKE '%" + condition.Trim() + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            var list = Supplier.Code.Model.ModelConvertHelper<Mould>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult SubmitAccountForm(string ADVPAY,decimal? COST, decimal? ADVSUM,decimal? BALANCE,string PAYDATE,decimal? PAYSUM,string INVOICE,decimal? COLLFEE,string ISRETURNALREADYFEE,string PAYREMARK,decimal? INVOICESUM,string MOULDID)
        {
            BALANCE = (COST ?? 0) - (ADVSUM ?? 0)-(PAYSUM ?? 0);
            var tag = mouldApp.UpdateData(ADVPAY, ADVSUM, BALANCE, PAYDATE, PAYSUM, INVOICE, COLLFEE, INVOICESUM, ISRETURNALREADYFEE, PAYREMARK,  MOULDID);
            if(tag>0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }
        #endregion

        #region 开模查询
        [HttpGet]
        public ActionResult CheckUser()
        {
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            if (role != null && role.F_FullName != "供应商")
            {
                return Json(true,JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult OpenMouldQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetOpenMouldQueryList(Pagination pagination,int ddlState, string condition, string startDate, string endDate)
        {
            var query = " 1=1 ";
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            var supplier = mouldApp.SupplierSim(userId)+ "(" + userId + ")";
            if (role != null && role.F_FullName == "供应商")
            {
                query = " MOULDCS ='" + supplier + "(" + userId + ")'";
            }
            var table = mouldApp.MouldDetails(startDate, endDate, false);
            switch (ddlState)
            {
                case 0:
                    break;
                case 1:
                    query += " AND ENG LIKE '%" + condition + "%'";
                    break;
                case 2:
                    query += " AND NAME LIKE '%" + condition + "%'";
                    break;
                case 3:
                    query += " AND MOULDTYPE LIKE '%" + condition + "%'";
                    break;
                case 4:
                    query = " AND CUSTOMER LIKE '%" + condition + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            var list = Supplier.Code.Model.ModelConvertHelper<Mould>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        #endregion

        #region 模具查询
        [HttpGet]
        public ActionResult MouldQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ContractForm()
        {
            return View();
        }
        [HttpGet]
        public ActionResult GetMouldQueryList(Pagination pagination,int ddlState, string condition, string startDate, string endDate)
        {
            var query = " 1=1 ";
            var userId = OperatorProvider.Provider.GetCurrent().UserCode;
            var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
            var address = mouldApp.SupplierSim(userId) + "(" + userId + ")";
            if (role != null && role.F_FullName == "供应商")
            {
                query = " ADDRESS ='" + address + "'";
            }
            var table = mouldApp.MouldDetails(startDate, endDate, false);
            switch (ddlState)
            {
                case 0:
                    break;
                case 1:
                    query += " AND ENG LIKE '%" + condition + "%'";
                    break;
                case 2:
                    query += " AND NAME LIKE '%" + condition + "%'";
                    break;
                case 3:
                    query += " AND MOULDTYPE LIKE '%" + condition + "%'";
                    break;
                case 4:
                    query = " AND CUSTOMER LIKE '%" + condition + "%'";
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            var list = Supplier.Code.Model.ModelConvertHelper<Mould>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult SubmitContractForm(string MOULDID,string CONFIRMUSER)
        {
            var tag = mouldApp.UpdateData(CONFIRMUSER,DateTime.Now.ToString("yyyy-MM-dd"),MOULDID);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        #endregion

       
    }
}
                                                                                                                                                                                                                                                                                                                                                                                                                        