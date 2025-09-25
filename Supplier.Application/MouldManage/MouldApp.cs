using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

using static System.Net.Mime.MediaTypeNames;

namespace Supplier.Application.MouldManage
{
    public class MouldApp
    {
        #region 模具资料建档
        public DataTable MouldDetails(string startDate, string endDate, bool whetherCheck)
        { 
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 20),
                new SqlParameter("@endDate", SqlDbType.VarChar, 20)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            var result = whetherCheck ? Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MouldDetail130126", array).Tables[0] : Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MouldDetail140407", array).Tables[0];
            return result;
        }

        public int Delete(string mouldId)
        {
            string value = "UPDATE PRDT SET OLD_CODE=NULL WHERE OLD_CODE IN (SELECT MOULDID FROM XY_MOULD130125 WHERE MOULDID='" + mouldId + "' AND ISNULL(ADVSUM,0)=0 AND ISNULL(PAYSUM,0)=0)";
            string value2 = "DELETE XY_MOULD130125 WHERE MOULDID='" + mouldId + "' AND ISNULL(ADVSUM,0)=0 AND ISNULL(PAYSUM,0)=0";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        public string LastValue(string mouldId, string startDate, string endDate, int tag)
        {
            DataView dataView = new DataView(this.MouldDetails(startDate, endDate, false));
            dataView.RowFilter = "MOULDID='" + mouldId + "'";
            string result = string.Empty;
            switch (tag)
            {
                case 0:
                    if (!object.Equals(dataView[0][27], DBNull.Value))
                    {
                        result = dataView[0][27].ToString();
                    }
                    break;
                case 1:
                    if (!object.Equals(dataView[0][28], DBNull.Value))
                    {
                        result = dataView[0][28].ToString();
                    }
                    break;
                case 2:
                    if (!object.Equals(dataView[0][29], DBNull.Value))
                    {
                        result = dataView[0][29].ToString();
                    }
                    break;
            }
            return result;
        }

        public int UpdateData(string advancePayDate, decimal? advancePay, decimal? balance, string payDate, decimal? paySum, string invoice, decimal? collectionPay, decimal? invoicePay, string isRetAlFee, string remark, string id)
        {
            string query = string.Concat(new object[]
            {
                "UPDATE XY_MOULD130125 SET ADVPAY='",
                string.IsNullOrEmpty(advancePayDate)?null:advancePayDate,
                "',ADVSUM=",
                advancePay??0,
                ",BALANCE=",
                balance??0,
                ",PAYDATE='",
                string.IsNullOrEmpty(payDate)?null:payDate,
                "',PAYSUM=",
                paySum??0,
                ",INVOICE='",
                invoice,
                "',COLLFEE=",
                collectionPay??0,
                ",ISRETURNALREADYFEE='",
                isRetAlFee,
                "',PAYREMARK='",
                remark,
                "',INVOICESUM=",
                invoicePay??0,
                " WHERE MOULDID='",
                id,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }


        public int UpdateMould(string CONTRACTNO, string MOULDCS, string ADDRESS, string CUSTOMER, string MOULDTYPE, string PRD_NO, string NAME, string ENG,
            string NUM, string COST, string ANTRUM, string STARTDATE, string CYCLE, string FINISHDATE,
               string SUPDATE, string REVIEWDATE, string SAMPLEDATE, string SAMPLEOK, string MOULDOK, string MOULDSIZE, string LIFETIMESUM, string ADDUPNUM, string LASTDATE, string REMARK, string ISVALID,
               string ISRETURNFEE, string ADVBUYERPAY, double EXCHANGERATE, string IMG,string DWG, string AFFANNEX, string CONTRACTANNEX, string PAYTYPE, string MOULDID)
        {
            string query = string.Concat(new object[]
            {
                    "UPDATE XY_MOULD130125 SET CONTRACTNO='",
                    CONTRACTNO,
                    "', MOULDCS='",
                    MOULDCS,
                    "',ADDRESS='",
                    ADDRESS,
                    "',CUSTOMER='",
                    CUSTOMER,
                    "',PRDNO='",
                    PRD_NO,
                    "',MOULDNAME='",
                    NAME,
                    "',ENG='",
                    ENG,
                    "',MOULDTYPE='",
                    MOULDTYPE,
                    "',NUM=",
                    string.IsNullOrEmpty(NUM)?"0":NUM,
                    ",COST=",
                     string.IsNullOrEmpty(COST)?"0":COST,
                    ",ANTRUM='",
                    ANTRUM,
                    "',STARTDATE='",
                    STARTDATE,
                    "',CYCLE=",
                     string.IsNullOrEmpty(CYCLE)?"0":CYCLE,
                    ",FINISHDATE='",
                    FINISHDATE,
                    "',SUPDATE='",
                    SUPDATE,
                    "',REVIEWDATE='",
                    REVIEWDATE,
                    "', SAMPLEDATE='",
                    SAMPLEDATE,
                    "',SAMPLEOK='",
                    SAMPLEOK,
                    "',MOULDOK='",
                    MOULDOK,
                    "',MOULDSIZE='",
                    MOULDSIZE,
                    "',LIFETIMESUM=",
                    string.IsNullOrEmpty(LIFETIMESUM)?"0":LIFETIMESUM,
                   // ",ADDUPNUM=",
                   // ADDUPNUM,
                    ",LASTDATE='",
                    LASTDATE,
                    "',REMARK='",
                    REMARK,
                    "',ISVALID='",
                    ISVALID,
                    "',ISRETURNFEE='",
                    ISRETURNFEE,
                    "',ADVBUYERPAY=",
                    string.IsNullOrEmpty(ADVBUYERPAY)?"0":ADVBUYERPAY,
                    ",EXCHANGERATE=",
                    EXCHANGERATE,
                    ",IMG='",
                    IMG,
                    "',DWG='",
                    DWG,
                    "',AFFANNEX='",
                    AFFANNEX,
                    "',CONTRACTANNEX='",
                    CONTRACTANNEX,
                    "',PAYTYPE='",
                    PAYTYPE,
                    "' WHERE MOULDID='",
                    MOULDID,
                    "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateData(string mouldid, string address, string changeUser, string changeRecord)
        {
            string value = string.Concat(new string[]
            {
                "INSERT INTO XY_MOULDADDCHANGE130305(MOULDID,ADDRESS,CHANGEUSER) VALUES('",
                mouldid,
                "','",
                address,
                "','",
                changeUser,
                "')"
            });
            string value2 = string.Concat(new string[]
            {
                "UPDATE XY_MOULD130125 SET CONTRACTISCONFIRM='N',CONFIRMUSER='',CONFIRMDATE=NULL,CHANGERECORD='",
                changeRecord,
                "' WHERE MOULDID='",
                mouldid,
                "'"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        public int UpdateData(string confirmUser, string date, string id)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE XY_MOULD130125 SET CONTRACTISCONFIRM='Y',CONFIRMUSER='",
                confirmUser,
                "',CONFIRMDATE='",
                date,
                "' WHERE MOULDID='",
                id,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

       
        public object OldMouldAdd(string id)
        {
            string query = "SELECT ADDRESS FROM XY_MOULD130125 WHERE MOULDID='" + id + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public bool WhetherChangeAdd(string id, string address)
        {
            bool result;
            if (!object.Equals(this.OldMouldAdd(id), DBNull.Value))
            {
                if (!this.OldMouldAdd(id).ToString().Equals(address))
                {
                    result = true;
                    return result;
                }
            }
            result = false;
            return result;
        }

        public bool FirstUpdate(string id)
        {
            string query = "SELECT CHANGEID FROM XY_MOULDADDCHANGE130305 WHERE MOULDID='" + id + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null);
        }

        public object NewMouldAdd(string id)
        {
            string query = "SELECT CHANGERECORD FROM XY_MOULD130125 WHERE MOULDID='" + id + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        // CLibrary.Mould.MouldMan
        public int UpdateData(string contractNo, string mouldCS, string address, string customer, string mouldType, int sum, decimal cost, string antrum, string startDate, int cycle, string finishDate, string supDate, string reviewDate, string samDate, string samAffDate, string mouldAffDate, string size, int lifetime, string remark, string state, string retFee, decimal buySum, decimal exchange, string mouldImg, string book, string contractAnnex, string payType, decimal restSum, string id)
        {
            string query = string.Concat(new object[]
            {
                "UPDATE XY_MOULD130125 SET CONTRACTNO='",
                contractNo,
                "', MOULDCS='",
                mouldCS,
                "',ADDRESS='",
                address,
                "',CUSTOMER='",
                customer,
                "',MOULDTYPE='",
                mouldType,
                "',NUM=",
                sum,
                ",COST=",
                cost,
                ",ANTRUM='",
                antrum,
                "',STARTDATE='",
                startDate,
                "',CYCLE=",
                cycle,
                ",FINISHDATE='",
                finishDate,
                "',SUPDATE='",
                supDate,
                "',REVIEWDATE='",
                reviewDate,
                "', SAMPLEDATE='",
                samDate,
                "',SAMPLEOK='",
                samAffDate,
                "',MOULDOK='",
                mouldAffDate,
                "',MOULDSIZE='",
                size,
                "',LIFETIMESUM=",
                lifetime,
                ",REMARK='",
                remark,
                "',ISVALID='",
                state,
                "',ISRETURNFEE='",
                retFee,
                "',ADVBUYERPAY=",
                buySum,
                ",EXCHANGERATE=",
                exchange,
                ",IMG='",
                mouldImg,
                "',AFFANNEX='",
                book,
                "',CONTRACTANNEX='",
                contractAnnex,
                "',PAYTYPE='",
                payType,
                "',BALANCE=",
                restSum,
                " WHERE MOULDID='",
                id,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        #endregion

        public object SupplierSim(string csId)
        {
            string query = "SELECT SNM FROM CUST WHERE CUS_NO='" + csId + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }
    }
}
