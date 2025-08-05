using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace DBBaseLibrary.DBAdapter.Database
{
	/// <summary>
	/// 数据库操作基类(for Sql2000/2005)
	/// </summary>
	public class SqlHelper : IDBHelper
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
			int pageSize = (int)(last - first + 1);

			if (first == 1)
			{
				return "select top " + pageSize + " * from " + tblName.ToString()
					+ ((string.IsNullOrEmpty(condition)) ? string.Empty : (" where " + condition))
					+ " order by " + fldSort;
			}
			else
			{
				StringBuilder strSql = new StringBuilder();
				strSql.AppendFormat("select top {0} * from {1} ", pageSize, tblName);
				strSql.AppendFormat(" where {1} not in (select top {0} {1} from {2} ", last - pageSize,
					(fldSort.Substring(fldSort.LastIndexOf(',') + 1, fldSort.Length - fldSort.LastIndexOf(',') - 1)), tblName);
				if (!string.IsNullOrEmpty(condition))
				{
					strSql.AppendFormat(" where {0} order by {1}) and {0}", condition, fldSort);
				}
				else
				{
					strSql.AppendFormat(" order by {0}) ", fldSort);
				}
				strSql.AppendFormat(" order by {0}", fldSort);
				return strSql.ToString();
			}
		}

		/// <summary>
		/// 获取分页SQL
		/// </summary>
		/// <param name="tblName">表名</param>
		/// <param name="fields">字段</param>
		/// <param name="pageSize">每页显示条数</param>
		/// <param name="pageIndex">第几页</param>
		/// <param name="fldSort">排序字段，例如：id asc或简写id，可写多个字段（如果是可重复字段建议最后带上主键，例如name desc,id）</param>
		/// <param name="condition">条件</param>
		/// <returns>返回用于分页的SQL语句</returns>
		private string GetPagerSQL(string tblName, string fields, string fldSort, string condition, int first, int last)
		{
			int pageSize = (int)(last - first + 1);

			if (first == 1)
			{
				StringBuilder strSql = new StringBuilder();
				strSql.AppendFormat("select top {0} {1} from {2} ", pageSize, fields, tblName);

				if (string.IsNullOrEmpty(condition) == false)
				{
					strSql.AppendFormat(" where {0}", condition);
				}

				strSql.AppendFormat(" order by {0}", fldSort);

				return strSql.ToString();
			}
			else
			{
				StringBuilder strSql = new StringBuilder();
				strSql.AppendFormat("select top {0} {1} from {2} ", pageSize, fields, tblName);
				strSql.AppendFormat(" where {1} not in (select top {0} {1} from {2} ", last - pageSize,
					(fldSort.Substring(fldSort.LastIndexOf(',') + 1, fldSort.Length - fldSort.LastIndexOf(',') - 1)), tblName);

				if (!string.IsNullOrEmpty(condition))
				{
					strSql.AppendFormat(" where {0} order by {1}) and {0}", condition, fldSort);
				}
				else
				{
					strSql.AppendFormat(" order by {0}) ", fldSort);
				}

				strSql.AppendFormat(" order by {0}", fldSort);

				return strSql.ToString();
			}
		}

		#endregion Private Methods

		#region Public Methods

		/// <summary>
		/// 执行 Transact-SQL 语句并返回受影响的行数。
		/// </summary>
		public int ExecuteNonQuery(string connectionString, CommandType cmdType, string cmdText,
			params DbParameter[] cmdParms)
		{
			SqlCommand cmd = new SqlCommand();

			using (SqlConnection conn = new SqlConnection(connectionString))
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
			SqlCommand cmd = new SqlCommand();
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
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				using (SqlCommand cmd = new SqlCommand())
				{
					PrepareCommand(cmd, conn, null, cmdType, cmdText, cmdParms);
					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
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
			SqlCommand cmd = new SqlCommand();
			PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);
			SqlDataAdapter da = new SqlDataAdapter(cmd);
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
			SqlCommand cmd = new SqlCommand();
			SqlConnection conn = new SqlConnection(connectionString);

			try
			{
				PrepareCommand(cmd, conn, null, cmdType, cmdText, cmdParms);
				SqlDataReader rdr;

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
			catch (Exception e)
			{
				conn.Close();
				throw e;
			}
		}

		/// <summary>
		/// 在事务中执行查询，返回DataReader
		/// </summary>
		public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, bool closeConn,
			params DbParameter[] cmdParms)
		{
			SqlCommand cmd = new SqlCommand();
			PrepareCommand(cmd, trans.Connection, trans, cmdType, cmdText, cmdParms);

			SqlDataReader rdr;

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
			SqlCommand cmd = new SqlCommand();

			using (SqlConnection connection = new SqlConnection(connectionString))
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
			SqlCommand cmd = new SqlCommand();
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
				cmdText = cmdText.Replace("?", "@").Replace(":", "@");

			if (conn.State != ConnectionState.Open)
				conn.Open();

			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
				cmd.Transaction = trans;
			cmd.CommandType = cmdType;

			if (cmdParms != null)
			{
				foreach (DbParameter parm in cmdParms)
				{
					parm.ParameterName = parm.ParameterName.Replace("?", "@").Replace(":", "@");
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
					cmd.Parameters.Add(parm);
				}
			}
		}

        public int CreateTable(string connectionString, string sql)
        {
            throw new NotImplementedException();
        }

        public int InsertAndUpdateData(string connectionString, string sql, Dictionary<string, string> map)
        {
            throw new NotImplementedException();
        }

        public int InsertAndUpdateData(string connectionString, SqlInfo sqlInfo)
        {
            throw new NotImplementedException();
        }
        public int CreateDataBase(string connectionString, string sql)
        {
            throw new NotImplementedException();
        }

        public int DeleteData(string connectionString, string sql)
        {
            throw new NotImplementedException();
        }

        #endregion Static Methods
    }
}