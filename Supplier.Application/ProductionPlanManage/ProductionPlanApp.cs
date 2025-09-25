using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using Supplier.Domain.Entity.PurchaseManage;
using Supplier.Domain.IRepository.PurchaseManage;
using Supplier.Domain.ViewModel;
using Supplier.Repository.PurchaseManage;

namespace Supplier.Application.ProductionPlanManage
{
   public class ProductionPlanApp
    {
        #region 生产计划配置
        //public DataTable ProPlanConfigureData()
        //{
        //    var query = "SELECT * FROM XY_PRIORITY131109;";
        //    return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        //}

        public DataTable BindParentPriority()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_priorityParentTree131111").Tables[0];
        }

        public DataTable BindPriority()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_priorityTree131111").Tables[0];
        }

        public DataTable ProPlanConfigureData()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_proPlanConf131109").Tables[0];
        }

        public int AddProductionPlan(string planNo, string customerNo, string bomNo, string prdNo, string qty, string planDate, string billPriority, string priority)
        {
            string query = string.Concat(new object[]
            {
                "INSERT INTO XY_PRIORITY131109(PRI_NO,CUS_OS_NO,BOM_NO,PRD_NO,SO_QTY,PLAN_DD,BILL_PRI,FIRST_ID) VALUES('",
                planNo,
                "','",
                customerNo,
                "','",
                bomNo,
                "','",
                prdNo,
                "',",
                qty,
                ",'",
                planDate,
                "',",
                billPriority,
                ",",
                priority,
                ")"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int GetLastPriId()
        {
            string query = "SELECT TOP 1 BILL_PRI FROM XY_PRIORITY131109 ORDER BY BILL_PRI DESC";
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            int result;
            if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
            {
                result = 0;
            }
            else
            {
                result = int.Parse(obj.ToString());
            }
            return result;
        }

        public int DeleteLastData()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureNonQuery("delLastPri140616");
        }

        public object GetBOMNo(string prdNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@prdNo", SqlDbType.VarChar, 12)
            };
            array[0].Value = prdNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_BOMNO140521", array);
        }

        public int DeletePlanConfig(string ID)
        {
            var query = "DELETE FROM XY_PRIORITY131109 WHERE ID=" + ID;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public bool ImportExcel(string path)
        {
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            var tag = 0;
            string planNo = "JH" + DateTime.Now.ToString("yyMMdd");
            int billPriority = GetLastPriId() + 1;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < table.Rows.Count; i++)
            {
                string prdNo = (object.Equals(table.Rows[0][1], DBNull.Value) || object.Equals(table.Rows[0][1], null))
                    ? string.Empty : table.Rows[i][1].ToString();
                object bomObj = GetBOMNo(prdNo);
                string bomNo = (object.Equals(bomObj, DBNull.Value) || object.Equals(bomObj, null))
                    ? string.Empty : bomObj.ToString();
                int firstId = i + 1;
                if(string.IsNullOrEmpty(table.Rows[i][2].ToString()))
                {
                    HttpContext.Current.Response.Write(i);
                }
                string CUS_OS_NO = ((object.Equals(table.Rows[i][0], DBNull.Value) || object.Equals(table.Rows[i][0], null)) ? "" : table.Rows[i][0].ToString());
                var str = string.Format(@"INSERT INTO XY_PRIORITY131109(PRI_NO,CUS_OS_NO,BOM_NO,PRD_NO,SO_QTY,PLAN_DD,BILL_PRI,FIRST_ID)
                      VALUES('{0}','{1}','{2}','{3}',{4},'{5}',{6},{7});", planNo, CUS_OS_NO, 
                      bomNo, prdNo, decimal.Parse(table.Rows[i][2].ToString()),
                    DateTime.Parse(table.Rows[i][3].ToString()), billPriority, firstId);
                sb.Append(str);
            }
            tag += Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb.ToString());
            if (tag > 0)
            {
                return true;
            }
            return false;
        }

        public int CleanAllTag()
        {
            string query = "UPDATE XY_PRIORITY131109 SET PAR_ALL=NULL,CHI_SIN=NULL WHERE PAR_ALL='Y' OR CHI_SIN='Y'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion

        #region 生产计划查询

        public DataTable GetProductionPlanData(string tag, string startDate, string endDate, string prdNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@tag", SqlDbType.VarChar, 1),
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10),
                new SqlParameter("@prdNo", SqlDbType.VarChar, 15)
            };
            array[0].Value = tag;
            array[1].Value = startDate;
            array[2].Value = endDate;
            array[3].Value = prdNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_productionPlan140529", array).Tables[0];
        }

        public void DataTableToXML(DataTable table)
        {
            XmlDocument xmlDocument = new XmlDocument();
            XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
            xmlDocument.AppendChild(newChild);
            XmlElement newChild2 = xmlDocument.CreateElement("BOM");
            xmlDocument.AppendChild(newChild2);
            XmlNode xmlNode = xmlDocument.SelectSingleNode("BOM");
            int count = table.Rows.Count;
            int num = table.Columns.Count - 2;
            for (int i = 0; i < count; i++)
            {
                XmlElement xmlElement = xmlDocument.CreateElement("row");
                xmlNode.AppendChild(xmlElement);
                for (int j = 1; j <= num; j++)
                {
                    XmlElement xmlElement2 = xmlDocument.CreateElement(table.Columns[j].ColumnName);
                    if (table.Rows[i][j].GetType() == typeof(DateTime))
                    {
                        xmlElement2.InnerText = DateTime.Parse(table.Rows[i][j].ToString()).ToShortDateString();
                    }
                    else if (j == 10 && !object.Equals(table.Rows[i][10], DBNull.Value))
                    {
                        xmlElement2.InnerText = double.Parse(table.Rows[i][10].ToString()).ToString("F") + "%";
                    }
                    else if (j > 20 && j < 25 && !object.Equals(table.Rows[i][j], DBNull.Value))
                    {
                        xmlElement2.InnerText = double.Parse(table.Rows[i][j].ToString()).ToString("F");
                    }
                    else if (j == 19 && table.Rows[i][19].Equals(0))
                    {
                        xmlElement2.InnerText = "待料中";
                    }
                    else if (j == 19 && table.Rows[i][19].Equals(1))
                    {
                        xmlElement2.InnerText = (table.Rows[i][27].Equals(1) ? "已回货" : "已生产");
                    }
                    else if (j == 19 && table.Rows[i][19].Equals(2))
                    {
                        xmlElement2.InnerText = "生产中";
                    }
                    else if (j == 19 && table.Rows[i][19].Equals(3))
                    {
                        xmlElement2.InnerText = "可生产";
                    }
                    else
                    {
                        xmlElement2.InnerText = table.Rows[i][j].ToString();
                    }
                    xmlElement.AppendChild(xmlElement2);
                }
            }
            xmlDocument.Save(HttpContext.Current.Server.MapPath("/File/BOM/bom.xml"));
        }

        public bool ExportXMLToExcel()
        {
            try
            {
                string fileName = HttpContext.Current.Server.MapPath("/File/BOM/bom.xml");
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(fileName);
                int num = dataSet.Tables[0].Rows.Count + 1;
                int count = dataSet.Tables[0].Columns.Count;
                int num2 = 10000;
                int num3 = Convert.ToInt32(Math.Ceiling((double)(num - 1) * 1.0 / (double)num2));
                string path = HttpContext.Current.Server.MapPath("/File/BOM/bomXml.xls");
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                StreamWriter streamWriter = new StreamWriter(path, false);
                streamWriter.WriteLine("<?xml version=\"1.0\"?>");
                streamWriter.WriteLine("<?mso-application progid=\"Excel.Sheet\"?>");
                streamWriter.WriteLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
                streamWriter.WriteLine(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"");
                streamWriter.WriteLine(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"");
                streamWriter.WriteLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\"");
                streamWriter.WriteLine(" xmlns:html=\"http://www.w3.org/TR/REC-html40/\">");
                streamWriter.WriteLine(" <DocumentProperties xmlns=\"urn:schemas-microsoft-com:office:office\">");
                streamWriter.WriteLine("  <Author>Automated Report Generator Example</Author>");
                streamWriter.WriteLine(string.Format("  <Created>{0}T{1}Z</Created>", DateTime.Now.ToString("yyyy-mm-dd"), DateTime.Now.ToString("HH:MM:SS")));
                streamWriter.WriteLine("  <Company>XiongYi</Company>");
                streamWriter.WriteLine("  <Version>11.6408</Version>");
                streamWriter.WriteLine(" </DocumentProperties>");
                streamWriter.WriteLine(" <ExcelWorkbook xmlns=\"urn:schemas-microsoft-com:office:excel\">");
                streamWriter.WriteLine("  <WindowHeight>8955</WindowHeight>");
                streamWriter.WriteLine("  <WindowWidth>11355</WindowWidth>");
                streamWriter.WriteLine("  <WindowTopX>480</WindowTopX>");
                streamWriter.WriteLine("  <WindowTopY>15</WindowTopY>");
                streamWriter.WriteLine("  <ProtectStructure>False</ProtectStructure>");
                streamWriter.WriteLine("  <ProtectWindows>False</ProtectWindows>");
                streamWriter.WriteLine(" </ExcelWorkbook>");
                streamWriter.WriteLine(" <Styles>");
                streamWriter.WriteLine("  <Style ss:ID=\"Default\" ss:Name=\"Normal\">");
                streamWriter.WriteLine("   <Alignment ss:Vertical=\"Bottom\"/>");
                streamWriter.WriteLine("   <Borders/>");
                streamWriter.WriteLine("   <Font/>");
                streamWriter.WriteLine("   <Interior/>");
                streamWriter.WriteLine("   <Protection/>");
                streamWriter.WriteLine("  </Style>");
                streamWriter.WriteLine("  <Style ss:ID=\"s21\">");
                streamWriter.WriteLine("   <Alignment ss:Vertical=\"Bottom\" ss:Horizontal=\"Center\" ss:WrapText=\"1\"/>");
                streamWriter.WriteLine("  </Style>");
                streamWriter.WriteLine(" </Styles>");
                for (int i = 1; i <= num3; i++)
                {
                    streamWriter.WriteLine(" <Worksheet ss:Name=\"Sheet" + i + "\">");
                    streamWriter.WriteLine(string.Format("  <Table ss:ExpandedColumnCount=\"{0}\" ss:ExpandedRowCount=\"{1}\" x:FullColumns=\"1\"", count.ToString(), num.ToString()));
                    streamWriter.WriteLine("   x:FullRows=\"1\">");
                    for (int j = 0; j < this.GetCNColumns().Keys.Count; j++)
                    {
                        streamWriter.WriteLine("<Column ss:AutoFitWidth=\"0\" ss:Width=\"" + this.GetCellWidth()[j] + "\"/>");
                    }
                    streamWriter.WriteLine("<Row>");
                    foreach (string current in this.GetCNColumns().Keys)
                    {
                        streamWriter.Write("<Cell ss:StyleID=\"s21\"><Data ss:Type=\"String\">");
                        streamWriter.Write(SecurityElement.Escape(this.GetCNColumns()[current]));
                        streamWriter.WriteLine("</Data></Cell>");
                    }
                    streamWriter.WriteLine("</Row>");
                    int k = (i == 1) ? 0 : (num2 * (i - 1));
                    int num4 = num - 1;
                    if (num > num2)
                    {
                        num4 = ((i == num3) ? (num - 1) : (num2 * i));
                    }
                    while (k < num4)
                    {
                        streamWriter.WriteLine("<Row>");
                        for (int l = 0; l < count; l++)
                        {
                            streamWriter.Write("<Cell ss:StyleID=\"s21\"><Data ss:Type=\"String\">");
                            streamWriter.Write(dataSet.Tables[0].Rows[k][l].ToString());
                            streamWriter.WriteLine("</Data></Cell>");
                        }
                        streamWriter.WriteLine("</Row>");
                        k++;
                    }
                    streamWriter.WriteLine("  </Table>");
                    streamWriter.WriteLine("  <WorksheetOptions xmlns=\"urn:schemas-microsoft-com:office:excel\">");
                    streamWriter.WriteLine("   <Selected/>");
                    streamWriter.WriteLine("   <Panes>");
                    streamWriter.WriteLine("    <Pane>");
                    streamWriter.WriteLine("     <Number>3</Number>");
                    streamWriter.WriteLine("     <ActiveRow>1</ActiveRow>");
                    streamWriter.WriteLine("    </Pane>");
                    streamWriter.WriteLine("   </Panes>");
                    streamWriter.WriteLine("   <ProtectObjects>False</ProtectObjects>");
                    streamWriter.WriteLine("   <ProtectScenarios>False</ProtectScenarios>");
                    streamWriter.WriteLine("  </WorksheetOptions>");
                    streamWriter.WriteLine(" </Worksheet>");
                }
                streamWriter.WriteLine("</Workbook>");
                streamWriter.Close();
                streamWriter.Dispose();
                streamWriter = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private Dictionary<string, string> GetCNColumns()
        {
            return new Dictionary<string, string>
            {
                {
                    "jh_no",
                    "计划单号"
                },
                {
                    "cus_os_no",
                    "客户订单"
                },
                {
                    "bom_no",
                    "配方号"
                },
                {
                    "itm",
                    "项次"
                },
                {
                    "prd_no",
                    "物料编码"
                },
                {
                    "prd_name",
                    "物料名称"
                },
                {
                    "name_eng",
                    "型号"
                },
                {
                    "snm",
                    "表面要求"
                },
                {
                    "qty",
                    "单位用量"
                },
                {
                    "los_rto",
                    "损耗率"
                },
                {
                    "ut",
                    "单位"
                },
                {
                    "need_qty",
                    "需求量"
                },
                {
                    "sqty",
                    "仓储量"
                },
                {
                    "prd_no_chg",
                    "替代品"
                },
                {
                    "plan_dd",
                    "开工日期"
                },
                {
                    "end_dd",
                    "完工日期"
                },
                {
                    "need_days",
                    "前置天数"
                },
                {
                    "need_dd",
                    "需求提前期"
                },
                {
                    "news_id",
                    "提示"
                },
                {
                    "mo_no",
                    "单号"
                },
                {
                    "pro_qty",
                    "生产量"
                },
                {
                    "qty_ml",
                    "已发量"
                },
                {
                    "qty_fin",
                    "已交量"
                },
                {
                    "qty_rk",
                    "在检量"
                },
                {
                    "est_dd",
                    "交期"
                },
                {
                    "name",
                    "生产部门"
                },
                {
                    "new_ml_no",
                    "领料单"
                },
                {
                    "cg_name",
                    "采购员"
                }
            };
        }

        private double[] GetCellWidth()
        {
            return new double[]
            {
                60.0,
                60.0,
                85.0,
                40.0,
                75.0,
                100.0,
                100.0,
                80.0,
                60.0,
                60.0,
                30.0,
                40.0,
                40.0,
                50.0,
                55.0,
                55.0,
                45.0,
                58.0,
                40.0,
                63.0,
                35.0,
                35.0,
                35.0,
                35.0,
                55.0,
                70.0,
                63.0,
                40.0
            };
        }
        #endregion

        #region 采购欠料表

        public DataTable LackOfDetail()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_LACKOFMAT140528").Tables[0];
        }

        #endregion

        #region 采购回货周计划
        
        public DataTable GetWeekPlan()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("purWeekPlan140701").Tables[0];
        }

        #endregion

        #region 托工回货周计划
        public DataTable EntrustWeekPlan()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_EntrustWeekPlan170210").Tables[0];
        }

        #endregion

        #region 托工欠料表
        public DataTable EntrustDetail()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_EntrustDetali170213").Tables[0];
        }
        #endregion

        #region 车间任务明细
        public DataTable WorkshopData()
        {
            DataTable workshopDutyData = GetWorkshopDutyData();
            int count = workshopDutyData.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                if (object.Equals(workshopDutyData.Rows[i][3], DBNull.Value))
                {
                    workshopDutyData.Rows[i][0] = workshopDutyData.Rows[i - 1][0].ToString();
                    workshopDutyData.Rows[i][1] = workshopDutyData.Rows[i - 1][1].ToString();
                    workshopDutyData.Rows[i][2] = workshopDutyData.Rows[i - 1][2].ToString();
                    workshopDutyData.Rows[i][5] = workshopDutyData.Rows[i - 1][5]== DBNull.Value ? DBNull.Value : workshopDutyData.Rows[i - 1][5];
                    workshopDutyData.Rows[i][6] = workshopDutyData.Rows[i - 1][6];
                    workshopDutyData.Rows[i][7] = workshopDutyData.Rows[i - 1][7];
                    workshopDutyData.Rows[i][8] = workshopDutyData.Rows[i - 1][8];
                }
            }
            return workshopDutyData;
        }

        private DataTable GetWorkshopDutyData()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_WorkshopDuty140529").Tables[0];
        }
        #endregion

        #region 数据统计

        public DataTable GetDataStatisticReportList(string ddlState,string Searchwhere,string txtStartDate,string txtEndDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@ddlState", SqlDbType.VarChar, 10),
                new SqlParameter("@Searchwhere", SqlDbType.VarChar, 10),
                new SqlParameter("@txtStartDate", SqlDbType.VarChar, 10),
                new SqlParameter("@txtEndDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = ddlState.Trim();
            array[1].Value = Searchwhere.Trim();
            array[2].Value = txtStartDate.Trim();
            array[3].Value = txtEndDate.Trim();
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("UP_SCM_DataStatisticsRepList", array);
            return dataSet.Tables[0];
        }

        public DataTable DataStatisticReportList(string startDate, string endDate,int type)
        {
            var func = "";
            switch (type)
            {
                case 0:
                    func = "pos_MiddleClass170316";
                    break;
                case 1:
                    func = "pos_Purchase170316";
                    break;
                case 2:
                    func = "pos_Supplier170316";
                    break;
                case 3:
                    func = "pos_WorkShopTask170316";
                    break;
                default:
                    func = "pos_FinishProduct170316";
                    break;
            }
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            };
            array[0].Value = startDate.Trim();
            array[1].Value = endDate.Trim();
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet(func, array);
            return dataSet.Tables[0];
        }

        #endregion

        #region 生产部时间配置
        public DataTable TimeConData(string dep, string date)
        {
            SqlParameter[] array = new SqlParameter[]
            {
              new SqlParameter("@department", SqlDbType.VarChar, 3),
              new SqlParameter("@date", SqlDbType.VarChar, 10)
            };
            array[0].Value = dep;
            array[1].Value = date;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("TimeConfigData140807", array).Tables[0];
        }

        public int UpdateTimeDate(string billNo, string human, string time)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE TIMECONFIG140807 SET HUMAN=",
                human,
                ",WORKTIME='",
                time,
                "' WHERE BILLNO='",
                billNo,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int InsertTimeData(string billNo, string groupNo, string produceDate, string human, string time)
        {
            string query = string.Concat(new string[]
            {
                "INSERT INTO TIMECONFIG140807 VALUES('",
                billNo,
                "','",
                groupNo,
                "','",
                produceDate,
                "',",
                human,
                ", '",
                time,
                "')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable PreviousData(string groupNo, string produceDate)
        {
            string query = string.Concat(new string[]
            {
                "SELECT TOP 1 HUMAN,WORKTIME FROM TIMECONFIG140807 WHERE GROUPNO='",
                groupNo,
                "' AND PRODUCTDATE<'",
                produceDate,
                "' ORDER BY PRODUCTDATE DESC"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public bool IsExistBillNo(string billNo)
        {
            string query = "SELECT TOP 1 HUMAN FROM TIMECONFIG140807 WHERE BILLNO='" + billNo + "'";
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, DBNull.Value) && !object.Equals(objA, null);
        }

        public int DeleteTimeConData(string billNo)
        {
            string query = "DELETE TIMECONFIG140807 WHERE BILLNO='" + billNo + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateWeight()
        {
            string value = "UPDATE A SET A.WEIGHT=B.NEWNO FROM PRDT A INNER JOIN XY_TEMPPRDNO130329 B ON A.PRD_NO=B.OLDNO";
            string value2 = "DELETE XY_TEMPPRDNO130329";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        public bool ImportWorkshopExcel(string path)
        {
            var table = Supplier.Code.ExcelHelper.ConnExcel(path).Tables[0];
            var tag = 0;
            StringBuilder sb = new StringBuilder();
            sb.Append("DELETE XY_TEMPPRDNO130329;");
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dr = table.Rows[i];
                string OLDNO = dr[0].ToString();
                string NEWNO = dr[1].ToString();
                object ZZGS = ((object.Equals(table.Rows[i][2], null) || table.Rows[i][2].ToString().Trim().Length == 0) ? 0 : table.Rows[i][2]);
                object BZGS = ((object.Equals(table.Rows[i][3], null) || table.Rows[i][3].ToString().Trim().Length == 0) ? 0 : table.Rows[i][3]);
                sb.Append("INSERT INTO XY_TempPRDNo130329(OLDNO,NEWNO,ZZGS,BZGS) VALUES('" +
                    OLDNO + "','" + NEWNO + "'," + ZZGS + "," + BZGS + ");");
            }
            tag += Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb.ToString());
            if (tag > 0)
            {
                return true;
            }
            return false;
        }

        public int UpdateBomTime()
        {
            string value = "UPDATE A SET A.USED_TIME=B.NEWNO FROM MF_BOM A INNER JOIN XY_TEMPPRDNO130329 B ON A.PRD_NO=B.OLDNO";
            string value2 = "UPDATE B SET B.ZZGS=A.ZZGS,B.BZGS=A.BZGS FROM XY_TEMPPRDNO130329 A INNER JOIN PRDT_Z B ON A.OLDNO=B.PRD_NO";
            string value3 = "INSERT INTO PRDT_Z (PRD_NO,ZZGS,BZGS)SELECT A.OLDNO,A.ZZGS,A.BZGS FROM XY_TEMPPRDNO130329 A INNER JOIN PRDT B ON A.OLDNO=B.PRD_NO LEFT JOIN PRDT_Z C ON B.PRD_NO=C.PRD_NO WHERE C.PRD_NO IS NULL";
            string value4 = "DELETE XY_TEMPPRDNO130329";
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            arrayList.Add(value4);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }
        #endregion

        #region 车间计划配置
        public DataTable WorkshopNotPlan(string dep, string line)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@workshopNo", SqlDbType.VarChar, 3),
                new SqlParameter("@dep", SqlDbType.VarChar, 6)
            };
            array[0].Value = dep;
            array[1].Value = line;
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("WorkNotPlan140809", array).Tables[0];
            dataTable.Columns.Add("totalTime", typeof(decimal));
            foreach (DataRow dataRow in dataTable.Rows)
            {
                dataRow["totalTime"] = (decimal.Parse(dataRow[10].ToString()) - decimal.Parse(dataRow[12].ToString())) * decimal.Parse(dataRow[14].ToString()) / 60m;
                dataRow["UNITTIME"] = decimal.TryParse(dataRow["UNITTIME"].ToString(), out decimal num) ? Math.Round(num / 60, 4) : 0;
            }
            return dataTable;
        }

        public DataTable WorkedPlan()
        {
            DataTable dataTable = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("WorkedPlan140811").Tables[0];
            dataTable.Columns.Add("totalTime", typeof(decimal));
            foreach (DataRow dataRow in dataTable.Rows)
            {
                dataRow["totalTime"] = 0;
                dataRow["UNITTIME"] = decimal.TryParse(dataRow["UNITTIME"].ToString(), out decimal num)? Math.Round(num / 60, 4): 0;
            }
            return dataTable;
        }

        public DataTable ProduceLine(string dep, string date)
        {
            string query = string.Concat(new string[]
            {
                "SELECT GROUPNO FROM TIMECONFIG140807 WHERE GROUPNO LIKE '",
                dep,
                "%' AND PRODUCTDATE='",
                date,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }
         
        public int InsertPlanData(string groupNo, string produceDate, decimal planNum, string produceNo)
        {
            string query = string.Concat(new object[]
            {
                "INSERT INTO PLANCONFIG140808(GROUPNO,PRODUCTDATE,PLANNUM,PRODUCENO) VALUES('",
                groupNo,
                "','",
                produceDate,
                "',",
                planNum,
                ",'",
                produceNo,
                "')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateGroup(string id, string date, string groupNo)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE PLANCONFIG140808 SET GROUPNO='",
                groupNo,
                "',PRODUCTDATE='",
                date,
                "' WHERE PRODUCTDATE>='",
                DateTime.Today.ToShortDateString(),
                "' AND ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int DeleteData(string id)
        {
            string query = "DELETE PLANCONFIG140808 WHERE ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int CancelProduce(string id, string finishNum, string remark, string mono)
        {
            string value = "UPDATE PLANCONFIG140808 SET PLANNUM=" + finishNum + " WHERE FINISHNUM>0 AND ID=" + id;
            string value2 = string.Concat(new string[]
            {
                "UPDATE MF_MO_Z SET MF_MO_REM='",
                remark,
                "' WHERE MO_NO='",
                mono,
                "'"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }
        
        public DataTable ProduceStatisticsData(string date)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@date", SqlDbType.VarChar, 10)
            };
            array[0].Value = date;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("produceStatistics140811", array).Tables[0];
        }
        
        public DataTable IsExistNo(string date, string groupNo)
        {
            string query = string.Concat(new string[]
            {
                "SELECT TOP 1 REGOODNO,PRINTTAG FROM PRODAILYREP140820 WHERE PRODUCEDATE='",
                date,
                "' AND GROUPNO='",
                groupNo,
                "' ORDER BY REGOODNO DESC"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public int WhetherUpperOrEqualZero(string no)
        {
            string query = "SELECT COUNT(ID) FROM PRODAILYREP140820 WHERE REGOODNO='" + no + "'";
            return Convert.ToInt32(Supplier.Data.Extensions.DbHelper.ExecuteScalar(query));
        }
        
        public int UpdateNumRemark(string id, int num, string groupNo, string makeNo, string actuallNum, string reason,
            string unusualTime, string remark, string actMan, int tag,string returnNo,string txtNumPer,string txtLength,
            string txtWidth,string txtHeight,string txtNumBox,string txtGrossWeight,string txtNetWeight,string txtCusPO)
        {
            System.Collections.ArrayList list = new System.Collections.ArrayList();
            string wherSql = (tag == 0) ? "FINISHNUM=FINISHNUM+" + num + ",ACTUALLYMAN=" + actMan : "PLANNUM=" + num;
            string sql01 = "UPDATE PLANCONFIG140808 SET " + wherSql + ",REMARK='" + remark + "' WHERE ID=" + id;
            string sql02 = "INSERT INTO PRODAILYREP140820 VALUES(" + id + ",'" + DateTime.Today.ToString("yyyy-MM-dd") + "','" +
                groupNo + "','" + makeNo + "'," + actuallNum + "," + unusualTime + ",'" + reason + "','" + remark + "','" +
                returnNo + "','N'," + txtNumPer + "," + txtLength + "," + txtWidth + "," + txtHeight + "," + txtNumBox + "," +
                txtGrossWeight + "," + txtNetWeight + ",'" + txtCusPO + "','N')";
            list.Add(sql01);
            if (tag == 0)
            {
                list.Add(sql02);
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(list);
        }

        #endregion

        #region 生产日报表
        public DataTable ProduceDailyReport(string dep, string date)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@dep", SqlDbType.VarChar, 3),
                new SqlParameter("@date", SqlDbType.VarChar, 10)
            };
            array[0].Value = dep;
            array[1].Value = date;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("produceDailyRep140821", array).Tables[0];
        }
        #endregion

        #region 产品入库单打印
        public DataTable ProducePrint(string line, string startDate,string endDate,string tag,string proType)
        {
            SqlParameter[] parms = new SqlParameter[]
            {
                new SqlParameter("@line",line),
                new SqlParameter("@startDate",startDate),
                new SqlParameter("@endDate",endDate),
                new SqlParameter("@tag",tag),
                new SqlParameter("@prdType",proType)
            };
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("productPrint140822", parms).Tables[0];
        }

        public DataTable FinishedProductBill(string keyValue)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@noList", SqlDbType.VarChar, 1000)
            };
            array[0].Value = keyValue;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("productPrintBill140822", array).Tables[0];
        }

        public DataTable PartiallyPreparedProductBill(string keyValue)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@noList", SqlDbType.VarChar, 1000)
            };
            array[0].Value = keyValue;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("productMiniPrintBill170306", array).Tables[0];
        }

        public int PrintTag(string REGOODNO,string ProType)
        {
            string sql = string.Concat("UPDATE A SET A.PRINTTAG='Y' FROM", "(",
                   "SELECT PRODUCEDATE,GROUPNO,MONO,REGOODNO,PRINTTAG FROM PRODAILYREP140820",
                   ") A INNER JOIN", "(", "SELECT MO_NO,CASE WHEN MRP_NO LIKE '%P' THEN 1 WHEN MRP_NO LIKE '%C' THEN 1 ELSE 2 END AS KND FROM MF_MO",
                   ") B ON A.MONO=B.MO_NO WHERE A.REGOODNO='" + REGOODNO + "' AND A.PRINTTAG='N' AND B.KND='" + ProType + "'");
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }
        #endregion

        #region 菲律宾物料交接表打印

        public DataTable TLPProducePrint(string startDate, string endDate)
        {
            try
            {
                string str = string.Concat(new object[]
                {
                    @"SELECT DISTINCT PRODUCEDATE,PONO,TLPPRINTTAG FROM proDailyRep140820 
                    WHERE PRODUCEDATE>='",
                    startDate
                    ,"' AND PRODUCEDATE<='",
                    endDate
                    ,"'AND PRINTTAG = 'Y' AND PONo LIKE 'VCB%' OR PONo LIKE'MDN%' "
                });
                DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str);
                return table;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public DataTable TLPProductBill(string keyValue)
        {
            try
            {
                string sql = string.Format(@"
                SELECT DISTINCT A.ID, A.GROUPNO, A.PRODUCEDATE, A.REGOODNO, B.MRP_NO, C.NAME_ENG, 
                CONVERT(VARCHAR(8000), C.SPC) SPC, C.UT, convert(INT, A.ACTUALLYNUM) AS ACTUALLYNUM, 
                A.PERBOXNUM AS COUNT1, A.BOXES AS PCSNUM, A.GROSSWEIGHT AS GROWEI, A.NETWEIGHT AS NETWEI, 
                A.BOXLENGTH AS LONG, A.BOXWIDTH AS WIDTH, A.BOXHEIGHT AS HIGH, A.MONO, A.PONO, CONVERT(VARCHAR(100), A.REMARK)  REMARK
                FROM (
                    SELECT ID, MONO, ACTUALLYNUM, GROUPNO, PRODUCEDATE, REGOODNO, PERBOXNUM, BOXES, 
                    GROSSWEIGHT, NETWEIGHT, BOXLENGTH, BOXWIDTH, BOXHEIGHT, PONO , REMARK
                    FROM PRODAILYREP140820 WHERE PONo IN (select col from [dbo].[f_split]('{0}',','))
                ) A LEFT JOIN ( SELECT MO_NO, MRP_NO, SO_NO, EST_ITM FROM MF_MO
                ) B ON A.MONO = B.MO_NO LEFT JOIN (
                    SELECT PRD_NO, NAME_ENG, UT, SPC FROM PRDT
                ) C ON B.MRP_NO = C.PRD_NO 
                LEFT JOIN 
                (SELECT OS_NO, ITM, AIROF FROM TF_POS_Z) D ON B.SO_NO = D.OS_NO AND B.EST_ITM = D.ITM 
                LEFT JOIN (
                    SELECT A.OS_NO, A.ITM, A.CUS_OS_NO, A.PRD_NO, B.AIROF  
                    FROM TF_POS A LEFT JOIN (SELECT OS_NO, ITM, AIROF FROM TF_POS_Z) B 
                    ON B.OS_NO = A.OS_NO AND B.ITM = A.ITM 
                ) E ON A.PONO = E.CUS_OS_NO AND B.MRP_NO = E.PRD_NO
                WHERE B.MRP_NO LIKE '%P' OR B.MRP_NO LIKE '%C' 
                ORDER BY A.REGOODNO,B.MRP_NO,A.ID",
                 keyValue.Replace("'", "''"));  
                DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
                return table;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int TLPPrintTag(string PONO)
        {
            string sql = string.Concat("UPDATE PRODAILYREP140820 SET TLPPRINTTAG='Y' WHERE PONO='" + PONO + "'");
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sql);
        }

        public int UpdateTLPRemark(List<ProductionPlan> list)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in list)
            {
                sb.Append($"UPDATE PRODAILYREP140820 SET REMARK = '{item.REMARK}' WHERE ID =" + item.ID+";");
            }
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(sb.ToString());
        }
        
        #endregion
    }
}
