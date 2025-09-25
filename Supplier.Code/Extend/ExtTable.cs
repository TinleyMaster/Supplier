/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using System;
using System.Data;

namespace Supplier.Code
{
    public static class ExtTable
    {
        /// <summary>
        /// 获取表里某页的数据
        /// </summary>
        /// <param name="data">表数据</param>
        /// <param name="pageIndex">当前页</param>
        /// <param name="pageSize">分页大小</param>
        /// <param name="allPage">返回总页数</param>
        /// <returns>返回当页表数据</returns>
        public static DataTable GetPage(this DataTable data, int pageIndex, int pageSize, out int allPage)
        {
            allPage = data.Rows.Count / pageSize;
            allPage += data.Rows.Count % pageSize == 0 ? 0 : 1;
            DataTable Ntable = data.Clone();
            int startIndex = pageIndex * pageSize;
            int endIndex = startIndex + pageSize > data.Rows.Count ? data.Rows.Count : startIndex + pageSize;
            if (startIndex < endIndex)
                for (int i = startIndex; i < endIndex; i++)
                {
                    Ntable.ImportRow(data.Rows[i]);
                }
            return Ntable;
        }
        /// <summary>
        /// 根据字段过滤表的内容
        /// </summary>
        /// <param name="data">表数据</param>
        /// <param name="condition">条件</param>
        /// <returns></returns>
        /// 
        public static DataTable GetDataFilter(DataTable data, string condition)
        {
            try
            {
                if (data != null && data.Rows.Count > 0)
                {
                    if (condition == null || condition.Trim() == "")
                    {
                        return data;
                    }
                    else
                    {
                        DataTable newdt = new DataTable();
                        newdt = data.Clone();
                        DataRow[] dr = data.Select(condition);
                        for (int i = 0; i < dr.Length; i++)
                        {
                            newdt.ImportRow((DataRow)dr[i]);
                        }
                        return newdt;
                    }
                }
                else
                {
                    return data;
                }
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }

        public static DataTable GetPriceDataFilter(DataTable data, string condition)
        {
            try
            {
                if (data != null && data.Rows.Count > 0)
                {
                    if (condition == null || condition.Trim() == "")
                    {
                        return data;
                    }
                    else
                    {
                        DataTable newdt = new DataTable();
                        newdt = data.Clone();
                        newdt.Columns[2].DataType = typeof(String);
                        foreach (DataColumn col in newdt.Columns)
                        {
                            if (col.ColumnName == "COUNTNUM")
                            {
                                col.DataType = typeof(String);
                            }
                        }
                        DataRow[] dr = data.Select(condition);
                        for (int i = 0; i < dr.Length; i++)
                        {
                            newdt.ImportRow((DataRow)dr[i]);
                            for (int j = 0; j < newdt.Columns.Count; j++)
                            {
                                if (newdt.Columns[j].ColumnName == "CHANGE_ID")
                                    newdt.Rows[i][j] = newdt.Rows[i][j].ToString() == "1" ? "采购" : newdt.Rows[i][j].ToString() == "3" ? "托工" : "型材";
                                if (newdt.Columns[j].ColumnName == "CWCHKE_ID")
                                    newdt.Rows[i][j] = newdt.Rows[i][j].ToString() == "F" ? "未审核" : newdt.Rows[i][j].ToString() == "N" ? "不通过" : "通过";
                            }
                        }
                        return newdt;
                    }
                }
                else
                {
                    return data;
                }
            }
            catch (System.Exception ex)
            {

                throw;
            }
        
        }
    }
}
