using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Supplier.Application.ProductManage
{
    public class ProductApp
    {
        #region 基础资料建档
        public DataTable GetBaseProductList(string prdNo)
        {
            string query = "SELECT * FROM XY_BASEPRDT;";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query,2);
            DataTable result;
            if (dataTable.Rows.Count > 0)
            {
                result = dataTable;
            }
            else
            {
                result = null;
            }
            return result;
        }
        
        public DataTable GetBaseProductForm(string prdNo)
        {
            string query = string.Concat(new string[]
            {
              "SELECT A.[PRD_NO],A.[SPC], A.[PRD_NAME],A.[ANNEX], A.[REMARK], B.[ITM], B.[IMG], B.[IMGURL], B.[RULE] FROM [dbo].[XY_BASEPRDT] A ",
              "LEFT JOIN (SELECT [PRD_NO], [ITM], [IMG], [IMGURL], [RULE] FROM [dbo].[XY_BASEPRDTITEM]) B ",
              "ON A.PRD_NO=B.PRD_NO WHERE A.[PRD_NO]='",
              prdNo,
              "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }
        public DataTable GetProductForm(string prdNo)
        {
            string query = string.Concat(new string[]
            {
              "SELECT [PRD_NO],[SPC],[PRD_NAME],[ANNEX],[REMARK] FROM [dbo].[XY_BASEPRDT]",
              " WHERE [PRD_NO]='",
              prdNo,
              "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetBaseProductItems(string prdNo)
        {
            string query = string.Concat(new string[]
            {
              "SELECT [PRD_NO], [ITM], [IMG], [IMGURL], [RULE] FROM [dbo].[XY_BASEPRDTITEM] ",
              "WHERE [PRD_NO]='",
              prdNo,
              "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public int InsertExammineProduct(ArrayList arrayList)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList, 2);
        }

        public int DistributeBill(ArrayList arrayList)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList, 2);
        }

        public int DeleteBaseProduct(ArrayList arrayList)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList, 2);
        }

        public object GetQCNo(string dateStr)
        {
            string query = "SELECT TOP 1 QC_NO FROM XY_QCPRODUCT WHERE QC_NO LIKE '" + dateStr + "%' ORDER BY QC_NO DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query, 2);
        }

        public int UploadProductDoc(string proNo, string annex)
        {
            string sql = string.Concat(new string[]
            {
                "UPDATE XY_BASEPRDT SET Annex='",
                annex
                ,"' WHERE PRD_NO='",
                proNo,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql, 2);
        }
        #endregion

        #region 检验派单

        public DataTable GetProductList()
        {
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("WorkedPlan140811").Tables[0];
            return dataTable;
        }

        #endregion

        #region 品质检验
        public DataTable GetExammineProductList()
        {
            string query = "SELECT A.*,B.ANNEX FROM XY_QCPRODUCT A LEFT JOIN XY_BASEPRDT B ON A.MRP_NO=B.PRD_NO WHERE CASE_TAG='F'";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
            DataTable result;
            if (dataTable.Rows.Count > 0)
            {
                result = dataTable;
            }
            else
            {
                result = null;
            }
            return result;
        }

        public DataTable GetExamineProductForm(string qcNo)
        {
            string query = string.Concat(new string[]
            {
              "SELECT A.[QC_NO], A.[ITM],D.[PRD_NO],D.[SPC], D.[PRD_NAME], D.[REMARK],A.[TEMPNUM],A.[REMAINNUM],A.[VERIFNUM],B.[EXAMINER],B.[REMARK],  ",
              "A.[QUALIFIED],A.[DISQUALIFIED],C.[IMG], C.[IMGURL], C.[RULE] FROM [dbo].[XY_QCPRODCTITEM] A ",
              "LEFT JOIN (SELECT [QC_NO],[MO_NO], [MRP_NO], [QTY], [TEMPNUM],[EXAMINER],[REMARK]  FROM [dbo].[XY_QCPRODUCT]) B ON A.QC_NO=B.QC_NO ",
              "LEFT JOIN (SELECT [PRD_NO], [ITM], [IMG], [IMGURL], [RULE] FROM [dbo].[XY_BASEPRDTITEM]) C ON C.PRD_NO=B.MRP_NO AND C.ITM=A.ITM ",
              "LEFT JOIN (SELECT [PRD_NO],[SPC], [PRD_NAME], [REMARK] FROM [dbo].[XY_BASEPRDT]) D ON D.PRD_NO=B.MRP_NO ",
              "WHERE A.[QC_NO]='",
              qcNo,
              "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetExamineProduct(string qcNo)
        {
            string query = string.Format(@"SELECT [QC_NO], [QC_DATE], [MO_NO], 
            [MRP_NO], [DEP], [NAME_ENG], [NAME], [QTY], [TEMPNUM], [UNITTIME], 
            [NEED_DD], [NEW_ML_NO], [CASE_TAG] FROM XY_QCPRODUCT WHERE QC_NO='{0}'", qcNo);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetExamineByMRPNo(string MRP_NO)
        {
            string query = string.Format(@"SELECT [QC_NO], [QC_DATE], [MO_NO], 
            [MRP_NO], [DEP], [NAME_ENG], [NAME], [QTY], [TEMPNUM], [UNITTIME], 
            [NEED_DD], [NEW_ML_NO], [CASE_TAG] FROM XY_QCPRODUCT WHERE MRP_NO='{0}'", MRP_NO);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }
        
        public bool GetExamineByMRPNo(string MRP_NO,string MO_NO)
        {
            string query = string.Format(@"SELECT [QC_NO] FROM XY_QCPRODUCT WHERE MRP_NO='{0}'
            AND MO_NO='{1}'", MRP_NO, MO_NO);
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query, 2);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public DataTable IsExamineProduct(string QC_NO)
        {
            string query = string.Format(@"SELECT * FROM XY_QCPRODCTITEM WHERE QC_NO='{0}'
            AND VERIFNUM>0", QC_NO);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable ProduceLine()
        {
            string query = string.Concat(new string[]
            {
                "SELECT DEP FROM XY_QCPRODUCT GROUP BY DEP;"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query,2);
        }

        public DataTable AllProduceLine()
        {
            string query = string.Concat(new string[]
            {
                "SELECT DEP FROM DEPT GROUP BY DEP;"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public object GetMaxITM(string keyValue)
        {
            string query = string.Concat(new string[]
            {
                "SELECT MAX(ITM) FROM XY_QCPRODCTITEM WHERE QC_NO='",
                keyValue
                ,"'"
            });
           return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query, 2);
        }

        public bool ExistMrpNo(string mrpNo)
        {
            string query = string.Concat(new string[]
            {
                "SELECT PRD_NO FROM PRDT WHERE PRD_NO='",
                mrpNo
                ,"'"
            });
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public int ExecuteSql(string sql)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql, 2);
        }
    #endregion

        #region 检验单查询
        public DataTable GetCaseExammineProductList()
        {
            string query = "SELECT * FROM XY_QCPRODUCT WHERE CASE_TAG='T'";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
            DataTable result;
            if (dataTable.Rows.Count > 0)
            {
                result = dataTable;
            }
            else
            {
                result = null;
            }
            return result;
        }

        
        #endregion

        #region 检验报表
        public DataTable GetReportListByDate(string startDate, string endDate)
        {
            string query = string.Format("SELECT * FROM XY_QCPRODUCT WHERE CONVERT(date, QC_DATE)>='{0}' AND CONVERT(date, QC_DATE)<='{1}'", startDate,endDate);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetAllReportListByDate(string date)
        {
            string query = string.Format(@"SELECT A.DEP,A.QC_NUM,ISNULL(B.FINISHNUM,0) FINISHNUM,ISNULL(A.QC_NUM, 0)-ISNULL(B.FINISHNUM, 0) UNFINISHNUM FROM
            (SELECT DEP, COUNT(QC_NO) QC_NUM FROM XY_QCPRODUCT WHERE CONVERT(date, QC_DATE) = '{0}' GROUP BY DEP) A
            LEFT JOIN(SELECT DEP, COUNT(QC_NO) FINISHNUM FROM XY_QCPRODUCT WHERE CONVERT(date, QC_DATE) = '{0}'AND CASE_TAG = 'T' GROUP BY DEP) B
            ON A.DEP = B.DEP", date);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetPrdtCompleStatus(string qcNo)
        {
            string query = string.Format("SELECT [QC_NO],'工序'+  CONVERT(VARCHAR(5), ITM)  ITM,[TEMPNUM], [VERIFNUM], [REMAINNUM], [VERIF_TAG], [QUALIFIED], [DISQUALIFIED] FROM XY_QCPRODCTITEM WHERE QC_NO='{0}' ORDER BY ITM ", qcNo);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetPrdtComplePercent(string qcNo)
        {
            string query = string.Format(@"SELECT ISNULL(B.VERIFNUM, 0) FINSH_NUM,ISNULL(A.TEMPNUM, 0)- ISNULL(B.VERIFNUM, 0)  UNFINSH_NUM FROM 
            (SELECT QC_NO,TEMPNUM FROM XY_QCPRODCTITEM WHERE QC_NO='{0}' AND ITM=(SELECT MIN(ITM) FROM XY_QCPRODCTITEM WHERE QC_NO='{0}'))  A
            LEFT JOIN (SELECT QC_NO,VERIFNUM FROM XY_QCPRODCTITEM WHERE QC_NO='{0}' AND ITM=(SELECT MAX(ITM) FROM XY_QCPRODCTITEM WHERE QC_NO='{0}')) B
            ON A.QC_NO=B.QC_NO", qcNo);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetAllPrdtComplePercent(string date,string dep)
        {
            string query = string.Format(@"SELECT A.DEP,A.QC_NUM,ISNULL(B.FINSH_NUM,0) FINSH_NUM,ISNULL(A.QC_NUM, 0)-ISNULL(B.FINSH_NUM, 0) UNFINSH_NUM FROM
            (SELECT DEP,COUNT(QC_NO) QC_NUM FROM XY_QCPRODUCT WHERE CONVERT(date, QC_DATE)='{0}' AND DEP='{1}' GROUP BY DEP) A
            LEFT JOIN (SELECT DEP,COUNT(QC_NO) FINSH_NUM FROM XY_QCPRODUCT WHERE CONVERT(date, QC_DATE)='{0}' AND DEP='{1}' AND CASE_TAG='T' GROUP BY DEP) B
            ON A.DEP=B.DEP", date, dep);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }

        public DataTable GetPrdtQualificationRate(string qcNo)
        {
            string query = string.Format(@"SELECT '工序'+ CONVERT(VARCHAR(5),ITM) process,ISNULL((LEN(QUALIFIED) - LEN(REPLACE(QUALIFIED, ',', ''))) / LEN(',') + 1, 0) qualified,
            ISNULL((LEN(DISQUALIFIED) - LEN(REPLACE(DISQUALIFIED, ',', ''))) / LEN(',') + 1, 0) unqualified, TEMPNUM-ISNULL(VERIFNUM, 0) uninspected             FROM XY_QCPRODCTITEM WHERE QC_NO='{0}'", qcNo);
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
        }
        #endregion

        #region 物料编码资料

        public DataTable GetMaterialFile(string keyValue)
        {
            string query = $"SELECT * FROM XY_MATERIALFILE WHERE PRD_NO = '{keyValue}';";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
            DataTable result;
            if (dataTable.Rows.Count > 0)
            {
                result = dataTable;
            }
            else
            {
                result = null;
            }
            return result;
        }


        public DataTable GetMaterialFileList(string keyword)
        {
            string query = $"SELECT * FROM XY_MATERIALFILE WHERE PRD_NO LIKE '%{ keyword }%' OR FILE_NAME LIKE '%{ keyword }%';";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query, 2);
            DataTable result;
            if (dataTable.Rows.Count > 0)
            {
                result = dataTable;
            }
            else
            {
                result = null;
            }
            return result;
        }

        public bool ImportExcel(string path)
        {
            StringBuilder sb = new StringBuilder();
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dr = table.Rows[i];
                string PRDNO = dr[0].ToString();
                string FILENAME = dr[1].ToString();
                sb.AppendLine($"INSERT INTO [dbo].[XY_MATERIALFILE]([PRD_NO], [FILE_NAME]) VALUES ('{PRDNO}', '{FILENAME}');");
            }
            if (Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb.ToString(), 2) > 0)
            {
                return true;
            }
            return false;
        }
        
        public int SubmitMaterialFile(string sql)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql, 2);
        }

        #endregion
    }
}
