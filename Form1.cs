using MySql.Data.MySqlClient;
using SistemaFacturacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaFacturacion_Fase4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Conectamos a la base de datos
                ConexionDB objetoConexion = new ConexionDB();
                objetoConexion.EstablecerConexion();

                // 2. Preparamos la orden usando los nombres por defecto de las cajas blancas
                string query = "INSERT INTO Productos (nombre, precio_unitario, stock) VALUES ('" +
                                txtNombre.Text + "', " + txtPrecio.Text + ", " + txtStock.Text + ");";

                // 3. Ejecutamos la orden
                MySqlCommand comando = new MySqlCommand(query, objetoConexion.conectar);
                comando.ExecuteNonQuery();

                System.Windows.Forms.MessageBox.Show("¡Producto guardado exitosamente en MySQL!");

                // 4. Limpiamos las cajas usando los nombres por defecto
                txtNombre.Clear();
                txtPrecio.Clear();
                txtStock.Clear();

                objetoConexion.CerrarConexion();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Llamamos a tu clase de conexión
                ConexionDB objetoConexion = new ConexionDB();
                objetoConexion.EstablecerConexion();

                // 2. Preparamos la consulta para TRAER todos los productos
                string query = "SELECT id_producto AS 'ID', nombre AS 'Nombre del Producto', precio_unitario AS 'Precio', stock AS 'Stock' FROM Productos;";

                // 3. Usamos un "Adaptador" que funciona como un camión de carga de datos
                MySqlDataAdapter adaptador = new MySqlDataAdapter(query, objetoConexion.conectar);

                // 4. Creamos una tabla virtual en la memoria y la llenamos con el camión
                System.Data.DataTable tabla = new System.Data.DataTable();
                adaptador.Fill(tabla);

                // 5. Le pasamos esa tabla virtual a tu tabla gráfica (DataGridView)
                dgvProductos.DataSource = tabla;

                // 6. Cerramos conexión
                objetoConexion.CerrarConexion();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al cargar el inventario: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmFacturacion ventanaFacturas = new FrmFacturacion();
            ventanaFacturas.Show();
        }
    }
}
