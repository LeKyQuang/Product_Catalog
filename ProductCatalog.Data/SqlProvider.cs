using Microsoft.Data.SqlClient;
using System.Data;

namespace ProductCatalog.Data
{
    public class SqlProvider
    {
        private readonly static string _connectionString = @"Data Source=DESKTOP-QN49O5B;Initial Catalog=ProductCatalogDB;Integrated Security=True;Trust Server Certificate=True";
        private SqlConnection? _connection;

        public void Connect()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
        }

        public void Disconnect()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        public DataTable Select(string query, params SqlParameter[] parameters)
        {
            return Select(query, CommandType.Text, parameters);
        }

        public DataTable Select(string query, CommandType commandType, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            try
            {
                Connect();
                using SqlCommand command = _connection!.CreateCommand();
                command.CommandType = commandType;
                command.CommandText = query;

                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                using SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }
            finally
            {
                Disconnect();
            }
            return dataTable;
        }

        public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            return ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public int ExecuteNonQuery(string query, CommandType commandType, params SqlParameter[] parameters)
        {
            int affectedRows = 0;
            try
            {
                Connect();
                using SqlCommand command = _connection!.CreateCommand();
                command.CommandType = commandType;
                command.CommandText = query;

                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                affectedRows = command.ExecuteNonQuery();
            }
            finally
            {
                Disconnect();
            }
            return affectedRows;
        }
    }
}