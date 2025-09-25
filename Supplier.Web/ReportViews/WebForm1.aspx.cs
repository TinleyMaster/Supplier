using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Supplier.Web.Views.Home
{
    public partial class WebForm1 : System.Web.UI.Page
    {

        List<ReportDataSource> subDataSource = new List<ReportDataSource>();
        private IList<Stream> m_streams;
        private int m_currentPageIndex;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string mlNoList = Request.QueryString["keyValue"];
                string connstr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;
                SqlConnection sqlConn = new SqlConnection(connstr);
                sqlConn.Open();
                DataSet dataSet = new DataSet();
                SqlCommand cmdTF = new SqlCommand("pos_TFML141203", sqlConn);
                cmdTF.CommandType = CommandType.StoredProcedure;
                cmdTF.Parameters.Add("@mlNoList", SqlDbType.VarChar, 1800);
                cmdTF.Parameters["@mlNoList"].Value = mlNoList;
                SqlDataAdapter daTF = new SqlDataAdapter(cmdTF);
                daTF.Fill(dataSet, "DataSet1");

                SqlCommand cmdMF = new SqlCommand("pos_MFML141203", sqlConn);
                cmdMF.CommandType = CommandType.StoredProcedure;
                cmdMF.Parameters.Add("@mlNoList", SqlDbType.VarChar, 1800);
                cmdMF.Parameters["@mlNoList"].Value = mlNoList;
                SqlDataAdapter daMF = new SqlDataAdapter(cmdMF);
                
                daMF.Fill(dataSet, "DataSet2");

                DataTable table = dataSet.Tables[1];
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    string used_time = "";
                    if (double.Parse(table.Rows[i]["ZZGS"].ToString() ?? "0") == 0)
                    {
                        used_time = (double.Parse(table.Rows[i]["ZZGS"].ToString() ?? "0") * double.Parse(string.IsNullOrEmpty(table.Rows[i]["used_time"].ToString()) ? "0": table.Rows[i]["used_time"].ToString())).ToString();
                    }
                    else if (double.Parse(table.Rows[i]["ZZGS"].ToString() ?? "0") != 0)
                    {
                        double num1 = double.Parse(table.Rows[i]["uqty"].ToString() ?? "0") * double.Parse(string.IsNullOrEmpty(table.Rows[i]["used_time"].ToString()) ? "0" : table.Rows[i]["used_time"].ToString());
                        double num2 = Math.Round(double.Parse(table.Rows[i]["ZZGS"].ToString() ?? "0"), 2);
                        double num3 = Math.Round(double.Parse(table.Rows[i]["BZGS"].ToString() ?? "0"), 2);
                        used_time = num1 + "组装工时:" + num2 + "包装工时:" + num3;
                    }
                    table.Rows[i]["used_time"] = used_time;
                    table.Rows[i]["uqty"] = Math.Round(double.Parse(table.Rows[i]["uqty"].ToString() ?? "0"), 2);
                }
               
                List<ReportDataSource> reportDataSource = new List<ReportDataSource>();
                List<string> subDataList = new List<string>();
       
                reportDataSource.Add(new ReportDataSource("DataSet1", dataSet.Tables[0]));
                reportDataSource.Add(new ReportDataSource("DataSet2", dataSet.Tables[1]));
                subDataList.Add("DataSet1");
                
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

                var data=ReportViewer1.LocalReport.GetDefaultPageSettings();

                ReportViewer1.ShowPrintButton = true;
                ReportViewer1.ShowFindControls = false;
                ReportViewer1.ShowRefreshButton = true;
                ReportViewer1.ShowPageNavigationControls = true;
                ReportViewer1.ShowDocumentMapButton = true;
                ReportViewer1.ShowPromptAreaButton = true;
                ReportViewer1.ShowParameterPrompts = false;
               
               
                ReportViewer1.ProcessingMode = ProcessingMode.Local;

                LocalReport localReport = ReportViewer1.LocalReport;
                
                ReportViewer1.LocalReport.Refresh();
               

                daTF.Dispose();
                daMF.Dispose();
                cmdTF.Dispose();
                cmdMF.Dispose();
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
        
        private  void Export(LocalReport report)
        {
            string deviceInfo =
              @"<DeviceInfo>
                <OutputFormat>EMF</OutputFormat>
                <PageWidth>8.5in</PageWidth>
                <PageHeight>11in</PageHeight>
                <MarginTop>0.25in</MarginTop>
                <MarginLeft>0.25in</MarginLeft>
                <MarginRight>0.25in</MarginRight>
                <MarginBottom>0.25in</MarginBottom>
            </DeviceInfo>";
            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("PDF", deviceInfo, CreateStream,
               out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;
        }

        private void NBPrint()
        {
            if (m_streams == null || m_streams.Count == 0)
                return;
            PrintDocument printDoc = new PrintDocument();

            if (!printDoc.PrinterSettings.IsValid)
            {
                string msg = String.Format("Can't find printer \"{0}\".", "默认打印机!");
                //MessageBox.Show(msg, "找不到默认打印机");
                return;
            }
            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
            printDoc.Print();
        }
        private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            string filenameext = DateTime.Now.Year.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
            Stream stream = new FileStream(name + "." + fileNameExtension, FileMode.Create);
            m_streams.Add(stream);
            return stream;
        }

        private void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        private void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }


    }
}