using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZFine.Application.SystemManage;

namespace Supplier.Application.PurchaseManage
{
   public class QualityExammineApp
    {
        #region 送检派单
        public DataSet QualityCheckDetails(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckAssign130701", array);
        }

        public DataSet QualityCheckAlreadyAssignDetails(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@startDate", SqlDbType.VarChar, 10),
               new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckAlreadyAssign130701", array);
        }


        public int QCAssign(string qcMan, string no, string time)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE TF_TY_Z SET CHK_MAN='",
               qcMan,
               "',START_TIME='",
               time,
               "' WHERE TY_NO='",
               no,
               "' AND CHE_ID<>'4'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int QCAssign(string itm, string tiNo, decimal quantity, float viceQua, string osNo)
        {
            string value = "UPDATE TF_TI_Z SET CHK_ID='2' WHERE TI_NO='" + tiNo + "' AND ITM=" + itm;
            string value2 = string.Concat(new object[]
            {
               "UPDATE TF_POS SET QTY_YS=ISNULL(QTY_YS,0)+",
               quantity,
               " WHERE OS_NO='",
               osNo,
               "' AND EST_ITM=",
               this.GetRemAndEstItm(tiNo, itm).Rows[0][1]
            });
            string value3 = string.Concat(new object[]
            {
                 "UPDATE TF_TI SET QTY_RTN=ISNULL(QTY_RTN,0)+",
                 quantity,
                 ",QTY1=",
                 viceQua,
                 " WHERE TI_NO='",
                 tiNo,
                 "' AND ITM=",
                 itm
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }
        /// <summary>
        /// 是否存在erp中
        /// </summary>
        /// <param name="tiNo"></param>
        /// <param name="itm"></param>
        /// <returns></returns>
        public bool WhetherEnrollERP1(string tiNo, string itm)
        {
            string query = "SELECT ITM FROM TF_TI_Z WHERE CHK_ID IS NULL AND TI_NO='" + tiNo + "' AND ITM=" + itm;
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public bool WhetherEnrollERP2(string tiNo, string itm)
        {
            string query = string.Concat(new string[]
            {
                "SELECT ITM FROM TF_TI WHERE TI_NO='",
                tiNo,
                "' AND ITM=",
                itm,
                " AND QTY>ISNULL(QTY_RTN,0)"
            });
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, null) && !object.Equals(objA, DBNull.Value);
        }

        public object WhetherExistItm(string tyNo)
        {
            string query = "SELECT TOP 1 ITM FROM TF_TY WHERE TY_NO='" + tyNo + "' ORDER BY ITM DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public object GetTyNo(string checkType)
        {
            string query = "SELECT TOP 1 TY_NO FROM MF_TY WHERE TY_ID='"+ checkType + "' AND TY_DD>='"+ DateTime.Now.Year +"-01-01' ORDER BY RIGHT(TY_NO,8) DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public int QCAssignTableHead(string checkType, string tyNo, string tydate, string supplierId, string storeNo, string assignTime, string osNo)
        {
            string text = string.Empty;
            string text2 = string.Empty;
            if (GetRemAndCusOsNo(osNo) == null)
            {
                text = "";
                text2 = "无";
            }
            else
            {
                if (object.Equals(GetRemAndCusOsNo(osNo).Rows[0][0], DBNull.Value))
                {
                    text = "";
                }
                else
                {
                    text = GetRemAndCusOsNo(osNo).Rows[0][0].ToString();
                }
                if (object.Equals(GetRemAndCusOsNo(osNo).Rows[0][1], DBNull.Value))
                {
                    text2 = "无";
                }
                else
                {
                    text2 = GetRemAndCusOsNo(osNo).Rows[0][1].ToString();
                }
            }
            string query = string.Concat(new string[]
            {
                 "INSERT INTO MF_TY(TY_ID,TY_NO,TY_DD,SAL_NO,CUS_NO,TI_NO,REM,USR,CHK_MAN,PRT_SW,CLS_DATE,BIL_TYPE,DEP,CUS_OS_NO,MOB_ID,SYS_DATE,PRT_USR,CNTT_NO,CHK_KND) VALUES('",
                 checkType,
                 "','",
                 tyNo,
                 "','",
                 tydate,
                 "','PMC03','",
                 supplierId,
                 "','",
                 storeNo,
                 "','",
                 text2,
                 "','PMC03','PMC03','N','",
                 assignTime,
                 "','','012','",
                 text,
                 "','','",
                 assignTime,
                 "','PMC03','','1')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        private DataTable GetRemAndCusOsNo(string osNo)
        {
            string query = "SELECT CUS_OS_NO,REM FROM (SELECT OS_NO,CUS_OS_NO,REM FROM MF_POS UNION ALL SELECT TW_NO,CUS_OS_NO,REM FROM MF_TW) A WHERE A.OS_NO='" + osNo + "'";
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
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
        
        public int QCAssignTableBody(string checkType, string tyNo, int newItm, string prdNo, string prdName, string storeNo, string number, string bilNo, string tiNo, string deputyNumber, string storeDate, string itm, string osNo, string checkMan, string assignTime)
        {
            string text = string.Empty;
            if (GetRemAndCusOsNo(osNo) == null)
            {
                text = "";
            }
            else if (object.Equals(GetRemAndCusOsNo(osNo).Rows[0][0], DBNull.Value))
            {
                text = "";
            }
            else
            {
                text = GetRemAndCusOsNo(osNo).Rows[0][0].ToString();
            }
            ArrayList arrayList = new ArrayList();
            string value = string.Concat(new object[]
            {
                "INSERT INTO TF_TY(TY_ID,TY_NO,ITM,PRD_NO,PRD_NAME,PRD_MARK,WH,UNIT,QTY_CHK,QTY_OK,REM,BIL_NO,TI_NO,BAT_NO,SPC_NO,PRC_ID,EST_ITM,PRE_ITM,QC_UP,QTY1_CHK,QTY1_OK,FREE_ID,VALID_DD,SL_NO,TI_ITM,SH_NO_CUS,CAS_NO,GF_NO,CUS_OS_NO,RK_DD,DEP_RK,CNTT_NO,AMT_DIS_CNT) VALUES('",
                checkType,
                "','",
                tyNo,
                "',",
                newItm,
                ",'",
                prdNo,
                "','",
                prdName,
                "','','",
                storeNo,
                "','1',",
                number,
                ",",
                number,
                ",'",
                GetRemAndEstItm(tiNo, itm).Rows[0][0].ToString().Replace("'", "’"),
                "','",
                bilNo,
                "','",
                tiNo,
                "','','','',",
                GetRemAndEstItm(tiNo, itm).Rows[0][1].ToString(),
                ",",
                newItm,
                ",0,",
                deputyNumber??"0",
                ",",
                deputyNumber??"0",
                ",'','1899-12-30','',",
                GetRemAndEstItm(tiNo, itm).Rows[0][2].ToString(),
                ",'','','','",
                text,
                "','",
                storeDate,
                "','','',0)"
            });
            string value2 = string.Concat(new object[]
            {
                "INSERT INTO TF_TY_Z(TY_ID,TY_NO,ITM,DEFER,PURPOSE,SQTY_PS,IQC_WHNO,CHK_MAN,START_TIME,CHE_ID,PRT_ID) VALUES('",
                checkType,
                "','",
                tyNo,
                "',",
                newItm,
                ",'1','",
                GetPurpose(osNo, itm, tiNo),
                "',",
                GetSqtyps(osNo, itm, tiNo),
                ",'",
                GetWh(prdNo),
                "','",
                checkMan,
                "','",
                assignTime,
                "','2','N')"
            });
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        private double GetSqtyps(string osNo, string itm, string tiNo)
        {
            string query = string.Concat(new object[]
            {
               "SELECT QTY-ISNULL(QTY_PS,0) FROM TF_POS WHERE OS_NO='",
               osNo,
               "' AND EST_ITM=",
               GetRemAndEstItm(tiNo, itm).Rows[0][1]
            });
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            double result;
            if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
            {
                result = 0.0;
            }
            else
            {
                result = double.Parse(obj.ToString());
            }
            return result;
        }

        private object GetWh(string prdNo)
        {
            string query = "SELECT WH FROM AAACHE_IQC WHERE PRD_NO='" + prdNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        private object GetPurpose(string osNo, string itm, string tiNo)
        {
            string query = string.Concat(new object[]
            {
               "SELECT PURPOSE FROM TF_POS_Z WHERE OS_NO='",
               osNo,
               "' AND ITM=(SELECT ITM FROM TF_POS WHERE OS_NO='",
               osNo,
               "' AND EST_ITM=",
               GetRemAndEstItm(tiNo, itm).Rows[0][1],
               ")"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        private DataTable GetRemAndEstItm(string tiNo, string itm)
        {
            string query = "SELECT REM,EST_ITM,PRE_ITM FROM TF_TI WHERE TI_NO='" + tiNo + "' AND ITM=" + itm;
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        /// <summary>
        /// 获取检验员列表
        /// </summary>
        /// <returns></returns>
        public DataTable QualityMen()
        {
            string sql = "SELECT A.F_Account AS CUS_NO ,A.F_RealName AS CNAME FROM Supplier.dbo.Sys_User A LEFT JOIN Supplier.dbo.Sys_Role B ON A.F_RoleId=B.F_Id WHERE A.F_Account LIKE 'ZG%' AND B.F_FullName LIKE '%质检%'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
        }

        public int CloseCase(string tiNo)
        {
            int result;
            if (this.WhetherCloseCase(tiNo))
            {
                string query = "UPDATE MF_TI SET CLOSE_ID='T' WHERE TI_NO='" + tiNo + "'";
                result = Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
            }
            else
            {
                result = 0;
            }
            return result;
        }

        private bool WhetherCloseCase(string tiNo)
        {
            string query = "SELECT TOP 1 ITM FROM TF_TI WHERE TI_NO='" + tiNo + "' AND QTY<>ISNULL(QTY_RTN,0)";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return object.Equals(objA, null) || object.Equals(objA, DBNull.Value);
        }

        /// <summary>
        /// 派单统计
        /// </summary>
        /// <returns></returns>
        public DataSet QualityStatistics()
        {
            SqlParameter[] array = new SqlParameter[]
            {
              new SqlParameter("@today", SqlDbType.VarChar, 10),
              new SqlParameter("@tomorrow", SqlDbType.VarChar, 10)
            };
            array[0].Value = DateTime.Now.ToShortDateString();
            array[1].Value = DateTime.Today.AddDays(1).ToShortDateString();
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityTestStat130626", array);
        }
        #endregion
        #region 检验处理

        public object GetChkMan(string TY_NO)
        {
            string query = "SELECT CHK_MAN FROM TF_TY_Z WHERE TY_NO = '" + TY_NO + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public DataTable CheckedReportDetails(string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@checkNo", SqlDbType.VarChar, 10)
            };
            array[0].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckDetails130705", array).Tables[0];
        }

        public int DeleteLabel(string checkNo)
        {
            string query = "DELETE XY_LABELPRINT131129 WHERE TY_NO = '" + checkNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable QualityTestDetails(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@startDate", SqlDbType.VarChar, 10),
               new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate.Trim();
            array[1].Value = endDate.Trim();
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityTest130626", array).Tables[0];
        }

        public void DeleteHistoryData(string checkNo)
        {
            string commandText = "SELECT ID FROM XY_CHECKREPORTS130703 WHERE CHK_NO='" + checkNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(commandText);
            if (object.Equals(objA, null) || object.Equals(objA, DBNull.Value))
            {
                string commandText2 = "DELETE FROM XY_PARTCHKREPORT130712 WHERE CHK_NO='" + checkNo + "'";
                Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(commandText2);
            }
        }

        public int SaveAccessoryReport(string checkNo, string type, string size, string matQua, string app, string pack, string disQuaDes, string wheAcc, string disposeWays, string finWheAcc, string qcDate, string chkDate, string manDate)
        {
            string query = string.Empty;
            if (!this.JudgeInsertOrUpdate(checkNo))
            {
                query = string.Concat(new string[]
                {
            "INSERT INTO XY_CHECKREPORTS130703(CHK_NO,ACC_TYPE,SIZE,MAT_QUA,APP,PACK,DISQUA_DES,WHE_ACC,DIS_WAY,FIN_WHEACC,QC_DATE,CHK_DATE,MAN_DATE) VALUES('",
            checkNo,
            "','",
            type,
            "','",
            size,
            "','",
            matQua,
            "','",
            app,
            "','",
            pack,
            "','",
            disQuaDes,
            "','",
            wheAcc,
            "','",
            disposeWays,
            "','",
            finWheAcc,
            "','",
            qcDate,
            "','",
            chkDate,
            "','",
            manDate,
            "')"
                });
            }
            else
            {
                query = string.Concat(new string[]
                {
            "UPDATE XY_CHECKREPORTS130703 SET ACC_TYPE='",
            type,
            "',SIZE='",
            size,
            "',MAT_QUA='",
            matQua,
            "',APP='",
            app,
            "',PACK='",
            pack,
            "',DISQUA_DES='",
            disQuaDes,
            "',WHE_ACC='",
            wheAcc,
            "',DIS_WAY='",
            disposeWays,
            "',FIN_WHEACC='",
            finWheAcc,
            "',QC_DATE='",
            qcDate,
            "',CHK_DATE='",
            chkDate,
            "',MAN_DATE='",
            manDate,
            "' WHERE CHK_NO='",
            checkNo,
            "'"
                });
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        
        public int SaveElectricalReport(string checkNo, string eleAut, string modMatSpe, string lamWiretra, string wireLen, string coreOfCab, string lamWei, string lamshrThi, string micplaThi, string vol, string pow,string LAMP_BEAD, string ligonTes, string linparDegoftig, string acc, string sur, string packWhePro, string disQuaDes, string wheAcc, string disposeWay, string finWheAcc, string qcDate, string chkDate, string manDate)
        {
            string query = string.Empty;
            if (!this.JudgeInsertOrUpdate(checkNo))
            {
                query = string.Concat(new string[]
                {
                    "INSERT INTO XY_CHECKREPORTS130703(CHK_NO,ELE_AUT,MOD_MAT_SPE,LAM_WIRE_TRA,WIRE_LEN,COREOFCAB,LAM_WEI,LAMSHR_THI,MICPLA_THI,VOL,POW,LAMP_BEAD,LIGON_TES,LINPAR_DEGOFTIG,ACC,SUR,PACK_WHE_PRO,DISQUA_DES,WHE_ACC,DIS_WAY,FIN_WHEACC,QC_DATE,CHK_DATE,MAN_DATE) VALUES('",
                    checkNo,
                    "','",
                    eleAut,
                    "','",
                    modMatSpe,
                    "','",
                    lamWiretra,
                    "','",
                    wireLen,
                    "','",
                    coreOfCab,
                    "','",
                    lamWei,
                    "','",
                    lamshrThi,
                    "','",
                    micplaThi,
                    "',",
                    vol,
                    ",",
                    pow,
                    ",'",
                    string.IsNullOrEmpty(LAMP_BEAD)?"":LAMP_BEAD,
                    "','",
                    ligonTes,
                    "','",
                    linparDegoftig,
                    "','",
                    acc,
                    "','",
                    sur,
                    "','",
                    packWhePro,
                    "','",
                    disQuaDes,
                    "','",
                    wheAcc,
                    "','",
                    disposeWay,
                    "','",
                    finWheAcc,
                    "','",
                    qcDate,
                    "','",
                    chkDate,
                    "','",
                    manDate,
                    "')"
                });
            }
            else
            {
                query = string.Concat(new string[]
                {
                 "UPDATE XY_CHECKREPORTS130703 SET ELE_AUT='",
                 eleAut,
                 "',MOD_MAT_SPE='",
                 modMatSpe,
                 "',LAM_WIRE_TRA='",
                 lamWiretra,
                 "',WIRE_LEN='",
                 wireLen,
                 "',LAMSHR_THI='",
                 lamshrThi,
                 "',MICPLA_THI='",
                 micplaThi,
                 "',VOL=",
                 vol,
                 ",POW=",
                 pow,
                 ",LIGON_TES='",
                 ligonTes,
                 "',LINPAR_DEGOFTIG='",
                 linparDegoftig,
                 "',ACC='",
                 acc,
                 "',SUR='",
                 sur,
                 "',PACK_WHE_PRO='",
                 packWhePro,
                 "',DISQUA_DES='",
                 disQuaDes,
                 "',WHE_ACC='",
                 wheAcc,
                 "',DIS_WAY='",
                 disposeWay,
                 "', FIN_WHEACC='",
                 finWheAcc,
                 "',QC_DATE='",
                 qcDate,
                 "',CHK_DATE='",
                 chkDate,
                 "',MAN_DATE='",
                 manDate,
                 "' WHERE CHK_NO='",
                 checkNo,
                 "'"
                });
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
         
        public int SavePartReport(string checkNo, string appSur, string appsurDes, string assRes, string disquaDes, string wheAcc, string disposeWay, string finWheAcc, string qcDate, string chkDate, string manDate, string unit)
        {
            string query = string.Empty;
            if (!this.JudgeInsertOrUpdate(checkNo))
            {
                query = string.Concat(new string[]
                {
                    "INSERT INTO XY_CHECKREPORTS130703(CHK_NO,APP_SUR,APPSUR_DES,ASS_RES,DISQUA_DES,WHE_ACC,DIS_WAY, FIN_WHEACC,QC_DATE,CHK_DATE,MAN_DATE,UNIT) VALUES('",
                    checkNo,
                    "','",
                    appSur,
                    "','",
                    appsurDes,
                    "','",
                    assRes,
                    "','",
                    disquaDes,
                    "','",
                    wheAcc,
                    "','",
                    disposeWay,
                    "','",
                    finWheAcc,
                    "','",
                    qcDate,
                    "','",
                    chkDate,
                    "','",
                    manDate,
                    "','",
                    unit,
                    "')"
                });
            }
            else
            {
                query = string.Concat(new string[]
                {
                    "UPDATE XY_CHECKREPORTS130703 SET APP_SUR='",
                    appSur,
                    "',APPSUR_DES='",
                    appsurDes,
                    "',ASS_RES='",
                    assRes,
                    "',DISQUA_DES='",
                    disquaDes,
                    "',WHE_ACC='",
                    wheAcc,
                    "',DIS_WAY='",
                    disposeWay,
                    "', FIN_WHEACC='",
                    finWheAcc,
                    "',QC_DATE='",
                    qcDate,
                    "',CHK_DATE='",
                    chkDate,
                    "',MAN_DATE='",
                    manDate,
                    "',UNIT='",
                    unit,
                    "' WHERE CHK_NO='",
                    checkNo,
                    "'"
                });
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        
        public int SaveSurfaceReport(string checkNo, string surQua, string bloproSalfogtes, string theendTes, string packPro, string disquaDes, string wheAcc, string disposeWay, string finWheacc, string qcDate, string chkDate, string manDate)
        {
            string query = string.Empty;
            if (!this.JudgeInsertOrUpdate(checkNo))
            {
                query = string.Concat(new string[]
                {
                    "INSERT INTO XY_CHECKREPORTS130703(CHK_NO,SUR_QUA,BLOPRO_SALFOGTES,THEEND_TES,PACK_PRO,DISQUA_DES,WHE_ACC,DIS_WAY,FIN_WHEACC,QC_DATE,CHK_DATE,MAN_DATE) VALUES('",
                    checkNo,
                    "','",
                    surQua,
                    "','",
                    bloproSalfogtes,
                    "','",
                    theendTes,
                    "','",
                    packPro,
                    "','",
                    disquaDes,
                    "','",
                    wheAcc,
                    "','",
                    disposeWay,
                    "','",
                    finWheacc,
                    "','",
                    qcDate,
                    "','",
                    chkDate,
                    "','",
                    manDate,
                    "')"
                });
            }
            else
            {
                query = string.Concat(new string[]
                {
                    "UPDATE XY_CHECKREPORTS130703 SET SUR_QUA='",
                    surQua,
                    "',BLOPRO_SALFOGTES='",
                    bloproSalfogtes,
                    "',THEEND_TES='",
                    theendTes,
                    "',PACK_PRO='",
                    packPro,
                    "',DISQUA_DES='",
                    disquaDes,
                    "',WHE_ACC='",
                    wheAcc,
                    "',DIS_WAY='",
                    disposeWay,
                    "',FIN_WHEACC='",
                    finWheacc,
                    "',QC_DATE='",
                    qcDate,
                    "',CHK_DATE='",
                    chkDate,
                    "',MAN_DATE='",
                    manDate,
                    "' WHERE CHK_NO='",
                    checkNo,
                    "'"
                });
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        
        public int UpdateReportTabBody(string type, string checkState, string checkNo)
        {
            string value = string.Concat(new string[]
            {
                "UPDATE TF_TY_Z SET CHK_KND='",
                type,
                "',CHE_ID='",
                checkState,
                "' WHERE TY_NO='",
                checkNo,
                "'"
            });
            string value2 = "UPDATE TF_TY SET PRC_ID='1',SPC_NO='D' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)<>0";
            string value3 = "UPDATE TF_TY SET PRC_ID='',SPC_NO='' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)=0";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        private bool JudgeInsertOrUpdate(string checkNo)
        {
            string query = "SELECT CHK_NO FROM XY_CHECKREPORTS130703 WHERE CHK_NO='" + checkNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, DBNull.Value) && !object.Equals(objA, null);
        }

        public string GetSupplier(string checkNo)
        {
            string query = "SELECT NAME FROM CUST WHERE CUS_NO=(SELECT CUS_NO FROM MF_TY WHERE TY_NO='" + checkNo + "')";
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            string result;
            if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
            {
                result = string.Empty;
            }
            else
            {
                result = obj.ToString();
            }
            return result;
        }

        public DataTable GetAccessoryTypeList(string checkNo)
        {
            string query = "SELECT A.PRD_NO,A.PRD_NAME,B.SPC,A.QTY_CHK,ISNULL(A.QTY_OK,0) AS QTY_OK,ISNULL(A.QTY_QC,0) AS QTY_QC,ISNULL(A.QTY_LOST,0) AS QTY_LOST,A.BIL_NO,A.TY_NO,A.ITM,C.CHE_ID,E.CHK_AREA FROM (SELECT TY_NO,PRD_NO,PRD_NAME,QTY_CHK,QTY_OK,QTY_QC,QTY_LOST,TI_NO,BIL_NO,ITM,TI_ITM FROM TF_TY WHERE TY_ID='TY' OR TY_ID='TO') A LEFT JOIN (SELECT PRD_NO,SPC FROM PRDT) B ON A.PRD_NO=B.PRD_NO LEFT JOIN (SELECT TY_NO,ITM,CHE_ID FROM TF_TY_Z WHERE TY_ID='TY' OR TY_ID='TO') C ON A.TY_NO=C.TY_NO AND A.ITM=C.ITM LEFT JOIN (SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI' OR TI_ID='T7') D ON A.TI_NO=D.TI_NO AND A.TI_ITM=D.PRE_ITM LEFT JOIN (SELECT TI_NO,ITM,CHK_AREA FROM TF_TI_Z WHERE TI_ID='TI' OR TI_ID='T7') E ON D.TI_NO=E.TI_NO AND D.ITM=E.ITM WHERE A.TY_NO='"+checkNo+"' ORDER BY A.ITM";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable QualityCheckHeadMsg130708(string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                  new SqlParameter("@checkNo", SqlDbType.VarChar, 200)
            };
            array[0].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckHeadMsg130708", array).Tables[0];
        }

        public DataTable QualityCheckBodyMsg130703(string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                  new SqlParameter("@checkNo", SqlDbType.VarChar, 200)
            };
            array[0].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckBodyMsg130703", array).Tables[0];
        }

        public DataTable GetEleEquTypeList(string checkNo)
        {
            string query = "SELECT A.PRD_NO,A.PRD_NAME,B.SPC,A.QTY_CHK,ISNULL(A.QTY_OK,0) AS QTY_OK,ISNULL(A.QTY_QC,0) AS QTY_QC,ISNULL(A.QTY_LOST,0) AS QTY_LOST,A.BIL_NO,A.TY_NO,A.ITM,C.CHE_ID,E.CHK_AREA FROM (SELECT TY_NO,PRD_NO,PRD_NAME,QTY_CHK,QTY_OK,QTY_QC,QTY_LOST,TI_NO,BIL_NO,ITM,TI_ITM FROM TF_TY WHERE TY_ID='TY' OR TY_ID='TO') A LEFT JOIN (SELECT PRD_NO,SPC FROM PRDT) B ON A.PRD_NO=B.PRD_NO LEFT JOIN (SELECT TY_NO,ITM,CHE_ID FROM TF_TY_Z WHERE TY_ID='TY' OR TY_ID='TO') C ON A.TY_NO=C.TY_NO AND A.ITM=C.ITM LEFT JOIN (SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI' OR TI_ID='T7') D ON A.TI_NO=D.TI_NO AND A.TI_ITM=D.PRE_ITM LEFT JOIN (SELECT TI_NO,ITM,CHK_AREA FROM TF_TI_Z WHERE TI_ID='TI' OR TI_ID='T7') E ON D.TI_NO=E.TI_NO AND D.ITM=E.ITM WHERE A.TY_NO='"+checkNo+"' ORDER BY A.ITM";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetSufaceTreatmentList(string checkNo)
        {
            string query = "SELECT A.PRD_NO,A.PRD_NAME,B.SPC,A.QTY_CHK,ISNULL(A.QTY_OK,0) AS QTY_OK,ISNULL(A.QTY_QC,0) AS QTY_QC,ISNULL(A.QTY_LOST,0) AS QTY_LOST,A.BIL_NO,A.TY_NO,A.ITM,C.CHE_ID,E.CHK_AREA FROM (SELECT TY_NO,PRD_NO,PRD_NAME,QTY_CHK,QTY_OK,QTY_QC,QTY_LOST,TI_NO,BIL_NO,ITM,TI_ITM FROM TF_TY WHERE TY_ID='TY' OR TY_ID='TO') A LEFT JOIN (SELECT PRD_NO,SPC FROM PRDT) B ON A.PRD_NO=B.PRD_NO LEFT JOIN (SELECT TY_NO,ITM,CHE_ID FROM TF_TY_Z WHERE TY_ID='TY' OR TY_ID='TO') C ON A.TY_NO=C.TY_NO AND A.ITM=C.ITM LEFT JOIN (SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI' OR TI_ID='T7') D ON A.TI_NO=D.TI_NO AND A.TI_ITM=D.PRE_ITM LEFT JOIN (SELECT TI_NO,ITM,CHK_AREA FROM TF_TI_Z WHERE TI_ID='TI' OR TI_ID='T7') E ON D.TI_NO=E.TI_NO AND D.ITM=E.ITM WHERE A.TY_NO='" + checkNo + "' ORDER BY A.ITM";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetPartList(string checkNo)
        {
            string query = "SELECT A.PRD_NO,A.PRD_NAME,B.SPC,A.QTY_CHK,ISNULL(A.QTY_OK,0) AS QTY_OK,ISNULL(A.QTY_QC,0) AS QTY_QC,ISNULL(A.QTY_LOST,0) AS QTY_LOST,A.BIL_NO,A.TY_NO,A.ITM,C.CHE_ID,E.CHK_AREA FROM (SELECT TY_NO,PRD_NO,PRD_NAME,QTY_CHK,QTY_OK,QTY_QC,QTY_LOST,TI_NO,BIL_NO,ITM,TI_ITM FROM TF_TY WHERE TY_ID='TY' OR TY_ID='TO') A LEFT JOIN (SELECT PRD_NO,SPC FROM PRDT) B ON A.PRD_NO=B.PRD_NO LEFT JOIN (SELECT TY_NO,ITM,CHE_ID FROM TF_TY_Z WHERE TY_ID='TY' OR TY_ID='TO') C ON A.TY_NO=C.TY_NO AND A.ITM=C.ITM LEFT JOIN (SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI' OR TI_ID='T7') D ON A.TI_NO=D.TI_NO AND A.TI_ITM=D.PRE_ITM LEFT JOIN (SELECT TI_NO,ITM,CHK_AREA FROM TF_TI_Z WHERE TI_ID='TI' OR TI_ID='T7') E ON D.TI_NO=E.TI_NO AND D.ITM=E.ITM WHERE A.TY_NO='" + checkNo + "' ORDER BY A.ITM";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetPartList2(string checkNo)
        {
            string query = "SELECT * FROM XY_PARTCHKREPORT130712 WHERE CHK_NO='"+checkNo+"'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetSizeRange(string prdNo)
        {
            string query = "SELECT * FROM SIZERANGE140701 WHERE PRD_NO='" + prdNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public int InsertPartSizeRange(string checkNo, string CEN_VAL, string UPP_LIM, string LOW_LIM)
        {
            string sql = string.Concat(new String[] {
                "INSERT INTO XY_PARTCHKREPORT130712(CHK_NO,[CEN_VAL],[UPP_LIM], [LOW_LIM]) VALUES('",
                checkNo,"','",CEN_VAL==null?"":CEN_VAL,"','", UPP_LIM==null?"":UPP_LIM,"','",LOW_LIM==null?"":LOW_LIM,"')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int UpdatePartSizeRange(string checkNo, string CEN_VAL, string UPP_LIM, string LOW_LIM)
        {
            string sql = $"UPDATE XY_PARTCHKREPORT130712 SET [CEN_VAL]={(CEN_VAL == null ? "" : CEN_VAL)},[UPP_LIM]={(UPP_LIM == null ? "" : UPP_LIM)}, [LOW_LIM]={(LOW_LIM == null ? "" : LOW_LIM)} WHERE CHK_NO={checkNo}";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }
        
        public int UpdateQty(string QTY_OK, string QTY_QC, string TY_NO, string ITM)
        {
            string sql = "UPDATE TF_TY SET QTY_OK = " + QTY_OK + ", QTY_LOST = QTY_CHK - " + QTY_OK + ", QTY_QC = " + QTY_QC + " WHERE TY_NO = '" + TY_NO + "' AND ITM = " + ITM;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int CheckAgree(string checkNo, string chkDate, string managerDate)
        {
            string value = string.Concat(new string[]
            {
               "UPDATE XY_CHECKREPORTS130703 SET CHK_DATE='",
               chkDate,
               "',MAN_DATE='",
               managerDate,
               "',FIN_WHEACC=WHE_ACC WHERE CHK_NO='",
               checkNo,
               "'"
            });
            string value2 = "UPDATE TF_TY_Z SET CHE_ID='4' WHERE TY_NO='" + checkNo + "'";
            string value3 = "UPDATE TF_TY SET PRC_ID='1',SPC_NO='D',BAT_NO='" + chkDate + "' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)<>0";
            string value4 = "UPDATE TF_TY SET PRC_ID='',SPC_NO='',BAT_NO='" + chkDate + "' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)=0";
            //string value5 = "UPDATE TF_TY SET PRC_ID='',SPC_NO='',BAT_NO='" + chkDate + "' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)=0";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            arrayList.Add(value4);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        public string CheckState(string checkNo, string itm)
        {
            string query = "SELECT CHE_ID FROM TF_TY_Z WHERE TY_NO='" + checkNo + "' AND ITM=" + itm;
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            string result;
            if (!object.Equals(obj, DBNull.Value))
            {
                result = obj.ToString();
            }
            else
            {
                result = string.Empty;
            }
            return result;
        }
        
        public int WhetherPrint(string checkNo)
        {
            string query = "UPDATE XY_CHECKREPORTS130703 SET PRINT_TAG='Y' WHERE CHK_NO='" + checkNo + "' AND PRINT_TAG='N'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        
        public DataTable GetTagPrint(string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                  new SqlParameter("@check_no", SqlDbType.VarChar, 10)
            };
            array[0].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_LabelPrint131129", array).Tables[0];
        }

        public DataTable GetAccessoryPrint(string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                  new SqlParameter("@check_no", SqlDbType.VarChar, 10)
            };
            array[0].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_QualityCheckBodyMsg130703", array).Tables[0];
        }

        public bool AcceptJudge(string checkNo)
        {
            string query = "SELECT COUNT(ITM) FROM TF_TY WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_OK,0)>0";
            int num = int.Parse(Supplier.Data.Extensions.DbHelper.ExecuteScalar(query).ToString());
            return num > 0;
        }

        public bool NoAcceptJudge(string checkNo)
        {
            string query = "SELECT COUNT(ITM) FROM TF_TY WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)>0";
            int num = int.Parse(Supplier.Data.Extensions.DbHelper.ExecuteScalar(query).ToString());
            return num > 0;
        }

        public int CheckNoAgree(string checkNo)
        {
            string value = "UPDATE TF_TY_Z SET CHE_ID='6' WHERE TY_NO='" + checkNo + "'";
            string value2 = "UPDATE TF_TY SET PRC_ID='1',SPC_NO='D' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)<>0";
            string value3 = "UPDATE TF_TY SET PRC_ID='',SPC_NO='' WHERE TY_NO='" + checkNo + "' AND ISNULL(QTY_LOST,0)=0";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        //public int InsertPartReport(string checkNo)
        //{
        //    string sql = "INSERT INTO XY_PARTCHKREPORT130712(CHK_NO) VALUES('" + checkNo + "')";
        //    return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        //}

        public int InsertPart(string checkNo,string CEN_VAL,string UPP_LIM, string LOW_LIM, string MEA_VAL1, string MEA_VAL2, string MEA_VAL3, string MEA_VAL4, string MEA_VAL5, string MEA_VAL6, string ISOVERPROOF, string ISUSE)
        {
            string sql = string.Concat(new String[] {
                "INSERT INTO XY_PARTCHKREPORT130712(CHK_NO,[CEN_VAL],[UPP_LIM], [LOW_LIM], [MEA_VAL1], [MEA_VAL2], [MEA_VAL3], [MEA_VAL4], [MEA_VAL5], [MEA_VAL6], [ISOVERPROOF], [ISUSE]) VALUES('",
                checkNo,"','",CEN_VAL==null?"":CEN_VAL,"','", UPP_LIM==null?"":UPP_LIM,"','",LOW_LIM==null?"":LOW_LIM,"','",MEA_VAL1==null?"":MEA_VAL1,"','",
                MEA_VAL2 ==null?"":MEA_VAL2,"','",MEA_VAL3==null?"":MEA_VAL3,"','",MEA_VAL4==null?"":MEA_VAL4,"','",MEA_VAL5==null?"":MEA_VAL5,"','",
                MEA_VAL6==null?"":MEA_VAL6,"','",ISOVERPROOF,"','",ISUSE,"')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int UpdatePart(string CEN_VAL, string UPP_LIM, string LOW_LIM, string MEA_VAL1, string MEA_VAL2, string MEA_VAL3, string MEA_VAL4, string MEA_VAL5, string MEA_VAL6,string ISOVERPROOF,string ISUSE, int ID)
        {
            string sql = "UPDATE XY_PARTCHKREPORT130712 SET MEA_VAL1='" + MEA_VAL1 + "',MEA_VAL2='" + MEA_VAL2 + "',MEA_VAL3='" + MEA_VAL3 + "',MEA_VAL4='" + MEA_VAL4 + "',MEA_VAL5='" + MEA_VAL5 + "',MEA_VAL6='" + MEA_VAL6 + "',ISOVERPROOF='" + ISOVERPROOF + "',ISUSE='" + ISUSE + "' WHERE ID ="+ID;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int SaveSizeRange(ArrayList list)
        {
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(list);
        }

        public int DeletePart(int ID)
        {
            string sql = "DELETE FROM XY_PARTCHKREPORT130712 WHERE ID =" + ID;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public bool WhetherExistChkNo(string checkNo)
        {
            string query = "SELECT TOP 1 ID FROM XY_PARTCHKREPORT130712 WHERE CHK_NO='" + checkNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return object.Equals(objA, DBNull.Value) || object.Equals(objA, null);
        }

        public object WhetherGTNum(string itm, string tyNo)
        {
            string query = "SELECT ISNULL(QTY_OK_RTN,0) FROM TF_TY WHERE TY_NO='" + tyNo + "' AND ITM=" + itm;
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public DataTable LabelPrintDetails(string checkNo, string prdNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@check_no", SqlDbType.VarChar, 10),
               new SqlParameter("@prd_no", SqlDbType.VarChar, 12)
            };
            array[0].Value = checkNo;
            array[1].Value = prdNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_LabelPrint131128", array).Tables[0];
        }

        public bool WhetherExistNo(string checkNo)
        {
            string query = "SELECT TY_NO FROM XY_LABELPRINT131129 WHERE TY_NO='" + checkNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return object.Equals(objA, null) || object.Equals(objA, DBNull.Value);
        }

        public int InsertLabelPrint(string checkNo, string productionNo, string productionName, string specification, decimal quantity, string boxQuantity, string supplier, string storeNo, string checkMan, string disquaDescription, string disposeWay, string checkResult)
        {
            string query = string.Concat(new object[]
            {
              "INSERT INTO XY_LABELPRINT131129 VALUES('",
              checkNo,
              "','",
              productionNo,
              "','",
              productionName.Replace("'", "‘").Replace('"', '“'),
              "','",
              specification.Replace("'", "‘").Replace('"', '“'),
              "',",
              quantity,
              ",",
              string.IsNullOrEmpty(boxQuantity)?"0":boxQuantity,
              ",'",
              supplier,
              "','",
              storeNo,
              "','",
              checkMan,
              "','",
              disquaDescription.Replace("'", "‘").Replace('"', '“'),
              "','",
              disposeWay,
              "','",
              checkResult,
              "')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable LatelyChkData(string materialNo, string checkNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@prdNO", SqlDbType.VarChar, 30),
                new SqlParameter("@checkNo", SqlDbType.VarChar, 10)
            };
            array[0].Value = materialNo;
            array[1].Value = checkNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("latelyCheckData140730", array).Tables[0];
        }

        public DataTable GetSize(string materialNo)
        {
            string query = "SELECT ORI_SIZE,MAX_SIZE,MIN_SIZE FROM SIZERANGE140701 WHERE PRD_NO='" + materialNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public DataTable GetIDListByCheckNo(string checkNo)
        {
            string query = "SELECT ID FROM XY_PARTCHKREPORT130712 WHERE CHK_NO='" + checkNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public int UpdateExistSize(object val1, object val2, object val3, object val4, object val5, object val6, string id, string productNo)
        {
            string query = string.Concat(new object[]
            {
                "UPDATE XY_PARTCHKREPORT130712 SET MEA_VAL1='",
                val1,
                "',MEA_VAL2='",
                val2,
                "',MEA_VAL3='",
                val3,
                "',MEA_VAL4='",
                val4,
                "',MEA_VAL5='",
                val5,
                "',MEA_VAL6='",
                val6,
                "',PRD_NO='",
                productNo,
                "' WHERE ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion
        #region 入库打印
        public DataTable InStorePrint(string startDate, string endDate, string printSign)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@startDate", SqlDbType.VarChar, 10),
               new SqlParameter("@endDate", SqlDbType.VarChar, 10),
               new SqlParameter("@printSign", SqlDbType.VarChar, 1)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            array[2].Value = printSign;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InStoreReport130717", array).Tables[0];
        }

        public int UpdatePrintSign(string itm, string chkNo)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE TF_TY_Z SET PRT_ID='Y' WHERE TY_NO='",
               chkNo,
               "' AND ITM=",
               itm,
               " AND PRT_ID='N'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable GetPrintDetail(string checkNoList,string store)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT B.TY_DD,G.SNM,A.TY_NO,A.ITM,A.PRD_NO,A.PRD_NAME,E.TUR_PACK,E.UT,A.QTY_CHK,A.QTY_OK,A.QTY_QC,A.QTY_LOST,E.UT1,CASE WHEN F.REM IS NULL OR F.REM='' THEN F.WH ELSE F.REM END AS REM,CHK_AREA ");
            sb.Append("FROM (SELECT TY_NO,ITM,PRD_NO,PRD_NAME,QTY_CHK,QTY_OK,QTY_QC,QTY_LOST,WH,TI_NO,TI_ITM FROM TF_TY WHERE (TY_ID='TY' OR TY_ID='TO') AND ISNULL(QTY_OK_RTN,0)+ISNULL(QTY_LOST_RTN,0)<>QTY_CHK) A INNER JOIN");
            sb.Append("(SELECT TY_NO,TY_DD,CUS_NO FROM MF_TY WHERE TY_ID='TY' OR TY_ID='TO') B ON A.TY_NO=B.TY_NO INNER JOIN");
            sb.Append("(SELECT TY_NO,ITM,PRT_ID FROM TF_TY_Z WHERE (TY_ID='TY' OR TY_ID='TO') AND CHE_ID='4') C ON A.TY_NO=C.TY_NO AND A.ITM=C.ITM INNER JOIN");
            sb.Append("(SELECT CHK_NO FROM XY_CHECKREPORTS130703 WHERE CHK_DATE IS NOT NULL AND CHK_DATE<>'') D ON A.TY_NO=D.CHK_NO LEFT JOIN");
            sb.Append("(SELECT PRD_NO,SUBSTRING(REM,5,3) AS TUR_PACK,UT,UT1 FROM PRDT) E ON A.PRD_NO=E.PRD_NO LEFT JOIN");
            sb.Append("(SELECT PRD_NO,WH,REM FROM PRDT1) F ON A.PRD_NO=F.PRD_NO AND A.WH=F.WH LEFT JOIN");
            sb.Append("(SELECT CUS_NO,SNM FROM CUST) G ON B.CUS_NO=G.CUS_NO LEFT JOIN");
            sb.Append("(SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI' UNION ALL SELECT TI_NO,ITM,PRE_ITM FROM TF_TI WHERE TI_ID='T7') H ON A.TI_NO=H.TI_NO AND A.TI_ITM=H.PRE_ITM LEFT JOIN");
            sb.Append("(SELECT TI_NO,ITM,TFPOS_ESTDD,CHK_AREA FROM TF_TI_Z WHERE TI_ID='TI' UNION ALL SELECT TI_NO,ITM,TFPOS_ESTDD,CHK_AREA FROM TF_TI_Z WHERE TI_ID='T7') I ON H.TI_NO=I.TI_NO AND H.ITM=I.ITM ");
            string checkNoListSub = checkNoList.Substring(0, checkNoList.LastIndexOf(',', checkNoList.Length - 1));
            sb.Append("WHERE A.TY_NO+CONVERT(VARCHAR(3),A.ITM) IN(" + checkNoListSub + ")");
            switch (store)
            {
                case "0":
                    break;
                case "1":
                    sb.Append(" AND (Left(F.REM,3) NOT IN('1FC','2FC','3FC','OCC','MPC','BLC','BCC','GJC','DZC','OTC') OR F.REM IS NULL OR F.REM='')");
                    break;
                default:
                    sb.Append(" AND F.REM LIKE '" + store + "%'");
                    break;
            }

           return  Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sb.ToString());
        }
        #endregion

        #region 检验审核
        public DataTable HeadManCheckTest(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
              new SqlParameter("@startDate", SqlDbType.VarChar, 10),
              new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_ManCheckTest1300731", array).Tables[0];
        }
        /// <summary>
        /// 反审
        /// </summary>
        /// <param name="checkNo"></param>
        /// <returns></returns>
        public int ReCheck(string checkNo)
        {
            string value = "UPDATE XY_CHECKREPORTS130703 SET CHK_DATE='',MAN_DATE='',FIN_WHEACC='A' WHERE CHK_NO='" + checkNo + "'";
            string value2 = "UPDATE TF_TY_Z SET CHE_ID='7' WHERE TY_NO='" + checkNo + "'";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }
        #endregion

        #region 退货检验报告
        public DataTable ReturnGoods(string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
              new SqlParameter("@startDate", SqlDbType.VarChar, 10),
              new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate;
            array[1].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_ReturnGoods130823", array).Tables[0];
        }
        #endregion

        #region 检验标准建档
        public DataTable GetAllSize()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("sizeRange140702").Tables[0];
        }

        public int UpdateSizeRange(string PRD_NO, string ORI_SIZE, string MAX_SIZE, string MIN_SIZE, string ID)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE SIZERANGE140701 SET PRD_NO='",
                PRD_NO,
                "',ORI_SIZE=N'",
                ORI_SIZE,
                "',MAX_SIZE=N'",
                MAX_SIZE,
                "',MIN_SIZE=N'",
                MIN_SIZE,
                "' WHERE ID=",
                ID
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int InsertSizeRange(string materialNo, string centerVal, string maxVal, string minVal)
        {
            string query = string.Concat(new string[]
            {
                "INSERT INTO SIZERANGE140701 values('",
                materialNo,
                "',N'",
                centerVal,
                "',N'",
                maxVal,
                "',N'",
                minVal,
                "')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public bool ImportExcel(string path)
        {
            int tag = 0;
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dr = table.Rows[i];
                string PRDNO = dr[0].ToString();
                string CENVAL = dr[1].ToString();
                string MAXVAL = dr[2].ToString();
                string MINVAL = dr[3].ToString();
                tag += AddSizeStandard(PRDNO,CENVAL,MAXVAL,MINVAL);
            }
            if (tag > 0)
            {
                return true;
            }
            return false;
        }

        public int AddSizeStandard(string PRDNO, string CENVAL,string MAXVAL,string MINVAL)
        {
            try
            {
                SqlParameter[] array = new SqlParameter[]
                 {
                   new SqlParameter("@PRDNO", SqlDbType.VarChar, 30),
                   new SqlParameter("@CENVAL", SqlDbType.VarChar, 30),
                   new SqlParameter("@MAXVAL", SqlDbType.VarChar, 30),
                   new SqlParameter("@MINVAL", SqlDbType.VarChar, 30),
                 };
                array[0].Value = PRDNO;
                array[1].Value = CENVAL;
                array[2].Value = MAXVAL;
                array[3].Value = MINVAL;
                return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("addSizeRange140716", array);
            }
            catch (Exception ex)
            {
                new ErrorLogApp().SubmitForm(ex);
                throw;
            }
        }

        public int DeleteSizeRange(string id)
        {
            string query = "DELETE FROM SIZERANGE140701 WHERE ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion
    }
}
