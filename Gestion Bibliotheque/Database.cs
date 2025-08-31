using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Data;


namespace Gestion_Bibliotheque
{
    internal class Database
    {
        private OracleConnection connection;

        private string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public OracleConnection GetConnection()
        {
            if (connection == null)
                connection = new OracleConnection(connectionString);
            return connection;
        }

        public void OpenConnection()
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();
        }

        public void CloseConnection()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
    }
}
