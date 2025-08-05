using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.DBAdapter.Database
{
    public class SQLiteHelper : IDBHelper
    {
        #region Private Methods

        /// <summary>
        /// 获取分页SQL
        /// </summary>
        /// <param name="tblName">表名</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
        /// <param name="condition">条件</param>
        /// <returns>返回用于分页的SQL语句</returns>
        private string GetPagerSQL(string tblName, string fldSort, string condition, int first, int last)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select * from {0}", tblName);

            if (!string.IsNullOrEmpty(condition))
            {
                strSql.AppendFormat(" where {0}", condition);
            }
            if (!string.IsNullOrEmpty(fldSort))
            {
                strSql.AppendFormat(" ORDER BY {0}", fldSort);
            }

            strSql.AppendFormat(" LIMIT {0}, {1}", first, last - first);

            return strSql.ToString();
        }

        /// <summary>
        /// 获取分页SQL
        /// </summary>
        /// <param name="tblName">表名</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
        /// <param name="condition">条件</param>
        /// <returns>返回用于分页的SQL语句</returns>
        private string GetPagerSQL(string tblName, string fields, string fldSort, string condition, int first, int last)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select {0} from {1}", fields, tblName);

            if (!string.IsNullOrEmpty(condition))
            {
                strSql.AppendFormat(" where {0}", condition);
            }
            if (!string.IsNullOrEmpty(fldSort))
            {
                strSql.AppendFormat(" ORDER BY {0}", fldSort);
            }

            strSql.AppendFormat(" LIMIT {0}, {1}", first, last - first);

            return strSql.ToString();
        }

        #endregion Private Methods

        /// <summary>
        /// 执行 Transact-SQL 语句并返回受影响的行数
        /// </summary>
        /// <param name="trans"></param>
        /// <param name="cmdType"></param>
        /// <param name="cmdText"></param>
        /// <param name="cmdParms"></param>
        /// <returns></returns>
        public int ExecuteNonQuery(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            SQLiteCommand cmd = new SQLiteCommand();
            PrepareCommand(cmd, (SQLiteConnection)trans.Connection, (SQLiteTransaction)trans, cmdText, cmdParms);
            int val = cmd.ExecuteNonQuery();
            cmd.Parameters.Clear();
            return val;
        }
        /// <summary>
        /// 在事务中执行 Transact-SQL 语句并返回受影响的行数。
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="cmdType"></param>
        /// <param name="cmdText"></param>
        /// <param name="cmdParms"></param>
        /// <returns></returns>
        public int ExecuteNonQuery(string connectionString, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                using (SQLiteCommand cmd = new SQLiteCommand())
                {
                    PrepareCommand(cmd, conn, null, cmdText, cmdParms);
                    conn.Open();
                    int val = cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    conn.Close();
                    return val;
                }
            }
        }

        public DataSet ExecuteQuery(string connectionString, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                using (SQLiteCommand cmd = new SQLiteCommand())
                {
                    PrepareCommand(cmd, conn, null, cmdText, cmdParms);
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds, "ds");
                        cmd.Parameters.Clear();
                        return ds;
                    }
                }
            }
        }

        public DataSet ExecuteQuery(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            SQLiteCommand cmd = new SQLiteCommand();
            PrepareCommand(cmd, (SQLiteConnection)trans.Connection, (SQLiteTransaction)trans, cmdText, cmdParms);
            SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds, "ds");
            cmd.Parameters.Clear();
            return ds;
        }

        public DbDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return this.ExecuteReader(connectionString, cmdType, cmdText, true, cmdParms);
        }

        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return this.ExecuteReader(trans, cmdType, cmdText, false, cmdParms);
        }

        /// <summary>
		/// 执行查询，返回DataReader
		/// </summary>
        public DbDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText, bool closeConn, params DbParameter[] cmdParms)
        {
            SQLiteCommand cmd = new SQLiteCommand();
            SQLiteConnection conn = new SQLiteConnection(connectionString);

            try
            {
                PrepareCommand(cmd, conn, null, cmdText, cmdParms);

                SQLiteDataReader rdr;

                if (closeConn == true)
                {
                    rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    rdr = cmd.ExecuteReader(CommandBehavior.Default);
                }

                cmd.Parameters.Clear();
                return rdr;
            }
            catch
            {
                conn.Close();
                throw;
            }
        }

        /// <summary>
		/// 在事务中执行查询，返回DataReader
		/// </summary>
        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, bool closeConn, params DbParameter[] cmdParms)
        {
            throw new NotImplementedException();
        }

        /// <summary>
		/// 执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
		/// </summary>
        public object ExecuteScalar(string connectionString, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            SQLiteCommand cmd = new SQLiteCommand();

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                PrepareCommand(cmd, connection, null, cmdText, cmdParms);
                object val = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return val;
            }
        }

        /// <summary>
		/// 在事务中执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
		/// </summary>
        public object ExecuteScalar(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            SQLiteCommand cmd = new SQLiteCommand();
            PrepareCommand(cmd, (SQLiteConnection)trans.Connection, (SQLiteTransaction)trans, cmdText, cmdParms);
            object val = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return val;
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string connectionString, string tblName, string fldSort, string condition, int first, int last)
        {
            string sql = GetPagerSQL(tblName, fldSort, condition, first, last);
            return ExecuteReader(connectionString, CommandType.Text, sql, null);
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string connectionString, string tblName, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, "*", fldSort, condition, first, last);
            return ExecuteReader(connectionString, CommandType.Text, sql, cmdParms);
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string connectionString, string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, fields, fldSort, condition, first, last);
            return ExecuteReader(connectionString, CommandType.Text, sql, cmdParms);
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(string connectionString, string tblName, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, "*", fldSort, condition, first, last);
            return ExecuteQuery(connectionString, CommandType.Text, sql, cmdParms);
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(DbTransaction trans, string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, fields, fldSort, condition, first, last);
            return ExecuteQuery(trans, CommandType.Text, sql, cmdParms);
        }

        /// <summary>
		/// 分页获取数据
		/// </summary>
		/// <param name="connectionString">连接字符串</param>
		/// <param name="tblName">表名</param>
		/// <param name="fldName">字段名</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件(不需要where)</param>
		/// <param name="first">从第几条数据开始（从1开始）</param>
		/// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(string connectionString, string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, fields, fldSort, condition, first, last);
            return ExecuteQuery(connectionString, CommandType.Text, sql, cmdParms);
        }

        /// <summary>
		/// 生成要执行的命令
		/// </summary>
		private static void PrepareCommand(SQLiteCommand cmd, SQLiteConnection conn, SQLiteTransaction trans, string cmdText, DbParameter[] cmdParms)
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
            cmd.Connection = conn;
            cmd.CommandText = cmdText;
            if (trans != null)
                cmd.Transaction = trans;
            cmd.CommandType = CommandType.Text;//cmdType;
            if (cmdParms != null)
            {
                SQLiteParameter par;
                foreach (DbParameter parameter in cmdParms)
                {
                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&
                        (parameter.Value == null))
                    {
                        parameter.Value = DBNull.Value;
                    }
                    par = new SQLiteParameter(parameter.ParameterName, parameter.Value);
                    cmd.Parameters.Add(par);
                }
            }
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
        /// <summary>
        /// 创建表
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="sql"></param>
        /// <returns></returns>
        public int CreateTable(string connectionString, string sql)
        {
            int result = -1;
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                // 创建表（如果不存在）
                using (SQLiteCommand createTableCommand = new SQLiteCommand(sql, conn))
                {
                    result = createTableCommand.ExecuteNonQuery();
                }
            }
            return result;
        }
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="sql">string updateSql = "UPDATE myTable SET columnName = @newValue WHERE condition";/   string insertSql = "INSERT INTO myTable (column1, column2) VALUES (@value1, @value2)";</param>
        /// <param name="map"></param>
        /// <returns></returns>
        public int InsertAndUpdateData(string connectionString, string sql, Dictionary<string, string> map)
        {
            int result = -1;
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                // 插入数据
                using (SQLiteCommand command = new SQLiteCommand(sql, conn))
                {
                    foreach (var key in map.Keys)
                    {
                        command.Parameters.AddWithValue($"@{key}", map[key]);
                    }
                   result =  command.ExecuteNonQuery();
                }
            }
            return result;
        }
        public int InsertAndUpdateData(string connectionString, SqlInfo sqlInfo)
        {
            int result = -1;
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // 插入数据
                using (SQLiteCommand command = new SQLiteCommand(sqlInfo.headSql, conn))
                {
                    foreach (var key in sqlInfo.dataMap.Keys)
                    {
                        command.Parameters.AddWithValue(key, sqlInfo.dataMap[key]);
                    }
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }
        /// <summary>
        /// 创建库
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="sql"></param>
        /// <param name="map"></param>
        /// <returns></returns>
        public int CreateDataBase(string connectionString, string sql)
        {
            int result = -1;
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                // 创建库（如果不存在）
                using (SQLiteCommand command = new SQLiteCommand(sql, conn))
                {
                   result = command.ExecuteNonQuery();
                }
            }
            return result;
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="connectionString">连接参数 "Data Source=myDatabase.sqlite;Version=3;" </param>
        /// <param name="sql">完整的删除sql语句</param>
        /// <returns></returns>
        public int DeleteData(string connectionString, string sql)
        {
            int result = -1;
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                // 插入数据
                using (SQLiteCommand command = new SQLiteCommand(sql, conn))
                {
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }
    }
}
