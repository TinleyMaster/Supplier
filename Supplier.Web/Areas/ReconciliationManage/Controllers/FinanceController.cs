using Newtonsoft.Json;
using Supplier.Application.ReconciliationManage;
using Supplier.Application.SystemManage;
using Supplier.Code;
using Supplier.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;

namespace Supplier.Web.Areas.ReconciliationManage.Controllers
{
    [HandlerLogin]
    public class FinanceController : ControllerBase
    {
        ReconciliationApp reconcApp = new ReconciliationApp();
        // GET: /ReconciliationManage/Finance/
        
        #region 财务对账
        [HttpGet]
        public ActionResult FinanceReconcIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetFinanceReconcList(Pagination pagination, string supplier)
        {
            var table = reconcApp.FinacialReconcileInfo(supplier);
            var list = Supplier.Code.Model.ModelConvertHelper<Reconciliation>.ConvertToModel(table).Skip(pagination.rows * (pagination.page - 1)).Take(pagination.rows).ToList();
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
        public ActionResult FinanceReconciliation(string AllData)
        {
            try
            {
                var list = JsonConvert.DeserializeObject<List<Reconciliation>>(HttpUtility.UrlDecode(AllData));
                foreach (var item in list)
                {
                    if (reconcApp.IsExistApplyNo(item.cs_sq_no))
                    {
                        reconcApp.InsertSelectDataToTables(item.cs_no, item.mf_year, item.mf_month, item.cs_sq_no);
                    }
                }
                return Success("操作成功");
            }
            catch (Exception ex)
            {
                return Error("操作失败");
            }
        }

        #endregion

        #region 物料编码
        [HttpGet]
        public ActionResult PrdNoForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetReconcPrdNoList(string keyValue, string inputStr, int tag)
        {
            var table = reconcApp.GetMaterialNoDetails(keyValue);
            var query = "";
            switch (tag)
            {
                case 1:
                    query += string.IsNullOrEmpty(inputStr) ? "" : (inputStr.StartsWith("0") ? "CS_AMT<=0 OR AMT<=0" : string.Concat(new string[]
                    {
                        "CS_AMT=",
                        inputStr,
                        " OR AMT=",
                        inputStr,
                        " OR DIFF_AMT=",
                        inputStr
                    })); 
                    break;
                case 2:
                    query += string.IsNullOrEmpty(inputStr) ? "" : string.Concat(new string[]
                    {
                        "Trim(XY_PRD_NO)='",
                        inputStr,
                        "' OR Trim(PRD_NO)='",
                        inputStr,
                        "'"
                    });
                    break;
                case 3:
                    query += string.IsNullOrEmpty(inputStr)?"": string.Concat(new string[]
                    {
                        "Trim(SH_NO)='",
                        inputStr,
                        "' OR Trim(CS_SH_NO)='",
                        inputStr,
                        "'"
                    });
                    break;
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetSendGoodsCheckList(string CS_SH_NO, string SH_NO, string CUS_NO)
        {
            var table = reconcApp.SendGoodsCheck1st(CS_SH_NO, SH_NO, CUS_NO);
            if (table.Rows.Count==0) {
                table = reconcApp.SendGoodsCheck2st(CS_SH_NO, SH_NO, CUS_NO);
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        [HttpPost]
        public ActionResult OKItem(string keyValue,string ids)
        {
            string[] array = ids.Split(',');
            var tag = 0;
            for (int i = 0; i < array.Length; i++)
            {
                tag += reconcApp.OKItem(keyValue, array[i]);
            }
            if (tag > 0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        [HttpPost]
        public ActionResult DeliveryProcess(string keyValue)
        {
            var tag = reconcApp.DeliveryProcess(keyValue);
            return Success("共"+tag+"行更改");
        }

        [HttpPost]
        public ActionResult OrderProcess(string keyValue)
        {
            var tag = reconcApp.OrderProcess(keyValue);
            return Success("共" + tag + "行更改");
        }

        [HttpPost]
        public ActionResult SaveData(string id,string CS_REMARK, string AFFIRM_AMT)
        {
            var tag = reconcApp.SaveData(AFFIRM_AMT, CS_REMARK, id);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        
        #endregion

        #region 对账单号

        [HttpGet]
        public ActionResult GetReconNoList(string keyValue)
        {
            string csId = keyValue.Substring(0, 6);
            string year = keyValue.Substring(0, 10).Remove(0, 6);
            string month = keyValue.Substring(0, 12).Remove(0, 10);
            var table = reconcApp.SupplierAndXYCount(keyValue);
            var PurchaseXYCount = reconcApp.PurchaseXYCount(csId, year, month);
            var PayableXYCount = reconcApp.PayableXYCount(csId, year, month);
            var NotStrikeABalanceCount = reconcApp.NotStrikeABalanceCount(csId, year, month);
            return Json(new
            {
                SupplierAndXYCount = Supplier.Code.Json.DataTableToJson(table),
                PurchaseXYCount = PurchaseXYCount,
                PayableXYCount = PayableXYCount,
                NotStrikeABalanceCount = NotStrikeABalanceCount
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult FinishReconcile(string reconcileNo, string reconcileName)
        {
            var tag = reconcApp.FinishReconcile(reconcileNo, reconcileName);
            SendEmail(reconcileNo);
            if (tag > 0)
            {
                return Success("操作成功");
            }
            return Error("操作失败");
        }

        private void SendEmail(string reconcileNo)
        {
            if(!string.IsNullOrEmpty(reconcileNo))
            {
                string csId = reconcileNo.Substring(0, 6);
                string supplierEmail = new UserApp().GetFormByAccount(csId);
                if (!string.IsNullOrEmpty(supplierEmail))
                {
                    try
                    {
                        MailMessage mail = new MailMessage();
                        SmtpClient smtpServer = new SmtpClient();
                        smtpServer.Host = "smtphz.qiye.163.com";
                        smtpServer.Port = 25; 
                        smtpServer.EnableSsl = true; 
                        smtpServer.Credentials = new System.Net.NetworkCredential("ouwuhong@xiongyiprecision.com.cn", "BaFzhWTtbAy96bt1"); // 使用授权码代替密码
                        mail.From = new MailAddress("ouwuhong@xiongyiprecision.com.cn");
                        mail.To.Add(supplierEmail); 
                        mail.Subject = "雄义对帐已完成通知";
                        mail.Body = " 致各友好供应商:\n雄义对帐已完成，请仔细阅读以下信息：\n为了不影响付款，烦请各友好供应商准备以下资料连同发票一起：\n确认对账单后，请把对账单用A4纸打印出来（不能用回收纸）；\n此对账单对应厂商对账人员需在纸质的对账单上手签名，且必须加盖公章（或财务章）。\n  谢谢！  ";
                        smtpServer.Send(mail);
                    }
                    catch (SocketException ex)
                    {
                        Console.WriteLine("SocketException: " + ex.Message);
                    }
                    catch (SmtpException ex)
                    {
                        Console.WriteLine("SmtpException: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Exception: " + ex.Message);
                    }
                    //MailHelper mail = new MailHelper();
                    //MailMessage myMail = new MailMessage("ouwuhong@xiongyiprecision.com.cn", supplierEmail, "致各友好供应商",
                    //    " 致各友好供应商:\n雄义对帐已完成，请仔细阅读以下信息：\n为了不影响付款，烦请各友好供应商准备以下资料连同发票一起：\n确认对账单后，请把对账单用A4纸打印出来（不能用回收纸）；\n此对账单对应厂商对账人员需在纸质的对账单上手签名，且必须加盖公章（或财务章）。\n  谢谢！  ");
                    //myMail.Priority = MailPriority.High;
                    //SmtpClient client = new SmtpClient("smtp.163.com", 25);
                    //client.UseDefaultCredentials = false;
                    //client.Credentials = new System.Net.NetworkCredential("ouwuhong@xiongyiprecision.com.cn", "Xiongyi7612");//761220
                    //client.Send(myMail);
                }
            }
        }

        [HttpPost]
        public ActionResult Send()
        {
            var table = reconcApp.GetSupplierNo();
            //MailHelper mail = new MailHelper();
            //MailMessage myMail = new MailMessage("ouwuhong@xiongyiprecision.com.cn", "1140866075@qq.com", "对帐信息", "雄义对帐已完成，请登录平台确认http://219.136.117.29:8091/");
            //myMail.Priority = MailPriority.High;
            //SmtpClient client = new SmtpClient("smtp.ym.163.com", 25);
            //client.UseDefaultCredentials = false;
            //client.Credentials = new System.Net.NetworkCredential("ouwuhong@xiongyiprecision.com.cn", "761220");
            //client.Send(myMail);
            for (int i = 12; i < table.Rows.Count; i++)
            {
                try
                {
                    SendEmail(table.Rows[i][0].ToString());
                }
                catch (Exception ex)
                {

                    continue;
                }
            }
            return Success("操作成功");
        }

        #endregion

        #region  整体对账

        [HttpGet]
        public ActionResult AddSendGoodsForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult EditReconciForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetOverallList(string keyValue)
        {
            var table = reconcApp.ReconcileAffirmDetailInfo(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpPost]
        public ActionResult SubmitReconcForm(string CS_SH_DD, string CS_SH_NO, string XY_PO_NO, string XY_PRD_NO, string XY_PRD_NAME,
                      string CS_QTY, string CS_UP, string CS_AMT, string AFFIRM_AMT, string CS_REMARK, string CS_SQ_NO)
        {
            try
            {
                var tag = reconcApp.InsertNewData(CS_SH_DD.Replace("&nbsp;", ""), CS_SH_NO.Replace("&nbsp;", ""), XY_PO_NO.Replace("&nbsp;", ""), XY_PRD_NO.Replace("&nbsp;", ""), XY_PRD_NAME.Replace("&nbsp;", ""),
                      CS_QTY.Replace("&nbsp;", ""), CS_UP.Replace("&nbsp;", ""), CS_AMT.Replace("&nbsp;", ""), AFFIRM_AMT.Replace("&nbsp;", ""), CS_REMARK.Replace("&nbsp;", ""), CS_SQ_NO);
                if (tag > 0)
                {
                    return Success("操作成功");
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpPost]
        public ActionResult UpdateReconc(Reconciliation rec)
        {
            try
            {
                var tag = reconcApp.InsertNewData(rec.CS_SH_DD, rec.CS_SH_NO, rec.XY_PO_NO, rec.XY_PRD_NO, rec.XY_PRD_NAME,
                      rec.CS_QTY, rec.CS_UP, rec.CS_AMT, rec.AFFIRM_AMT, rec.CS_REMARK, rec.CS_SQ_NO);
                if (tag >= 0)
                {
                    return Success("操作成功");
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpPost]
        public ActionResult AffirmAmount(string AFFIRM_AMT,string CS_REMARK,string id)
        {
            try
            {
                var tag = reconcApp.AffirmAmount(AFFIRM_AMT, CS_REMARK, id);
                if (tag >= 0)
                {
                    return Success("操作成功");
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region 对账差异
        [HttpGet]
        public ActionResult GetDifferenceList(string startDate, string endDate, string conditionValue, string selectedIndex)
        {
            var table = reconcApp.FinancialDifferenceDetail(startDate, endDate, conditionValue, selectedIndex);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 数据查询
        [HttpGet]
        public ActionResult GetDataSearchList(string csId, string startDate, string endDate, string csNo, string prdNo)
        {
            var table = reconcApp.PurchaseDetails(csId, startDate, endDate);
            var query = " 1=1 ";
            if (!string.IsNullOrEmpty(csNo))
            {
                query += " AND SH_NO='" + csNo + "'";
            }
            if (!string.IsNullOrEmpty(prdNo))
            {
                query += " AND PRD_NO='" + prdNo + "'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpGet]
        public ActionResult GetCheckSearchList(string csId, string startDate, string endDate, string csNo, string prdNo)
        {
            var table = reconcApp.CheckAndAcceptDetails(csId, startDate, endDate);
            var query = " 1=1 ";
            if (!string.IsNullOrEmpty(csNo))
            {
                query += " AND XY_SH_NO='" + csNo + "'";
            }
            if (!string.IsNullOrEmpty(prdNo))
            {
                query += " AND PRD_NO='" + prdNo + "'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        
        #endregion

        #region 定价政策查询
        [HttpGet]
        public ActionResult GetPricePolicyList(string prdNo, string csId)
        {
            var table = reconcApp.PricePolicy(prdNo);
            if (!string.IsNullOrEmpty(csId))
            {
                table = Supplier.Code.ExtTable.GetDataFilter(table, "CUS_NO='" + csId.Trim().Replace("'", "") + "'");
            }
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 对账单详细信息

        [HttpGet]
        public ActionResult ReconciDetailIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetReconciDetailList(string keyValue)
        {
            var table = reconcApp.ReconcileAffirmDetailInfo(keyValue);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        #endregion

        #region 发票录入
        [HttpGet]
        public ActionResult InvoiceIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult InvoiceForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetInvoiceList(string year,string month,string csId)
        {
            var table = reconcApp.InvoiceData();
            var query = "1=1";
            if(!string.IsNullOrEmpty(year))
            {
                query += " AND mf_year='" + year + "'";
            }
            if (!string.IsNullOrEmpty(month))
            {
                query += " AND mf_month='" + month + "'";
            }
            if (!string.IsNullOrEmpty(csId))
            {
                query += " AND cs_no LIKE '%" + csId + "%'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table,query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        [HttpPost]
        public ActionResult UpdateInvoice(decimal bill_count, string bill_no, string cs_sq_no)
        {
            var tag = reconcApp.UpdateInvoice(bill_count, bill_no, cs_sq_no);
            if(tag>0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败");
        }

        #endregion

        #region 对账单处理
        [HttpGet]
        public ActionResult ReconciHanleIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetSupplierName(string oldBillNo)
        {
            if(!string.IsNullOrEmpty(oldBillNo)&&oldBillNo.Length==13)
            {
                string supplierNo = oldBillNo.Substring(0, 6);
                string supplier = reconcApp.SupplierName(supplierNo, oldBillNo);
                string year = oldBillNo.Substring(6, 4);
                string month = oldBillNo.Substring(10, 2);
                return Json(new { supplier=supplier, year= year,month = month }, JsonRequestBehavior.AllowGet);
            }
            return null;
        }

        [HttpPost]
        public ActionResult UpdateInfo(string ddlYear, string ddlMonth, string oldBillNo)
        {
            string newBillNo = oldBillNo.Trim().Substring(0, 6) + ddlYear + ddlMonth + Supplier.Code.Common.RndNum(1);
            if(reconcApp.IsExistApplyNo(newBillNo))
            {
                var tag = reconcApp.UpdateInfo(ddlYear, ddlMonth, oldBillNo, newBillNo);
                if (tag > 0)
                {
                    return Success("操作成功！");
                }
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult DeleteInfo(string oldBillNo)
        {
            var tag = reconcApp.DeleteInfo(oldBillNo);
            if (tag > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }

        [HttpPost]
        public ActionResult AgainBill(string oldBillNo)
        {
            var tag = reconcApp.AgainBill(oldBillNo);
            if (tag > 0)
            {
                return Success("操作成功！");
            }
            return Error("操作失败！");
        }
        #endregion

        #region 应付帐与进货金额差异查询
        [HttpGet] 
        public ActionResult  CashDiffrentIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetCashDiffrentList(string startDate, string endDate, string csId)
        {
            var table = reconcApp.PayablePurchase();
            var query = "1=1";
            if (!string.IsNullOrEmpty(startDate))
            {
                query += " AND PS_DD>='" + startDate + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                query += " AND PS_DD<='" + endDate + "'";
            }
            if (!string.IsNullOrEmpty(csId))
            {
                query += " AND CUS_NO = '" + csId + "'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }
        #endregion

        #region 财务对账查询
        [HttpGet]
        public ActionResult FinanceQueryIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult FinanceQueryDetailIndex()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetReconcQueryList(string  year1,string year2,string month1,string month2, string csId)
        {
            var table = reconcApp.ReconcileSearch();
            var query = "1=1";
            if (!string.IsNullOrEmpty(year1) && !string.IsNullOrEmpty(year2) && !string.IsNullOrEmpty(month1) && !string.IsNullOrEmpty(month2))
            {
                query += " AND mf_year >='" + year1 + "' AND mf_month >='" + month1 + "' AND mf_year <='" + year2 + "' AND mf_month <='" + month2 + "'";
            }
            if (!string.IsNullOrEmpty(csId))
            {
                query += " AND cs_no LIKE '%" + csId + "%'";
            }
            table = Supplier.Code.ExtTable.GetDataFilter(table, query);
            return Content(Supplier.Code.Json.DataTableToJson(table));
        }

        #endregion
    }
}
