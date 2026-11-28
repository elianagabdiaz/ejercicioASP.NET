using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace AppNetCore.Queries
{
    public class BaseQuery
    {
        // guarda la cadena de conexion internamente para todas las llamadas a DB
        internal string _connectionString;

        // contructor
        public BaseQuery()
        {
            _connectionString = Environment.GetEnvironmentVariable("VAP_Demo_ConnStr");
        }

        public IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public class BaseResult
        {

            /// Tiene el valor de si fue exitoso el proceso en la DB
            public bool Success { get; set; }

            /// Mensaje de error si es que existiera alguno

            public string Message { get; set; }

            /// ID del objeto recien creado
            public int ObjectID { get; set; }
        }
    }
}
