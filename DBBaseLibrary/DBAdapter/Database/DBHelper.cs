using MySql.Data.MySqlClient;
using System.Data;
using System.Data.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Collections.Generic;
using DBBaseLibrary.MappingUtils;

namespace DBBaseLibrary.DBAdapter.Database
{
    /// <summary>
    /// 数据库操作
    /// </summary>
    public class DBHelper
    {
        #region Fields

        private DatabaseTypes _databaseType;
        private IDBHelper _dbHelper;
        private string _connectionString;

        #endregion Fields

        #region Constructors

        public DBHelper()
        {
        }

        public DBHelper(DatabaseTypes databaseType, string connectionString)
        {
            DatabaseType = databaseType;
            this._connectionString = connectionString;
        }

        #endregion Constructors

        #region Public Properties

        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        public string ConnectionString
        {
            get { return _connectionString; }
            set { _connectionString = value; }
        }

        /// <summary>
        /// 数据库类型
        /// </summary>
        public DatabaseTypes DatabaseType
        {
            get
            {
                return _databaseType;
            }
            set
            {
                _databaseType = value;

                switch (value)
                {
                    case DatabaseTypes.Oracle:
                        _dbHelper = new OracleHelper();
                        break;
                    case DatabaseTypes.SQLServer:
                        _dbHelper = new SqlHelper();
                        break;
                    case DatabaseTypes.SQLite:
                        _dbHelper = new SQLiteHelper();
                        break;
                    case DatabaseTypes.MySql:
                    default:
                        _dbHelper = new MySqlHelper();
                        break;
                }
            }
        }

        #endregion Public Properties

        #region Public Methods

        /// <summary>
        /// 创建数据库连接
        /// </summary>
        public DbConnection CreateConnection()
        {
            switch (_databaseType)
            {
                case DatabaseTypes.Oracle:
                    return new OracleConnection(_connectionString);
                case DatabaseTypes.SQLServer:
                    return new SqlConnection(_connectionString);
                case DatabaseTypes.MySql:
                default:
                    return new MySqlConnection(_connectionString);

            }
        }

        /// <summary>
        /// 创造DbParameter的实例
        /// </summary>
        public DbParameter CreateDbParameter(string paraName, DbType dbType, int size, object value, ParameterDirection direction)
        {
            DbParameter para;
            switch (_databaseType)
            {
                case DatabaseTypes.Oracle:
                    para = new OracleParameter();
                    break;

                case DatabaseTypes.SQLServer:
                    para = new SqlParameter();
                    break;
                case DatabaseTypes.SQLite:
                    para = new SQLiteParameter();
                    break;
                case DatabaseTypes.MySql:
                default:
                    para = new MySqlParameter();
                    break;
            }

            para.ParameterName = paraName;

            if (size != 0)
                para.Size = size;

            para.DbType = dbType;

            if (value != null)
                para.Value = value;

            para.Direction = direction;

            return para;
        }

        /// <summary>
        /// 创造输入DbParameter的实例
        /// </summary>
        public DbParameter CreateInDbParameter(string paraName, DbType dbType, int size, object value)
        {
            return CreateDbParameter(paraName, dbType, size, value, ParameterDirection.Input);
        }

        /// <summary>
        /// 创造输入DbParameter的实例
        /// </summary>
        public DbParameter CreateInDbParameter(string paraName, DbType dbType, object value)
        {
            return CreateDbParameter(paraName, dbType, 0, value, ParameterDirection.Input);
        }

        /// <summary>
        /// 创造输出DbParameter的实例
        /// </summary>        
        public DbParameter CreateOutDbParameter(string paraName, DbType dbType, int size)
        {
            return CreateDbParameter(paraName, dbType, size, null, ParameterDirection.Output);
        }

        /// <summary>
        /// 创造输出DbParameter的实例
        /// </summary>        
        public DbParameter CreateOutDbParameter(string paraName, DbType dbType)
        {
            return CreateDbParameter(paraName, dbType, 0, null, ParameterDirection.Output);
        }

        /// <summary>
        /// 创造返回DbParameter的实例
        /// </summary>        
        public DbParameter CreateReturnDbParameter(string paraName, DbType dbType, int size)
        {
            return CreateDbParameter(paraName, dbType, size, null, ParameterDirection.ReturnValue);
        }

        /// <summary>
        /// 创造返回DbParameter的实例
        /// </summary>        
        public DbParameter CreateReturnDbParameter(string paraName, DbType dbType)
        {
            return CreateDbParameter(paraName, dbType, 0, null, ParameterDirection.ReturnValue);
        }

        /// <summary>
        /// 执行 Transact-SQL 语句并返回受影响的行数。
        /// </summary>
        public int ExecuteNonQuery(CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteNonQuery(_connectionString, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 在事务中执行 Transact-SQL 语句并返回受影响的行数。
        /// </summary>
        public int ExecuteNonQuery(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteNonQuery(trans, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 在事务中执行查询，返回DataSet
        /// </summary>
        public DataSet ExecuteQuery(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteQuery(trans, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 执行查询，返回DataSet
        /// </summary>
        public DataSet ExecuteQuery(CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteQuery(_connectionString, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 在事务中执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteReader(trans, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteReader(_connectionString, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 在事务中执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(DbTransaction trans, CommandType cmdType, string cmdText, bool closeConn, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteReader(trans, cmdType, cmdText, closeConn, cmdParms);
        }

        /// <summary>
        /// 执行查询，返回DataReader
        /// </summary>
        public DbDataReader ExecuteReader(CommandType cmdType, string cmdText, bool closeConn, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteReader(_connectionString, cmdType, cmdText, closeConn, cmdParms);
        }

        /// <summary>
        /// 在事务中执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
        /// </summary>
        public object ExecuteScalar(DbTransaction trans, CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteScalar(trans, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 执行查询，并返回查询所返回的结果集中第一行的第一列。忽略其他列或行。
        /// </summary>
        public object ExecuteScalar(CommandType cmdType, string cmdText, params DbParameter[] cmdParms)
        {
            return _dbHelper.ExecuteScalar(_connectionString, cmdType, cmdText, cmdParms);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string tblName, string fldSort, string condition, int first, int last)
        {
            return _dbHelper.GetPageList(_connectionString, tblName, fldSort, condition, first, last);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string tblName, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            return _dbHelper.GetPageList(_connectionString, tblName, fldSort, condition, first, last, cmdParms);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DbDataReader GetPageList(string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            return _dbHelper.GetPageList(_connectionString, tblName, fields, fldSort, condition, first, last, cmdParms);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(string tblName, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            return _dbHelper.GetPageListToDataSet(_connectionString, tblName, fldSort, condition, first, last, cmdParms);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            return _dbHelper.GetPageListToDataSet(_connectionString, tblName, fields, fldSort, condition, first, last, cmdParms);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="tblName">表名</param>
        /// <param name="fldName">字段名</param>
        /// <param name="fldSort">排序字段</param>
        /// <param name="fldDir">升序{False}/降序(True)</param>
        /// <param name="condition">条件(不需要where)</param>
        /// <param name="first">从第几条数据开始（从1开始）</param>
        /// <param name="last">到第几条结束</param>
        public DataSet GetPageListToDataSet(DbTransaction trans, string tblName, string fields, string fldSort, string condition, int first, int last, params DbParameter[] cmdParms)
        {
            return _dbHelper.GetPageListToDataSet(trans, tblName, fields, fldSort, condition, first, last, cmdParms);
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
            return _dbHelper.InsertAndUpdateData(connectionString, sql, map);
        }
        public int InsertAndUpdateData(string connectionString, SqlInfo sqlInfo)
        {
            return _dbHelper.InsertAndUpdateData(connectionString, sqlInfo);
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
        #endregion Public Methods

    }
}