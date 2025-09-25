using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Supplier.Code;
using Supplier.Domain.Entity.PurchaseManage;
using Supplier.Domain.IRepository.PurchaseManage;
using Supplier.Repository.PurchaseManage;

namespace Supplier.Application.ReconciliationManage
{
    public class ReconciliationApp
    {
        private static object obj = new object();

        #region 对账申请
        public bool ImportExcel(string path,string ddlYear,string ddlMonth,string txtMan)
        {
            lock (obj) {
                ArrayList array = new ArrayList();
                var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
                var supplier = OperatorProvider.Provider.GetCurrent().UserCode;
                string CS_SQ_NO = supplier + ddlYear + ddlMonth + Supplier.Code.Ext.Number(1, true);
                string sql = "INSERT INTO XY_MF_DZ(CS_SQ_DD,MF_YEAR,MF_MONTH,CS_SQ_NO,CS_NO,CS_SQUSR,XY_DZ_ID,CS_DZ_ID) VALUES('" +
                    DateTime.Now.ToString() + "'," + ddlYear + "," + ddlMonth + ",'" + CS_SQ_NO + "','" +
                    supplier + "','" + txtMan.Trim().Replace("'", "") + "',0,'N'" + " ); ";
                array.Add(sql);
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    string sql1 = "";
                    var dr = table.Rows[i];
                    if (string.IsNullOrEmpty(dr[0].ToString()) && string.IsNullOrEmpty(dr[1].ToString()) && string.IsNullOrEmpty(dr[2].ToString())
                        && string.IsNullOrEmpty(dr[3].ToString()) && string.IsNullOrEmpty(dr[4].ToString()) && string.IsNullOrEmpty(dr[5].ToString())
                        && string.IsNullOrEmpty(dr[6].ToString()) && string.IsNullOrEmpty(dr[7].ToString()) && string.IsNullOrEmpty(dr[8].ToString()))
                    {
                        continue;
                    }
                    else {
                        string CS_SH_DD = string.IsNullOrEmpty(dr[0].ToString())?null: dr[0].ToString();
                        string CS_SH_NO = dr[1].ToString();
                        string XY_PO_NO = dr[2].ToString().Trim().Replace("'", "");
                        string XY_PRD_NO = dr[3].ToString().Trim().Replace("'", "");
                        string XY_PRD_NAME = dr[4].ToString().Trim().Replace("'", "");
                        string CS_QTY = string.IsNullOrEmpty(dr[5].ToString().Replace(",", "")) ? "0" : dr[5].ToString().Replace(",", "");
                        string CS_UP = string.IsNullOrEmpty(dr[6].ToString().Replace(",", "")) ? "0" : dr[6].ToString().Replace(",", "");
                        string CS_AMT = string.IsNullOrEmpty(dr[7].ToString().Replace(",", "")) ? "0" : dr[7].ToString().Replace(",", "");
                        string CS_REMARK = dr[8].ToString().Trim().Replace("'", "");
                        sql1 += "INSERT INTO XY_TF_DZ(TF_DZ_YEAR,TF_DZ_MONTH,CS_NO,CS_SQ_NO,CS_SH_DD,CS_SH_NO,XY_PO_NO,XY_PRD_NO,XY_PRD_NAME,CS_QTY,CS_UP,CS_AMT,CS_REMARK) VALUES('" +
                   ddlYear + "','" + ddlMonth + "','" + supplier + "','" + CS_SQ_NO + "','" + CS_SH_DD + "','" + CS_SH_NO + "','" + XY_PO_NO + "','" + XY_PRD_NO + "','" + XY_PRD_NAME + "'," + CS_QTY.Trim() +
                   "," + CS_UP.Trim() + "," + CS_AMT.Trim() + ",'" + CS_REMARK + "');";
                        array.Add(sql1);
                    }
                    
                }
                if (Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(array, 1) > 0)
                {
                    return true;
                }
                return false;
            }
        }
        #endregion

        #region 供应商对账查询
        public DataTable ReconcileDtInfo(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@csId", SqlDbType.VarChar, 6)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OutRconcileDataDetails", array, 1).Tables[0];
        }

        public DataTable ReconcilePreviewInfo(string proNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_csSqNo", SqlDbType.VarChar, 13)
            };
            array[0].Value = proNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OutRecDetails", array, 1).Tables[0];
        }

        public DataTable ReconcilePreviewHeadInfo(string proNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sqNo", SqlDbType.VarChar, 13)
            };
            array[0].Value = proNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PreviewMsgHead", array,1).Tables[0];
        }
        #endregion

        #region 对账确认
        public DataTable ReconcileAffirmInfo(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_csNo", SqlDbType.VarChar, 6)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OutFinReconcileAffirm", array, 1).Tables[0];
        }

        public DataTable ReconcileAffirmDetailInfo(string proNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sqNO", SqlDbType.VarChar, 13)
            };
            array[0].Value = proNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PreviewMsg", array,1).Tables[0];
        }

        public object GetOneReconciliation(string id)
        {
            var query = string.Format("SELECT CS_REMARK FROM XY_RECONCILEDETAILS WHERE id={0}",id);
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query,1);
        }

        public int UpdateRemark(string remark, string id)
        {
            string sql = "UPDATE XY_RECONCILEDETAILS SET CS_REMARK='" + remark.Trim().Replace("'", "") + "' WHERE ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        public int Affirm(string proNo, string user)
        {
            string sql = string.Concat(new string[]
            {
                "UPDATE [XY_MF_DZ] SET cs_dz_id='Y',cs_affirmUser='",
                user.Trim().Replace("'", ""),
                "', affirm_time ='",
                DateTime.Now.ToLocalTime().ToString(),
                "' WHERE cs_sq_no='",
                proNo,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        public int UploadTicket(string proNo, string ticketNo)
        {
            string sql = string.Concat(new string[]
            {
                "UPDATE XY_MF_DZ SET bill_no='",
                ticketNo
                ,"' WHERE cs_sq_no='",
                proNo,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql, 1);
        }

        public int AgainAffirm(string proNo)
        {
            string value = "UPDATE [XY_MF_DZ] SET xy_dz_id=2 WHERE cs_sq_no='" + proNo + "'";
            string value2 = "UPDATE [XY_ReconcileDetails] SET IS_Reconcile='N' WHERE CS_SQ_NO='" + proNo + "'";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList,1);
        }

        #endregion

        #region 财务对账

        public DataTable FinacialReconcileInfo(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_csNo", SqlDbType.VarChar, 6)
            };
            array[0].Value = csId.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_selectFinReconcile",array, 1).Tables[0];
        }

        public bool IsExistApplyNo(string applyNo)
        {
            string sql = "SELECT TOP 1 CS_SQ_NO FROM XY_RECONCILEDETAILS WHERE CS_SQ_NO='" + applyNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(sql,1);
            return object.Equals(objA, null) || object.Equals(objA, DBNull.Value);
        }

        public int InsertSelectDataToTables(string csId, string year, string month, string applyNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_no", SqlDbType.VarChar, 6),
                new SqlParameter("@pro_year", SqlDbType.VarChar, 4),
                new SqlParameter("@pro_month", SqlDbType.VarChar, 2),
                new SqlParameter("@pro_allNo", SqlDbType.VarChar, 13)
            };
            array[0].Value = csId;
            array[1].Value = year;
            array[2].Value = month;
            array[3].Value = applyNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("pos_AddSelectGoodsDetailsToTable", array,1);
        }

        #endregion

        #region 物料编码
        public DataTable GetMaterialNoDetails(string reconcileNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@reconcileNo", SqlDbType.VarChar, 15)
            };
            array[0].Value = reconcileNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MaterialNo130119", array, 1).Tables[0];
        }

        public int OKItem(string reconcileNo, string id)
        {
            string sql = "UPDATE XY_ReconcileDetails SET IS_Reconcile='Y' WHERE CS_SQ_NO='" + reconcileNo + "' AND ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql, 1);
        }

        public int DeliveryProcess(string reconcileNo)
        {
            string value = string.Concat(new string[]
            {
                "update xy_reconciledetails set affirm_amt=cs_amt,is_reconcile='Y'WHERE CS_SQ_NO='",
                reconcileNo,
                "'AND is_reconcile='N' AND CS_SH_NO IN (SELECT D.CS_SH_NO FROM (SELECT CS_SQ_NO,CS_SH_NO,SUM(isnull(CS_AMT,0))AS CS_AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,CS_SH_NO)D LEFT JOIN (SELECT CS_SQ_NO,SH_NO,SUM(isnull(AMT,0))AS AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,SH_NO)C ON D.CS_SQ_NO=C.CS_SQ_NO AND D.CS_SH_NO=C.SH_NO WHERE D.CS_SH_NO IS NOT NULL AND D.CS_SH_NO<>''AND D.CS_AMT-ISNULL(C.AMT,0)=0)"
            });
            string value2 = string.Concat(new string[]
            {
                "UPDATE XY_RECONCILEDETAILS SET IS_RECONCILE='Y'WHERE CS_SQ_NO='",
                reconcileNo,
                "'AND is_reconcile='N' AND CS_AMT IS NULL AND SH_NO IN (SELECT C.SH_NO FROM (SELECT CS_SQ_NO,CS_SH_NO,SUM(isnull(CS_AMT,0))AS CS_AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,CS_SH_NO)D LEFT JOIN (SELECT CS_SQ_NO,SH_NO,SUM(isnull(AMT,0))AS AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,SH_NO)C ON D.CS_SQ_NO=C.CS_SQ_NO AND D.CS_SH_NO=C.SH_NO WHERE D.CS_SH_NO IS NOT NULL AND D.CS_SH_NO<>''AND D.CS_AMT-ISNULL(C.AMT,0)=0)"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList,1);
        }

        public int OrderProcess(string reconcileNo)
        {
            string value = string.Concat(new string[]
            {
                "UPDATE Y SET Y.AFFIRM_AMT=Y.CS_AMT,IS_RECONCILE='Y' FROM XY_RECONCILEDETAILS Y right JOIN(SELECT D.CS_SQ_NO,D.CS_SH_NO,D.XY_PO_NO FROM (SELECT CS_SQ_NO,CS_SH_NO,XY_PO_NO,SUM(ISNULL(CS_AMT,0))AS CS_AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,CS_SH_NO,XY_PO_NO)D LEFT JOIN (SELECT CS_SQ_NO,SH_NO,BIL_NO,SUM(ISNULL(AMT,0))AS AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,SH_NO,BIL_NO)C ON D.CS_SQ_NO=C.CS_SQ_NO AND D.CS_SH_NO=C.SH_NO AND D.XY_PO_NO=C.BIL_NO WHERE D.CS_SH_NO IS NOT NULL AND D.CS_SH_NO<>''AND D.XY_PO_NO IS NOT NULL AND D.XY_PO_NO<>'' AND D.CS_AMT-ISNULL(C.AMT,0)=0)X ON Y.CS_SQ_NO=X.CS_SQ_NO AND Y.CS_SH_NO=X.CS_SH_NO AND Y.XY_PO_NO=X.XY_PO_NO WHERE Y.CS_SQ_NO='",
                reconcileNo,
                "'AND Y.IS_RECONCILE='N'"
            });
            string value2 = string.Concat(new string[]
            {
                "UPDATE Y SET IS_RECONCILE='Y' FROM XY_RECONCILEDETAILS Y right JOIN(SELECT D.CS_SQ_NO,C.BIL_NO,C.SH_NO FROM (SELECT CS_SQ_NO,CS_SH_NO,XY_PO_NO,SUM(ISNULL(CS_AMT,0))AS CS_AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,CS_SH_NO,XY_PO_NO)D LEFT JOIN (SELECT CS_SQ_NO,SH_NO,BIL_NO,SUM(ISNULL(AMT,0))AS AMT FROM xy_reconciledetails WHERE CS_SQ_NO='",
                reconcileNo,
                "' GROUP BY CS_SQ_NO,SH_NO,BIL_NO)C ON D.CS_SQ_NO=C.CS_SQ_NO AND D.CS_SH_NO=C.SH_NO AND D.XY_PO_NO=C.BIL_NO WHERE D.CS_SH_NO IS NOT NULL AND D.CS_SH_NO<>''AND D.XY_PO_NO IS NOT NULL AND D.XY_PO_NO<>'' AND D.CS_AMT-ISNULL(C.AMT,0)=0)X ON Y.CS_SQ_NO=X.CS_SQ_NO AND Y.SH_NO=X.SH_NO AND Y.BIL_NO=X.BIL_NO WHERE Y.CS_SQ_NO='",
                reconcileNo,
                "'AND Y.IS_RECONCILE='N' AND Y.CS_AMT IS NULL"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList,1);
        }

        public int FinReconcile(string reconcileNo, string reconcileName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_IDName", SqlDbType.VarChar, 13),
                new SqlParameter("@pro_Usr", SqlDbType.VarChar, 10)
            };
            array[0].Value = reconcileNo;
            array[1].Value = reconcileName.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("pos_UpdateXY_MF_DZData", array,1);
        }

        public int SaveData(string amt, string remark, string id)
        {
            string sql = string.Concat(new string[]
            {
                "update XY_ReconcileDetails set AFFIRM_AMT=",
                amt,
                ",CS_REMARK='",
                remark.Trim().Replace("'", ""),
                "' where [id]=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        public DataTable SendGoodsCheck1st(string sendNo1, string sendNo2, string supplier)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@sendNo1", SqlDbType.VarChar, 20),
                new SqlParameter("@sendNo2", SqlDbType.VarChar, 20),
                new SqlParameter("@supplier", SqlDbType.VarChar, 6)
            };
            array[0].Value = sendNo1;
            array[1].Value = sendNo2;
            array[2].Value = supplier;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_sendGoodChkUpAccount1309261", array,1).Tables[0];
        }

     
        public DataTable SendGoodsCheck2st(string sendNo1, string sendNo2, string supplier)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                 new SqlParameter("@sendNo1", SqlDbType.VarChar, 20),
                 new SqlParameter("@sendNo2", SqlDbType.VarChar, 20),
                 new SqlParameter("@supplier", SqlDbType.VarChar, 6)
            };
            array[0].Value = sendNo1;
            array[1].Value = sendNo2;
            array[2].Value = supplier;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_sendGoodChkUpAccount1309262", array,1).Tables[0];
        }


        #endregion

        #region 对账单号
        public DataTable SupplierAndXYCount(string reconcileNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_no", SqlDbType.VarChar, 13)
            };
            array[0].Value = reconcileNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_FinReconcileCountMsg", array,1).Tables[0];
        }

        public object NotStrikeABalanceCount(string csId, string year, string month)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sqNo", SqlDbType.VarChar, 6),
                new SqlParameter("@pro_year", SqlDbType.VarChar, 4),
                new SqlParameter("@pro_month", SqlDbType.VarChar, 2)
            };
            array[0].Value = csId;
            array[1].Value = year;
            array[2].Value = month;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_PastMonthCount", array,1);
        }
        
        public object PayableXYCount(string csId, string year, string month)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sqNo", SqlDbType.VarChar, 6),
                new SqlParameter("@pro_year", SqlDbType.VarChar, 4),
                new SqlParameter("@pro_month", SqlDbType.VarChar, 2)
            };
            array[0].Value = csId;
            array[1].Value = year;
            array[2].Value = month;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_DueCount", array, 1);
        }

        public object PurchaseXYCount(string csId, string year, string month)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sqNo", SqlDbType.VarChar, 6),
                new SqlParameter("@pro_year", SqlDbType.VarChar, 4),
                new SqlParameter("@pro_month", SqlDbType.VarChar, 2)
            };
            array[0].Value = csId;
            array[1].Value = year;
            array[2].Value = month;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_FinReconcileXYGoodsCount", array, 1);
        }

        public int FinishReconcile(string reconcileNo, string reconcileName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_IDName", SqlDbType.VarChar, 13),
                new SqlParameter("@pro_Usr", SqlDbType.VarChar, 10)
            };
            array[0].Value = reconcileNo.Trim();
            array[1].Value = reconcileName.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("pos_UpdateXY_MF_DZData", array, 1);
        }

        public DataTable GetSupplierNo()
        {
            string query = "SELECT cs_sq_no FROM XY_MF_DZ WHERE xy_dzusr IS NOT NULL and xy_dz_id=1 and cs_dz_id='N' and mf_year='2019' AND mf_month='12';";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 1);
        }
        

        #endregion

        #region 整体对账
        public int InsertNewData(string goodsDate, string goodsId, string customerId, string prdId, string prdName, string num, string price, string amount, string againAmount, string remark, string reconcileNo)
        {
            string sql = string.Concat(new object[]
            {
                "INSERT INTO XY_RECONCILEDETAILS(CS_SH_DD,CS_SH_NO,XY_PO_NO,XY_PRD_NO,XY_PRD_NAME,CS_QTY,CS_UP,CS_AMT,AFFIRM_AMT,CS_REMARK,CS_SQ_NO,IS_NewAddData)values('",
                goodsDate,
                "','",
                goodsId.Trim().Replace("'", ""),
                "','",
                customerId.Trim().Replace("'", ""),
                "','",
                prdId.Trim().Replace("'", ""),
                "','",
                prdName.Trim().Replace("'", ""),
                "',",
               string.IsNullOrEmpty(num)?"0":num,
                ",",
                string.IsNullOrEmpty(price)?"0":price,
                ",",
                string.IsNullOrEmpty(amount)?"0":amount,
                ",",
                 string.IsNullOrEmpty(againAmount)?"0":againAmount,
                ",'",
                remark.Trim().Replace("'", ""),
                "','",
                reconcileNo,
                "','Y')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        public int AffirmAmount(string affAmount, string remark, string id)
        {
            string sql = string.Concat(new object[]
            {
                "UPDATE [XY_ReconcileDetails] SET AFFIRM_AMT=",
                affAmount,
                " ,CS_REMARK='",
                remark.Trim().Replace("'", ""),
                "' where [ID]=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        #endregion

        #region 对账差异

        public DataTable FinancialDifferenceDetail(string StartDate,string EndDate,string ConditionValue,string SelectedIndex)
        {
            SqlParameter[] pars ={
                               new SqlParameter("@startDate",SqlDbType.VarChar,10),
                               new SqlParameter("@endDate",SqlDbType.VarChar,10),
                               new SqlParameter("@conditionValue",SqlDbType.VarChar,20),
                               new SqlParameter("@selectedIndex",SqlDbType.VarChar,1)
                            };
            pars[0].Value = StartDate;
            pars[1].Value = EndDate;
            pars[2].Value = ConditionValue;
            pars[3].Value = SelectedIndex;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_FinancialDifference151010", pars,1).Tables[0];
        }

        #endregion

        #region 数据查询
        public DataTable PurchaseDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@csId", SqlDbType.VarChar, 6),
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PurchaseDetails130123", array,1).Tables[0];
        }

        public DataTable CheckAndAcceptDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@csId", SqlDbType.VarChar, 6),
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_CheckAndAcceptDetails130123", array,1).Tables[0];
        }
        #endregion

        #region 定价政策查询
        public DataTable PricePolicy(string prdNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_NameNo", SqlDbType.VarChar, 20)
            };
            array[0].Value = prdNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PricePolicy", array,1).Tables[0];
        }
        #endregion
        
        #region 发票录入
        public DataTable InvoiceData()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_Invoice130122",null,1).Tables[0];
        }

        public int UpdateInvoice(decimal invoiceAmount, string invoiceNo, string id)
        {
            string sql = string.Concat(new object[]
            {
                "UPDATE [XY_MF_DZ] SET bill_count=",
                invoiceAmount,
                ",bill_no='",
                invoiceNo.Trim().Replace("'", ""),
                "' WHERE cs_sq_no='",
                id,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }
        #endregion

        #region 对账单处理
        public int UpdateInfo(string year, string month, string oldBillNo, string newBillNo)
        {
            string value = "DELETE XY_RECONCILEDETAILS WHERE CS_SQ_NO='" + oldBillNo + "'";
            string value2 = string.Concat(new string[]
            {
                "UPDATE XY_MF_DZ SET MF_YEAR='",
                year,
                "',MF_MONTH='",
                month,
                "',CS_SQ_NO='",
                newBillNo,
                "' WHERE CS_SQ_NO='",
                oldBillNo,
                "'"
            });
            string value3 = string.Concat(new string[]
            {
                "UPDATE XY_TF_DZ SET TF_DZ_YEAR='",
                year,
                "',TF_DZ_MONTH='",
                month,
                "',CS_SQ_NO='",
                newBillNo,
                "' WHERE CS_SQ_NO='",
                oldBillNo,
                "'"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList,1);
        }

        public int DeleteInfo(string billNo)
        {
            string value = "DELETE XY_RECONCILEDETAILS WHERE CS_SQ_NO='" + billNo + "'";
            string value2 = "DELETE XY_MF_DZ WHERE CS_SQ_NO='" + billNo + "'";
            string value3 = "DELETE XY_TF_DZ WHERE CS_SQ_NO='" + billNo + "'";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList,1);
        }

        public int AgainBill(string billNo)
        {
            string sql = "UPDATE XY_MF_DZ SET XY_DZ_ID=0 WHERE CS_SQ_NO='" + billNo + "' AND XY_DZ_ID=1 AND CS_DZ_ID='N'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql,1);
        }

        public string SupplierName(string supplierNo, string billNo)
        {
            string sql = "SELECT SNM FROM CUST WHERE CUS_NO='" + supplierNo + "'";
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(sql);
            string result;
            if (this.IsExistApplyNo(billNo))
            {
                result = "无此对帐单号";
            }
            else
            {
                result = obj.ToString();
            }
            return result;
        }
        #endregion

        #region
        public DataTable PayablePurchase()
        {
            SqlParameter[] array = new SqlParameter[]
            {
                 new SqlParameter("@tbDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = string.Format("{0}0101", DateTime.Now.Year - 1);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PayablePurchase130121", array,1).Tables[0];
        }
        #endregion

        #region 财务对账查询
        public DataTable ReconcileSearch()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_FinReconcilDetails",null,1).Tables[0];
        }

        
        #endregion
    }
}
