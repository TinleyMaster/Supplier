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
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ZFine.Application.SystemManage;

namespace Supplier.Web.Areas.DeliveryManage.Controllers
{
    [HandlerLogin]
    public class DeliveryController : ControllerBase
    {
        OrderApp orderApp = new OrderApp();
        private static object obj = new object();
        #region 送货配置
        /// <summary>
        /// 送货配置列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="orderId"></param>
        /// <param name="prdNo"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetDeliveryList(Pagination pagination,string orderId, string prdNo, string startDate, string endDate)
        {
            try
            {
                DataRow[] rows = null; List<TF_POS> list = null;
                string query = "1=1 ";
                DataTable dt = orderApp.SendGoodsSearch(OperatorProvider.Provider.GetCurrent().UserCode);
                if (!string.IsNullOrEmpty(orderId))
                {
                    query += " AND OS_NO LIKE '%" + orderId + "%'";
                }
                if (!string.IsNullOrEmpty(prdNo))
                {
                    query += " AND PRD_NO LIKE '%" + prdNo + "%'";
                }
                
                if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                {
                    query += " AND HOPE_DD>='" + startDate + "' AND HOPE_DD<='"+ endDate+"'";
                }
                rows = dt.Select(query);
                DataTable table = dt.Clone();
                if (rows != null)
                {
                    pagination.records = rows.Count();
                    rows = rows.Skip(pagination.rows * (pagination.page-1)).Take(pagination.rows).ToArray();
                    foreach (DataRow row in rows)
                    {
                        table.ImportRow(row);
                    }
                    list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                }
                else {
                    pagination.records = dt.Rows.Count;
                    var Rows = dt.Rows.Cast<DataRow>();
                    var curRows = Rows.Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToArray();
                    foreach (DataRow row in curRows)
                    {
                        table.ImportRow(row);
                    }
                    list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).ToList();
                }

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
                throw;
            }
        }

        /// <summary>
        /// 加入送货单
        /// </summary>
        /// <param name="AllData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AddSendOrder(string AllData)
        {
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            var tag = 0;
           
            foreach (var item in list)
            {
                tag = orderApp.AddSendOrder(DateTime.Now.AddDays(1).ToShortDateString(), item.OS_NO, OperatorProvider.Provider.GetCurrent().UserCode, int.Parse(item.EST_ITM ?? "0"), decimal.Parse(item.SEND_QTY ?? "0"));
            }
            if (tag > 0)
            {
                return Success("操作成功。");
            }
            return Error("操作失败。");
        }

        #endregion

        #region 送货申请
        /// <summary>
        /// 送货申请页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HandlerAuthorize] 
        public ActionResult DeliveryApplyIndex()
        {
            return View();
        }

        /// <summary>
        /// 修改页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult EditForm()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult EditOrderForm()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult SupplierEditForm()
        {
            return View();
        }
        

        [HttpGet]
        public ActionResult GetFormTable(string CUS_NO,string PRD_NO)
        {
            DataTable table = null;
            if (string.IsNullOrEmpty(PRD_NO))
            {
                table = orderApp.UpdateItmOsNoDetail(CUS_NO);
            }
            else {
                table = orderApp.UpdateItmOsNoDetail(CUS_NO, PRD_NO);
            }
            var list = Supplier.Code.Json.DataTableToJson(table);
            return Content(list);
        }


        /// <summary>
        /// 角色是否为供应商
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult RoleIsCUS()
        {
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            if(!string.IsNullOrEmpty(RoleId))
            {
                var role = new RoleApp().GetForm(RoleId);
                if(role.F_FullName.Equals("供应商"))
                {
                    return Json(true,JsonRequestBehavior.AllowGet);
                }
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }
        
        /// <summary>
        /// 送货申请列表
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="sendGoodsNo"></param>
        /// <param name="orderId"></param>
        /// <param name="prdNo"></param>
        /// <param name="sign"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="supplier"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetSendGoodsApplyFor(Pagination pagination,string sendGoodsNo, string orderId, string prdNo, string sign, string startDate, string endDate, string supplier)
        {
           
            try
            {
                List<TF_POS> list = null;
                DataTable table = orderApp.SendGoodsApplyFor();
                string userCode = OperatorProvider.Provider.GetCurrent().UserCode;
                string roleId = OperatorProvider.Provider.GetCurrent().RoleId;
                if (string.IsNullOrEmpty(sign))
                {
                    sign = "1";
                }
                string query = "";
                if (!string.IsNullOrEmpty(roleId))
                {
                    var role = new RoleApp().GetForm(roleId);
                    if (role.F_FullName.Equals("供应商"))
                    {
                        query += "CUS_NO='" + userCode + "' AND QTY_ID='" + sign + "'";//送货状态
                    }
                    else
                    {
                        query += " QTY_ID='" + sign + "' AND TEST_ID IS NOT NULL";
                    }
                }
                else
                {
                    query += "' QTY_ID='" + sign + "' AND TEST_ID IS NOT NULL";
                }

                if (!string.IsNullOrEmpty(sendGoodsNo))
                {
                    query += " AND CS_SH_NO LIKE '%" + sendGoodsNo + "%'";
                }
                if (!string.IsNullOrEmpty(orderId))
                {
                    query += " AND OS_NO LIKE '%" + orderId + "%'";
                }
                if (!string.IsNullOrEmpty(prdNo))
                {
                    query += " AND PRD_NO LIKE '%" + prdNo + "%'";
                }
                if (!string.IsNullOrEmpty(supplier))
                {
                    query += " AND CUS_NO LIKE '%" + supplier + "%'";
                }
                if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                {
                    query += " AND HOPE_DD>='" + startDate + "' AND HOPE_DD<='" + endDate + "'";
                }

                table = Supplier.Code.ExtTable.GetDataFilter(table, query);

                list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();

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
                throw;
            }
        }

        /// <summary>
        /// 修改送货数量
        /// </summary>
        /// <param name="tF_POS"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitEditForm(string QTY_REDAY,string OS_NO1,string EST_ITM1,string ID,string QTY1,int? CARTON,string CS_REM,string CS_SH_DD,string QTY_REDAY1,string MAT_POSITION)
        {
            if (!string.IsNullOrEmpty(OperatorProvider.Provider.GetCurrent().RoleId))
            {
                var role = new RoleApp().GetForm(OperatorProvider.Provider.GetCurrent().RoleId);
                if (role.F_FullName.Equals("供应商"))
                {
                    decimal beNum = decimal.Parse(orderApp.BehadMaxVal(OS_NO1, int.Parse(EST_ITM1), int.Parse(ID)));
                    decimal inputNum = decimal.Parse(QTY_REDAY??"0");
                    if (inputNum <= beNum)
                    {
                        orderApp.UpdateSendGoodsNum(CS_SH_DD.ToString(), QTY_REDAY.ToString(), CARTON, CS_REM, ID.ToString());
                        orderApp.UpdatePromptSign("S", ID.ToString());
                        return Success("修改成功");
                    }
                    else
                    {
                        orderApp.UpdatePromptSign("F", ID.ToString());
                        return Error("预送数量超出订单数量范围，此项值不能大于" + beNum + "");
                    }
                }
                else {
                    orderApp.UpdateSendGoodsNum(QTY1.ToString() ,decimal.Parse(QTY_REDAY1), CARTON, MAT_POSITION, CS_REM.Replace("'", ""), ID.ToString());
                    return Success("修改成功");
                }
                
            }
            else
            {
                orderApp.UpdateSendGoodsNum(QTY1.ToString(), decimal.Parse(QTY_REDAY1), CARTON, MAT_POSITION, CS_REM.Replace("'", ""), ID.ToString());
                return Success("修改成功");
            }
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tF_POS"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitEditOrderForm(string OS_NO1,string EST_ITM1,string ID)
        {
            var tag = orderApp.UpdateOsItm(OS_NO1,EST_ITM1,ID);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        /// <summary>
        /// 产生送货单号
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        string GetSD(string userCode, string date)
        {
            DataTable table = orderApp.WhetherExistNo(userCode, date);

            if (table.Rows.Count > 0)
            {
                object sendGoodsNo = table.Rows[0][0];
                if (sendGoodsNo != null)
                {
                    int lastTwo = int.Parse(sendGoodsNo.ToString().Remove(0, 12));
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

        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="prdNo"></param>
        /// <param name="txtDate"></param>
        /// <param name="txtCount"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AddSendGoods(string prdNo,string txtDate,string txtCount,string remark)
        {
            var userCode = OperatorProvider.Provider.GetCurrent().UserCode;
            try
            {
                if (orderApp.WhetherExistPrdNo(userCode, prdNo))
                {
                    DataTable table = orderApp.SendGoodsSearch(userCode);
                    DataRow[] rowList = table.Select("PRD_NO='" + prdNo + "'");
                    if (rowList.Length > 0)
                        return Error("此物料编码存在未结案订单，请从‘送货配置’提交送货");
                    else
                    {
                        int tag = orderApp.AddNewSendGoodsOrder(prdNo, txtDate, txtCount, userCode, remark.Trim().Replace("'", ""));
                        if (tag > 0)
                        {
                            return Success("操作成功");
                        }
                    }
                }
                else {
                    return Error("没有此物料编码的历史订单");
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }
        
        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="AllData"></param>
        /// <returns></returns>
        public ActionResult Sumbit(string AllData)
        {
            int tag = 0;
            var userCode = OperatorProvider.Provider.GetCurrent().UserCode;
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            var POList = list.Where(l => l.OS_NO.StartsWith("PO"));//采购单
            var TWList = list.Where(l=>l.OS_NO.StartsWith("TW"));//托工单
            #region 采购单的送货单号
            foreach (var item in POList)
            {
                var MMdd = Convert.ToDateTime(item.CS_SH_DD).ToString("yyMMdd");
                string initSendGoodsNo = userCode + MMdd + "01";//送货单号
                DataTable table = orderApp.WhetherExistNo(userCode, MMdd);
                if (table.Rows.Count > 0)
                    {
                        object printSign = table.Rows[0][1];
                        object sendGoodsNo = table.Rows[0][0];
                        string orderNo = table.Rows[0][2].ToString();
                    if (Object.Equals(sendGoodsNo, DBNull.Value) || Object.Equals(sendGoodsNo, null))//不存在送货单号
                        {
                            tag += orderApp.SubmitSendGoods(initSendGoodsNo, item.ID.ToString());
                        }
                        else
                        {
                            string newSendGoodsNo = userCode + MMdd + GetSD(userCode,item.CS_SH_DD.ToString());
                            if (printSign.ToString().Equals("Y"))
                            {
                                tag += orderApp.SubmitSendGoods(newSendGoodsNo, item.ID.ToString());
                            }
                            else
                            {
                                int total = orderApp.WhetherUpperOrEqualZero(sendGoodsNo.ToString());//统计送货单号的数量  
                                if (total < 10 && orderNo.StartsWith("PO"))
                                    tag += orderApp.SubmitSendGoods(sendGoodsNo.ToString(), item.ID.ToString());
                                else
                                {
                                    tag += orderApp.SubmitSendGoods(newSendGoodsNo, item.ID.ToString());
                                }
                            }

                        }
                    }
                else
                    {
                        tag += orderApp.SubmitSendGoods(initSendGoodsNo, item.ID.ToString());
                    }
            }
            #endregion
            #region 托工单的送货单号
            foreach (var item in TWList)
            {
                var MMdd = Convert.ToDateTime(item.CS_SH_DD).ToString("yyMMdd");
                string initSendGoodsNo = userCode + MMdd + "01";//送货单号
                DataTable table = orderApp.WhetherExistNo(userCode, MMdd);
                if (table.Rows.Count > 0)
                {
                    object printSign = table.Rows[0][1];
                    object sendGoodsNo = table.Rows[0][0];
                    string orderNo = table.Rows[0][2].ToString();
                    if (Object.Equals(sendGoodsNo, DBNull.Value) || Object.Equals(sendGoodsNo, null))//不存在送货单号
                    {
                        tag += orderApp.SubmitSendGoods(initSendGoodsNo, item.ID.ToString());
                    }
                    else
                    {
                        string newSendGoodsNo = userCode + MMdd + GetSD(userCode,item.CS_SH_DD.ToString());
                        if (printSign.ToString().Equals("Y"))
                        {
                            tag += orderApp.SubmitSendGoods(newSendGoodsNo, item.ID.ToString());
                        }
                        else
                        {
                            int total = orderApp.WhetherUpperOrEqualZero(sendGoodsNo.ToString());//统计送货单号的数量  
                            if (total < 10 && orderNo.StartsWith("TW"))
                                tag += orderApp.SubmitSendGoods(sendGoodsNo.ToString(), item.ID.ToString());
                            else
                            {
                                tag += orderApp.SubmitSendGoods(newSendGoodsNo, item.ID.ToString());
                            }
                        }

                    }
                }
                else
                {
                    tag += orderApp.SubmitSendGoods(initSendGoodsNo, item.ID.ToString());
                }
            }
            #endregion
            if (tag > 0)
            {
                return Success("共 " + tag + " 行记录提交成功");
            }
            return Error("操作失败！");
        }

        /// <summary>
        /// 删除
        /// </summary>
        public ActionResult Delete(string keyValue)
        {
            // int[] ids = Array.ConvertAll<string,int>(keyValue.Split(','),t=>int.Parse(t));
            string[] ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                tag=orderApp.DeleteNotSubmit(ids[i]);
            }
             return Success("已删除"+tag+"条记录");
        }

        /// <summary>
        /// 拒收
        /// </summary>
        public ActionResult Refuse(string keyValue)
        {
            string[] ids = keyValue.Split(',');
            var tag = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                tag = orderApp.RefuseGoods(ids[i]);
            }
            return Success("已拒收" + tag + "条记录");
        }

        /// <summary>
        /// 入库
        /// </summary>
        /// <param name="AllData"></param>
        /// <returns></returns>
        public ActionResult ADDERP(string AllData,string hfIsNotCheck)
        {
            ArrayList sendGoodsNoList = new ArrayList();//送货单号列表
            ArrayList orderIdList = new  ArrayList();//采购单号列表
            ArrayList itemList = new ArrayList();//ID列表
            string todayTime = DateTime.Now.ToLocalTime().ToString();
            List<TF_POS> list = JsonConvert.DeserializeObject<List<TF_POS>>(AllData);
            int preNum = 0;
            int itm = 0;//记录表身循环
            int tag = 0;
            lock (obj)
            {
                foreach (var item in list)
                {
                    if (!sendGoodsNoList.Contains(item.CS_SH_NO) && orderApp.WhetherExistPOS(item.OS_NO1, item.EST_ITM1))
                    {
                        sendGoodsNoList.Add(item.CS_SH_NO);
                        orderIdList.Add(item.OS_NO1);
                    }
                    itemList.Add(item.ID);
                }
                for (int i = 0; i < sendGoodsNoList.Count; i++)
                {
                    #region 获取单号
                    const string ci = "CI";
                    object obj = orderApp.GetTiNo();
                    string tiNo = Supplier.Code.Ext.GetNo(obj, ci);
                    #endregion
                    var count = list.Where(t=>t.CS_SH_NO==sendGoodsNoList[i].ToString()).Count();//表身循环次数
                    var mfEntity = list.Where(t => t.CS_SH_NO == sendGoodsNoList[i].ToString() && t.OS_NO1 == orderIdList[i].ToString()).FirstOrDefault();
                    #region 插入表头
                    if (orderApp.WhetherEnrollStore(itemList[itm].ToString()))//判断当前记录是否已被操作
                    {
                        orderApp.InsertERPTHeader(tiNo, DateTime.Today.ToString("yyyy-MM-dd"), todayTime, mfEntity.OS_NO1, mfEntity.CUS_NO, mfEntity.CS_SH_NO);
                    }
                    #endregion
                    #region 插入表身
                    for (int j = itm; j < (itm + count); j++)
                    {
                        preNum = int.Parse(itemList[j].ToString());//当前行的ID
                        var item = list.Where(t => t.ID == itemList[j].ToString()).FirstOrDefault();
                        var nextItem = new TF_POS();
                        if (j < itemList.Count - 1)
                            nextItem = list.Where(t => t.ID == itemList[j + 1].ToString()).FirstOrDefault();
                        object objItm = orderApp.WhetherExistItm(tiNo);
                        double qtyRk = double.Parse(item.QTY_REDAY1);//实收数量
                        if (orderApp.WhetherEnrollStore(itemList[j].ToString()))
                        {
                            if (object.Equals(objItm, null))
                            {
                                tag += orderApp.InsertERPTBody(item.CUS_NO, tiNo, 1, item.PRD_NO,
                                    item.NAME.Replace("'", "\""), item.WH,
                                    item.QTY_REDAY1.ToString(),
                                    item.OS_NO1,
                                    item.REM.Replace("'", "\""),
                                    item.EST_ITM1,
                                    item.QTY_REDAY1,
                                    item.QTY1.ToString(),
                                    item.EST_DD,
                                    item.CUS_NO,
                                    hfIsNotCheck, item.CARTON,
                                    item.MAT_POSITION);
                                orderApp.UpdateMsg(tiNo, item.ID.ToString(),
                                item.QTY_REDAY1, item.OS_NO1,
                                item.EST_ITM1.ToString(),
                                item.PRD_NO,
                                item.WH, 1);
                            }
                            else
                            {
                                int Itm = int.Parse(objItm.ToString()) + 1;
                                tag += orderApp.InsertERPTBody(item.CUS_NO, tiNo, Itm,
                                    item.PRD_NO,
                                    item.NAME.Replace("'", "\""),
                                    item.WH,
                                    item.QTY_REDAY1,
                                    item.OS_NO1,
                                    item.REM.Replace("'", "\""),
                                    item.EST_ITM1, qtyRk.ToString(),
                                    item.QTY1,
                                    item.EST_DD,
                                    item.CUS_NO,
                                    hfIsNotCheck, item.CARTON,
                                    item.MAT_POSITION);
                                orderApp.UpdateMsg(tiNo, item.ID.ToString(), item.QTY_REDAY1,
                                                 item.OS_NO1, item.EST_ITM1.ToString(),
                                                 item.PRD_NO, item.WH, Itm);
                            }
                            if (itemList.Count == 1)
                                break;
                            else
                            {
                                if (item.CS_SH_NO == nextItem.CS_SH_NO)//CS_SH_NO采购单号是否相等
                                    continue;
                                else
                                    break;
                            }
                        }
                    }
                    itm += count;//记录下次循环开始的次数
                    #endregion
                }
            }
            if(tag>0)
            {
                return Success("操作成功。");
            }
            return Error("操作失败。");
        }

        [HttpGet]
        public ActionResult WhetherSupplier()
        {
            var RoleId = OperatorProvider.Provider.GetCurrent().RoleId;
            if(!string.IsNullOrEmpty(RoleId))
            {
                var role = new RoleApp().GetForm(RoleId);
                if(role.F_FullName.Equals("供应商"))
                {
                    return Json(true,JsonRequestBehavior.AllowGet);
                }
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult InitNum(string keyValue)
        {
            try
            {
                var num = orderApp.CalculateNum(keyValue);
                return Json(num, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }
        #endregion

        #region 送货单打印

        public ActionResult DeliveryPrintIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPrintTableHeader(Pagination pagination, string startDate, string endDate,string state)
        {
            try
            {
                DataTable table = orderApp.PrintTableHeader(startDate,endDate,state);
                if (!string.IsNullOrEmpty(OperatorProvider.Provider.GetCurrent().RoleId))
                {
                    var query = "CUS_NO='" + OperatorProvider.Provider.GetCurrent().UserCode + "'";
                    table = Supplier.Code.ExtTable.GetDataFilter(table,query);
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
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        [HttpGet]
        public ActionResult GetPrintTableBody(string keyValue)
        {
            var table = orderApp.GetPrintTable(keyValue);
            var list = Supplier.Code.Model.ModelConvertHelper<Print>.ConvertToModel(table).ToList();
            var Items = (from l in list
                               where l.CS_SH_NO == keyValue
                               select new PrintItem
                               {
                                   CS_REM = l.CS_REM,
                                   OS_NO = l.OS_NO,
                                   PRD_NAME = l.PRD_NAME,
                                   PRD_NO = l.PRD_NO,
                                   QTY_REDAY = l.QTY_REDAY,
                                   WH=l.WH,
                                   REM=l.REM,
                                   UT = l.UT
                               }).ToList();
            return Content(Items.ToJson());
        }

        [HttpGet]
        public ActionResult Print(string keyValue)
        {
            try
            {
                List<Print> pList = new List<Print>();
                var table = orderApp.GetPrintTable(keyValue);
                var list = Supplier.Code.Model.ModelConvertHelper<Print>.ConvertToModel(table).ToList();
                pList = (from l in list
                            group l by new { l.CS_SH_NO,l.NAME,l.CS_SH_DD } into g
                            select new Print
                            {
                                CS_SH_DD=g.Key.CS_SH_DD,
                                NAME=g.Key.NAME,
                                CS_SH_NO=g.Key.CS_SH_NO
                            }).ToList();
                foreach (var item in pList)
                {
                    orderApp.PrintSign(OperatorProvider.Provider.GetCurrent().UserCode, item.CS_SH_NO);
                    item.printItems = (from l in list
                                where l.CS_SH_NO == item.CS_SH_NO
                                select new PrintItem
                                {
                                    CS_REM = l.CS_REM,
                                    OS_NO = l.OS_NO,
                                    PRD_NAME = l.PRD_NAME,
                                    PRD_NO = l.PRD_NO,
                                    QTY_REDAY = l.QTY_REDAY,
                                    UT = l.UT,
                                    REM = l.REM,
                                    WH =l.WH
                                }).ToList();
                }
                return View(pList);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        [HttpGet]
        public ActionResult ExportPrint(string keyValue)
        {
            try
            {
                List<Print> pList = new List<Print>();
                var table = orderApp.GetPrintTable(keyValue);
                var list = Supplier.Code.Model.ModelConvertHelper<Print>.ConvertToModel(table).ToList();
                pList = (from l in list
                         group l by new { l.CS_SH_NO, l.NAME, l.CS_SH_DD } into g
                         select new Print
                         {
                             CS_SH_DD = g.Key.CS_SH_DD,
                             NAME = g.Key.NAME,
                             CS_SH_NO = g.Key.CS_SH_NO
                         }).ToList();
                foreach (var item in pList)
                {
                    orderApp.PrintSign(OperatorProvider.Provider.GetCurrent().UserCode, item.CS_SH_NO);
                    item.printItems = (from l in list
                                       where l.CS_SH_NO == item.CS_SH_NO
                                       select new PrintItem
                                       {
                                           CS_REM = l.CS_REM,
                                           OS_NO = l.OS_NO,
                                           PRD_NAME = l.PRD_NAME,
                                           PRD_NO = l.PRD_NO,
                                           QTY_REDAY = l.QTY_REDAY,
                                           UT = l.UT,
                                           WH = l.WH
                                       }).ToList();
                }
                return View(pList);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }
        #endregion

        #region 送货明细导出
        [HttpGet]
        public ActionResult SendDetailExportIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetSendDetailExport(Pagination pagination,string startDate, string endDate,string sendNo, string orderNo)
        {
            DataRow[] rows = null; List<TF_POS> list = null;
            DataTable table = orderApp.SuppliersExport(startDate,endDate,OperatorProvider.Provider.GetCurrent().UserCode);
            var query = " 1=1 ";
            if(!string.IsNullOrEmpty(sendNo))
            {
                query += " AND CS_SH_NO LIKE '%" + sendNo + "%'";
            }
            else if (!string.IsNullOrEmpty(orderNo))
            {
                query += "AND OS_NO LIKE '%" + orderNo + "%' OR OS_NO1 LIKE '%" + orderNo + "%'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            list = Supplier.Code.Model.ModelConvertHelper<TF_POS>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        [HandlerAuthorize]
        public ActionResult SendExport(string keyValue,string startDate, string endDate, string sendNo, string orderNo)
        {
            DataTable dt = orderApp.SuppliersExport(startDate, endDate, OperatorProvider.Provider.GetCurrent().UserCode);
            var query = " 1=1 ";
            if (!string.IsNullOrEmpty(sendNo))
            {
                query += " AND CS_SH_NO LIKE '%" + sendNo + "%'";
            }
            else if (!string.IsNullOrEmpty(orderNo))
            {
                query += "AND OS_NO LIKE '%" + orderNo + "%' OR OS_NO1 LIKE '%" + orderNo + "%'";
            }
            
            DataTable table = Supplier.Code.ExtTable.GetDataFilter(dt,query);

            #region 修改列名
            table.Columns["CS_SH_DD"].ColumnName="送货日期";
            table.Columns["TI_DD"].ColumnName="收货日期";
            table.Columns["CS_SH_NO"].ColumnName="送货单号";
            table.Columns["OS_NO"].ColumnName="预送订单号";
            table.Columns["OS_NO1"].ColumnName="实收订单号";
            table.Columns["PRD_NO"].ColumnName="物料编码";
            table.Columns["PRD_NAME"].ColumnName="物料名称";
            table.Columns["QTY_REDAY"].ColumnName="预送数量";
            table.Columns["QTY_REDAY1"].ColumnName="实收数量";
            table.Columns["QTY_CHK"].ColumnName="验退数量";
            table.Columns["QTY_PAY"].ColumnName="对帐数量";
            table.Columns["CS_REM"].ColumnName="厂商备注";
            table.Columns["QTY_ID"].ColumnName="状态";
            table.Columns["XY_REM"].ColumnName="拒收原因";
            table.Columns["MESSAGES"].ColumnName="退货信息";
            table.Columns["SUGGESTS"].ColumnName="对帐建议";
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
        
        #endregion
    }
}
