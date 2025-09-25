using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZFine.Application.SystemManage;

namespace Supplier.Application.PriceAdjustManage
{
   public class PriceApp
    {
        #region 录入调价单
        public bool ImportExcel(string path,string CHANGE_NO)
        {
            int tag = 0; string sql = "";
             var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dr = table.Rows[i];
                if(!string.IsNullOrEmpty(dr[2].ToString()))
                {
                    string CHANGE_ID = dr[0].ToString();
                    string CUR_ID = dr[1].ToString();
                    string PRD_NO = dr[2].ToString();
                    string OLD_CUS = dr[3].ToString();
                    string NEW_CUS = dr[4].ToString();
                    string OLD_UP = dr[5].ToString();
                    string NEW_UP = dr[6].ToString();
                    string OLD_TAX = dr[7].ToString();
                    string NEW_TAX = dr[8].ToString();
                    string START_NO = dr[9].ToString();
                    string START_DATE = dr[10].ToString();
                    string REM = dr[11].ToString();
                    string BUYER = dr[12].ToString();
                    string CWCHKE_ID = "F";
                    string DATASENT_ID = "F";
                    string CLASSIFY = dr[13].ToString();
                    sql += string.Format(@"INSERT INTO XY_CHANGE_CUS_PRICE VALUES('{0}',{1},
                    '{2}','{3}','{4}','{5}',{6},{7},{8},{9},'{10}',
                    '{11}','{12}','{13}','{14}','{15}','{16}','{17}');", CHANGE_NO, CHANGE_ID,
                        CUR_ID, PRD_NO, OLD_CUS, NEW_CUS, OLD_UP, NEW_UP, OLD_TAX, NEW_TAX,
                        START_NO, START_DATE, REM, BUYER, CWCHKE_ID, DATASENT_ID, null, CLASSIFY);
                }
                
            }
            tag = Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
            if (tag>0)
            {
                return true;
            }
            return false;
            
        }

        public object LastRecordNo()
        {
            string query = "SELECT TOP 1 CHANGE_NO FROM XY_CHANGE_CUS_PRICE ORDER BY ID DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public DataTable ImportAhjustData(string No)
        {
            string query = "SELECT * FROM XY_CHANGE_CUS_PRICE WHERE CHANGE_NO ='"+ No +"' ORDER BY ID DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        #endregion

        #region 报价审核
        public DataTable AjustPriceNotCheck(string startDate,string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_AjustPrice130323", array).Tables[0];

            //string sql = string.Format(@"SELECT A.ID,A.CUR_ID,A.CHANGE_ID,A.CHANGE_NO,A.BUYER,A.PRD_NO,A.NAME,A.SPC,A.OLD_CUS,A.NEW_CUS,A.OLD_UP,A.NEW_UP,
            //A.OLD_TAX,A.NEW_TAX,A.START_DATE,A.RTO_TAX_OLD,A.RTO_TAX_NEW,A.CWCHKE_ID,A.REM,A.DATASENT_ID,A.NOT_REASON,A.COUNTNUM,A.SUP1,E.MDJUP,F.MTDJUP,G.SUP1_MDJUP FROM 
            //(SELECT A.ID,A.CUR_ID,A.CHANGE_ID,A.CHANGE_NO,A.BUYER,A.PRD_NO,B.NAME,B.SPC,A.OLD_CUS+'('+C.SNM+')' AS OLD_CUS,
            //A.NEW_CUS+'('+D.SNM+')' AS NEW_CUS,A.OLD_UP,A.NEW_UP,A.OLD_TAX,A.NEW_TAX,A.START_DATE,
            //ISNULL(C.RTO_TAX_OLD,0)AS RTO_TAX_OLD,ISNULL(D.RTO_TAX_NEW,0)AS RTO_TAX_NEW,
            //A.CWCHKE_ID,A.REM,A.DATASENT_ID,A.NOT_REASON,H.COUNTNUM,B.SUP1 FROM XY_CHANGE_CUS_PRICE  A 
            //LEFT JOIN (SELECT PRD_NO,NAME,SPC,SUP1 FROM PRDT) B ON A.PRD_NO=B.PRD_NO
            //LEFT JOIN (SELECT CUS_NO,SNM,RTO_TAX AS RTO_TAX_OLD FROM CUST) C ON A.OLD_CUS=C.CUS_NO
            //LEFT JOIN (SELECT CUS_NO,SNM,RTO_TAX AS RTO_TAX_NEW FROM CUST) D ON A.NEW_CUS=D.CUS_NO
            //LEFT JOIN (SELECT CUR_ID,CHANGE_ID,PRD_NO,NEW_CUS,NEW_UP,COUNT(ID) AS COUNTNUM 
            //FROM XY_CHANGE_CUS_PRICE GROUP BY CUR_ID,CHANGE_ID,PRD_NO,NEW_CUS,NEW_UP)H ON 
            //A.CUR_ID=H.CUR_ID AND A.CHANGE_ID=H.CHANGE_ID AND A.PRD_NO=H.PRD_NO AND A.NEW_CUS=H.NEW_CUS AND A.NEW_UP=H.NEW_UP) A
            //LEFT JOIN (SELECT CUR_ID,PRD_NO,MIN(UP) AS MDJUP FROM UP_DEF WHERE E_DD='1899-12-30' OR E_DD IS NULL GROUP BY CUR_ID,PRD_NO) 
            //E ON A.CUR_ID=E.CUR_ID AND A.PRD_NO=E.PRD_NO
            //LEFT JOIN (SELECT A.CUR_ID,A.PRD_NO,MIN(A.UP) AS MTDJUP FROM (SELECT CUR_ID,PRD_NO,UP,E_DD FROM UP_DEF 
            //WHERE E_DD IS NOT NULL AND E_DD<>'1899-12-30') A INNER JOIN 
            //(SELECT CUR_ID,PRD_NO,MAX(E_DD) AS ME_DD FROM UP_DEF WHERE E_DD IS NOT NULL AND E_DD<>'1899-12-30' GROUP BY CUR_ID,PRD_NO) B
            // ON A.CUR_ID=B.CUR_ID AND A.PRD_NO=B.PRD_NO AND A.E_DD=B.ME_DD GROUP BY A.CUR_ID,A.PRD_NO) F 
            //ON A.CUR_ID=F.CUR_ID AND A.PRD_NO=F.PRD_NO
            //LEFT JOIN (SELECT CUR_ID,CUS_NO,PRD_NO,MIN(UP) AS SUP1_MDJUP FROM UP_DEF WHERE E_DD='1899-12-30' 
            //OR E_DD IS NULL GROUP BY CUR_ID,CUS_NO,PRD_NO) G ON A.CUR_ID=G.CUR_ID AND A.SUP1=G.CUS_NO AND A.PRD_NO=G.PRD_NO;");
            
            //return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public int CheckAjustPrice(string id, string tag, string reason, string isPass)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE XY_CHANGE_CUS_PRICE SET CWCHKE_ID='",
                tag,
                "',NOT_REASON='",
                reason,
                "',DATASENT_ID='",
                isPass,
                "' WHERE ID=",
                id,
                " AND CWCHKE_ID='F'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int DeleteAjustPrice(string id)
        {
            string query = string.Concat(new string[]
            {
                "DELETE XY_CHANGE_CUS_PRICE WHERE ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }


        public DataTable CheckTestDetail(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_CheckTest130326", array).Tables[0];
        }

        public DataTable CTStatistics()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_CTStatistics130328").Tables[0];
        }

        public DataTable OrderDropSum(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OrderSumDrop130521", array).Tables[0];
        }

        public string DropPriceItems(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            object obj = Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_DropPriceItem130521", array);
            string result;
            if (object.Equals(obj, DBNull.Value))
            {
                result = string.Empty;
            }
            else
            {
                result = obj.ToString();
            }
            return result;
        }
        #endregion

        #region 调价考核
        public int UpdateCheckTestDetail()
        {
            string query = "UPDATE XY_CHECKTEST130325 SET CLOSE_ID='T' WHERE CLOSE_ID='F'AND OS_NO+PRD_NO IN(SELECT A.OS_NO+A.PRD_NO FROM (SELECT OS_NO,PRD_NO,COUNT(ID) AS NUM1 FROM XY_CHECKTEST130325 WHERE CLOSE_ID='F' GROUP BY OS_NO,PRD_NO) A INNER JOIN (SELECT OS_NO,PRD_NO,COUNT(ITM) AS NUM2 FROM TF_POS WHERE OS_ID='PO'GROUP BY OS_NO,PRD_NO) B ON A.OS_NO=B.OS_NO AND A.PRD_NO=B.PRD_NO AND A.NUM1=B.NUM2)";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int CheckTest()
        {
            string query = "UPDATE XY_CHECKTEST130325 SET TEST_FIN='T',CTNO='" + DateTime.Now.ToString("yyyyMM") + "' WHERE TEST_FIN='F'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable InitCheckTest01()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InitCheckTest130325").Tables[0];
        }

        public DataTable InitCheckTest02()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InitCheckTest130409").Tables[0];
        }

        public int SuccessMakeTable()
        {
            string query = "UPDATE XY_CHANGE_CUS_PRICE SET DATASENT_ID='T' WHERE DATASENT_ID='F' AND ID IN (SELECT ID FROM XY_CHECKTEST130325)";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateCheckTestPrice()
        {
            string query = "UPDATE XY_CHANGE_CUS_PRICE SET CWCHKE_ID='N',DATASENT_ID='N',NOT_REASON='超半年未下单，考核取消' WHERE DATASENT_ID='F' AND DATEDIFF(DD,START_DATE,GETDATE())>=180";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int Tabulation(DataTable table,DataTable table02)
        {
            int rows = table.Rows.Count;
            int rows02 = table02.Rows.Count;
            int num1 = 0, num2 = 0;
            if (rows > 0 || rows02 > 0)
            {
                string sql = "INSERT INTO XY_CHECKTEST130325(ID,CUR_ID,TAX,CHANGE_ID,CHANGE_NO,BUYER,PRD_NO,PRD_NAME,OLD_CUS,NEW_CUS,OLD_UP,NEW_UP,OLD_TAX,NEW_TAX,"
                            + "START_NO,START_DATE,OS_DD,OS_NO,ITM,EST_ITM,QTY,QTY1,UP,UP_QTY1,QTY_PS,EST_DD,SYS_DATE,MPS_DD,SUP1,TQTY,DJUP,MDJUP,LLDATA,PRDATA) VALUES(";

                try
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder sb02 = new StringBuilder();
                    #region initialize table01(loop get value)
                    for (int i = 0; i < rows; i++)
                    {
                        sb.Append(sql);
                        sb.Append("" + table.Rows[i][0].ToString() + ",");//ID
                        sb.Append("'" + table.Rows[i][1].ToString() + "',");//CUR_ID
                        sb.Append("0,");//TAX
                        sb.Append("" + table.Rows[i][2].ToString() + ",");//CHANGE_ID
                        sb.Append("'" + table.Rows[i][3].ToString() + "',");//CHANGE_NO
                        sb.Append("'" + table.Rows[i][4].ToString() + "',");//BUYER                   
                        sb.Append("'" + table.Rows[i][5].ToString() + "',");//PRD_NO
                        sb.Append("'" + table.Rows[i][6].ToString() + "',");//PRD_NAME
                        sb.Append("'" + table.Rows[i][7].ToString() + "',");//OLD_CUS                 
                        sb.Append("'" + table.Rows[i][8].ToString() + "',");//NEW_CUS
                        if (table.Rows[i][9] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][9].ToString() + ",");//OLD_UP
                        if (table.Rows[i][10] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][10].ToString() + ",");//NEW_UP
                        sb.Append("" + table.Rows[i][11].ToString() + ",");//OLD_TAX
                        sb.Append("" + table.Rows[i][12].ToString() + ",");//NEW_TAX
                        sb.Append("'" + table.Rows[i][13].ToString() + "',");//START_NO
                        sb.Append("'" + table.Rows[i][14].ToString() + "',");//START_DATE
                        sb.Append("'" + table.Rows[i][15].ToString() + "',");//OS_DD
                        sb.Append("'" + table.Rows[i][16].ToString() + "',");//OS_NO
                        sb.Append("" + table.Rows[i][17].ToString() + ",");//ITM
                        sb.Append("" + table.Rows[i][18].ToString() + ",");//EST_ITM                    
                        sb.Append("" + table.Rows[i][19].ToString() + ",");//QTY    
                        if (table.Rows[i][20] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][20].ToString() + ",");//QTY1
                        if (table.Rows[i][21] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][21].ToString() + ",");//UP
                        if (table.Rows[i][22] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][22].ToString() + ",");//UP_QTY1
                        sb.Append("" + table.Rows[i][23].ToString() + ",");//QTY_PS
                        sb.Append("'" + table.Rows[i][24].ToString() + "',");//EST_DD
                        sb.Append("'" + table.Rows[i][25].ToString() + "',");//SYS_DATE
                        sb.Append("'" + table.Rows[i][26].ToString() + "',");//MPS_DD
                        sb.Append("'" + table.Rows[i][27].ToString() + "',");//SUP1
                        if (table.Rows[i][28] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][28].ToString() + ",");//TQTY
                        if (table.Rows[i][29] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][29].ToString() + ",");//DJUP
                        if (table.Rows[i][30] == DBNull.Value)
                            sb.Append("NULL,");
                        else
                            sb.Append("" + table.Rows[i][30].ToString() + ",");//MDJUP
                        sb.Append("" + table.Rows[i][31].ToString() + ",");//LLDATA
                        sb.Append("" + table.Rows[i][31].ToString() + ")");//PRDATA                          
                        num1 += Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb.ToString());
                    }
                    #endregion
                    #region Initialize table02(loop get value)
                    for (int j = 0; j < rows02; j++)
                    {
                        sb02.Append(sql);
                        sb02.Append("" + table02.Rows[j][0].ToString() + ",");//ID
                        sb02.Append("'" + table02.Rows[j][1].ToString() + "',");//CUR_ID
                        sb02.Append("0,");//TAX
                        sb02.Append("" + table02.Rows[j][2].ToString() + ",");//CHANGE_ID
                        sb02.Append("'" + table02.Rows[j][3].ToString() + "',");//CHANGE_NO
                        sb02.Append("'" + table02.Rows[j][4].ToString() + "',");//BUYER       
                        sb02.Append("'" + table02.Rows[j][5].ToString() + "',");//PRD_NO
                        sb02.Append("'" + table02.Rows[j][6].ToString() + "',");//PRD_NAME
                        sb02.Append("'" + table02.Rows[j][7].ToString() + "',");//OLD_CUS
                        sb02.Append("'" + table02.Rows[j][8].ToString() + "',");//NEW_CUS
                        if (table02.Rows[j][9] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][9].ToString() + ",");//OLD_UP
                        if (table02.Rows[j][10] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][10].ToString() + ",");//NEW_UP
                        sb02.Append("" + table02.Rows[j][11].ToString() + ",");//OLD_TAX
                        sb02.Append("" + table02.Rows[j][12].ToString() + ",");//NEW_TAX
                        sb02.Append("'" + table02.Rows[j][13].ToString() + "',");//START_NO
                        sb02.Append("'" + table02.Rows[j][14].ToString() + "',");//START_DATE
                        sb02.Append("'" + table02.Rows[j][15].ToString() + "',");//OS_DD
                        sb02.Append("'" + table02.Rows[j][16].ToString() + "',");//OS_NO
                        sb02.Append("" + table02.Rows[j][17].ToString() + ",");//ITM
                        sb02.Append("" + table02.Rows[j][18].ToString() + ",");//EST_ITM                    
                        sb02.Append("" + table02.Rows[j][19].ToString() + ",");//QTY
                        if (table02.Rows[j][20] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][20].ToString() + ",");//QTY1
                        if (table02.Rows[j][21] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][21].ToString() + ",");//UP
                        if (table02.Rows[j][22] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][22].ToString() + ",");//UP_QTY1
                        sb02.Append("" + table02.Rows[j][23].ToString() + ",");//QTY_PS
                        sb02.Append("'" + table02.Rows[j][24].ToString() + "',");//EST_DD
                        sb02.Append("'" + table02.Rows[j][25].ToString() + "',");//SYS_DATE
                        sb02.Append("'" + table02.Rows[j][26].ToString() + "',");//MPS_DD
                        sb02.Append("'" + table02.Rows[j][27].ToString() + "',");//SUP1
                        if (table02.Rows[j][28] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][28].ToString() + ",");//TQTY
                        if (table02.Rows[j][29] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][29].ToString() + ",");//DJUP
                        if (table02.Rows[j][30] == DBNull.Value)
                            sb02.Append("NULL,");
                        else
                            sb02.Append("" + table02.Rows[j][30].ToString() + ",");//MDJUP
                        sb02.Append("" + table02.Rows[j][31].ToString() + ",");//LLDATA
                        sb02.Append("" + table02.Rows[j][31].ToString() + ")");//PRDATA        
                        num2 += Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb02.ToString());
                    }
                    #endregion
                    return num1 + num2;
                }
                catch (Exception ex)
                {
                    new ErrorLogApp().SubmitForm(ex);
                    return 0;
                }
            }
            return 0;
        }

        public int UpdateParticalValue(string id, decimal parValue)
        {
            string query = string.Concat(new object[]
            {
                "UPDATE XY_CHECKTEST130325 SET PRDATA=",
                parValue,
                " WHERE CT_ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateTax(decimal tax, string coinType)
        {
            string query = string.Concat(new object[]
            {
                "UPDATE XY_CHECKTEST130325 SET TAX=",
                tax,
                ",LLDATA=",
                tax,
                "*LLDATA,PRDATA=",
                tax,
                "*LLDATA WHERE CUR_ID='",
                coinType,
                "' AND TEST_FIN='F' AND TAX=0"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion

        #region 编码替换
        public bool ImportReplaceExcel(string path)
        {
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            ArrayList arrayList = new ArrayList();
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dr = table.Rows[i];
                string OLDNO = dr[0].ToString();
                string NEWNO = dr[1].ToString();
                string sql = string.Format(@"INSERT INTO XY_TempPRDNo130329(OLDNO,NEWNO) VALUES('{0}','{1}')",OLDNO,NEWNO);
                arrayList.Add(sql);
            }
            if (Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList)>0)
            {
                return true;
            }
            return false;

        }

        public int ReplaceNewPrdNo()
        {
            string sql = "UPDATE A SET A.PRD_NO=B.NEWNO FROM XY_CHANGE_CUS_PRICE A INNER JOIN XY_TEMPPRDNO130329 B ON A.PRD_NO=B.OLDNO";
            string sql2 = "UPDATE A SET A.PRD_NO=B.NEWNO FROM XY_CHECKTEST130325 A INNER JOIN XY_TEMPPRDNO130329 B ON A.PRD_NO=B.OLDNO";
            string sql3 = "UPDATE A SET A.PRD_NO=B.NEWNO FROM XY_SendGoodsMan130604 A INNER JOIN XY_TEMPPRDNO130329 B ON A.PRD_NO=B.OLDNO";
            string sql4 = "DELETE XY_TEMPPRDNO130329";
            ArrayList list = new ArrayList();
            list.Add(sql);
            list.Add(sql2);
            list.Add(sql3);
            list.Add(sql4);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(list);
        }
        #endregion

        #region 考核统计


        #endregion
    }
}
