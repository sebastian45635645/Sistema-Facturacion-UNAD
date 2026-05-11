using MySql.Data.MySqlClient;
using System;

namespace SistemaFacturacion
{
    public class ConexionDB
    {
        // Cambia 'TU_CONTRASEÑA' por la de tu MySQL local
        private string cadena = "Server=localhost; Database=SistemaFacturacion; Uid=root; Pwd=root;";
        public MySqlConnection conectar = new MySqlConnection();

        public void EstablecerConexion()
        {
            try
            {
                conectar.ConnectionString = cadena;
                conectar.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Error de conexión: " + ex.Message);
            }
        }

        public void CerrarConexion()
        {
            conectar.Close();
        }
    }
}