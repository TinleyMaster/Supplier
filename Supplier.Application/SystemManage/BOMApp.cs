using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZFine.Application.SystemManage;

namespace Supplier.Application.SystemManage
{
   public class BOMApp
    {
        public DataTable GetBOMList(string BOM_NO)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@BOM_NO", SqlDbType.VarChar, 50)
            };
            array[0].Value = BOM_NO.Trim();
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_BOMUPLIST", array).Tables[0];
        }

        /// <summary>
        /// 物料分析明细表
        /// </summary>
        /// <param name="MRP_NO"></param>
        /// <param name="QTY_MRP"></param>
        /// <returns></returns>
        public DataSet InserBOMQtyList(string SPC, decimal QTY_MRP,int keyValue)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@SPC", SqlDbType.VarChar, 50),
               new SqlParameter("@QTY_MRP", SqlDbType.Decimal, 18),
               new SqlParameter("@ORDER_ID", SqlDbType.Int, 4)
            };
            array[0].Value = SPC.Trim();
            array[1].Value = QTY_MRP;
            array[2].Value = keyValue;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InserBOMQtyList", array);
        }

        public DataSet SelectMrpNoByBOM()
        {
            try
            {
                return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_SelectMrpNoByBOM");
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw (ex);
            }
        }

        public DataTable GetBOMQtyList(int keyValue)
        {
            string sql = string.Format("SELECT PRD_NO,NAME,SUM(QTY_AddLOST) QTY,CONVERT(VARCHAR(8000),MRP_NO) MRP_NO  FROM XY_ForecastOrderBom WHERE ORDER_ID={0} GROUP BY NAME,PRD_NO,CONVERT(VARCHAR(8000),MRP_NO)", keyValue);

            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public DataTable GetComparisonList()
        {
            string sql = string.Format(@"SELECT DISTINCT * FROM  (SELECT A.PRD_NO,A.NAME,A.QTY PREDICT_QTY,B.QTY REAL_QTY,A.MRP_NO FROM(
            SELECT PRD_NO,NAME,SUM(QTY_AddLOST) QTY,CONVERT(VARCHAR(8000),MRP_NO) MRP_NO FROM XY_ForecastOrderBom
            WHERE ORDER_ID=0 GROUP BY NAME,PRD_NO,CONVERT(VARCHAR(8000),MRP_NO)
            ) A LEFT JOIN (
            SELECT PRD_NO,NAME,SUM(QTY_AddLOST) QTY,CONVERT(VARCHAR(8000),MRP_NO) MRP_NO FROM XY_ForecastOrderBom
            WHERE ORDER_ID=1 GROUP BY NAME,PRD_NO,CONVERT(VARCHAR(8000),MRP_NO)
            ) B ON A.PRD_NO=B.PRD_NO
            UNION ALL
            SELECT A.PRD_NO,A.NAME,B.QTY PREDICT_QTY,A.QTY REAL_QTY,A.MRP_NO FROM(
            SELECT PRD_NO,NAME,SUM(QTY_AddLOST) QTY,CONVERT(VARCHAR(8000),MRP_NO) MRP_NO FROM XY_ForecastOrderBom
            WHERE ORDER_ID=1 GROUP BY NAME,PRD_NO,CONVERT(VARCHAR(8000),MRP_NO)
            ) A LEFT JOIN (
            SELECT PRD_NO,NAME,SUM(QTY_AddLOST) QTY,CONVERT(VARCHAR(8000),MRP_NO) MRP_NO FROM XY_ForecastOrderBom
            WHERE ORDER_ID=0 GROUP BY NAME,PRD_NO,CONVERT(VARCHAR(8000),MRP_NO)
            ) B ON A.PRD_NO=B.PRD_NO) Z");
             
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }


        public DataTable GetQueryList(string keyword)
        {
            string sql = string.Format(@"SELECT TOP 20 A.BOM_NO,C.NAME_ENG,A.PRD_NO FROM MF_BOM A LEFT JOIN PRDT C ON A.PRD_NO = C.PRD_NO
WHERE C.NAME_ENG LIKE '%{0}%' OR C.SPC LIKE '%{0}%' OR A.BOM_NO LIKE '%{0}%';", keyword.Trim());

            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public DataTable GetBOMHeadList(string keyword)
        {
            string sql = string.Format(@"SELECT TOP 1 A.PRD_NO,A.PF_NO,C.Name,A.SPC,A.USED_TIME,C.NAME_ENG FROM MF_BOM A LEFT JOIN PRDT C ON A.PRD_NO = C.PRD_NO
WHERE A.BOM_NO ='{0}';", keyword.Trim());

            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public int InsertWrapList(string spc, string qty)
        {
            string sql = string.Format(@"INSERT INTO XY_PACKINGMATERIALQTY 
								SELECT a.prd_no,a.prd_name,a.spc,SUM(a.qty)*{0} qty FROM(
                select a.bom_no mrp_bom_no,a.prd_no mrp_no,a.spc mrp_spc,b.prd_no,c.name prd_name,CONVERT(VARCHAR(8000),c.spc) spc,b.qty,c.ut
                from mf_bom a left join tf_bom b on a.bom_no = b.bom_no
                left join prdt c on b.prd_no = c.prd_no              
                where a.PRD_KND = 2 and c.IDX1 = 9 and c.name not like '%密实袋%'and c.name not like '%开口袋%'
                and c.name not like '%型号标%'and c.name not like '%电脑码%'and c.name not like '%说明书%'
                and c.name not like '%标贴%'and c.name not like '%汽泡袋%'and c.name not like '%标%'
                and c.name not like '%吊牌%'and c.name not like '%防静电袋%'and c.name not like '%告示牌%'
                and c.name not like '%挂牌%'and c.name not like '%布袋%'and c.name not like '%塑料袋%'
                and c.name not like '%纸袋%'and c.name not like '%保护膜%'and c.name not like '%封箱胶带%'  and c.name not like '%条码贴%' 
                and a.SPC ='{1}') a
                GROUP BY a.prd_no,a.prd_no,a.spc,a.prd_name", qty, spc);

            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int InsertMrpList(ArrayList sb)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb);
        }
        

        public DataTable GetWrapList()
        {
            string sql = string.Format(@"SELECT A.PRD_NO,A.PRD_NAME,A.SPC,CEILING(SUM(A.QTY)) QTY FROM (
       SELECT B.PRD_NO,C.NAME PRD_NAME,CONVERT(VARCHAR(8000),C.SPC) SPC,SUM(B.QTY)*D.QTY QTY
                FROM  XY_MRPQTY D LEFT JOIN MF_BOM A  ON A.SPC = D.SPC 
                LEFT JOIN TF_BOM B ON A.BOM_NO = B.BOM_NO
                LEFT JOIN PRDT C ON B.PRD_NO = C.PRD_NO 
                WHERE A.PRD_KND = 2 AND C.IDX1 = 9 AND C.NAME NOT LIKE '%密实袋%'AND C.NAME NOT LIKE '%开口袋%'
                AND C.NAME NOT LIKE '%型号标%'AND C.NAME NOT LIKE '%电脑码%'AND C.NAME NOT LIKE '%说明书%'
                AND C.NAME NOT LIKE '%标贴%'AND C.NAME NOT LIKE '%汽泡袋%'AND C.NAME NOT LIKE '%标%'
                AND C.NAME NOT LIKE '%吊牌%'AND C.NAME NOT LIKE '%防静电袋%'AND C.NAME NOT LIKE '%告示牌%'
                AND C.NAME NOT LIKE '%挂牌%'AND C.NAME NOT LIKE '%布袋%'AND C.NAME NOT LIKE '%塑料袋%'
                AND C.NAME NOT LIKE '%纸袋%'AND C.NAME NOT LIKE '%保护膜%'AND C.NAME NOT LIKE '%封箱胶带%'  AND C.NAME NOT LIKE '%条码贴%' 
				GROUP BY B.PRD_NO,CONVERT(VARCHAR(8000),C.SPC),C.NAME,D.QTY         
				) A GROUP BY A.PRD_NO,A.PRD_NAME,A.SPC");

            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }
        
         public DataTable GetNoWrapList()
        {
            string sql = string.Format(@"SELECT  SPC,QTY FROM XY_MRPQTY WHERE SPC NOT IN (
                SELECT D.SPC FROM  XY_MRPQTY D LEFT JOIN MF_BOM A  ON A.SPC = D.SPC 
                LEFT JOIN TF_BOM B ON A.BOM_NO = B.BOM_NO
                LEFT JOIN PRDT C ON B.PRD_NO = C.PRD_NO 
                WHERE A.PRD_KND = 2 AND C.IDX1 = 9 AND C.NAME NOT LIKE '%密实袋%'AND C.NAME NOT LIKE '%开口袋%'
                AND C.NAME NOT LIKE '%型号标%'AND C.NAME NOT LIKE '%电脑码%'AND C.NAME NOT LIKE '%说明书%'
                AND C.NAME NOT LIKE '%标贴%'AND C.NAME NOT LIKE '%汽泡袋%'AND C.NAME NOT LIKE '%标%'
                AND C.NAME NOT LIKE '%吊牌%'AND C.NAME NOT LIKE '%防静电袋%'AND C.NAME NOT LIKE '%告示牌%'
                AND C.NAME NOT LIKE '%挂牌%'AND C.NAME NOT LIKE '%布袋%'AND C.NAME NOT LIKE '%塑料袋%'
                AND C.NAME NOT LIKE '%纸袋%'AND C.NAME NOT LIKE '%保护膜%'AND C.NAME NOT LIKE '%封箱胶带%'  AND C.NAME NOT LIKE '%条码贴%'
				GROUP BY D.SPC) ");

            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public bool ImportExcel(string path) {

            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            int tag = 0;
            if (table.Rows.Count > 0)
            {
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    tag +=InsertWrapList(table.Rows[i][0].ToString(), table.Rows[i][1].ToString());
                }
            }
            if (tag > 0)
            {
                return true;
            }
            return false;
        }


        public int DeletePackingMaterials()
        {
            string query = "DELETE FROM XY_PACKINGMATERIALQTY;";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int DeleteMrpList()
        {
            string query = "DELETE FROM XY_MRPQTY;";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
    }
}
