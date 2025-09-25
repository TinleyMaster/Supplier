using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Supplier.Repository.PurchaseManage;
using Supplier.Domain.IRepository.PurchaseManage;
using Supplier.Domain.Entity.PurchaseManage;
using System.Data.OleDb;
using System.Data;
using System.Data.SqlClient;
using Supplier.Code;
using System.Collections;
using System.Net.Mail;
using Supplier.Application.SystemManage;

namespace Supplier.Application.PurchaseManage
{
    public class PurchaseApp
    {
        private IPurchaseRepository service = new PurchaseRepository();
        Supplier.Data.Extensions.DbHelper db = new Data.Extensions.DbHelper();
        private static string firstDate = string.Format("{0}0101", DateTime.Now.Year);


        public DataTable GetNoOutDays(string userName, string hopeDays, string startDate, string endDate, string startEstDate, string endEstDate, string buyName, string est, string analysis, string sqlString)
        {
            try
            {
                string str = string.Concat(new object[]
                {
                    @"SELECT B.OS_DD,B.CUS_NO,C.SNM,B.OS_NO,A.ITM,A.PRD_NO,A.PRD_NAME,D.NAME_ENG,D.SPC,A.QTY,D.UT,
A.UP,F.UP AS UPPrice,(CASE WHEN (ISNULL(A.UP,0)=0 AND ISNULL(F.UP,0)=0) THEN '请速报价'WHEN (ISNULL(A.UP,0)=0 AND ISNULL(F.UP,0)<>0)THEN '有报价了，请变更'WHEN (ISNULL(A.UP,0)<>0 AND ISNULL(F.UP,0)=0)THEN '无此报价，请查'WHEN A.UP=F.UP THEN '√'WHEN A.UP<>F.UP
THEN '单价不相同'END) AS AlertMessage,A.EST_DD,(A.EST_DD-ISNULL(E.EARLYDAYS,0)) AS hopeDate,
A.WH,W.REM AS WARE,(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and 
isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))
end) AS YiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))when 
(a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,ISNULL(A.QTY_PS,0) AS YiJieNo,
(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))when a.qty_ys is null then (isnull(a.qty_ys,0))
end) AS PanTuiNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty-a.qty_rk)when 
(a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))end) AS WeiSongNo,
(case when E.AFFIRMUSR IS NOT NULL THEN 'Y' ELSE 'N' END) AS IsAffirm,B.BIL_NO,
CASE CHARINDEX('免费',ISNULL(B.REM,''))  WHEN 0 THEN (CASE CHARINDEX('免费',ISNULL(A.REM,'')) 
WHEN 0 THEN '' ELSE '免费' END)  ELSE '免费' END REM,d.snm as simpleName,d.sup1,E.SUGGEST FROM TF_POS A
LEFT JOIN MF_POS B ON A.OS_NO=B.OS_NO LEFT JOIN CUST C ON B.CUS_NO=C.CUS_NO LEFT JOIN PRDT D ON A.PRD_NO=D.PRD_NO 
LEFT JOIN TF_POS_Z E ON A.OS_NO=E.OS_NO AND A.ITM=E.ITM LEFT JOIN (SELECT CUS_NO,PRD_NO,CUR_ID,UP,S_DD FROM UP_DEF 
WHERE PRICE_ID=2 AND QTY=1 AND (E_DD IS NULL OR E_DD='1899-12-30'))F ON B.CUS_NO=F.CUS_NO AND A.PRD_NO=F.PRD_NO 
AND (CASE WHEN (B.CUR_ID=''OR B.CUR_ID IS NULL)THEN '000000'ELSE B.CUR_ID END)=F.CUR_ID 
LEFT JOIN (SELECT PRD_NO,WH,REM FROM PRDT1) W ON A.PRD_NO = W.PRD_NO  AND A.WH = W.WH 
WHERE B.OS_ID='PO' AND 
B.OS_DD>='",
                    firstDate,
                    "'AND B.CLS_ID='F'",
                    sqlString,
                    " AND (A.EST_DD IS NULL OR datepart(mm,A.EST_DD)=datepart(mm,Convert(datetime,(A.EST_DD-",
                    int.Parse(hopeDays),
                    "))))"
                });
                DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + this.GroupSql(startDate, endDate, startEstDate, endEstDate, buyName, est, analysis));
                return table;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public bool ExistTF_POS_Z(string OS_NO, string ITM)
        {
            string query = "SELECT ITM FROM TF_POS_Z WHERE OS_NO='" + OS_NO + "' AND ITM="+ITM;
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public int ExcuteSql(string SQL)
        {
           return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(SQL);
        } 


        /// <summary>
        /// 查询权限
        /// </summary>
        /// <returns></returns>
        public DataTable PowerTab(string roleId,string menuId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@roleId", SqlDbType.VarChar, 2),
                new SqlParameter("@menuid", SqlDbType.VarChar, 3)
            };
            array[0].Value = roleId;
            array[1].Value = menuId;
           return  Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_ActionAndRoleInfo130128",array).Tables[0];
        }
        
        private string GroupSql(string startDate, string endDate, string startEstDate, string endEstDate, string buyName, string est, string analysis)
        {
            string text = "ORDER BY C.SNM,A.EST_DD";
            string text2 = string.Empty;
            string text3 = string.Empty;
            string text4 = string.Empty;
            string text5 = string.Empty;
            string text6 = string.Empty;
            string text7 = string.Empty;
            string text8 = string.Empty;
            if (!string.IsNullOrEmpty(startDate))
            {
                text2 = "AND B.OS_DD>='" + startDate + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                text3 = "AND B.OS_DD<='" + endDate + "'";
            }
            if (!string.IsNullOrEmpty(startEstDate))
            {
                text4 = "AND A.EST_DD>='" + startEstDate + "'";
            }
            if (!string.IsNullOrEmpty(endEstDate))
            {
                text5 = "AND A.EST_DD<='" + endEstDate + "'";
            }
            if (!string.IsNullOrEmpty(buyName))
            {
                text6 = "AND B.CUS_NO LIKE '%" + buyName.Trim().Replace("'", "") + "%'";
            }
            if (!string.IsNullOrEmpty(est))
            {
                text7 = "AND B.OS_NO LIKE '%" + est.Trim().Replace("'", "") + "%'";
            }
            if (!string.IsNullOrEmpty(analysis))
            {
                text8 = "AND B.BIL_NO LIKE '%" + analysis.Trim().Replace("'", "") + "%'";
            }
            return string.Concat(new string[]
            {
                text2,
                text3,
                text4,
                text5,
                text6,
                text7,
                text8,
                text
            });
        }

        public string GetUpdateSql(string userName, string tickesID, string prdNo, string whereSql)
        {
            string result = string.Empty;
            result = "UPDATE TF_POS_Z SET TAGS='T',AFFIRMSTAFF='" + userName + "'" + whereSql
                   + " WHERE OS_ID='PO' AND ISNULL(AFFIRMSTAFF,'')='' AND OS_NO+CONVERT(VARCHAR(3),ITM) IN"
                   + "(SELECT OS_NO+CONVERT(VARCHAR(3),ITM) FROM TF_POS WHERE OS_ID='PO' AND OS_NO='" + tickesID + "' AND PRD_NO='" + prdNo + "' "
                   + "AND OS_NO NOT IN (SELECT OS_NO FROM MF_POS WHERE OS_ID='PO' AND CUS_NO IN ('CS0145','CS0149','CS1197')) "
                   + "AND OS_NO+PRD_NO IN (SELECT OS_NO+PRD_NO FROM TF_POS WHERE OS_ID='PO' GROUP BY OS_NO,PRD_NO HAVING SUM(ISNULL(AMT,0))>=5000))";
            return result;
        }

        public int IsOutgoingEmail(string po, string prdNo)
        {
            System.Text.StringBuilder sqlText = new System.Text.StringBuilder();
            sqlText.AppendFormat("SELECT COUNT(ITM) FROM TF_POS WHERE OS_ID='PO' AND OS_NO='{0}' AND PRD_NO='{1}' AND OS_NO+PRD_NO ", po, prdNo);
            sqlText.Append("IN(SELECT OS_NO+PRD_NO FROM TF_POS WHERE OS_ID='PO' GROUP BY OS_NO,PRD_NO HAVING SUM(ISNULL(AMT,0))<5000)");
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sqlText.ToString());
        }
        
        public void SendPurchaseEmail(string csId)
        {
            try
            {
                MailHelper mHelper = new MailHelper();
                string toEmail = new UserApp().GetFormByAccount(csId);
                if (!string.IsNullOrEmpty(toEmail))
                {
                    MailMessage myMail = new MailMessage("purchase@xiongyiprecision.com.cn", toEmail, "雄义订单信息", "系统自动邮件，请勿回复。你有新的订单待确认，请登录雄义平台确认：http://219.136.117.29:8091/");
                    myMail.Priority = MailPriority.High;
                    SmtpClient client = new SmtpClient("smtp.ym.163.com", 25);
                    client.Credentials = new System.Net.NetworkCredential("purchase@xiongyiprecision.com.cn", "xiongyi3256");
                    client.Send(myMail);
                }
            }
            catch
            { }
        }

        public int Execute(string hopeDays, string tickesID, string tickesITM)
        {
            string query = string.Concat(new string[]
            {
                  "UPDATE tf_pos_z SET earlydays='",
                  hopeDays,
                  "' WHERE OS_NO='",
                  tickesID,
                  "' AND ITM='",
                  tickesITM,
                  "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        public int Execute(string hopeDays, string userName, string os_no, string tickesITM, string prdNo)
        {
            string sql = "UPDATE tf_pos_z SET earlydays='" + hopeDays + "',affirmstaff='" + userName + "',tags='Y' WHERE OS_NO='" + os_no + "' AND ITM='" + tickesITM + "' AND tags IS NULL";
            ArrayList list = new ArrayList();
            list.Add(GetUpdateSql(userName, os_no, prdNo, ",earlydays='" + hopeDays + "'"));
            list.Add(sql);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(list);
        }

        public int OutGoing(ArrayList list)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(list);
        }

        public int CheckData(string osNo, string item)
        {
            string query = "UPDATE tf_pos_z SET tags='Y' WHERE os_no='" + osNo + "' AND itm=" + item;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable GetSQLList(string Procedure, SqlParameter[] parameter)
        {
            try
            {
                DataTable table = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet(Procedure, parameter).Tables[0];
                return table;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void DeleteForm(string keyValue)
        {
            service.Delete(t => t.F_Id == keyValue);
        }

        //public DataSet ConnExcel(FileUpload PosUpload, int tag)
        //{
        //    string extension = Path.GetExtension(PosUpload.PostedFile.FileName);
        //    string text = Guid.NewGuid().ToString() + extension;
        //    string path = "~/Uploads/" + text;
        //    PosUpload.PostedFile.SaveAs(HttpContext.Current.Server.MapPath(path));
        //    text = HttpContext.Current.Server.MapPath(path);
        //    string connectionString = string.Empty;
        //    DataSet result;
        //    try
        //    {
        //        OleDbConnection oleDbConnection = new OleDbConnection();
        //        if (tag == 0)
        //        {
        //            connectionString = "Provider=Microsoft.Jet.Oledb.4.0;Data Source=" + text + ";Extended Properties='Excel 8.0;HDR=yes;IMEX=1;'";
        //            oleDbConnection.ConnectionString = connectionString;
        //        }
        //        else
        //        {
        //            connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + text + ";Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1'";
        //            oleDbConnection.ConnectionString = connectionString;
        //        }
        //        OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM [Sheet1$]", oleDbConnection);
        //        DataSet dataSet = new DataSet();
        //        oleDbDataAdapter.Fill(dataSet);
        //        result = dataSet;
        //        return result;
        //    }
        //    catch
        //    {
        //        HttpContext.Current.Response.Write("<script>alert('没有安装Excel或者导入Excel文档不是默认的Sheet1');</script>");
        //    }
        //    finally
        //    {
        //        File.Delete(text);
        //    }
        //    result = null;
        //    return result;
        //}

        //public string DataTableToJson(DataTable table)
        //{
        //    var JsonString = new StringBuilder();
        //    if (table.Rows.Count > 0)
        //    {
        //        JsonString.Append("[");
        //        for (int i = 0; i < table.Rows.Count; i++)
        //        {
        //            JsonString.Append("{");
        //            for (int j = 0; j < table.Columns.Count; j++)
        //            {
        //                if (j < table.Columns.Count - 1)
        //                {
        //                    JsonString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\",");
        //                }
        //                else if (j == table.Columns.Count - 1)
        //                {
        //                    JsonString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"");
        //                }
        //            }
        //            if (i == table.Rows.Count - 1)
        //            {
        //                JsonString.Append("}");
        //            }
        //            else
        //            {
        //                JsonString.Append("},");
        //            }
        //        }
        //        JsonString.Append("]");
        //    }
        //    return JsonString.ToString();
        //}


        #region 主供应商设置

        public DataTable GetOldSupplier(string prdNo)
        {
            string query = "SELECT A.[NAME],B.[NAME] FROM PRDT A LEFT JOIN CUST B ON A.SUP1=B.CUS_NO WHERE A.PRD_NO='" + prdNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        /// <summary>
        /// 供应商是否存在
        /// </summary>
        /// <param name="cusNo"></param>
        /// <returns></returns>
        public bool ExistSupplier(string cusNo)
        {
            string query = "SELECT CUS_NO FROM CUST WHERE CUS_NO='" + cusNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        /// <summary>
        /// 更新供应商
        /// </summary>
        /// <param name="prdNo"></param>
        /// <param name="newSupplier"></param>
        /// <returns></returns>
        public int UpdateNewSupplier(string prdNo, string newSupplier)
        {
            string query = string.Concat(new string[]
            {
                 "UPDATE PRDT SET SUP1='",
                 newSupplier,
                 "' WHERE PRD_NO='",
                 prdNo,
                 "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable ImportExcel(string path)
        {
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            return table;
        }

        #endregion

        #region  厂商更改

        public DataTable FirmDetails(string orderNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pos_OsNo", SqlDbType.VarChar, 20)
            };
            array[0].Value = orderNo.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_AppointOrderDetails", array).Tables[0];
        }

        public object GetFirmNo(string orderNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pos_OsNo", SqlDbType.VarChar, 20)
            };
            array[0].Value = orderNo.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_AffirmMessage", array);
        }

        public object GetFirmName(string orderNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pos_OsNo", SqlDbType.VarChar, 20)
            };
            array[0].Value = orderNo.Trim().Replace("'", "");
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_AffirmName", array);
        }

        public bool IsExistFirmNo(string firmNo)
        {
            string query = "SELECT CUS_NO FROM CUST WHERE CUS_NO='" + firmNo.Trim().Replace("'", "") + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public bool IsAlreadyCase(string orderNo)
        {
            string query = "SELECT CLS_ID FROM MF_POS WHERE OS_NO='" + orderNo.Trim().Replace("'", "") + "'";
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return (!object.Equals(obj, null) && !object.Equals(obj, DBNull.Value)) || !obj.ToString().Equals("T");
        }

        public bool IsAlreadyCheck(string orderNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_OsNo", SqlDbType.VarChar, 20)
            };
            array[0].Value = orderNo.Trim().Replace("'", "");
            object obj = Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_isZero", array);
            return obj.ToString().Equals("0");
        }

        public int ChangeFirmNo(string orderNo, string oldFirmNo, string newFirmNo, string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_OsNo", SqlDbType.VarChar, 20),
                new SqlParameter("@pro_OldOrder", SqlDbType.VarChar, 20),
                new SqlParameter("@pro_NewOrder", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_chgName", SqlDbType.VarChar, 20)
            };
            array[0].Value = orderNo.Trim().Replace("'", "");
            array[1].Value = oldFirmNo;
            array[2].Value = newFirmNo.Trim().Replace("'", "");
            array[3].Value = userName;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("pos_updateNewAffirmName", array);
        }
        #endregion

    }
}
