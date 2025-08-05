using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DBBaseLibrary.DBAdapter.Database;

namespace DBBaseLibrary.DBAdapter
{
    public class DatabaseAdapter
    {
        #region Static Methods
        public static DBHelper GetDBHelper(string dbType, string connStr) {
            DBHelper dbHelper = null;
            switch (dbType.ToUpper())
            {
                case "SQLSERVER":
                    dbHelper = new DBHelper(DatabaseTypes.SQLServer, connStr);
                    break;
                case "ORACLE":
                    dbHelper = new DBHelper(DatabaseTypes.Oracle, connStr);
                    break;
                case "SQLLITE":
                    dbHelper = new DBHelper(DatabaseTypes.SQLite, connStr);
                    break;
                case "MYSQL":
                    dbHelper = new DBHelper(DatabaseTypes.MySql, connStr);
                    break;
            }
            return dbHelper;


        }
        /// <summary>
        /// 执行sql语句 带条件
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="connStr"></param>
        /// <param name="sql"></param>
        /// <param name="conditions"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static DataSet QueryWithConditions(string dbType, string connStr, ref string sql, List<string> conditions)
        {
            DBHelper dbHelper = GetDBHelper(dbType,connStr);
           
            if (null!= conditions && conditions.Count > 0)
            {
                if (sql.ToLower().Contains("where"))
                {
                    sql += " And ";
                }
                else
                {
                    sql += " Where ";
                }
                sql += string.Join(" and ", conditions);
            }
            try
            {
                Console.WriteLine(sql);
                return dbHelper.ExecuteQuery(CommandType.Text, sql);
            }
            catch (Exception ex)
            {
                throw new Exception("第三方系统查询错误。sql语句：" + sql + "。" + ex.Message, ex);
            }
        }
        public static DataSet QueryWithConditions(string dbType, string connStr, ref string sql, List<string> conditions,string order)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);

            if (null != conditions && conditions.Count > 0)
            {
                if (sql.ToLower().Contains("where"))
                {
                    sql += " And ";
                }
                else
                {
                    sql += " Where ";
                }
                sql += string.Join(" and ", conditions);
            }
            if (!string.IsNullOrEmpty(order))
            {
                sql += order;
            }
            try
            {
                Console.WriteLine(sql);
                return dbHelper.ExecuteQuery(CommandType.Text, sql);
            }
            catch (Exception ex)
            {
                throw new Exception("第三方系统查询错误。sql语句：" + sql + "。" + ex.Message, ex);
            }
        }
        public static DataSet QueryWithTime(string dbType, string connStr, ref string sql, string order, string timeStr)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            //string sqlString = queryString;
            if (sql.ToLower().Contains("where"))
            {
                sql += " And ";
            }
            else
            {
                sql += " Where ";
            }
            sql += timeStr;
            if (order.Trim() != string.Empty)
            {
                sql += order;
            }
            try
            {
                return dbHelper.ExecuteQuery(CommandType.Text, sql);
            }
            catch (Exception ex)
            {
                throw new Exception("第三方系统查询错误。sql语句：" + sql + "。" + ex.Message, ex);
            }
        }
        
        public static DataSet QueryWithoutDate(string dbType, string connStr, string queryString, string orderString)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);

            string sqlString = queryString;

            if (orderString.Trim() != string.Empty)
            {
                sqlString += orderString;
            }

            try
            {
                return dbHelper.ExecuteQuery(CommandType.Text, sqlString);
            }
            catch (Exception ex)
            {
                throw new Exception("第三方系统查询错误。" + sqlString + ex.Message, ex);
            }
        }
        /// <summary>
        /// 执行sql语句
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="connectionString"></param>
        /// <param name="queryString"></param>
        /// <param name="order"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
		public static DataSet Query(string dbType, string tc, string connStr, ref string sql, string order, DateTime startDate)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            if (sql.ToLower().Contains("where"))
            {
                sql += " And ";
            }
            else
            {
                sql += " Where ";
            }
            sql += $" ({tc} >= @in_startdate) ";
            if (order.Trim() != string.Empty)
            {
                sql += order;
            }
            DbParameter[] parameters = new DbParameter[]
            {
                dbHelper.CreateInDbParameter("@in_startdate", DbType.DateTime, startDate)
            };
            try
            {
                return dbHelper.ExecuteQuery(CommandType.Text, sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("第三方系统查询错误。" + sql + ex.Message, ex);
            }
        }

        #endregion Static Methods
    }
}
