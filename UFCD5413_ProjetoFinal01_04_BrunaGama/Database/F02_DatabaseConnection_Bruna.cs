using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Database
{
    internal class F02_DatabaseConnection_Bruna
    {

        private const string ConnectionStringLocalDB =
            "Server=(localdb)\\MSSQLLocalDB;"
            + "Database=calcas_db;"
            + "Integrated Security=True;"
            + "TrustServerCertificate=True;";

        private const string ConnectionStringSQLExp =
            "Server=DESKTOP-N98D7EB\\SQLEXPRESS;"
            + "Database=calcas_db;"
            + "Integrated Security=True;"
            + "TrustServerCertificate=True;";

        private const string ConnectionStringMaquina =
            "Server=DESKTOP-N98D7EB\\SQLEXPRESS;"
            + "Database=calcas_db;"
            + "User Id=sa;"
            + "Password=;"
            + "TrustServerCertificate=True;";

        private const string ConnectionStringLocalHost =
            "Server=localhost,49375;"
            + "Database=calcas_db;"
            + "User Id=sa;"
            + "Password=;"
            + "TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {

            return new SqlConnection(ConnectionStringLocalDB);

        }

    }
}