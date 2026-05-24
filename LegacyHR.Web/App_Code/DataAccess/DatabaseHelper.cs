using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LegacyHR.Web.DataAccess
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["HRDatabase"].ConnectionString;
            }
        }

        public static DataTable ExecuteDataTable(string sql, IEnumerable<SqlParameter> parameters = null)
        {
            var dataSet = ExecuteDataSet(sql, parameters);
            return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : new DataTable();
        }

        public static DataSet ExecuteDataSet(string sql, IEnumerable<SqlParameter> parameters = null)
        {
            var dataSet = new DataSet();
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                AddParameters(command, parameters);
                adapter.Fill(dataSet);
            }

            return dataSet;
        }

        public static int ExecuteNonQuery(string sql, IEnumerable<SqlParameter> parameters = null)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, IEnumerable<SqlParameter> parameters = null)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        private static void AddParameters(SqlCommand command, IEnumerable<SqlParameter> parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (var parameter in parameters)
            {
                command.Parameters.Add(parameter);
            }
        }
    }
}
