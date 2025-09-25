/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Data;
using System.IO;
using System.Text;

namespace Supplier.Code.Excel
{
    public class NPOIExcel
    {
        private string _title;
        private string _sheetName;
        private string _filePath;
        private static object obj = new object();
        /// <summary>
        /// 导出到Excel
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public bool ToExcel(DataTable table)
        {
            FileStream fs = new FileStream(this._filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            IWorkbook workBook = new HSSFWorkbook();
            this._sheetName = this._sheetName.IsEmpty() ? "sheet1" : this._sheetName;
            ISheet sheet = workBook.CreateSheet(this._sheetName);

            //处理表格标题
            IRow row = sheet.CreateRow(0);
            row.CreateCell(0).SetCellValue(this._title);
            sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, table.Columns.Count - 1));
            row.Height = 500;

            ICellStyle cellStyle = workBook.CreateCellStyle();
            IFont font = workBook.CreateFont();
            font.FontName = "微软雅黑";
            font.FontHeightInPoints = 17;
            cellStyle.SetFont(font);
            cellStyle.VerticalAlignment = VerticalAlignment.Center;
            cellStyle.Alignment = HorizontalAlignment.Center;
            row.Cells[0].CellStyle = cellStyle;

            //处理表格列头
            row = sheet.CreateRow(1);
            for (int i = 0; i < table.Columns.Count; i++)
            {
                row.CreateCell(i).SetCellValue(table.Columns[i].ColumnName);
                row.Height = 350;
                sheet.AutoSizeColumn(i);
            }

            //处理数据内容
            for (int i = 0; i < table.Rows.Count; i++)
            {
                row = sheet.CreateRow(2 + i);
                row.Height = 250;
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    row.CreateCell(j).SetCellValue(table.Rows[i][j].ToString());
                    sheet.SetColumnWidth(j, 256 * 15);
                }
            }

            //写入数据流
            workBook.Write(fs);
            fs.Flush();
            fs.Close();

            return true;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        /// <param name="savePath"></param>
        public void Export(DataTable dt, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {

                    IWorkbook workbook;

                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }

                    if (workbook == null)
                    {
                        return;
                    }

                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dt.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dt.TableName);

                    StringBuilder strbu = new StringBuilder();
                    IFont font = workbook.CreateFont();
                    font.FontName = "宋体";
                    ICellStyle dateStyle = workbook.CreateCellStyle();
                    dateStyle.Alignment = HorizontalAlignment.Center;
                    dateStyle.SetFont(font);
                    dateStyle.WrapText = true;
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Center;
                    style12.SetFont(font);
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    ICellStyle style3 = workbook.CreateCellStyle();
                    style3.Alignment = HorizontalAlignment.Left;
                    style3.SetFont(font);
                    int[] arrColWidth = new int[dt.Columns.Count];

                    foreach (DataColumn item in dt.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            int intTemp = 0;
                            if (dt.Columns[j].DataType.FullName == "System.DateTime" && !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                intTemp = Encoding.GetEncoding(936).GetBytes(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd")).Length;
                            else if ((dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32")&& !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                intTemp = Encoding.GetEncoding(936).GetBytes(double.Parse(dt.Rows[i][j].ToString()).ToString()).Length;
                            else
                                intTemp = Encoding.GetEncoding(936).GetBytes(dt.Rows[i][j].ToString()).Length;
                            if (intTemp > 15)
                            {
                                intTemp = 15;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp;
                            }
                        }
                    }
                 
                    IRow row = sheet.CreateRow(0);
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dt.Columns[i].ColumnName);
                        sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        cell.CellStyle = dateStyle;
                    }

                   
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 1);
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if ((dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32")&& dt.Columns[j].ColumnName != "标准工时(H)")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(double.Parse(dt.Rows[i][j].ToString()));
                                }
                                cell.CellStyle = style12;
                            }
                            else if (dt.Columns[j].DataType.FullName == "System.DateTime" && !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                            {
                                cell.CellStyle = dateStyle;
                                cell.SetCellValue(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                            }
                            else
                            {
                                cell.SetCellValue(dt.Rows[i][j].ToString());
                                cell.CellStyle = style3;
                            }
                        }
                    }

                    #endregion
 
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public void ExportBOM(DataTable dt, DataTable head, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {

                    IWorkbook workbook;

                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }
                    
                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dt.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dt.TableName);

                    #region 样式
                    #region 无背景色
                    IFont font = workbook.CreateFont();
                    font.FontName = "宋体";
                    ICellStyle dateStyle = workbook.CreateCellStyle();
                    dateStyle.Alignment = HorizontalAlignment.Center;
                    dateStyle.BorderTop = BorderStyle.Thin;
                    dateStyle.BorderRight = BorderStyle.Thin;
                    dateStyle.BorderLeft = BorderStyle.Thin;
                    dateStyle.BorderBottom = BorderStyle.Thin;
                    dateStyle.SetFont(font);
                    dateStyle.WrapText = true;

                    ICellStyle numStyle = workbook.CreateCellStyle();
                    numStyle.Alignment = HorizontalAlignment.Right;
                    numStyle.SetFont(font);
                    numStyle.BorderTop = BorderStyle.Thin;
                    numStyle.BorderRight = BorderStyle.Thin;
                    numStyle.BorderLeft = BorderStyle.Thin;
                    numStyle.BorderBottom = BorderStyle.Thin;


                    ICellStyle footStyle = workbook.CreateCellStyle();
                    footStyle.SetFont(font);
                    footStyle.Alignment = HorizontalAlignment.Right;
                    footStyle.BorderTop = BorderStyle.Thin;
                    footStyle.BorderRight = BorderStyle.Thin;
                    footStyle.BorderLeft = BorderStyle.Thin;
                    footStyle.BorderBottom = BorderStyle.Thin;
                    footStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    #endregion


                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.FillBackgroundColor = HSSFColor.Red.Index;
                    cellStyle.FillPattern = FillPattern.SolidForeground;
                    #endregion

                    #region 表头
                    IRow headRow = sheet.CreateRow(0);
                    ICell headCell0 = headRow.CreateCell(0);
                    headCell0.SetCellValue("商品编码：" + head.Rows[0][0].ToString());
                    ICell headCell2 = headRow.CreateCell(4);
                    headCell2.SetCellValue("版本号："+ head.Rows[0][1].ToString());

                    IRow headRow1 = sheet.CreateRow(1);
                    ICell headCell1 = headRow1.CreateCell(0);
                    headCell1.SetCellValue("商品名称：" + head.Rows[0][2].ToString());
                    ICell headCell5 = headRow1.CreateCell(4);
                    headCell5.SetCellValue("产品型号：" + head.Rows[0][3].ToString());
                    #endregion

                    #region 表身
                    int[] arrColWidth = new int[dt.Columns.Count];

                    foreach (DataColumn item in dt.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            int intTemp = 0;
                            if (dt.Columns[j].DataType.FullName == "System.DateTime" && !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                intTemp = Encoding.GetEncoding(936).GetBytes(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd")).Length;
                            else if ((dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32") && !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                intTemp = Encoding.GetEncoding(936).GetBytes(double.Parse(dt.Rows[i][j].ToString()).ToString()).Length;
                            else
                                intTemp = Encoding.GetEncoding(936).GetBytes(dt.Rows[i][j].ToString()).Length;
                            if (intTemp > 15)
                            {
                                intTemp = 15;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp;
                            }
                        }
                    }

                    IRow row = sheet.CreateRow(3);
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dt.Columns[i].ColumnName);
                        sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        cell.CellStyle = dateStyle;
                    }

                    int num = 4;

                    string moneyFlag = "￥";

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + num);
                        #region 整行样式
                        ICellStyle style12 = workbook.CreateCellStyle();
                        style12.Alignment = HorizontalAlignment.Right;
                        style12.SetFont(font);
                        style12.BorderTop = BorderStyle.Thin;
                        style12.BorderRight = BorderStyle.Thin;
                        style12.BorderLeft = BorderStyle.Thin;
                        style12.BorderBottom = BorderStyle.Thin;
                        
                        ICellStyle style3 = workbook.CreateCellStyle();
                        style3.Alignment = HorizontalAlignment.Left;
                        style3.BorderTop = BorderStyle.Thin;
                        style3.BorderRight = BorderStyle.Thin;
                        style3.BorderLeft = BorderStyle.Thin;
                        style3.BorderBottom = BorderStyle.Thin;
                        style3.SetFont(font);

                        ICellStyle numberStyle = workbook.CreateCellStyle();
                        numberStyle.Alignment = HorizontalAlignment.Right;
                        numberStyle.SetFont(font);
                        numberStyle.BorderTop = BorderStyle.Thin;
                        numberStyle.BorderRight = BorderStyle.Thin;
                        numberStyle.BorderLeft = BorderStyle.Thin;
                        numberStyle.BorderBottom = BorderStyle.Thin;
                        #endregion
                        if (DBNull.Value.Equals(dt.Rows[i][10]))
                        {
                            style12.FillForegroundColor = HSSFColor.LightYellow.Index;
                            style3.FillForegroundColor = HSSFColor.LightYellow.Index;
                            numberStyle.FillForegroundColor = HSSFColor.LightYellow.Index;
                            style12.FillPattern = FillPattern.SolidForeground;
                            style3.FillPattern = FillPattern.SolidForeground;
                            numberStyle.FillPattern = FillPattern.SolidForeground;
                        }
                        if(!DBNull.Value.Equals(dt.Rows[i][10]) && dt.Rows[i][12].ToString()!= "人民币")
                        {
                            style12.FillForegroundColor = HSSFColor.LightBlue.Index;
                            style3.FillForegroundColor = HSSFColor.LightBlue.Index;
                            numberStyle.FillForegroundColor = HSSFColor.LightBlue.Index;
                            style12.FillPattern = FillPattern.SolidForeground;
                            style3.FillPattern = FillPattern.SolidForeground;
                            numberStyle.FillPattern = FillPattern.SolidForeground;
                        }
                        switch (dt.Rows[i][12].ToString())
                        {
                            case "人民币":
                                moneyFlag = "￥";
                                break;
                            case "欧元":
                                moneyFlag = "€";
                                break;
                            case "美元":
                                moneyFlag = "$";
                                break;
                            case "丹麦币":
                                moneyFlag = "kr";
                                break;
                            case "港币":
                                moneyFlag = "HK$";
                                break;
                            default:
                                moneyFlag = "￥";
                                break;
                        }
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                          
                            if (j == 11) {
                                string CellFormula = "J" + (i + num +1) + "*K" + (i + num + 1) + "";
                                cell.CellStyle = style12;
                                cell.SetCellFormula(CellFormula);
                            }
                            else if (dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32" ||dt.Columns[j].ColumnName == "工时")
                            {
                                IDataFormat dataformat0 = workbook.CreateDataFormat();
                                if (dt.Columns[j].ColumnName!="用量"&&dt.Columns[j].ColumnName!="工时")
                                {
                                    if (!DBNull.Value.Equals(dt.Rows[i][j]))
                                    {
                                        cell.SetCellType(CellType.Numeric);
                                        cell.SetCellValue(double.Parse(dt.Rows[i][j].ToString()));
                                        cell.CellStyle = style12;
                                        cell.CellStyle.DataFormat = dataformat0.GetFormat(moneyFlag + "0.00");
                                    }
                                    else { cell.CellStyle = style3; }
                                }
                                else {
                                    if (!DBNull.Value.Equals(dt.Rows[i][j]))
                                    {
                                        cell.SetCellValue(double.Parse(dt.Rows[i][j].ToString()));
                                        cell.CellStyle = numberStyle;
                                    }
                                    else { cell.CellStyle = style3; }
                                }
                            }
                            else
                            {
                                cell.SetCellValue(DBNull.Value.Equals(dt.Rows[i][j])?null: dt.Rows[i][j].ToString());
                                cell.CellStyle = style3;
                            }
                        }
                    }

                    #endregion

                    #region 表尾

                    IDataFormat dataformat = workbook.CreateDataFormat();
                    int foot = num + dt.Rows.Count;
                    int foot1 = foot + 1;
                    var footRow0 = sheet.CreateRow(foot);
                    var footCell0= footRow0.CreateCell(0);
                    footCell0.SetCellValue("装配费用：");
                    footCell0.CellStyle = footStyle;
                    var timeCell = footRow0.CreateCell(9);
                    if(!DBNull.Value.Equals(head.Rows[0][4]))
                    {
                        timeCell.SetCellValue(double.Parse(head.Rows[0][4].ToString()));
                        timeCell.CellStyle = numStyle;
                       // timeCell.CellStyle.DataFormat = dataformat.GetFormat(moneyFlag + "0.00");
                    }
                    var footCell2 = footRow0.CreateCell(10);
                    footCell2.SetCellValue(0.3);
                    footCell2.CellStyle = footStyle;
                    footCell2.CellStyle.DataFormat = dataformat.GetFormat(moneyFlag + "0.00");
                    var footCell3 = footRow0.CreateCell(11);
                    string CellFormulaString = "J" + foot1 + "*K" + foot1 + "";
                    footCell3.CellStyle = footStyle;
                    footCell3.SetCellFormula(CellFormulaString);
                    footCell3.CellStyle.DataFormat = dataformat.GetFormat(moneyFlag + "0.00");

                    var footRow1 = sheet.CreateRow(foot + 1);
                    var footCell1 = footRow1.CreateCell(0);
                    footCell1.SetCellValue("合计：");
                    footCell1.CellStyle = footStyle;
                    var totalCell = footRow1.CreateCell(11);
                    ICellStyle style = workbook.CreateCellStyle();
                    style.Alignment = HorizontalAlignment.Right;
                    style.SetFont(font);
                    style.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    style.BorderTop = BorderStyle.Thin;
                    style.BorderRight = BorderStyle.Thin;
                    style.BorderLeft = BorderStyle.Thin;
                    style.BorderBottom = BorderStyle.Thin;
                    totalCell.CellStyle = style;
                    string CellFormulaString1 = "sum(L5:L" + foot1 + ")";
                    sheet.GetRow(foot1).GetCell(11).SetCellFormula(CellFormulaString1);
                    sheet.GetRow(foot1).GetCell(11).CellStyle.DataFormat= dataformat.GetFormat(moneyFlag + "0.00");

                    CellRangeAddress region1 = new CellRangeAddress(foot, foot, 0, 8);
                    CellRangeAddress region2 = new CellRangeAddress(foot1, foot1, 0, 10);
                    sheet.AddMergedRegion(region1);
                    sheet.AddMergedRegion(region2);

                    ((HSSFSheet)sheet).SetEnclosedBorderOfRegion(region1, BorderStyle.Thin, NPOI.HSSF.Util.HSSFColor.Black.Index);
                    ((HSSFSheet)sheet).SetEnclosedBorderOfRegion(region2, BorderStyle.Thin, NPOI.HSSF.Util.HSSFColor.Black.Index);

                    for (int j = 12; j < 17; j++)
                    {
                        var cell = footRow0.CreateCell(j);
                        cell.CellStyle = footStyle;
                    }
                    for (int j = 12; j < 17; j++)
                    {
                        var cell = footRow1.CreateCell(j);
                        cell.CellStyle = footStyle;
                    }


                    #endregion

                    #endregion

                    if (File.Exists(savePath))
                    {
                        FileInfo file = new FileInfo(savePath);
                        file.Delete();
                    }

                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }


        /// <summary>
        /// 导出入库成品打印
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        /// <param name="savePath"></param>
        public void ExportPrint(DataTable dt, string fileName, string savePath)
        {
            lock (obj) {
                try
                {
                    IWorkbook workbook;

                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }

                    if (workbook == null)
                    {
                        return;
                    }

                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dt.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dt.TableName);

                    StringBuilder strbu = new StringBuilder();

                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 15;
                    cellStyle.SetFont(font);

                    ICellStyle dateStyle = workbook.CreateCellStyle();
                    dateStyle.Alignment = HorizontalAlignment.Left;
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Left;
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    int[] arrColWidth = new int[dt.Columns.Count];

                    foreach (DataColumn item in dt.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(dt.Rows[i][j].ToString()).Length;
                            if (intTemp > 20)
                            {
                                intTemp = 20;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp;
                            }
                        }
                    }

                    IRow row0 = sheet.CreateRow(0);
                    row0.HeightInPoints = 30;//行高
                    ICell cell0 = row0.CreateCell(0);
                    cell0.SetCellValue("广州雄义精密五金有限公司");
                    cell0.CellStyle = cellStyle;

                    IRow row11 = sheet.CreateRow(1);
                    row11.HeightInPoints = 30;//行高
                    ICell cell11 = row11.CreateCell(0);
                    cell11.SetCellValue("入库明细表");
                    cell11.CellStyle = cellStyle;

                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dt.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, dt.Columns.Count - 1));

                    //表头  
                    IRow row = sheet.CreateRow(2);
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dt.Columns[i].ColumnName);
                        sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        cell.CellStyle = dateStyle;
                    }

                    //数据  
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 3);
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if (dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(dt.Rows[i][j].ToDouble());
                                    cell.CellStyle = style12;
                                }
                            }
                            else if (dt.Columns[j].DataType.FullName == "System.DateTime" && !string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                            {
                                cell.SetCellValue(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                                cell.CellStyle = dateStyle;
                            }
                            else
                            {
                                cell.SetCellValue(dt.Rows[i][j].ToString());
                                cell.CellStyle = dateStyle;
                            }
                        }
                    }

                    #endregion

                    //转为字节数组  
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();
                    //保存为Excel文件
                    //创建文件
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            } 
        }
        
        public void ExportPartialPrint(DataTable dt, string title, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {
                    IWorkbook workbook;

                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }

                    if (workbook == null)
                    {
                        return;
                    }

                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dt.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dt.TableName);

                    StringBuilder strbu = new StringBuilder();

                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 15;
                    cellStyle.SetFont(font);

                    ICellStyle commStyle = workbook.CreateCellStyle();
                    commStyle.Alignment = HorizontalAlignment.Center;//普通格式

                    ICellStyle dateStyle = workbook.CreateCellStyle();
                    dateStyle.Alignment = HorizontalAlignment.Left;
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Left;
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    ICellStyle rightStyle = workbook.CreateCellStyle();
                    rightStyle.Alignment = HorizontalAlignment.Right;

                    ICellStyle borderStyle = workbook.CreateCellStyle();
                    borderStyle.Alignment = HorizontalAlignment.Left;
                    borderStyle.BorderTop = BorderStyle.Thin;
                    borderStyle.BorderRight = BorderStyle.Thin;
                    borderStyle.BorderLeft = BorderStyle.Thin;
                    borderStyle.BorderBottom = BorderStyle.Thin;
                    borderStyle.WrapText = true;

                    ICellStyle borderNumStyle = workbook.CreateCellStyle();
                    borderNumStyle.Alignment = HorizontalAlignment.Left;
                    borderNumStyle.BorderTop = BorderStyle.Thin;
                    borderNumStyle.BorderRight = BorderStyle.Thin;
                    borderNumStyle.BorderLeft = BorderStyle.Thin;
                    borderNumStyle.BorderBottom = BorderStyle.Thin;
                    borderNumStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");

                    IRow row0 = sheet.CreateRow(0);
                    row0.HeightInPoints = 30;//行高
                    ICell cell0 = row0.CreateCell(0);
                    cell0.SetCellValue("广州雄义精密五金有限公司");
                    cell0.CellStyle = cellStyle;

                    IRow row11 = sheet.CreateRow(1);
                    row11.HeightInPoints = 25;//行高
                    ICell cell11 = row11.CreateCell(0);
                    cell11.SetCellValue(title);
                    cell11.CellStyle = cellStyle;

                    IRow row2 = sheet.CreateRow(2);
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dt.Columns.Count - 4));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, dt.Columns.Count - 4));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 0, 1));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 2, 4));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 5, 6));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 0, 1));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 2, 4));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 5, 6));
                    ICell cell21 = row2.CreateCell(0);
                    ICell cell22 = row2.CreateCell(2);
                    ICell cell23 = row2.CreateCell(5);
                    cell21.SetCellValue("生产单位：" + dt.Rows[0][1].ToString());
                    cell22.SetCellValue("入库日期：" + DateTime.Parse(dt.Rows[0][3].ToString()).ToString("yyyy-MM-dd"));
                    cell23.SetCellValue("NO：" + dt.Rows[0][4].ToString());
                    cell21.CellStyle = dateStyle;
                    cell22.CellStyle = dateStyle;
                    cell23.CellStyle = dateStyle;

                    IRow rowz = sheet.CreateRow(dt.Rows.Count + 4);
                    ICell cellz1 = rowz.CreateCell(0);
                    ICell cellz2 = rowz.CreateCell(2);
                    ICell cellz3 = rowz.CreateCell(5);
                    cellz1.SetCellValue("制单:");
                    cellz2.SetCellValue("QC:");
                    cellz3.SetCellValue("仓库:");
                    cellz1.CellStyle = dateStyle;
                    cellz2.CellStyle = dateStyle;
                    cellz3.CellStyle = dateStyle;

                    dt.Columns.Remove("生产单位");
                    dt.Columns.Remove("入库日期");
                    dt.Columns.Remove("NO");
                    int[] arrColWidth = new int[dt.Columns.Count];

                    foreach (DataColumn item in dt.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(dt.Rows[i][j].ToString()).Length;
                            if (intTemp > 20)
                            {
                                intTemp = 20;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp + 1;
                            }
                        }
                    }
                    //表头  
                    IRow row = sheet.CreateRow(3);
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dt.Columns[i].ColumnName);
                        sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        cell.CellStyle = borderStyle;
                    }
                    //数据  
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 4);
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if (dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(dt.Rows[i][j].ToDouble());
                                }
                                cell.CellStyle = borderNumStyle;
                            }
                            else if (dt.Columns[j].DataType.FullName == "System.DateTime")
                            {
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                                }
                                cell.CellStyle = borderStyle;
                            }
                            else
                            {
                                cell.SetCellValue(dt.Rows[i][j].ToString());
                                cell.CellStyle = borderStyle;
                            }
                        }
                    }

                    #endregion

                    //转为字节数组  
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();
                    //保存为Excel文件
                    //创建文件
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }
        /// <summary>
        /// 导出入库打印
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        /// <param name="savePath"></param>
        public void ExportFinishPrint(DataTable dt,string title, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {
                    IWorkbook workbook;

                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }

                    if (workbook == null)
                    {
                        return;
                    }

                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dt.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dt.TableName);

                    StringBuilder strbu = new StringBuilder();

                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 15;
                    cellStyle.SetFont(font);

                    ICellStyle commStyle = workbook.CreateCellStyle();
                    commStyle.Alignment = HorizontalAlignment.Center;//普通格式

                    ICellStyle dateStyle = workbook.CreateCellStyle();
                    dateStyle.Alignment = HorizontalAlignment.Left;
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Left;
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");
                    ICellStyle rightStyle = workbook.CreateCellStyle();
                    rightStyle.Alignment = HorizontalAlignment.Right;

                    ICellStyle borderStyle = workbook.CreateCellStyle();
                    borderStyle.Alignment = HorizontalAlignment.Left;
                    borderStyle.BorderTop = BorderStyle.Thin;
                    borderStyle.BorderRight = BorderStyle.Thin;
                    borderStyle.BorderLeft = BorderStyle.Thin;
                    borderStyle.BorderBottom = BorderStyle.Thin;
                    borderStyle.WrapText = true;

                    ICellStyle borderNumStyle = workbook.CreateCellStyle();
                    borderNumStyle.Alignment = HorizontalAlignment.Left;
                    borderNumStyle.BorderTop = BorderStyle.Thin;
                    borderNumStyle.BorderRight = BorderStyle.Thin;
                    borderNumStyle.BorderLeft = BorderStyle.Thin;
                    borderNumStyle.BorderBottom = BorderStyle.Thin;
                    borderNumStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");

                    IRow row0 = sheet.CreateRow(0);
                    row0.HeightInPoints = 30;//行高
                    ICell cell0 = row0.CreateCell(0);
                    cell0.SetCellValue("广州雄义精密五金有限公司");
                    cell0.CellStyle = cellStyle;

                    IRow row11 = sheet.CreateRow(1);
                    row11.HeightInPoints = 25;//行高
                    ICell cell11 = row11.CreateCell(0);
                    cell11.SetCellValue(title);
                    cell11.CellStyle = cellStyle;

                    IRow row2 = sheet.CreateRow(2);
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dt.Columns.Count - 4));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, dt.Columns.Count - 4));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 0, 2));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 3, 7));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 8, 10));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 0, 2));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 3, 7));
                    sheet.AddMergedRegion(new CellRangeAddress(dt.Rows.Count + 4, dt.Rows.Count + 4, 8, 10));
                    ICell cell21 = row2.CreateCell(0);
                    ICell cell22 = row2.CreateCell(3);
                    ICell cell23 = row2.CreateCell(8);
                    cell21.SetCellValue("生产单位：" + dt.Rows[0][0].ToString());
                    cell22.SetCellValue("入库日期：" + DateTime.Parse(dt.Rows[0][1].ToString()).ToString("yyyy-MM-dd"));
                    cell23.SetCellValue("NO：" + dt.Rows[0][2].ToString());
                    cell21.CellStyle = dateStyle;
                    cell22.CellStyle = dateStyle;
                    cell23.CellStyle = dateStyle;

                    IRow rowz = sheet.CreateRow(dt.Rows.Count + 4);
                    ICell cellz1 = rowz.CreateCell(0);
                    ICell cellz2 = rowz.CreateCell(3);
                    ICell cellz3 = rowz.CreateCell(8);
                    cellz1.SetCellValue("制单:");
                    cellz2.SetCellValue("QC:");
                    cellz3.SetCellValue("仓库:");
                    cellz1.CellStyle = dateStyle;
                    cellz2.CellStyle = dateStyle;
                    cellz3.CellStyle = dateStyle;

                    dt.Columns.Remove("生产单位");
                    dt.Columns.Remove("入库日期");
                    dt.Columns.Remove("NO");
                    int[] arrColWidth = new int[dt.Columns.Count];

                    foreach (DataColumn item in dt.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(dt.Rows[i][j].ToString()).Length;
                            if (intTemp > 20)
                            {
                                intTemp = 20;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp+1;
                            }
                        }
                    }
                    //表头  
                    IRow row = sheet.CreateRow(3);
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dt.Columns[i].ColumnName);
                        sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        cell.CellStyle = borderStyle;
                    }
                    //数据  
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 4);
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if (dt.Columns[j].DataType.FullName == "System.Decimal" || dt.Columns[j].DataType.FullName == "System.Int32")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(dt.Rows[i][j].ToDouble());
                                }
                                cell.CellStyle = borderNumStyle;
                            }
                            else if (dt.Columns[j].DataType.FullName == "System.DateTime")
                            {
                                if (!string.IsNullOrEmpty(dt.Rows[i][j].ToString()))
                                {
                                    cell.SetCellValue(DateTime.Parse(dt.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                                }
                                cell.CellStyle = borderStyle;
                            }
                            else
                            {
                                cell.SetCellValue(dt.Rows[i][j].ToString());
                                cell.CellStyle = borderStyle;
                            }
                        }
                    }

                    #endregion

                    //转为字节数组  
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();
                    //保存为Excel文件
                    //创建文件
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 导出采购单
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        /// <param name="savePath"></param>
        public void ExportPurchase(DataTable dtBody, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {
                    IWorkbook workbook;

                    //XSSFWorkbook 适用XLSX格式，HSSFWorkbook 适用XLS格式
                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }
                    if (workbook == null)
                    {
                        return;
                    }
                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dtBody.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dtBody.TableName);

                    StringBuilder strbu = new StringBuilder();

                    #region 定义单元格样式
                    IDataFormat dataformat = workbook.CreateDataFormat();
                    ICellStyle commStyle = workbook.CreateCellStyle();
                    commStyle.Alignment = HorizontalAlignment.Center;
                    commStyle.VerticalAlignment = VerticalAlignment.Center;
                    commStyle.WrapText = true;
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Center;
                    IDataFormat dataformat0 = workbook.CreateDataFormat();
                    style12.DataFormat = dataformat0.GetFormat("0.0000");
                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 14;
                    cellStyle.SetFont(font);
                    ICellStyle style3 = workbook.CreateCellStyle();
                    IFont font1 = workbook.CreateFont();
                    font1.Color = (Int16)FontColor.Red;
                    style3.SetFont(font1);
                    style3.DataFormat = dataformat.GetFormat("￥0.00"); ;
                    #endregion

                    #region 计算列宽
                    int[] arrColWidth = new int[dtBody.Columns.Count];
                    foreach (DataColumn item in dtBody.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dtBody.Rows.Count; i++)
                    {
                        for (int j = 0; j < dtBody.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(dtBody.Rows[i][j].ToString()).Length;
                            if (intTemp > 10)
                            {
                                intTemp = 10;
                            }
                            if (intTemp > arrColWidth[j])
                            {
                                arrColWidth[j] = intTemp;
                            }
                        }
                    }
                    #endregion

                    #region 标题 
                    IRow row0 = sheet.CreateRow(0);
                    IRow row1 = sheet.CreateRow(1);
                    IRow row2 = sheet.CreateRow(2);
                    IRow row3 = sheet.CreateRow(3);
                    row0.HeightInPoints = 18;
                    row1.HeightInPoints = 18;
                    row2.HeightInPoints = 18;
                    row3.HeightInPoints = 18;
                    ICell cell0 = row0.CreateCell(0);
                    ICell cell1 = row1.CreateCell(0);
                    ICell cell2 = row2.CreateCell(0);
                    ICell cell3 = row3.CreateCell(0);
                    cell0.SetCellValue("广州雄义精密五金有限公司");
                    cell1.SetCellValue("地址：广州市番禺区石基镇塱边村汉塘工业区");
                    cell2.SetCellValue("电话：（020）84556181    传真：（020）84557415");
                    cell3.SetCellValue("采购单");
                    cell0.CellStyle = cellStyle;
                    cell1.CellStyle = cellStyle;
                    cell2.CellStyle = cellStyle;
                    cell3.CellStyle = cellStyle;
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dtBody.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, dtBody.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 0, dtBody.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(3, 3, 0, dtBody.Columns.Count - 1));


                    #endregion

                    #region 填充表头
                    IRow row = sheet.CreateRow(4);
                    for (int i = 0; i < dtBody.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dtBody.Columns[i].ColumnName);
                        if (dtBody.Columns[i].DataType.FullName == "System.Decimal")
                        {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 200);
                        }
                        else {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 300);
                        }
                            
                        cell.CellStyle = commStyle;
                    }
                    #endregion

                    #region  填充表身
                    for (int i = 0; i < dtBody.Rows.Count; i++)
                    {
                        IRow row5 = sheet.CreateRow(i + 5);
                        for (int j = 0; j < dtBody.Columns.Count; j++)
                        {
                            ICell cell = row5.CreateCell(j);
                            if (dtBody.Columns[j].DataType.FullName == "System.Decimal")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (dtBody.Rows[i][j].ToString() == "")
                                {
                                    cell.SetCellValue(0);
                                }
                                else
                                {
                                    cell.SetCellValue(double.Parse(dtBody.Rows[i][j].ToString()));
                                }
                                cell.CellStyle = style12;
                            }
                            else if (dtBody.Columns[j].DataType.FullName == "System.DateTime")
                            {
                                cell.CellStyle = commStyle;
                                cell.SetCellValue(dtBody.Rows[i][j].ToString() == "" ? "" : DateTime.Parse(dtBody.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                            }
                            else
                            {
                                cell.SetCellValue(dtBody.Rows[i][j].ToString());
                                cell.CellStyle = commStyle;
                            }
                        }
                        
                    }

                    #endregion

                    #endregion
                    #region 导出文件
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();//转为字节数组 
                                               //创建文件
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }


        /// <summary>
        /// 导出对账单
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="fileName"></param>
        /// <param name="savePath"></param>
        public void ExportReconciliation(DataTable dtHead, DataTable dtBody,string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {
                    IWorkbook workbook;

                    //XSSFWorkbook 适用XLSX格式，HSSFWorkbook 适用XLS格式
                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }
                    if (workbook == null)
                    {
                        return;
                    }
                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(dtBody.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dtBody.TableName);

                    StringBuilder strbu = new StringBuilder();

                    #region 定义单元格样式
                    IDataFormat dataformat = workbook.CreateDataFormat();
                    ICellStyle commStyle = workbook.CreateCellStyle();
                    commStyle.Alignment = HorizontalAlignment.Center;//普通格式
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Center;
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");//数字格式
                    ICellStyle style22 = workbook.CreateCellStyle();
                    style22.Alignment = HorizontalAlignment.Center;
                    IDataFormat dataformat0 = workbook.CreateDataFormat();
                    style22.DataFormat = dataformat0.GetFormat("0.0000");//HSSFDataFormat.GetBuiltinFormat("0.0000");//保留4位小数
                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 18;
                    cellStyle.SetFont(font);
                    ICellStyle style3 = workbook.CreateCellStyle();
                    IFont font1 = workbook.CreateFont();
                    font1.Color = (Int16)FontColor.Red;
                    style3.SetFont(font1);
                    style3.DataFormat = dataformat.GetFormat("￥0.00"); 
                    #endregion

                    #region 计算列宽
                    int[] arrColWidth = new int[dtBody.Columns.Count];

                    foreach (DataColumn item in dtBody.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < dtBody.Rows.Count; i++)
                    {
                        for (int j = 0; j < dtBody.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(dtBody.Rows[i][j].ToString()).Length;
                            if (intTemp > 20)
                            {
                                intTemp = 20;
                            }
                            if (intTemp > arrColWidth[j])
                                arrColWidth[j] = intTemp;
                            if (j == 0)
                                arrColWidth[j] = 10;
                        }
                    }
                    #endregion

                    #region 标题 
                    IRow row0 = sheet.CreateRow(0);
                    row0.HeightInPoints = 35;//行高
                    ICell cell0 = row0.CreateCell(0);
                    string title = dtHead.Rows[0][0].ToString() + "年" + dtHead.Rows[0][1].ToString() + "月" + dtHead.Rows[0][2].ToString() + "对账单";
                    cell0.SetCellValue(title);
                    cell0.CellStyle = cellStyle;
                    IRow row11 = sheet.CreateRow(1);
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dtBody.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 3));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 4, 6));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 7, 9));
                    ICell cell11 = row11.CreateCell(0);
                    ICell cell12 = row11.CreateCell(4);
                    ICell cell13 = row11.CreateCell(7);
                    string value11 = string.IsNullOrEmpty(dtHead.Rows[0][4].ToString()) ? "对账人：" : "对账人：" + dtHead.Rows[0][4].ToString();
                    string value12 = string.IsNullOrEmpty(dtHead.Rows[0][5].ToString()) ? "确认人：" : "确认人：" + dtHead.Rows[0][5].ToString();
                    cell11.SetCellValue("对账单号：" + dtHead.Rows[0][3].ToString());
                    cell12.SetCellValue(value11);
                    cell13.SetCellValue(value12);
                    cell11.CellStyle = commStyle;
                    cell12.CellStyle = commStyle;
                    cell13.CellStyle = commStyle;
                    #endregion

                    #region 填充表头
                    IRow row = sheet.CreateRow(2);
                    for (int i = 0; i < dtBody.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(dtBody.Columns[i].ColumnName);
                        if (dtBody.Columns[i].DataType.FullName == "System.Decimal")
                        {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 256);
                        }
                        else
                        {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 278);
                        }
                        cell.CellStyle = commStyle;
                    }
                    #endregion

                    #region  填充表身
                    for (int i = 0; i < dtBody.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 3);
                        for (int j = 0; j < dtBody.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if (dtBody.Columns[j].DataType.FullName == "System.Decimal")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (dtBody.Rows[i][j].ToString() == "")
                                {
                                    cell.SetCellValue(0);
                                }
                                else
                                {
                                    cell.SetCellValue(double.Parse(dtBody.Rows[i][j].ToString()));
                                }
                                if (dtBody.Columns[j].ColumnName == "单价")
                                {
                                    cell.CellStyle = style22;
                                }
                                else
                                {
                                    cell.CellStyle = style12;
                                }
                            }
                            else if (dtBody.Columns[j].DataType.FullName == "System.DateTime")
                            {
                                cell.CellStyle = commStyle;
                                cell.SetCellValue(dtBody.Rows[i][j].ToString() == "" ? "" : DateTime.Parse(dtBody.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                            }
                            else
                            {
                                cell.SetCellValue(dtBody.Rows[i][j].ToString());
                                cell.CellStyle = commStyle;
                            }
                        }
                        #region 统计行
                        if (i == dtBody.Rows.Count - 1)
                        {
                            IRow rowCount = sheet.CreateRow(i + 4);
                            ICell cellEnd1 = rowCount.CreateCell(2);
                            ICell cellEnd2 = rowCount.CreateCell(3);
                            ICell cellEnd3 = rowCount.CreateCell(4);
                            ICell cellEnd4 = rowCount.CreateCell(5); ;
                            cellEnd1.SetCellValue("对帐总金额：");
                            cellEnd3.SetCellValue("雄义确认总金额：");
                            cellEnd1.CellStyle = commStyle;
                            cellEnd3.CellStyle = commStyle;
                            cellEnd2.CellStyle = style3;
                            cellEnd4.CellStyle = style3;
                            sheet.SetColumnWidth(2, 16 * 256);
                            sheet.SetColumnWidth(3, 14 * 256);
                            sheet.SetColumnWidth(4, 16 * 256);
                            sheet.SetColumnWidth(5, 14 * 256);
                            string CellFormulaString1 = "sum(H4:H" + (dtBody.Rows.Count + 3) + ")"; //计算表达式
                            string CellFormulaString2 = "sum(I4:I" + (dtBody.Rows.Count + 3) + ")"; //计算表达式
                            sheet.GetRow(dtBody.Rows.Count + 3).GetCell(3).SetCellFormula(CellFormulaString1);
                            sheet.GetRow(dtBody.Rows.Count + 3).GetCell(5).SetCellFormula(CellFormulaString2);
                        }
                        #endregion
                    }

                    #endregion

                    #endregion
                    #region 导出文件
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();//转为字节数组 
                                               //创建文件
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public void ExportFinishPrintExcel(DataTable table,string title, string fileName, string savePath)
        {
            lock (obj)
            {
                try
                {
                    IWorkbook workbook;

                    //XSSFWorkbook 适用XLSX格式，HSSFWorkbook 适用XLS格式
                    string fileExt = Path.GetExtension(fileName).ToLower();

                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook();
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook();
                    }
                    else
                    {
                        workbook = null;
                    }
                    if (workbook == null)
                    {
                        return;
                    }
                    #region 填充数据

                    ISheet sheet = string.IsNullOrEmpty(table.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(table.TableName);

                    StringBuilder strbu = new StringBuilder();

                    #region 定义单元格样式
                    IDataFormat dataformat = workbook.CreateDataFormat();
                    ICellStyle commStyle = workbook.CreateCellStyle();
                    commStyle.Alignment = HorizontalAlignment.Center;//普通格式
                    ICellStyle style12 = workbook.CreateCellStyle();
                    style12.Alignment = HorizontalAlignment.Center;
                    style12.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00");//数字格式
                    ICellStyle style22 = workbook.CreateCellStyle();
                    style22.Alignment = HorizontalAlignment.Center;
                    IDataFormat dataformat0 = workbook.CreateDataFormat();
                    style22.DataFormat = dataformat0.GetFormat("0.0000");//HSSFDataFormat.GetBuiltinFormat("0.0000");//保留4位小数
                    ICellStyle cellStyle = workbook.CreateCellStyle();
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;
                    IFont font = workbook.CreateFont();
                    font.Boldweight = (Int16)FontBoldWeight.Bold;
                    font.FontHeightInPoints = 18;
                    cellStyle.SetFont(font);
                    ICellStyle style3 = workbook.CreateCellStyle();
                    IFont font1 = workbook.CreateFont();
                    font1.Color = (Int16)FontColor.Red;
                    style3.SetFont(font1);
                    style3.DataFormat = dataformat.GetFormat("￥0.00");
                    #endregion

                    #region 计算列宽
                    int[] arrColWidth = new int[table.Columns.Count];

                    foreach (DataColumn item in table.Columns)
                    {
                        arrColWidth[item.Ordinal] = Encoding.GetEncoding(936).GetBytes(item.ColumnName.ToString()).Length;
                    }
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            int intTemp = Encoding.GetEncoding(936).GetBytes(table.Rows[i][j].ToString()).Length;
                            if (intTemp > 20)
                            {
                                intTemp = 20;
                            }
                            if (intTemp > arrColWidth[j])
                                arrColWidth[j] = intTemp;
                            if (j == 0)
                                arrColWidth[j] = 10;
                        }
                    }
                    #endregion

                    #region 标题 
                    IRow row0 = sheet.CreateRow(0);
                    row0.HeightInPoints = 25;//行高
                    ICell cell0 = row0.CreateCell(0);
                    cell0.SetCellValue("广 州 雄 义 精 密 五 金 有 限 公 司");
                    cell0.CellStyle = cellStyle;
                    IRow row00 = sheet.CreateRow(1);
                    row00.HeightInPoints = 25;//行高
                    ICell cell00 = row0.CreateCell(0);
                    cell00.SetCellValue(title);
                    cell00.CellStyle = cellStyle;
                    IRow row11 = sheet.CreateRow(2);
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, table.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, table.Columns.Count - 1));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 0, 3));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 4, 6));
                    sheet.AddMergedRegion(new CellRangeAddress(2, 2, 7, 9));
                    ICell cell11 = row11.CreateCell(0);
                    ICell cell12 = row11.CreateCell(4);
                    ICell cell13 = row11.CreateCell(7);
                    cell11.SetCellValue("生产单位：" + table.Rows[0][3].ToString());
                    cell12.SetCellValue("入库日期：" + table.Rows[0][3].ToString());
                    cell13.SetCellValue("NO：" + table.Rows[0][3].ToString());
                    cell11.CellStyle = commStyle;
                    cell12.CellStyle = commStyle;
                    cell13.CellStyle = commStyle;
                    #endregion

                    #region 填充表头
                    IRow row = sheet.CreateRow(3);
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        ICell cell = row.CreateCell(i);
                        cell.SetCellValue(table.Columns[i].ColumnName);
                        if (table.Columns[i].DataType.FullName == "System.Decimal")
                        {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 256);
                        }
                        else
                        {
                            sheet.SetColumnWidth(i, arrColWidth[i] * 278);
                        }
                        cell.CellStyle = commStyle;
                    }
                    #endregion

                    #region  填充表身
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        IRow row1 = sheet.CreateRow(i + 3);
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            ICell cell = row1.CreateCell(j);
                            if (table.Columns[j].DataType.FullName == "System.Decimal")
                            {
                                cell.SetCellType(CellType.Numeric);
                                if (table.Rows[i][j].ToString() == "")
                                {
                                    cell.SetCellValue(0);
                                }
                                else
                                {
                                    cell.SetCellValue(double.Parse(table.Rows[i][j].ToString()));
                                }
                                cell.CellStyle = style12;
                            }
                            else if (table.Columns[j].DataType.FullName == "System.DateTime")
                            {
                                cell.CellStyle = commStyle;
                                cell.SetCellValue(table.Rows[i][j].ToString() == "" ? "" : DateTime.Parse(table.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
                            }
                            else
                            {
                                cell.SetCellValue(table.Rows[i][j].ToString());
                                cell.CellStyle = commStyle;
                            }
                        }
                    }

                    #endregion


                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 2, table.Rows.Count + 14, 0, 0));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 3, table.Rows.Count + 3, 1, 8));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 3, table.Rows.Count + 3, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 4, table.Rows.Count + 4, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 5, table.Rows.Count + 5, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 6, table.Rows.Count + 6, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 7, table.Rows.Count + 7, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 8, table.Rows.Count + 8, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 9, table.Rows.Count + 9, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 10, table.Rows.Count + 10, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 11, table.Rows.Count + 11, 1, 9));
                    sheet.AddMergedRegion(new CellRangeAddress(table.Rows.Count + 12, table.Rows.Count + 12, 1, 9));

                    #endregion
                    #region 导出文件
                    MemoryStream stream = new MemoryStream();
                    workbook.Write(stream);
                    var buf = stream.ToArray();//转为字节数组 
                    using (FileStream fs = new FileStream(savePath, FileMode.CreateNew, FileAccess.Write))//创建文件
                    {
                        fs.Write(buf, 0, buf.Length);
                        fs.Flush();
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }


        /// <summary>
        /// 导出到Excel
        /// </summary>
        /// <param name="table"></param>
        /// <param name="title"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public bool ToExcel(DataTable table, string title, string sheetName, string filePath)
        {
            this._title = title;
            this._sheetName = sheetName;
            this._filePath = filePath;
            return ToExcel(table);
        }
    }
}
