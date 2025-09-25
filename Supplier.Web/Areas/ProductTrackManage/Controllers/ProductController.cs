using Newtonsoft.Json;
using Supplier.Application.ProductManage;
using Supplier.Code;
using Supplier.Domain.ViewModel;
using Supplier.Web.Areas.ProductTrackManage.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.ProductTrackManage.Controllers
{
    public class ProductController : ControllerBase
    {
        ProductApp productApp = new ProductApp();
        private object obj = new object();

        #region 视图
        // GET: ProductTrackManage/Product
        public ActionResult BaseIndex()
        {
            return View();
        }
        
        public ActionResult BaseProductForm()
        {
            return View();
        }
        
        public ActionResult UploadForm()
        {
            return View();
        }

        public ActionResult BaseProductDetail()
        {
            return View();
        }

        public ActionResult SaveAsBaseProductForm()
        {
            return View();
        }

        public ActionResult ExammineProductIndex()
        {
            return View();
        }

        public ActionResult ExammineProductForm()
        {
            return View();
        }

        public ActionResult ExammineProductQueryIndex()
        {
            return View();
        }

        public ActionResult ExammineProductDetail()
        {
            return View();
        }
        public ActionResult SaveExmineProductForm()
        {
            return View();
        }

        public ActionResult ExmineProductReportIndex()
        {
            return View();
        }

        public ActionResult DocViewForm()
        {
            return View();
        }

        public ActionResult MaterialFileIndex()
        {
            return View();
        }

        public ActionResult MaterialFileForm()
        {
            return View();
        }
        
        #endregion

        #region 查询
        public ActionResult GetBaseProductList(string keyValue)
        {
            try
            {
                DataTable dt = productApp.GetBaseProductList(keyValue);
                DataView dv = dt.DefaultView;
                if (!string.IsNullOrEmpty(keyValue))
                {
                    dv.RowFilter = "PRD_NO='" + keyValue + "'";
                }
                dv.Sort = "CREATE_DATE DESC";
                dt = dv.ToTable();
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetProductList(string MrpNo,string MoNo)
        {
            try
            {
                if (string.IsNullOrEmpty(MrpNo) && string.IsNullOrEmpty(MoNo))
                {
                    return null;
                }
                DataTable dt = productApp.GetProductList();
                DataView dv = dt.DefaultView;
                string query = "1=1 ";
                if (!string.IsNullOrEmpty(MrpNo))
                {
                    query += " AND MRP_NO =  '" + MrpNo + "'";
                }
                if (!string.IsNullOrEmpty(MoNo))
                {
                    query += " AND MO_NO = '" + MoNo + "'";
                }
                dv.RowFilter = query;
                dt = dv.ToTable();
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetProductForm(string keyValue)
        {
            try
            {
                DataTable dt = productApp.GetBaseProductForm(keyValue);

                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetBaseProductForm(string keyValue)
        {
            try
            {
                DataTable dt = productApp.GetProductForm(keyValue);

                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetExamineProductForm(string keyValue)
        {
            try
            {
                DataTable dt = productApp.GetExamineProductForm(keyValue);

                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetExammineProductList(string MrpNo, string MoNo,string dep)
        {
            try
            {
                DataTable dt = productApp.GetExammineProductList();
                DataView dv = dt.DefaultView;
                string query = "1=1 ";
                if (!string.IsNullOrEmpty(MrpNo))
                {
                    query += " AND MRP_NO = '" + MrpNo + "'";
                }

                if (!string.IsNullOrEmpty(MoNo))
                {
                    query += " AND MO_NO = '" + MoNo + "'";
                }

                if (!string.IsNullOrEmpty(dep))
                {
                    query += " AND DEP = '" + dep + "'";
                }
                dv.RowFilter = query;
                dt = dv.ToTable();
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetProduceLineList()
        {
            try
            {
                DataTable dt = productApp.ProduceLine();

                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetAllProduceLineList()
        {
            try
            {
                DataTable dt = productApp.AllProduceLine();

                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetCaseExammineProductList(string MrpNo, string MoNo, string dep, string startDate, string endDate)
        {
            try
            {
                DataTable dt = productApp.GetCaseExammineProductList();
                DataView dv = dt.DefaultView;
                string query = "1=1 ";
                if (!string.IsNullOrEmpty(MrpNo))
                {
                    query += " AND MRP_NO = '" + MrpNo + "'";
                }
                if (!string.IsNullOrEmpty(MoNo))
                {
                    query += " AND MO_NO = '" + MoNo + "'";
                }
                if (!string.IsNullOrEmpty(dep))
                {
                    query += " AND DEP = '" + dep + "'";
                }
                if (!string.IsNullOrEmpty(startDate))
                {
                    query += " AND QC_DATE >= '" + startDate + "'";
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    query += " AND QC_DATE <= '" + endDate + "'";
                }
                dv.RowFilter = query;
                dt = dv.ToTable();
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex );
                return null;
            }
        }

        public ActionResult GetTodayReportList(string DEP,string startDate,string endDate)
        {
            try
            {
                DataTable dt = productApp.GetReportListByDate(startDate, endDate);
                DataView dv = dt.DefaultView;
                if (!string.IsNullOrEmpty(DEP))
                {
                    dv.RowFilter = " DEP = '" + DEP + "'";
                }
                dt = dv.ToTable();
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetTodayAllReportList() {
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                DataTable dt = productApp.GetAllReportListByDate(date);
                return Content(Supplier.Code.Json.DataTableToJson(dt));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetPrdtCompleStatus(string qcNo)
        {
            try
            {
                DataTable table = productApp.GetPrdtCompleStatus(qcNo);
                return Content(Supplier.Code.Json.DataTableToJson(table));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetPrdtComplePercent(string qcNo)
        {
            try
            {
                DataTable table = productApp.GetPrdtComplePercent(qcNo);
                
                return Content(Supplier.Code.Json.DataTableToJson(table));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }

        public ActionResult GetDepPrdtComplePercent(string dep)
        {
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");

                DataTable table = productApp.GetAllPrdtComplePercent(date, dep);

                return Content(Supplier.Code.Json.DataTableToJson(table));
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }
        
        public ActionResult GetPrdtQualificationRate(string qcNo)
        {
            DataTable dt = productApp.GetPrdtQualificationRate(qcNo);

            return Content(Supplier.Code.Json.DataTableToJson(dt));
        }

        public ActionResult GetMaterialFileList(Pagination pagination, string keyword)
        {
            try
            {
                DataTable table = productApp.GetMaterialFileList(keyword);
                var list = Supplier.Code.Model.ModelConvertHelper<Mould>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
                pagination.records = table==null?0:table.Rows.Count;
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
                new ErrorLogApp().SubmitForm(ex);
                return null;
            }
        }
        
        #endregion

        #region 提交数据
        [HttpPost]
        public ActionResult SaveUploadFile(string PRD_NO)
        {
            string path = "";
            if (Request.Files.Count > 0)
            {
                string files = string.Empty;
                Supplier.Code.FileHelper.CreateProductDocFolder(PRD_NO);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    string virtualPath = String.Format("~/File/ProductDoc/{0}/{1}", PRD_NO, file.FileName);
                    path = System.Web.HttpContext.Current.Server.MapPath(virtualPath);
                    file.SaveAs(path);
                    files += file.FileName;
                    if (i != Request.Files.Count - 1)
                    {
                        files += ",";
                    }
                }
                var tag = productApp.UploadProductDoc(PRD_NO, files);
                if (tag > 0)
                {
                    return Success("操作成功！");
                }
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult SubmitProductForm(string keyValue,string PRD_NO,string SPC,string PRD_NAME,string REMARK, string Str)
        {
            try
            {
                List<BASEPRODUCTIEM> list = JsonConvert.DeserializeObject<List<BASEPRODUCTIEM>>(Str);
                List<string> delList = list.Select(t=>t.ITM).ToList();
                if (string.IsNullOrEmpty(keyValue))
                {
                    if (Request.Files.Count == 0)
                    {
                        return Error("文件未上传");
                    }
                }
                else{
                    var delItem = string.Join(",", delList);
                    var maxItem = list.Max(t => t.ITM);
                    ArrayList arrayList = new ArrayList();
                    string str = "DELETE FROM XY_BASEPRDT WHERE PRD_NO='" + keyValue + "';";
                    string str1 = "DELETE FROM XY_BASEPRDTITEM WHERE PRD_NO='" + keyValue + "' AND ITM >"+ maxItem + ";";
                    arrayList.Add(str);
                    arrayList.Add(str1);
                    productApp.DeleteBaseProduct(arrayList);
                }
                ArrayList sqlList = new ArrayList();
                string sql = string.Concat(new object[]
                {
                    "INSERT INTO [dbo].[XY_BASEPRDT]([CREATE_DATE],[PRD_NO], [SPC], [PRD_NAME], [REMARK]) VALUES('",
                    DateTime.Now,
                    "','",
                    PRD_NO,
                    "','",
                    SPC,
                    "','",
                    PRD_NAME,
                    "','",
                    REMARK,
                    "')"
                });
                sqlList.Add(sql);
                if (!string.IsNullOrEmpty(keyValue))
                {
                    DataTable dt = productApp.GetBaseProductItems(keyValue);
                    var oldlist = Supplier.Code.Model.ModelConvertHelper<BASEPRODUCTIEM>.ConvertToModel(dt).ToList();
                    for (int i = 0; i < list.Count; i++)
                    {
                        lock (obj)
                        {
                            var item = list[i];
                            bool isExist = oldlist.Count(t => t.ITM == item.ITM) > 0;
                            var file = Request.Files[item.ITM];
                            string fileName = string.Empty;
                            string str = string.Empty;
                            if (file != null)
                            {
                                string ext = Path.GetExtension(file.FileName);
                                fileName = PRD_NO + item.ITM + DateTime.Now.ToString("yy-MM-dd-HH-mm-ss") + ext;
                                string virtualPath = String.Format("~/File/BASE_PRODUCT/");
                                string path = Server.MapPath(virtualPath);
                                Directory.CreateDirectory(path);
                                if (Directory.Exists(path))
                                {
                                    file.SaveAs(path + Path.DirectorySeparatorChar + fileName);
                                }
                                if (isExist)
                                {
                                    str = string.Concat(new object[]{
                                    "UPDATE [dbo].[XY_BASEPRDTITEM] SET [PRD_NO]='",
                                    PRD_NO
                                    ,"', [IMG]='",
                                    file.FileName
                                    ,"', [IMGURL]='"
                                    ,"/File/BASE_PRODUCT/"+ fileName
                                    ,"', [RULE]='",
                                    item.RULE
                                    ,"' WHERE [PRD_NO]='",
                                    keyValue
                                    ,"' AND ITM=",
                                    item.ITM,
                                    ";"
                                });
                                }
                                else
                                {
                                    str = string.Concat(new object[]{
                                    "INSERT INTO [dbo].[XY_BASEPRDTITEM]([PRD_NO], [ITM], [IMG], [IMGURL], [RULE]) VALUES('",
                                    PRD_NO,
                                    "',",
                                    item.ITM,
                                    ",'",
                                    file.FileName,
                                    "','",
                                    "/File/BASE_PRODUCT/"+ fileName,
                                    "','",
                                    item == null ? "" : item.RULE,
                                    "');"
                                });
                                }
                            }
                            else
                            {
                                if (isExist)
                                {
                                    str = string.Concat(new object[]{
                                "UPDATE [dbo].[XY_BASEPRDTITEM] SET [PRD_NO]='",
                                PRD_NO
                                ,"', [RULE]='",
                                item.RULE
                                ,"' WHERE [PRD_NO]='",
                                keyValue
                                ,"' AND ITM=",
                                item.ITM,
                                ";"
                             });
                                }
                                else
                                {
                                    str = string.Concat(new object[]{
                                    "INSERT INTO [dbo].[XY_BASEPRDTITEM]([PRD_NO], [ITM],[RULE]) VALUES('",
                                    PRD_NO,
                                    "',",
                                    item.ITM,
                                    ",'",
                                    item == null ? "" : item.RULE,
                                    "');"
                                });
                                }
                            }
                            sqlList.Add(str);
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < Request.Files.Count; i++)
                    {
                        string ITM = Request.Files.AllKeys[i].Trim();
                        string ext = Path.GetExtension(Request.Files[i].FileName);
                        string filename = PRD_NO + ITM + DateTime.Now.ToString("yy-MM-dd-HH-mm-ss") + ext;
                        string virtualPath = String.Format("~/File/BASE_PRODUCT/");
                        string path = Server.MapPath(virtualPath);
                        Directory.CreateDirectory(path);
                        if (Directory.Exists(path))
                        {
                            Request.Files[i].SaveAs(path + Path.DirectorySeparatorChar + filename);
                        }
                        var item = list.Where(t => t.ITM == ITM).FirstOrDefault();
                        string str = string.Concat(new object[]{
                                "INSERT INTO [dbo].[XY_BASEPRDTITEM]([PRD_NO], [ITM], [IMG], [IMGURL], [RULE]) VALUES('",
                                PRD_NO,
                                "',",
                                ITM,
                                ",'",
                                Request.Files[i].FileName,
                                "','",
                                "/File/BASE_PRODUCT/"+ filename,
                                "','",
                                item == null ? "" : item.RULE,
                                "')"
                            });
                        sqlList.Add(str);
                    }
                }
                if (productApp.InsertExammineProduct(sqlList) > 0)
                {
                    return Success("操作成功！");
                }
                else
                {
                    return Error("操作失败！");
                }
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("操作失败:"+ex.Message);
            }
        }

        [HttpPost]
        public ActionResult SaveAsProductForm(string keyValue, string PRD_NO, string SPC, string PRD_NAME, string REMARK, string Str)
        {
            try
            {
                List<BASEPRODUCTIEM> list = JsonConvert.DeserializeObject<List<BASEPRODUCTIEM>>(Str);
                List<string> delList = list.Select(t => t.ITM).ToList();
                DataTable dt = productApp.GetBaseProductForm(keyValue);
                List<BASEPRODUCTIEM> oldlist = Supplier.Code.Model.ModelConvertHelper<BASEPRODUCTIEM>.ConvertToModel(dt).ToList();
                if (string.IsNullOrEmpty(keyValue))
                {
                    if (Request.Files.Count == 0)
                    {
                        return Error("文件未上传");
                    }
                }
                ArrayList sqlList = new ArrayList();
                string sql = string.Concat(new object[]
                {
                    "INSERT INTO [dbo].[XY_BASEPRDT]([CREATE_DATE],[PRD_NO], [SPC], [PRD_NAME], [REMARK]) VALUES('",
                     DateTime.Now,
                    "','",
                    PRD_NO,
                    "','",
                    SPC,
                    "','",
                    PRD_NAME,
                    "','",
                    REMARK,
                    "')"
                });
                sqlList.Add(sql);
                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    bool isExist = oldlist.Count(t => t.ITM == item.ITM) > 0;
                    var file = Request.Files[item.ITM];
                    string fileName = string.Empty;
                    string str = string.Empty;
                    if (file != null)
                    {
                        string ext = Path.GetExtension(file.FileName);
                        fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ext;
                        string virtualPath = String.Format("~/File/BASE_PRODUCT/");
                        string path = Server.MapPath(virtualPath);
                        Directory.CreateDirectory(path);
                        if (Directory.Exists(path))
                        {
                            file.SaveAs(path + Path.DirectorySeparatorChar + fileName);
                        }
                        string IMGURL = isExist ? oldlist[i].IMGURL : "/File/BASE_PRODUCT/" + fileName;
                        string IMG = isExist ? oldlist[i].IMG : file.FileName;
                        str = string.Concat(new object[]{
                                    "INSERT INTO [dbo].[XY_BASEPRDTITEM]([PRD_NO], [ITM], [IMG], [IMGURL], [RULE]) VALUES('",
                                    PRD_NO,
                                    "',",
                                    item.ITM,
                                    ",'",
                                    IMG,
                                    "','",
                                    IMGURL,
                                    "','",
                                    item == null ? "" : item.RULE,
                                    "');"
                                });
                    }
                    else
                    {
                        string IMGURL = isExist ? oldlist[i].IMGURL : "";
                        string IMG = isExist ? oldlist[i].IMG : "";
                        str = string.Concat(new object[]{
                                    "INSERT INTO [dbo].[XY_BASEPRDTITEM]([PRD_NO], [ITM], [IMG], [IMGURL], [RULE]) VALUES('",
                                    PRD_NO,
                                    "',",
                                    item.ITM,
                                    ",'",
                                    IMG,
                                    "','",
                                    IMGURL,
                                    "','",
                                    item == null ? "" : item.RULE,
                                    "');"
                                });
                    }
                    sqlList.Add(str);
                }
                if (productApp.InsertExammineProduct(sqlList) > 0)
                {
                    return Success("操作成功！");
                }
                else
                {
                    return Error("操作失败！");
                }
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("操作失败:" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult DeleteBaseProduct(string keyValue)
        {
            var Ids = keyValue.Split(',');
            ArrayList arrayList = new ArrayList();
            for (int i = 0; i < Ids.Length; i++)
            {
                DataTable baseTable = productApp.GetExamineByMRPNo(Ids[i]);
                if (baseTable.Rows.Count > 0)
                {
                    return Error("成品编码：" + Ids[i] + "已生成检验单，不能删除！");
                }
                string str = "DELETE FROM XY_BASEPRDT WHERE PRD_NO='"+Ids[i] + "';";
                string str1 = "DELETE FROM XY_BASEPRDTITEM WHERE PRD_NO='" + Ids[i] + "';";
                arrayList.Add(str);
                arrayList.Add(str1);
            }
            if (productApp.DeleteBaseProduct(arrayList) > 0)
            {
                return Success("成功删除数据！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult DistributeBill(string AllData)
        {
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            ArrayList arrayList = new ArrayList();
            foreach (var item in list)
            {
                 
                DataTable baseTable = productApp.GetBaseProductForm(item.MRP_NO);
                if (baseTable.Rows.Count==0) {
                    return Error("成品编码："+ item.MRP_NO + "未录入检验基础资料！");
                }
                if (productApp.GetExamineByMRPNo(item.MRP_NO, item.MO_NO)) {
                    return Error("该制令单已派单！");
                }
                string QC_NO = CreateQCNo();
                string str = string.Format(@"INSERT INTO [dbo].[XY_QCPRODUCT]([QC_NO],[QC_DATE],[MO_NO], [MRP_NO], 
                [NAME_ENG], [NAME], [QTY], [TEMPNUM], [UNITTIME], [NEED_DD],
                [NEW_ML_NO],[DEP], [CASE_TAG]) VALUES ('{0}','{1}','{2}', '{3}', '{4}', '{5}', 
                {6}, {7}, {8}, '{9}', '{10}', '{11}', 'F');",
                QC_NO,DateTime.Now.ToShortDateString(), item.MO_NO, item.MRP_NO, item.NAME_ENG, item.NAME, item.QTY,
                string.IsNullOrEmpty(item.TEMPNUM) ? "null" : item.TEMPNUM,
                string.IsNullOrEmpty(item.UNITTIME) ? "null" : item.UNITTIME,
                item.NEED_DD, item.NEW_ML_NO,
                item.DEP);
                arrayList.Add(str);
                DataTable table = productApp.GetBaseProductForm(item.MRP_NO);
                if (table.Rows.Count > 0){
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        string str1 = string.Format(@"INSERT INTO [dbo].[XY_QCPRODCTITEM]([QC_NO], 
                        [ITM], [TEMPNUM], [VERIFNUM], [REMAINNUM], [VERIF_TAG]) 
                        VALUES ('{0}',{1}, {2}, {3}, {4}, '{5}');",
                        QC_NO, (i + 1), item.TEMPNUM, 0, item.TEMPNUM, 0);
                        arrayList.Add(str1);
                    }
                }
            }
            if (productApp.DistributeBill(arrayList) > 0)
            {
                return Success("操作成功！");
            }
            else
            {
                return Error("操作失败！");
            }
        }

        [HttpPost]
        public ActionResult SubmitExammineProduct(string MO_NO,string MRP_NO,string NAME_ENG, string NAME
            , string QTY, string TEMPNUM, string UNITTIME, string NEED_DD, string NEW_ML_NO, string DEP)
        {
            ArrayList arrayList = new ArrayList();
            if (!productApp.ExistMrpNo(MRP_NO)) {
                return Error("不存在该成品编码！");
            }
            DataTable baseTable = productApp.GetBaseProductForm(MRP_NO);
            if (baseTable.Rows.Count == 0)
            {
                return Error("成品编码：" + MRP_NO + "未录入检验基础资料！");
            }
            string QC_NO = CreateQCNo();
            string str = string.Format(@"INSERT INTO [dbo].[XY_QCPRODUCT]([QC_NO],[QC_DATE],[MO_NO], [MRP_NO], 
                [NAME_ENG], [NAME], [QTY], [TEMPNUM], [UNITTIME], [NEED_DD],
                [NEW_ML_NO],[DEP], [CASE_TAG]) VALUES ('{0}','{1}','{2}', '{3}', '{4}', '{5}', 
                {6}, {7}, {8}, '{9}', '{10}', '{11}', 'F');",
            QC_NO, DateTime.Now.ToShortDateString(), MO_NO, MRP_NO, NAME_ENG, NAME, QTY,
            string.IsNullOrEmpty(TEMPNUM) ? "null" : TEMPNUM,
            string.IsNullOrEmpty(UNITTIME) ? "null" : UNITTIME,
            NEED_DD, NEW_ML_NO,DEP);
            arrayList.Add(str);
            DataTable table = productApp.GetBaseProductForm(MRP_NO);
            if (table.Rows.Count > 0)
            {
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    string str1 = string.Format(@"INSERT INTO [dbo].[XY_QCPRODCTITEM]([QC_NO], 
                        [ITM], [TEMPNUM], [VERIFNUM], [REMAINNUM], [VERIF_TAG]) 
                        VALUES ('{0}',{1}, {2}, {3}, {4}, '{5}');",
                    QC_NO, (i + 1), TEMPNUM, 0, i == 0 ? TEMPNUM : "0", 0);
                    arrayList.Add(str1);
                }
            }
            if (productApp.DistributeBill(arrayList) > 0)
            {
                return Success("操作成功！");
            }
            else
            {
                return Error("操作失败！");
            }
        }

        private string CreateQCNo()
        {
            string qcStr = string.Empty;
            string date = DateTime.Now.Date.ToString("yyyyMMdd");
            object obj = productApp.GetQCNo(date);
            if (obj != null)
            {
                int dbNum = int.Parse(obj.ToString().Remove(0, 8));
                int tempNum = dbNum + 1;
                string tempVal = string.Empty;
                if (dbNum < 9)
                    tempVal = "000" + tempNum.ToString();
                else if (dbNum == 9) tempVal = "0010";
                else if (dbNum > 9 && dbNum < 99)
                    tempVal = "00" + tempNum.ToString();
                else if (dbNum == 99) tempVal = "0100";
                else
                    tempVal = "0" + tempNum.ToString();
                qcStr = date + tempVal;
            }
            else {
                qcStr = date + "0001";
            }
            return qcStr;
        }

        //[HttpPost]
        //public ActionResult SaveItems(string QC_NO, int ITM,string VERIFNUM,string REMAINNUM,bool VERIF_TAG)
        //{

        //    ArrayList arrayList = new ArrayList();
        //    DataTable table = productApp.GetExamineProduct(QC_NO);
        //    if (table.Rows.Count > 0) {
        //        string tempNum = table.Rows[0]["TEMPNUM"].ToString();
        //        if (VERIF_TAG)
        //        {
        //            string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET [VERIFNUM] =[VERIFNUM]+1,NOWNUM=VERIFNUM+1,
        //        [REMAINNUM] = [REMAINNUM]-1,[QUALIFIED] = (CASE WHEN QUALIFIED IS NULL THEN CONVERT(varchar, VERIFNUM+1) ELSE QUALIFIED+','+ CONVERT(varchar, VERIFNUM+1) END)
        //        WHERE [QC_NO] = '{0}' AND [ITM] = {1} AND [VERIFNUM]<[TEMPNUM];",
        //            QC_NO, ITM,tempNum);
        //            arrayList.Add(str);
        //        }
        //        else
        //        {
        //            string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET  [VERIFNUM] =[VERIFNUM]+1,NOWNUM=VERIFNUM+1,
        //        [REMAINNUM] = [REMAINNUM]-1,[DISQUALIFIED] = (CASE WHEN DISQUALIFIED IS NULL THEN CONVERT(varchar, VERIFNUM+1) ELSE DISQUALIFIED+','+ CONVERT(varchar, VERIFNUM+1) END) 
        //        WHERE [QC_NO] = '{0}' AND [ITM] = {1} AND [VERIFNUM]<[TEMPNUM];",
        //            QC_NO, ITM);
        //            arrayList.Add(str);
        //        }

        //        if (productApp.DistributeBill(arrayList) > 0)
        //        {
        //            arrayList = new ArrayList();
        //            string str1 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
        //            [REMAINNUM] = [REMAINNUM]+1 WHERE [QC_NO] = '{0}' AND [ITM] = {1};",
        //            QC_NO, ITM + 1);
        //            arrayList.Add(str1);
        //            if (productApp.DistributeBill(arrayList) > 0)
        //                return Success("操作成功！");
        //        }
        //    }
        //    return Error("操作失败！");
        //}

        [HttpPost]
        public ActionResult SaveItems(string QC_NO, int ITM, string VERIFNUM, string REMAINNUM, bool VERIF_TAG)
        {
            ArrayList arrayList = new ArrayList();
            DataTable table = productApp.GetExamineProduct(QC_NO);
            if (table.Rows.Count > 0)
            {
                string tempNum = table.Rows[0]["TEMPNUM"].ToString();
                if (VERIF_TAG)
                {
                    string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET [VERIFNUM] =[VERIFNUM]+1,NOWNUM=VERIFNUM+1,
                    [REMAINNUM] = [REMAINNUM]-1,[QUALIFIED] = (CASE WHEN QUALIFIED IS NULL THEN CONVERT(varchar, VERIFNUM+1) ELSE QUALIFIED+','+ CONVERT(varchar, VERIFNUM+1) END)
                    WHERE [QC_NO] = '{0}' AND [VERIFNUM]<[TEMPNUM];",
                    QC_NO,tempNum);
                    arrayList.Add(str);
                }
                else
                {
                    string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET  [VERIFNUM] =[VERIFNUM]+1,NOWNUM=VERIFNUM+1,
                    [REMAINNUM] = [REMAINNUM]-1,[DISQUALIFIED] = (CASE WHEN DISQUALIFIED IS NULL THEN CONVERT(varchar, VERIFNUM+1) ELSE DISQUALIFIED+','+ CONVERT(varchar, VERIFNUM+1) END) 
                    WHERE [QC_NO] = '{0}' AND [VERIFNUM]<[TEMPNUM];",
                    QC_NO);
                    arrayList.Add(str);
                }
                if (productApp.DistributeBill(arrayList) > 0)
                {
                    string sql = string.Format(@"UPDATE A SET A.CASE_TAG='T' FROM XY_QCPRODUCT A
                    LEFT JOIN (SELECT QC_NO,VERIFNUM,TEMPNUM FROM XY_QCPRODCTITEM WHERE QC_NO='{0}' 
                    AND ITM=(SELECT MAX(ITM) FROM XY_QCPRODCTITEM WHERE QC_NO='{0}')) B
                    ON A.QC_NO=B.QC_NO WHERE B.VERIFNUM=B.TEMPNUM",
                    QC_NO);
                    if (productApp.ExecuteSql(sql) > 0)
                    {
                        return Success("已检完!");
                    }
                    else return Success("操作成功！");
                }
            }
            return Error("操作失败！");
        }

        //[HttpPost]
        //public ActionResult SaveProcess(string QC_NO, int ITM, string EXAMINER, string REMARK)
        //{
        //    ArrayList arrayList = new ArrayList();
        //    string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
        //        [EXAMINER] = '{0}',[REMARK] = '{1}'
        //        WHERE [QC_NO] = '{2}' AND [ITM] = {3};",
        //        EXAMINER, REMARK, QC_NO, ITM);
        //    object objItm = productApp.GetMaxITM(QC_NO);
        //    if (objItm != null && ITM == int.Parse(objItm.ToString()))
        //    {
        //        string str2 = string.Format(@"UPDATE [dbo].[XY_QCPRODUCT] SET CASE_TAG='T'
        //            WHERE [QC_NO] = '{0}';",
        //            QC_NO
        //        );
        //        arrayList.Add(str2);
        //    }
        //    arrayList.Add(str);
        //    if (productApp.DistributeBill(arrayList) > 0)
        //    {
        //        return Success("操作成功！");
        //    }
        //    else
        //    {
        //        return Error("操作失败！");
        //    }
        //}

        [HttpPost]
        public ActionResult SaveProcess(string QC_NO, string EXAMINER, string REMARK)
        {
            ArrayList arrayList = new ArrayList();
            string str = string.Format(@"UPDATE [dbo].[XY_QCPRODUCT] SET 
                [EXAMINER] = '{0}',[REMARK] = '{1}',CASE_TAG='T'
                WHERE [QC_NO] = '{2}';",
                EXAMINER, REMARK, QC_NO);
            arrayList.Add(str);
            if (productApp.DistributeBill(arrayList) > 0)
            {
                return Success("操作成功！");
            }
            else
            {
                return Error("操作失败！");
            }
        }


        [HttpPost]
        public ActionResult DeleteItems(string QC_NO, int ITM,string VERIFNUM, string REMAINNUM)
        {
            ArrayList arrayList = new ArrayList();
            string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
                [QUALIFIED] = (CASE VERIFNUM WHEN 1 THEN NULL ELSE LEFT(QUALIFIED, CHARINDEX('{1}', QUALIFIED)-1) END),
                [VERIFNUM] =[VERIFNUM]-1,[REMAINNUM] = [REMAINNUM]+1
                WHERE [QC_NO] = '{0}' AND CHARINDEX('{1}', QUALIFIED)>0  AND [VERIFNUM]>0 ;",
                QC_NO, VERIFNUM);
            string str1 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
                [DISQUALIFIED] = (CASE VERIFNUM WHEN 1 THEN NULL ELSE LEFT(DISQUALIFIED, CHARINDEX('{1}', DISQUALIFIED)-1) END),
                [VERIFNUM] =[VERIFNUM]-1,[REMAINNUM] = [REMAINNUM]+1
                WHERE [QC_NO] = '{0}' AND CHARINDEX('{1}', DISQUALIFIED)>0  AND [VERIFNUM]>0 ;",
                QC_NO, VERIFNUM);
            string str2 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET QUALIFIED=LEFT(QUALIFIED,LEN(QUALIFIED)-1) WHERE [QC_NO] = '{0}' AND RIGHT(QUALIFIED,1)=','",
                QC_NO);
            string str3 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET DISQUALIFIED=LEFT(DISQUALIFIED,LEN(DISQUALIFIED)-1) WHERE [QC_NO] = '{0}' AND RIGHT(DISQUALIFIED,1)=','",
               QC_NO);
            arrayList.Add(str);
            arrayList.Add(str1);
            arrayList.Add(str2);
            arrayList.Add(str3);
            if (productApp.DistributeBill(arrayList) > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        
        [HttpPost]
        public ActionResult DeleteItem(string QC_NO, int ITM,int INDEX, string VERIFNUM, string REMAINNUM)
        {
            ArrayList arrayList = new ArrayList();
            string str = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
                [QUALIFIED] = (CASE VERIFNUM WHEN 1 THEN NULL ELSE SUBSTRING(QUALIFIED, 1, LEN(QUALIFIED) - CHARINDEX(',', {0})) END),
                [VERIFNUM] =[VERIFNUM]-1,[REMAINNUM] = [REMAINNUM]+1
                WHERE [QC_NO] = '{1}' AND [ITM] = {2} AND CHARINDEX(CONVERT(varchar, {0}), QUALIFIED)>0  AND [VERIFNUM]>0 ;",
                INDEX, QC_NO, ITM);
            string str1 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
                [DISQUALIFIED] = (CASE VERIFNUM WHEN 1 THEN NULL ELSE SUBSTRING(DISQUALIFIED, 1, LEN(DISQUALIFIED) - CHARINDEX(',', {0})) END),
                [VERIFNUM] =[VERIFNUM]-1,[REMAINNUM] = [REMAINNUM]+1
                WHERE [QC_NO] = '{1}' AND [ITM] = {2} AND CHARINDEX(CONVERT(varchar, {0}), DISQUALIFIED)>0  AND [VERIFNUM]>0 ;",
                INDEX, QC_NO, ITM);
            arrayList.Add(str);
            arrayList.Add(str1);
            if (productApp.DistributeBill(arrayList) > 0)
            {
                arrayList = new ArrayList();
                string str2 = string.Format(@"UPDATE [dbo].[XY_QCPRODCTITEM] SET 
                [REMAINNUM] = [REMAINNUM]-1 WHERE [QC_NO] = '{0}' AND [ITM] = {1};",
                QC_NO, ITM + 1);
                arrayList.Add(str2);
                if (productApp.DistributeBill(arrayList) > 0)
                    return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult DeleteExammineProduct(string keyValue)
        {
            var Ids = keyValue.Split(',');
            ArrayList arrayList = new ArrayList();
            for (int i = 0; i < Ids.Length; i++)
            {
                DataTable baseTable = productApp.IsExamineProduct(Ids[i]);
                if (baseTable.Rows.Count > 0)
                {
                    return Error("该检验单已经开始检验，不能删除！");
                }
                string str = "DELETE FROM XY_QCPRODUCT WHERE QC_NO='" + Ids[i] + "';";
                string str1 = "DELETE FROM XY_QCPRODCTITEM WHERE QC_NO='" + Ids[i] + "';";
                arrayList.Add(str);
                arrayList.Add(str1);
            }
            if (productApp.DeleteBaseProduct(arrayList) > 0)
            {
                return Success("成功删除数据！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public void DownloadProductAnnex(string keyValue, string fileName)
        {
            try
            {
                string filepath = Path.Combine(Server.MapPath("/File/ProductDoc"), keyValue, fileName);
                if (FileDownHelper.FileExists(filepath))
                {
                    FileDownHelper.DownLoadDoc(filepath);
                }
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
                if (Request.Files.Count < 1)
                {
                    return Error("操作失败");
                }
                string filename = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
                string virtualPath = String.Format("~/Excel/{0}", filename);
                string path = Server.MapPath(virtualPath);
                Request.Files[0].SaveAs(path);
                if (productApp.ImportExcel(path))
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

        public ActionResult SubmitMaterialFile(string PRD_NO, string FILE_NAME, string ID)
        {
            try
            {
                string sql = string.Empty;
                if (!string.IsNullOrEmpty(ID))
                {
                    sql = $"UPDATE [dbo].[XY_MATERIALFILE] SET [PRD_NO]='{ PRD_NO }', [FILE_NAME]='{ FILE_NAME }',[MODIFY_DATE] ='{DateTime.Now}' WHERE ID={ID};";
                }
                else
                {
                    sql = $"INSERT INTO [dbo].[XY_MATERIALFILE]([PRD_NO], [FILE_NAME], [CREATE_DATE]) VALUES ('{ PRD_NO }', '{ FILE_NAME}', '{ DateTime.Now }');";
                }
                if (productApp.SubmitMaterialFile(sql) > 0)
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

        public ActionResult DeleteMaterialFile(string keyValue)
        {
            StringBuilder sb = new StringBuilder();
            var Ids = keyValue.Split(',');
            for (int i = 0; i < Ids.Length; i++)
            {
                sb.Append($"DELETE [dbo].[XY_MATERIALFILE] WHERE ID={Ids[i]};");
            }
            if (productApp.SubmitMaterialFile(sb.ToString()) > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        #endregion
    }
}