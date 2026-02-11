using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public class SqlConnectionFactory : Infrastructure.Helper.Interfaces.Helper.IConnectionFactory
    {
        public SqlConnectionFactory(string connectionString)
        {
            ConnectionString = connectionString;
        }

        private string ConnectionString { get; }


        public async Task<IDbConnection> OpenConnectionAsync()
        {
            var connection = new MySqlConnection(ConnectionString);

            if (connection == null) throw new InvalidOperationException();

            await connection.OpenAsync();
            return connection;
        }


        public IDbConnection OpenConnection()
        {
            var connection = new MySqlConnection(ConnectionString);

            if (connection == null) throw new InvalidOperationException();

            connection.ConnectionString = ConnectionString;

            connection.Open();
            return connection;
        }

    }
}