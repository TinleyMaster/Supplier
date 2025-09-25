/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace Supplier.Data.Extensions
{
    public class DbHelper
    {
        private static string connstring = ConfigurationManager.ConnectionStrings["ZFineDbContext"].ConnectionString;
        public static int ExecuteSqlCommand(string cmdText)
        {
            using (DbConnection conn = new SqlConnection(connstring))
            {
                DbCommand cmd = new SqlCommand();
                PrepareCommand(cmd, conn, null, CommandType.Text, cmdText, null);
                return cmd.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// 获取连接字符串
        /// </summary>
        /// <returns>连接字符串</returns>
        public static string GetSqlConnectionString()
         {
             return ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;
         }

        /// <summary>
        /// 对账连接字符串
        /// </summary>
        /// <returns></returns>
        public static string GetDZSqlConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DZDbContext"].ConnectionString;
        }

        public static string GetQCSqlConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["QCDbContext"].ConnectionString;
        }

        /// <summary>
        /// 封装一个执行的sql 返回受影响的行数
        /// </summary>
        /// <param name="sqlText">执行的sql脚本</param>
        /// <param name="parameters">参数集合</param>
        /// <returns>受影响的行数</returns>
        public static int ExecuteNonQuery(string sqlText, int? isDZ = null, params SqlParameter[] parameters)
         {
            int num = 0;
            string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = sqlText;
                    SqlTransaction sqlTransaction = conn.BeginTransaction();
                    cmd.Transaction = sqlTransaction;
                    try
                    {
                        cmd.Parameters.AddRange(parameters);
                        num=cmd.ExecuteNonQuery();
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        sqlTransaction.Rollback();
                    }
                }
                return num;
            }
        
         }
 
        /// <summary>
        /// 执行sql，返回查询结果中的第一行第一列的值
        /// </summary>
        /// <param name="sqlText">执行的sql脚本</param>
        /// <param name="parameters">参数集合</param>
        /// <returns>查询结果中的第一行第一列的值</returns>
        public static object ExecuteScalar(string sqlText, int? isDZ = null, params SqlParameter[] parameters)
         {
            string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
             using (SqlConnection conn=new SqlConnection(connStr))
             {
                 using (SqlCommand cmd=conn.CreateCommand())
                 {
                     conn.Open();
                     cmd.CommandText = sqlText;
                     cmd.Parameters.AddRange(parameters);
                     return cmd.ExecuteScalar();
                 }
             }
         }

        public static object GetStoredProcedureExecuteScalar(string cmdText, SqlParameter[] ps = null, int? isDZ = null)
        {
            try
            {
                object num=0;
                string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
                using (SqlConnection sqlConnection = new SqlConnection(connStr))
                {
                    sqlConnection.Open();
                    SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
                    SqlCommand cmd = new SqlCommand(cmdText, sqlConnection);
                    cmd.Transaction = sqlTransaction;
                    if (ps != null)
                    {
                        cmd.Parameters.AddRange(ps);
                    }
                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        num = cmd.ExecuteScalar();
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        sqlTransaction.Rollback();
                    }
                    cmd.Dispose();
                }
                return num;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        /// <summary>
        /// 执行sql 返回一个DataTable
        /// </summary>
        /// <param name="sqlText">执行的sql脚本</param>
        /// <param name="parameters">参数集合</param>
        /// <returns>返回一个DataTable</returns>
        public static DataTable ExecuteDataTable(string sqlText, int? isDZ = null, SqlParameter[] parameters=null)
        {
            string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1 ? GetDZSqlConnectionString(): GetQCSqlConnectionString();
            using (SqlDataAdapter adapter =new SqlDataAdapter(sqlText, connStr))
            {
                adapter.SelectCommand.CommandTimeout = 36000;
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
 
        /// <summary>
        /// 执行sql脚本
        /// </summary>
        /// <param name="sqlText">执行的sql脚本</param>
        /// <param name="parameters">参数集合</param>
        /// <returns>返回一个SqlDataReader</returns>
        public static SqlDataReader ExecuteReader(string sqlText, params SqlParameter[] parameters)
         {
             //SqlDataReader要求，它读取数据的时候有，它独占它的SqlConnection对象，而且SqlConnection必须是Open状态
             SqlConnection conn = new SqlConnection(GetSqlConnectionString());//不要释放连接，因为后面还需要连接打开状态
             SqlCommand cmd = conn.CreateCommand();
             conn.Open();
             cmd.CommandText = sqlText;
             cmd.Parameters.AddRange(parameters);
             //CommandBehavior.CloseConnection当SqlDataReader释放的时候，顺便把SqlConnection对象也释放掉
             return cmd.ExecuteReader(CommandBehavior.CloseConnection);  
         }

        /// <summary>
        /// 执行存储过程，或SQL语句，返回DataSet
        /// </summary>
        /// <param name="cmdText">SQL语句或存储过程名称</param>
        /// <param name="type">执行类型</param>
        /// <param name="ps">参数列表</param>
        /// <returns>返回DataSet</returns>
        public  static DataSet GetStoredProcedureDataSet(string cmdText, SqlParameter[] ps= null,int? isDZ = null)
        {
            DataSet ds = new DataSet();
            try
            {
                string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
                using (SqlDataAdapter sda = new SqlDataAdapter(cmdText, connStr))
                {
                    sda.SelectCommand.CommandTimeout = 36000; 
                    if (ps != null)
                    {
                        sda.SelectCommand.Parameters.AddRange(ps);
                    }
                    sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sda.Fill(ds);
                }
                return ds;
            }
            catch (Exception ex)
            {
                ds.Dispose();
                throw (ex);
            }
        }

        
        public static int GetStoredProcedureNonQuery(string cmdText, SqlParameter[] ps = null, int? isDZ = null)
        {
            try
            {
                int num;
                string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
                using (SqlConnection sqlConnection = new SqlConnection(connStr))
                {
                    sqlConnection.Open();
                    SqlCommand cmd = new SqlCommand(cmdText, sqlConnection);
                    if (ps != null)
                    {
                        cmd.Parameters.AddRange(ps);
                    }
                    cmd.CommandType = CommandType.StoredProcedure;
                    num = cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
                return num;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }


        /// <summary>
        /// 执行数组Sql语句
        /// </summary>
        /// <param name="sqlList"></param>
        /// <returns></returns>
        public static int ExecuteNonQuery(ArrayList sqlList, int? isDZ = null)
        {
            int result;
            string connStr = isDZ == null ? GetSqlConnectionString() :isDZ == 1? GetDZSqlConnectionString(): GetQCSqlConnectionString();
            using (SqlConnection sqlConnection = new SqlConnection(connStr))
            {
                int num = 0;
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
                sqlCommand.Transaction = sqlTransaction;
                try
                {
                    for (int i = 0; i < sqlList.Count; i++)
                    {
                        string text = sqlList[i].ToString();
                        if (text.Trim().Length > 1)
                        {
                            sqlCommand.CommandText = text;
                            num += sqlCommand.ExecuteNonQuery();
                        }
                    }
                    sqlTransaction.Commit();
                }
                catch (SqlException ex)
                {
                    sqlTransaction.Rollback();
                    throw;
                }
                finally
                {
                    sqlCommand.Dispose();
                    sqlConnection.Close();
                }
                result = num;
            };
            return result;
        }

        private static void PrepareCommand(DbCommand cmd, DbConnection conn, DbTransaction isOpenTrans, CommandType cmdType, string cmdText, DbParameter[] cmdParms)
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
            cmd.Connection = conn;
            cmd.CommandText = cmdText;
            if (isOpenTrans != null)
                cmd.Transaction = isOpenTrans;
            cmd.CommandType = cmdType;
            if (cmdParms != null)
            {
                cmd.Parameters.AddRange(cmdParms);
            }
        }
        
    }
}
