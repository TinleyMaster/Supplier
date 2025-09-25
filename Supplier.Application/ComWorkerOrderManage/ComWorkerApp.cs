using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Application.ComWorkerOrderManage
{
   public class ComWorkerApp
    {
        #region 订单查询

        public DataTable GetComWorkerOrderList(string CUS_NO)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@CUS_NO", SqlDbType.VarChar, 10),
            };
            array[0].Value = CUS_NO;
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_CommissionWorkerOrder", array);
            return dataSet.Tables[0];
        }

        #endregion
        
        #region 收料确认

        public DataTable GetGoodsReceiptList(string CUS_NO)
        {
            SqlParameter[] array = new SqlParameter[]
           {
                new SqlParameter("@CUS_NO", SqlDbType.VarChar, 10),
           };
            array[0].Value = CUS_NO;
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_GetGoodsReceiptData190226",array);
            return dataSet.Tables[0];
        }

        public int UpdateGoodsReceipt(string ML_NO,string ITM)
        {
            var query = string.Concat(new object[] {
                "UPDATE TF_ML_Z SET CUS_NO_ML='Y',MF_MO_REM='",
                DateTime.Now.ToString(),
                "' WHERE MLID='M4' AND ML_NO='",
                ML_NO,
                "' AND ITM='",
                ITM,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        #endregion

        #region 退料申请
        /// <summary>
        /// 获取退料申请列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetReturnGoodsApplyList(string CUS_NO)
        {
            SqlParameter[] array = new SqlParameter[]
           {
                new SqlParameter("@CUS_NO", SqlDbType.VarChar, 10),
           };
            array[0].Value = CUS_NO;
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_GetReturnGoodsApplyData0226",array);
            return dataSet.Tables[0];
        }
        /// <summary>
        /// 添加退料申请
        /// </summary>
        /// <param name="CS_SH_DD">退货日期</param>
        /// <param name="CS_SH_NO">退货单号</param>
        /// <param name="TW_NO">来源单号</param>
        /// <param name="PRE_ITM">项次</param>
        /// <param name="QTY_KT">退货数量</param>
        /// <param name="CUS_NO">供应商编号</param>
        /// <returns></returns>
        public int InsertReturnGoodsApply(string CS_SH_DD,string CS_SH_NO,string TW_NO, string PRE_ITM, string QTY_KT, string CUS_NO)
        {
            var query = string.Concat(new object[] {
                "INSERT INTO XY_SENDGOODSMAN130604(CS_SH_DD,CS_SH_NO,OS_NO,OS_NO1,CUS_NO,EST_ITM,EST_ITM1,QTY_REDAY,QTY_REDAY1,QTY_ID,OUTSTRIP_QTY,TEST_ID,PROMPT_SIGN,PRINT_SIGN) VALUES ('",
                CS_SH_DD,
                "','",
                CS_SH_NO,
                "','",
                TW_NO,
                "','",
                TW_NO,
                "','",
                CUS_NO,
                "',",
                PRE_ITM,
                ",",
                PRE_ITM,
                ",",
                QTY_KT,
                ",",
                QTY_KT,
                ",0,1,'Y','N','N');"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable WhetherExistNo(string supplierId, string sendGoodsDate)
        {
            string query = string.Concat(new string[]
            {
              "SELECT TOP 1 CS_SH_NO,PRINT_SIGN FROM XY_SENDGOODSMAN130604 WHERE CUS_NO='",
              supplierId,
              "' AND CS_SH_DD='",
              sendGoodsDate,
              "' AND CS_SH_NO IS NOT NULL AND QTY_ID=0 ORDER BY CS_SH_NO DESC"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        /// <summary>
        /// 统计送货单号数量
        /// </summary>
        /// <param name="sendGoodsNo"></param>
        /// <returns></returns>
        public int WhetherUpperOrEqualZero(string sendGoodsNo)
        {
            string query = "SELECT COUNT(*) FROM XY_SENDGOODSMAN130604 WHERE CS_SH_NO='" + sendGoodsNo + "'";
            return Convert.ToInt32(Supplier.Data.Extensions.DbHelper.ExecuteScalar(query));
        }

        public string GetSD(string supplier, DataTable table)
        {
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

        #endregion

        #region 单据打印

        public DataTable PrintTableHeader(string startDate, string endDate, string state)
        {
            try
            {
                SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10),
                new SqlParameter("@state", SqlDbType.VarChar, 1)
            };
                array[0].Value = startDate.Trim();
                array[1].Value = endDate.Trim();
                array[2].Value = state;
                return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PrintReturnGoodsHeader190301", array).Tables[0];
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取打印数据
        /// </summary>
        /// <param name="sendGoodsList"></param>
        /// <returns></returns>
        public DataTable GetPrintTable(string sendGoodsList)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@sendGoodsList", SqlDbType.VarChar, 300)
            };
            array[0].Value = sendGoodsList;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PrintReturnGoodsDetail190308", array).Tables[0];
        }

        /// <summary>
        /// 修改打印标记
        /// </summary>
        /// <param name="supplier"></param>
        /// <param name="sendGoodsNo"></param>
        /// <returns></returns>
        public int PrintSign(string supplier, string sendGoodsNo)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE XY_SENDGOODSMAN130604 SET PRINT_SIGN='Y' WHERE QTY_ID='0' AND CUS_NO='",
               supplier,
               "' AND CS_SH_NO='",
               sendGoodsNo,
               "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion
    }

}
