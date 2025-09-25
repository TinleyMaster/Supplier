using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Supplier.Code;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Supplier.Application.DispathManage
{
    public class DispathApp
    {
        #region 派工打印查询

        

        public DataTable GetDispatching()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_Dispatching141203").Tables[0];
        }

        public DataTable GetDispatchPrintHead(string Ids)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@mlNoList", SqlDbType.VarChar, 500)
            };
            array[0].Value = Ids;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MFML141203", array).Tables[0];
        }


        public DataTable GetDispatchPrintHeadREM(string Ids)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@moNoList", SqlDbType.VarChar, 500)
            };
            array[0].Value = Ids;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MFM0PrintHeadRem", array).Tables[0];
        }

        public DataTable GetDispatchPrintBody(string Ids)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@mlNoList", SqlDbType.VarChar, 500)
            };
            array[0].Value = Ids;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_TFML141203", array).Tables[0];
        }

        public int UpdatePrint(string no)
        {
            string query = string.Concat(new string[]
            {
                "update mf_ml set prt_sw='Y',prt_usr='CK13',PRT_DATE='",
                DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss"),
                "' WHERE ML_NO='",
                no,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable GetDisDepartment()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_Department141203").Tables[0];
        }

        #endregion

        #region 仓位查询
        public DataTable GetWarehouse(string warehouse, string start, string end, string print)
        {
            DataTable data = this.GetData(warehouse, start, end, print);
            int num;
            for (int i = 0; i < data.Rows.Count; i += num)
            {
                DataRow[] array = data.Select("ML_NO='" + data.Rows[i][0].ToString() + "'");
                num = array.Length;
                if (num > 1)
                {
                    for (int j = 1; j < num; j++)
                    {
                        data.Rows[i + j][0] = null;
                        data.Rows[i + j][1] = null;
                        data.Rows[i + j][6] = DBNull.Value;
                        data.Rows[i + j][7] = DBNull.Value;
                        data.Rows[i + j][8] = null;
                    }
                }
            }
            return data;
        }

        private DataTable GetData(string warehouse, string start, string end, string print)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@ware", SqlDbType.VarChar, 3),
                new SqlParameter("@startDD", SqlDbType.VarChar, 10),
                new SqlParameter("@endDD", SqlDbType.VarChar, 10),
                new SqlParameter("@print", SqlDbType.Char, 1)
            };
            array[0].Value = warehouse;
            array[1].Value = start;
            array[2].Value = end;
            array[3].Value = print;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_Warehouse141205", array).Tables[0];
        }
        #endregion

        #region 仓位更新
        public DataTable ImportExcel(string path)
        {
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            table.Columns[0].ColumnName = "PRD_NO";
            table.Columns[1].ColumnName = "WH";
            table.Columns[2].ColumnName = "REM";
            table.Columns.Add("status", typeof(string));
            for (int i = 0; i < table.Rows.Count; i++)
            {
                bool isExist = ExistData(table.Rows[i][0].ToString(), table.Rows[i][1].ToString());
                table.Rows[i]["status"] = isExist ? "Y" : "N";
            }
            return table;
        }

        public bool ExistData(string prdNo, string warehouse)
        {
            string query = string.Concat(new string[]
            {
                "SELECT PRD_NO FROM PRDT1 WHERE PRD_NO='",
                prdNo,
                "' AND WH='",
                warehouse,
                "'"
            });
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public int Execute(string prdNo, string warehouse, string rem)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE PRDT1 SET REM='",
                rem,
                "' WHERE PRD_NO='",
                prdNo,
                "' AND WH='",
                warehouse,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public bool ExistWare(string prdNo, string warehouse)
        {
            string query = string.Concat(new string[]
            {
                 "SELECT PRD_NO FROM PRDT1_WHNO WHERE PRD_NO='",
                 prdNo,
                 "' AND WH='",
                 warehouse,
                 "'"
            });
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public int ExecuteWare(string prdNo, string warehouse, string rem, int tag)
        {
            string query = (tag == 0) ? string.Concat(new string[]
            {
                "UPDATE PRDT1_WHNO SET WH_NO='",
                rem,
                "' WHERE PRD_NO='",
                prdNo,
                "' AND WH='",
                warehouse,
                "'"
            }) : string.Concat(new string[]
            {
                "INSERT PRDT1_WHNO VALUES('",
                prdNo,
                "','",
                warehouse,
                "','",
                rem,
                "')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int DeleteWare(string prdNo, string warehouse)
        {
            string query = string.Concat(new string[]
            {
                "DELETE PRDT1_WHNO WHERE PRD_NO='",
                prdNo,
                "' AND WH='",
                warehouse,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        #endregion

        #region 领料单查询
        public DataTable GetDispatchQuery(string date)
        {
            string query = string.Format(@"SELECT A.ML_NO, A.MO_NO, A.MRP_NO, A.PRD_NAME, E.QTY, A.DEP, A.REM, A.USR, B.NAME,C.NAME_ENG, E.SO_NO, D.NAME AS SANAME, A.CUS_OS_NO,C.UT, X.PRODUCTDATE, X.GROUPNO 
            FROM (SELECT ML_DD,ML_NO,MO_NO,MRP_NO,PRD_NAME,DEP,REM,USR,CUS_OS_NO FROM MF_ML WHERE PRT_USR ='CK13' AND ML_NO IN(SELECT ML_NO FROM TF_ML WHERE ML_ID='1' AND ML_DD='{0}' GROUP BY ML_NO,PRD_NO HAVING COUNT(MO_NO) > 1)) A 
            LEFT JOIN (SELECT DEP,NAME FROM DEPT) B ON A.DEP = B.DEP LEFT JOIN (SELECT PRD_NO,NAME_ENG,UT FROM PRDT) C ON A.MRP_NO = C.PRD_NO 
            LEFT JOIN (SELECT SAL_NO,NAME FROM SALM) D ON A.USR = D.SAL_NO LEFT OUTER JOIN (SELECT MO_NO,QTY,SO_NO FROM MF_MO) E ON A.MO_NO = E.MO_NO 
            LEFT JOIN (SELECT MIN(GROUPNO) GROUPNO,MAX(PRODUCTDATE) PRODUCTDATE,PRODUCENO FROM PLANCONFIG140808 GROUP BY PRODUCENO) X ON A.MO_NO=X.PRODUCENO
            ORDER BY X.PRODUCTDATE,A.ML_NO", date);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }
        #endregion

        #region 批次发放查询
        /// <summary>
        /// 未发放尾数
        /// </summary>
        /// <returns></returns>
        public DataTable UndistributedQty()
        {
            string query = string.Format(@"WITH ValidTWs AS (
            SELECT  T.TW_NO FROM TF_TW T INNER JOIN PRDT1 H ON T.PRD_NO = H.PRD_NO AND T.WH = H.WH
            GROUP BY T.TW_NO HAVING  SUM(CASE WHEN H.QTY = 0 THEN 1 ELSE 0 END) = 0)
            SELECT A.TW_NO,A.MRP_NO,F.NAME,ISNULL(C.SNM, '') CUS_NO,E.SNM,A.EST_DD,
            A.QTY,D.NAME DEP,ISNULL(A.CUS_OS_NO, '') CUS_OS_NO, G.TW_ML4
            FROM MF_TW A LEFT JOIN MF_POS B ON A.SO_NO = B.OS_NO 
            LEFT JOIN CUST C ON B.CUS_NO = C.CUS_NO 
            LEFT JOIN DEPT D ON A.DEP = D.DEP
            LEFT JOIN CUST E ON A.CUS_NO = E.CUS_NO 
            LEFT JOIN PRDT F ON A.MRP_NO = F.PRD_NO 
            LEFT JOIN MF_TW_Z G ON G.TW_NO = A.TW_NO 
            LEFT JOIN TF_TW T ON A.TW_NO = T.TW_NO 
            LEFT JOIN PRDT1 H ON T.PRD_NO = H.PRD_NO AND A.WH = H.WH
            WHERE ISNULL(A.CF_ID, '') = 'F' AND ISNULL(A.CLOSE_ID, '') = 'F'
            AND A.TW_NO IN (SELECT TW_NO FROM ValidTWs) AND ISNULL(H.QTY, 0) <> 0 
            ORDER BY A.CUS_NO, A.EST_DD DESC;");
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        /// <summary>
        /// 已发放尾数
        /// </summary>
        /// <returns></returns>
        public DataTable DistributedQty()
        {
            string query = string.Format(@"
            SELECT A.TW_NO,A.MRP_NO,F.NAME,ISNULL(C.SNM,'')CUS_NO,E.SNM ,A.EST_DD,A.QTY,ISNULL(A.QTY,0)-ISNULL(QTY_RTN,0) REMAIN_QTY,D.NAME DEP,ISNULL(A.CUS_OS_NO,'') CUS_OS_NO,A.ML_NO 
            FROM MF_TW A LEFT JOIN MF_POS B ON A.SO_NO=B.OS_NO LEFT JOIN CUST C ON B.CUS_NO=C.CUS_NO LEFT JOIN DEPT D ON A.DEP=D.DEP
            LEFT JOIN CUST E ON A.CUS_NO=E.CUS_NO LEFT JOIN PRDT F ON A.MRP_NO=F.PRD_NO
            WHERE ISNULL(A.CF_ID,'')='T' AND ISNULL(A.CLOSE_ID,'')='F'
            AND ISNULL(A.QTY,0)-ISNULL(QTY_RTN,0)>0 
            AND ISNULL(A.QTY,0)-ISNULL(QTY_RTN,0)!= ISNULL(A.QTY,0)
            ORDER BY B.CUS_NO,A.EST_DD DESC");
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetDistributeDepartList()
        {
            string query = string.Format(@"SELECT D.NAME FROM MF_TW A LEFT JOIN DEPT D ON A.DEP= D.DEP GROUP BY D.NAME");
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetBatchDistributeBody(string keyValue)
        {
            string query = string.Format(@"SELECT A.TW_NO, A.PRD_NO, A.PRD_NAME, A.WH, A.QTY, B.QTY INV_QTY FROM TF_TW A 
            LEFT JOIN PRDT1 B ON A.PRD_NO= B.PRD_NO AND A.WH= B.WH WHERE A.TW_NO= '{0}'", keyValue);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }


        public int BatchDistribute(string keyValues)
        {
            string[] ids = keyValues.Split(',');
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in ids)
            {
                stringBuilder.Append($" UPDATE MF_TW SET CF_ID ='T' WHERE TW_NO='{ item }'");
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(stringBuilder.ToString());
        }

        public DataTable QueryMoList(string ids)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string query = string.Format(@"SELECT T.TW_NO,CONVERT(INT, T.ITM) ITM,T.PRD_NO,T.PRD_NAME,T.WH,T.UNIT,T.QTY,T.CST,
            T.BAT_NO,T.REM,T.QTY1,T.CST_STD,T.PRD_NO_CHG,T.ID_NO,T.LOS_RTO,T.QTY_STD,T.ZC_PRD,M.CUS_NO,M.DEP,B.QTY INV_QTY,
            T.PRD_MARK,T.CHG_RTO,T.USEIN_NO,T.QTY_RSV,T.QTY_LOST,T.QTY_RTN,T.UP_STD,M.QTY MF_QTY
            FROM TF_TW T LEFT JOIN MF_TW M ON M.TW_NO=T.TW_NO LEFT JOIN PRDT1 B ON T.PRD_NO= B.PRD_NO AND T.WH= B.WH
            WHERE T.TW_NO IN (SELECT col FROM [dbo].[f_split]('{0}', ','));", ids);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public int GetMaxSerialNo(string prefix, string dateCode)
        {
            string query = @"
            SELECT ISNULL(MAX(CAST(RIGHT(ML_NO, 4) AS INT)), 0) 
            FROM [dbo].[MF_ML]  WHERE ML_NO LIKE @mlNoPattern AND MLID = @prefix";  
            
            var parameters = new[]
            {
                new System.Data.SqlClient.SqlParameter("@mlNoPattern", $"{prefix}{dateCode}%"),
                new System.Data.SqlClient.SqlParameter("@prefix", prefix)
            };
            
            object result = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query, null, parameters);
            
            return result is DBNull ? 0 : Convert.ToInt32(result);
        }

        #endregion
    }

}
