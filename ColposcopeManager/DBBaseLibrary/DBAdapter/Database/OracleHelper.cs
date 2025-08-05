
using DBBaseLibrary.MappingUtils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using OracleCommand = Oracle.ManagedDataAccess.Client.OracleCommand;
using OracleConnection = Oracle.ManagedDataAccess.Client.OracleConnection;
using OracleDataAdapter = Oracle.ManagedDataAccess.Client.OracleDataAdapter;
using OracleDataReader = Oracle.ManagedDataAccess.Client.OracleDataReader;
using OracleParameter = Oracle.ManagedDataAccess.Client.OracleParameter;

namespace DBBaseLibrary.DBAdapter.Database
{
    /// <summary>
    /// 数据库操作基类(for Oracle)
    /// </summary>
    public class OracleHelper : IDBHelper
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
            StringBuilder strSql = new StringBuilder("select X.* from(");
            strSql.AppendFormat(" select row_number() over(order by {0}) as ROW_NO, * from {1}", fldSort, tblName);
            if (!string.IsNullOrEmpty(condition))
            {
                strSql.AppendFormat(" where {0}) X", condition);
            }
            else
            {
                strSql.AppendFormat(") X");
            }

            strSql.AppendFormat(" where X.ROW_NO <= {0} and X.ROW_NO >= {1}", last, first);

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
            StringBuilder strSql = new StringBuilder("select X.* from(");
            strSql.AppendFormat(" select row_number() over(order by {0}) as ROW_NO, {1} from {2}", fldSort, fields, tblName);
            if (!string.IsNullOrEmpty(condition))
            {
                strSql.AppendFormat(" where {0}) X", condition);
            }
            else
            {
                strSql.AppendFormat(") X");
            }

            strSql.AppendFormat(" where X.ROW_NO <= {0} and X.ROW_NO >= {1}", last, first);

            return strSql.ToString();
        }

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// 执行 Transact-SQL 语句并返回受影响的行数。
        /// </summary>
        public int ExecuteNonQuery(string connectionString, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                PrepareCommand(cmd, conn, null, cmdType, cmdText, cmdParms);
                int val = cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                return val;
            }
        }

        /// <summary>
        /// 在事务中执行 Transact-SQL 语句并返回受影响的行数。
        /// </summary>
        public int ExecuteNonQuery(DbTransaction trans, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();
            PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);
            int val = cmd.ExecuteNonQuery();
            cmd.Parameters.Clear();
            return val;
        }

        /// <summary>
        /// 执行查询，返回DataSet
        /// </summary>
        public DataSet ExecuteQuery(string connectionString, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    PrepareCommand(cmd, conn, null, cmdType, cmdText, cmdParms);
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds, "ds");
                        cmd.Parameters.Clear();
                        return ds;
                    }
                }
            }
        }

        /// <summary>
        /// 在事务中执行查询，返回DataSet
        /// </summary>
        public DataSet ExecuteQuery(DbTransaction trans, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();
            PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds, "ds");
            cmd.Parameters.Clear();
            return ds;
        }

        /// <summary>
        /// 执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            return this.ExecuteReader(connectionString, cmdType, cmdText, true, cmdParms);
        }

        /// <summary>
        /// 在事务中执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            return this.ExecuteReader(trans, cmdType, cmdText, false, cmdParms);
        }

        /// <summary>
        /// 执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(string connectionString, CommandType cmdType, string cmdText, bool closeConn,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();
            OracleConnection conn = new OracleConnection(connectionString);

            try
            {
                PrepareCommand(cmd, conn, null, cmdType, cmdText, cmdParms);

                OracleDataReader rdr;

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
        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, bool closeConn,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();
            PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);

            OracleDataReader rdr;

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

        /// <summary>
        /// 执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
        /// </summary>
        public object ExecuteScalar(string connectionString, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                PrepareCommand(cmd, connection, null, cmdType, cmdText, cmdParms);
                object val = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return val;
            }
        }

        /// <summary>
        /// 在事务中执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
        /// </summary>
        public object ExecuteScalar(DbTransaction trans, CommandType cmdType, string cmdText,
            params DbParameter[] cmdParms)
        {
            OracleCommand cmd = new OracleCommand();
            PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);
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
        public DataSet GetPageListToDataSet(string connectionString, string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            string sql = GetPagerSQL(tblName, fields, fldSort, condition, first, last);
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

        #endregion Public Methods

        #region Static Methods

        /// <summary>
        /// 生成要执行的命令
        /// </summary>
        private static void PrepareCommand(DbCommand cmd, DbConnection conn, DbTransaction trans, CommandType cmdType,
            string cmdText, DbParameter[] cmdParms)
        {
            // 如果存在参数，则表示用户是用参数形式的SQL语句，可以替换
            if (cmdParms != null && cmdParms.Length > 0)
            {
                cmdText = cmdText.Replace("@", ":").Replace("?", ":").Replace(":in_", ":");
            }

            if (conn.State != ConnectionState.Open)
                conn.Open();

            cmd.Connection = conn;
            cmd.CommandText = cmdText;
            if (trans != null)
                cmd.Transaction = trans;
            cmd.CommandType = cmdType;

            if (cmdParms != null)
            {
                foreach (OracleParameter parm in cmdParms)
                {
                    parm.ParameterName = parm.ParameterName.Replace("@", ":").Replace("?", ":").Replace(":in_", ":");
                    switch (parm.DbType)
                    {
                        case DbType.AnsiString:
                        case DbType.AnsiStringFixedLength:
                        case DbType.Binary:
                        case DbType.String:
                        case DbType.StringFixedLength:
                        case DbType.Xml:
                        case DbType.Object:
                            if (parm.Value == null)
                                parm.Value = DBNull.Value;
                            break;
                        case DbType.Date:
                        case DbType.DateTime:
                        case DbType.DateTime2:
                        case DbType.Time:
                        case DbType.DateTimeOffset:
                            DateTime dt = DateTime.MinValue;
                            if (DateTime.TryParse(parm.Value.ToString(), out dt) == false)
                            {
                                parm.Value = DBNull.Value;
                            }

                            if (dt.Equals(DateTime.MinValue) == true)
                            {
                                parm.Value = DBNull.Value;
                            }
                            break;
                        case DbType.Guid:
                        case DbType.Boolean:
                        case DbType.Byte:
                        case DbType.SByte:
                        case DbType.Single:
                        case DbType.Int16:
                        case DbType.Int32:
                        case DbType.Int64:
                        case DbType.UInt16:
                        case DbType.UInt32:
                        case DbType.UInt64:
                        case DbType.VarNumeric:
                        case DbType.Currency:
                        case DbType.Decimal:
                        case DbType.Double:
                        default:
                            break;
                    }

                    if (parm.DbType == DbType.String && parm.Value + "" != string.Empty)
                    {
                        parm.OracleDbType = OracleDbType.Clob;
                    }

                    cmd.Parameters.Add(parm);
                }
            }
        }

        public int CreateTable(string connectionString, string sql)
        {
            int result = -1;
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand command = new OracleCommand(sql, conn))
                {
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }

        public int InsertAndUpdateData(string connectionString, string sql, Dictionary<string, string> map)
        {
            int result = -1;
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand command = new OracleCommand(sql, conn))
                {
                    foreach (var key in map.Keys)
                    {
                        command.Parameters.Add($"@{key}", map[key]);
                    }
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }

        public int InsertAndUpdateData(string connectionString, SqlInfo sqlInfo)
        {
            int result = -1;
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                // 插入数据
                using (OracleCommand command = new OracleCommand(sqlInfo.headSql, conn))
                {
                    foreach (var key in sqlInfo.dataMap.Keys)
                    {
                        command.Parameters.Add(key, sqlInfo.dataMap[key]);
                    }
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }
        public int CreateDataBase(string connectionString, string sql)
        {
            int result = -1;
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand command = new OracleCommand(sql, conn))
                {
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }

        public int DeleteData(string connectionString, string sql)
        {
            int result = -1;
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand command = new OracleCommand(sql, conn))
                {
                    result = command.ExecuteNonQuery();
                }
            }
            return result;
        }

        #endregion Static Methods
    }
}