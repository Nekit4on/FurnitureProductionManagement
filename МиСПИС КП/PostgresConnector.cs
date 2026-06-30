
using Npgsql;
using System;

namespace FurnitureApp
{
    public class PostgresConnector
    {
        private readonly string connectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=2288;Database=course_db";
        private NpgsqlConnection connection;

        public PostgresConnector()
        {
            connection = new NpgsqlConnection(connectionString);
        }

        public void OpenConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
                connection.Open();
        }

        public void CloseConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        public NpgsqlConnection GetConnection() => connection;
    }
}