using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Datos
{
    public class DataHelper
    {
        private static DataHelper _instance;
        private SqlConnection _connection;

        private DataHelper()
        {
            _connection = new SqlConnection("Data Source=DESKTOP-SE1HU4Q\\SQLEXPRESS;Initial Catalog=FacturacionDB;Integrated Security=True;TrustServerCertificate=True;");
            //_connection = new SqlConnection(@"Data Source=localhost;Initial Catalog=Almacen;Integrated Security=True;Encrypt=False");
        }

        public static DataHelper GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataHelper();
            }
            return _instance;
        }

        // Ejecutar SP que devuelve DataTable (SELECT)
        public DataTable ExecuteSPQuery(string sp)
        {
            return ExecuteSPQuery(sp, null);
        }

        public DataTable ExecuteSPQuery(string sp, params object[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                _connection.Open();
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetros si existen
                    if (parameters != null)
                    {
                        for (int i = 0; i < parameters.Length; i++)
                        {
                            cmd.Parameters.AddWithValue($"@param{i + 1}", parameters[i]);
                        }
                    }

                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al ejecutar SP: " + sp, ex);
            }

            finally
            {
                _connection.Close();
            }
            return dt;
        }

        // Ejecutar SP que no devuelve datos (INSERT, UPDATE, DELETE)
        public bool ExecuteSPNonQuery(string sp, params object[] parameters)
        {
            bool resultado = false;
            try
            {
                _connection.Open();
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetros si existen
                    if (parameters != null)
                    {
                        for (int i = 0; i < parameters.Length; i++)
                        {
                            cmd.Parameters.AddWithValue($"@param{i + 1}", parameters[i]);
                        }
                    }

                    resultado = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                // Aquí se puede loguear el error
                resultado = false;
            }
            finally
            {
                _connection.Close();
            }
            return resultado;
        }

        internal object ExecuteScalar(string v, DateTime fecha, object idFormaPago, object idCliente)
        {
            throw new NotImplementedException();
        }
    }
}
