using System;
using MySql.Data.MySqlClient;

namespace SolucionCapas.Datos
{
    public class ProductoDatos
    {
        private string _conexionString = "Server=localhost;Database=comercio;Uid=root;Pwd=;";

        public (string Codigo, string Nombre, decimal Precio)? BuscarPorCodigo(string codigo)
        {
            string query = "SELECT Codigo, Nombre, Precio FROM productos WHERE Codigo = @Codigo";

            using (MySqlConnection conexion = new MySqlConnection(_conexionString))
            {
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Codigo", codigo);

                conexion.Open();

                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string codigoDb = reader["Codigo"].ToString();
                        string nombreDb = reader["Nombre"].ToString();
                        decimal precioDb = Convert.ToDecimal(reader["Precio"]);

                        return (codigoDb, nombreDb, precioDb);
                    }
                }
            }

            return null;
        }
    }
}