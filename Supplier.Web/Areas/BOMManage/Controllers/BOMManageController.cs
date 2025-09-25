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
using System.Web.Mvc;
using Supplier.Application.SystemManage;
using ZFine.Application.SystemManage;
using System.Collections;

namespace Supplier.Web.Areas.BOMManage.Controllers
{
    public class BOMManageController : ControllerBase
    {
        BOMApp bomApp = new BOMApp();
        public static object obj = new object();
        // GET: BOMManage/BOMManage
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 预测订单
        /// </summary>
        /// <returns></returns>
        public ActionResult OrderIndex()
        {
            return View();
        }

        /// <summary>
        /// 包材查询
        /// </summary>
        /// <returns></returns>
        public ActionResult PackingMaterialQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetQueryList(string keyValue)
        {
            if (!string.IsNullOrEmpty(keyValue))
            {
                var table = bomApp.GetQueryList(keyValue);

                return Content(Supplier.Code.Json.DataTableToJson(table));
            }
            return Content("[]");
        }

        [HttpGet]
        public ActionResult GetBOMList(string keyValue)
        {
            if(!string.IsNullOrEmpty(keyValue))
            {
                var table = bomApp.GetBOMList(keyValue);
                
                return Content(Supplier.Code.Json.DataTableToJson(table));
            }
            return Content("[]");
        }

        [HttpGet]
        public ActionResult ExportExcel(string keyValue)
        {
            try
            {
                var table = bomApp.GetBOMList(keyValue);
                
                var head = bomApp.GetBOMHeadList(keyValue);

                #region 修改列名 删除列
                table.Columns["pid"].ColumnName = "序号";
                table.Columns.Remove("t1");
                table.Columns.Remove("t2");
                table.Columns.Remove("t3");
                table.Columns.Remove("t4");
                table.Columns.Remove("t5");
                table.Columns.Remove("t6");
                table.Columns.Remove("t7");
                table.Columns.Remove("t8");
                table.Columns.Remove("t9");
                table.Columns.Remove("t10");
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");
                string prdNo = head.Rows[0][0].ToString();

                string fileName = prdNo.StartsWith("TLP") ? head.Rows[0][5].ToString() + "_" + head.Rows[0][3].ToString() : head.Rows[0][3].ToString();

                List<string> invalidCharList = (Array.ConvertAll<char, string>(Path.GetInvalidFileNameChars(),t=>t.ToString())).ToList();
                invalidCharList.Add(".");

                foreach (string invalidChar in invalidCharList)
                {
                    fileName = fileName.ToUpper().Replace(invalidChar, "_");
                }

                fileName = fileName + ".xls";
                
                string savePath = path + fileName;

                new NPOIExcel().ExportBOM(table, head, fileName, savePath);

                return Content(savePath);

            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex); 
                throw;
            }
        }

        private void SortTreeList(TF_BOM BOM,List<TF_BOM> bomlist,List<TF_BOM> parentList)
        {
            if (!string.IsNullOrEmpty(BOM.ID_NO))
            {
                var sortList = parentList.Where(t => t.BOM_NO == BOM.ID_NO).OrderBy(t=>t.ITM).ToList();
                foreach (var item in sortList)
                {
                    SortTreeList(item, bomlist, parentList);
                }
            }
            else {
                foreach (var item in parentList)
                {
                    if(!bomlist.Contains(item))
                    {
                        bomlist.Add(item);
                    }
                }
            }
        }

        [HttpPost]
        public ActionResult UploadFile(int keyValue)
        {
            try
            {
                lock (obj)
                {
                    var path = Supplier.Code.FileHelper.SaveUploadFile(Request);
                    if (!string.IsNullOrEmpty(path))
                    {
                        var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
                        if (keyValue == 0)//预测订单
                        {
                            var result = table.AsEnumerable().GroupBy<DataRow, string>(dr => dr[0].ToString());//按A分组

                            foreach (var item in result)
                            {
                                if (!string.IsNullOrEmpty(item.Key))
                                {
                                    decimal MaxValue = 0;
                                    List<decimal> valueList = new List<decimal>();
                                    for (int i = 1; i < table.Columns.Count; i++)
                                    {
                                        decimal deValue = 0;
                                        var value = table.AsEnumerable().Where(t => t[0].ToString() == item.Key).Max(t => t[i].ToString());
                                        decimal.TryParse(value, out deValue);
                                        valueList.Add(deValue);
                                    }
                                    MaxValue = valueList.Sum();
                                    bomApp.InserBOMQtyList(item.Key, MaxValue, keyValue);
                                }
                            }
                        }
                        else {
                            var result = table.AsEnumerable().GroupBy<DataRow, string>(dr => dr[0].ToString());//按型号分组

                            foreach (var item in result)
                            {
                                var SumValue = table.AsEnumerable().Where(t => t[0].ToString() == item.Key).Sum(t => t[1].ToDecimal());
                                bomApp.InserBOMQtyList(item.Key, SumValue, keyValue);
                            }
                        } 
                        return Success("操作成功！");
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

        /// <summary>
        /// 反查成品
        /// </summary>
        /// <param name="keyValue"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult UpdateBOMMRPNo()
        {
            try
            {
                bomApp.SelectMrpNoByBOM();
                return Success("操作成功！");
            }
            catch (Exception ex)
            {
                return Error("操作失败！");
            }
        }

        [HttpGet]
        public ActionResult GetBOMQtyList(int keyValue)
        {
            var table = bomApp.GetBOMQtyList(keyValue);

            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetComparisonList()
        {
            var table = bomApp.GetComparisonList();

            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        public ActionResult ImportExcel()
        {
            try
            {
                var path = Supplier.Code.FileHelper.SaveUploadFile(Request);
                var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
                int tag = 0;
                if (table.Rows.Count > 0)
                {
                    bomApp.DeleteMrpList();
                    ArrayList list = new ArrayList();
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        list.Add("INSERT INTO XY_MRPQTY VALUES('"+ table.Rows[i][0].ToString() + "',"+ table.Rows[i][1].ToString() + ");");
                    }
                   tag += bomApp.InsertMrpList(list);
                }
                
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                return Error("操作失败");
            }
            return Success("操作成功");
        }

        [HttpGet]
        public ActionResult GetWrapList()
        {
            var table = bomApp.GetWrapList();
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetNoWrapList()
        {
            var table = bomApp.GetNoWrapList();
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        
        [HttpGet]
        public ActionResult ExportPackingExcel(string keyValue)
        {
            try
            {
                var table = bomApp.GetWrapList();
                
                #region 修改列名 删除列
                table.Columns["PRD_NO"].ColumnName = "包材编码";
                table.Columns["PRD_NAME"].ColumnName = "包材名称";
                table.Columns["SPC"].ColumnName = "包材规格";
                table.Columns["QTY"].ColumnName = "包材申购数量";
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                var fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")+ ".xls";
                
                string savePath = path + fileName;

                new NPOIExcel().Export(table,fileName, savePath);

                return Content(savePath);

            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }
        

        [HttpGet]
        public ActionResult ExportNoPackingExcel(string keyValue)
        {
            try
            {
                var table = bomApp.GetNoWrapList();

                #region 修改列名 删除列
                table.Columns["SPC"].ColumnName = "成品规格";
                table.Columns["QTY"].ColumnName = "订单数量";
                #endregion

                string path = HttpContext.Server.MapPath("/Excel/");

                var fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";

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
    }
}