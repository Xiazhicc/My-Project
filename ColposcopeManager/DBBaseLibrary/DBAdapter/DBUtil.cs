using DBBaseLibrary.DBAdapter.Database;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;

namespace DBBaseLibrary.DBAdapter
{
    public class DBUtil
    {
        public static DBHelper GetDBHelper(string dbType, string connStr)
        {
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

        public static int InsertObj(string dbType ,string connStr, object obj)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            SqlInfo sqlInfo  = BuildSql.CreateAddSql(obj);
            return dbHelper.InsertAndUpdateData(connStr, sqlInfo);
        }
        public static int UpdateObj(string dbType, string connStr, object obj,string whereSql)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            //string sql = BuildSql.CreateUpdateSql(obj)+ whereSql;
            SqlInfo sqlInfo = BuildSql.CreateUpdateSql(obj, whereSql);
            return dbHelper.InsertAndUpdateData(connStr, sqlInfo);
        }
        public static int UpdateObj(string dbType, string connStr, string sql, Dictionary<string, Object> keyValues)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            SqlInfo sqlInfo = new SqlInfo();
            sqlInfo.headSql = sql;
            sqlInfo.dataMap = keyValues;
            return dbHelper.InsertAndUpdateData(connStr, sqlInfo);
        }
        public static DataSet QueryObj(string dbType ,string connStr, object obj)
        {
            DBHelper dbHelper = GetDBHelper(dbType, connStr);
            string sql = BuildSql.CreateInsertSql(obj);
            return dbHelper.ExecuteQuery(CommandType.Text, sql);
        }
    }
}
