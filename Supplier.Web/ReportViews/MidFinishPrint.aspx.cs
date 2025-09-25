using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Supplier.Web.ReportViews
{
    public partial class MidFinishPrint : System.Web.UI.Page
    {
        List<ReportDataSource> subDataSource = new List<ReportDataSource>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string noList = Request.QueryString["keyValue"];
                string connstr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;
                SqlConnection sqlConn = new SqlConnection(connstr);
                sqlConn.Open();
                DataSet dataSet = new DataSet();
                SqlCommand cmd = new SqlCommand("productMiniPrintBill170306", sqlConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@noList", SqlDbType.VarChar, 1000);
                cmd.Parameters["@noList"].Value = noList;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dataSet, "DataSet5");

                DataTable table = dataSet.Tables[0];
                DataTable dt = new DataTable();
                var query = (from g in table.AsEnumerable()
                group g by new { t1 = g.Field<string>("REGOODNO"), t2 = g.Field<string>("GROUPNO"), t3 = g.Field<DateTime>("PRODUCEDATE") } into companys
                select new { REGOODNO = companys.Key.t1, GROUPNO = companys.Key.t2, PRODUCEDATE = companys.Key.t3 });

                PropertyInfo[] props = null;

                foreach (var item in query){
                    if (props == null) //尚未初始化
                    {                    
                        Type t = item.GetType();
                        props = t.GetProperties();
                        foreach (PropertyInfo pi in props)
                        {
                            Type colType = pi.PropertyType;
                            //針對Nullable<>特別處理
                            if (colType.IsGenericType && colType.GetGenericTypeDefinition() == typeof(Nullable<>))
                            {
                                colType = colType.GetGenericArguments()[0];
                            }
                            //建立欄位
                            dt.Columns.Add(pi.Name, colType);
                        }
                    }
                    DataRow row = dt.NewRow();
                    foreach (PropertyInfo pi in props)
                    {
                        row[pi.Name] = pi.GetValue(item, null) ?? DBNull.Value;
                    }
                    dt.Rows.Add(row);
                }
                List<ReportDataSource> reportDataSource = new List<ReportDataSource>();
                List<string> subDataList = new List<string>();

                reportDataSource.Add(new ReportDataSource("DataSet5", dataSet.Tables[0]));
                reportDataSource.Add(new ReportDataSource("DataSet4", dt));
                subDataList.Add("DataSet5");

                //为主报表加数据源
                foreach (ReportDataSource re in reportDataSource)
                {
                    ReportViewer1.LocalReport.DataSources.Add(re);
                    if (subDataList.Contains(re.Name))
                    {
                        subDataSource.Add(re);
                        continue;
                    }
                }

                //设置ReportViewer进行事件订阅
                ReportViewer1.LocalReport.SubreportProcessing +=
                     new SubreportProcessingEventHandler(SubreportProcessingEventHandler);

                ReportViewer1.ShowPrintButton = true;
                ReportViewer1.ShowFindControls = false;
                ReportViewer1.ShowRefreshButton = true;
                ReportViewer1.ShowPageNavigationControls = true;
                ReportViewer1.ShowDocumentMapButton = true;
                ReportViewer1.ShowPromptAreaButton = true;
                ReportViewer1.ShowParameterPrompts = false;
                ReportViewer1.LocalReport.Refresh();

                da.Dispose();
                cmd.Dispose();
                sqlConn.Close();
            }
         
        }

        /// <summary>
        /// 为子报表加数据源
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void SubreportProcessingEventHandler(object sender, SubreportProcessingEventArgs e)
        {
            foreach (var ReportDataSource in subDataSource)
            {
                e.DataSources.Add(ReportDataSource);
            }
        }
    }
}