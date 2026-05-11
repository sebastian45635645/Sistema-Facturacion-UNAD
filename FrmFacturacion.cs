using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaFacturacion_Fase4
{
    public partial class FrmFacturacion : Form
    {
        public FrmFacturacion()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblIva_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void FrmFacturacion_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Configuramos las columnas de la tabla de la factura
                dgvDetalle.Columns.Clear();
                dgvDetalle.Columns.Add("Producto", "Producto");
                dgvDetalle.Columns.Add("Cantidad", "Cantidad");
                dgvDetalle.Columns.Add("Precio", "Precio Unitario");
                dgvDetalle.Columns.Add("Subtotal", "Subtotal");

                // 2. Traemos los productos de tu base de datos
                SistemaFacturacion.ConexionDB objetoConexion = new SistemaFacturacion.ConexionDB();
                objetoConexion.EstablecerConexion();

                string query = "SELECT id_producto, nombre, precio_unitario FROM Productos;";
                MySql.Data.MySqlClient.MySqlDataAdapter adaptador = new MySql.Data.MySqlClient.MySqlDataAdapter(query, objetoConexion.conectar);
                System.Data.DataTable tabla = new System.Data.DataTable();
                adaptador.Fill(tabla);

                // 3. Llenamos la lista desplegable
                cmbProductos.DataSource = tabla;
                cmbProductos.DisplayMember = "nombre"; // Lo que ve el usuario
                cmbProductos.ValueMember = "precio_unitario"; // El valor oculto para hacer la matemática

                objetoConexion.CerrarConexion();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Capturamos lo que escogió el usuario
                string nombreProducto = cmbProductos.Text;
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                double precio = Convert.ToDouble(cmbProductos.SelectedValue);

                // 2. Calculamos el subtotal de esa línea
                double subtotalFila = cantidad * precio;

                // 3. Agregamos la fila a la tabla visual
                dgvDetalle.Rows.Add(nombreProducto, cantidad, precio, subtotalFila);

                // 4. MOTOR DE CÁLCULO GENERAL (Exigencia DIAN)
                double sumaSubtotal = 0;

                // Sumamos todo lo que hay en la columna "Subtotal"
                foreach (System.Windows.Forms.DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (fila.Cells["Subtotal"].Value != null)
                    {
                        sumaSubtotal += Convert.ToDouble(fila.Cells["Subtotal"].Value);
                    }
                }

                // Calculamos los impuestos
                double iva = sumaSubtotal * 0.19; // IVA del 19% en Colombia
                double totalAPagar = sumaSubtotal + iva;

                // 5. Mostramos los resultados en tus Labels de abajo
                lblSubtotal.Text = "$" + sumaSubtotal.ToString("N2");
                lblIva.Text = "$" + iva.ToString("N2");
                lblTotal.Text = "$" + totalAPagar.ToString("N2");

                // Limpiamos la cantidad para el siguiente producto
                txtCantidad.Clear();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Por favor, ingrese una cantidad válida. Error: " + ex.Message);
            }
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            try
            {
                SistemaFacturacion.ConexionDB objetoConexion = new SistemaFacturacion.ConexionDB();
                objetoConexion.EstablecerConexion();

                // A. REGISTRAR O ACTUALIZAR AL CLIENTE (Llenando todos los campos requeridos por tu DER)
                string queryCliente = "INSERT IGNORE INTO clientes (id_cliente, nit_cedula, nombre, correo) VALUES ('" +
                                       txtIdCliente.Text + "', '" + txtIdCliente.Text + "', '" + txtNombreCliente.Text + "', 'noregistra@correo.com');";

                MySql.Data.MySqlClient.MySqlCommand cmdCliente = new MySql.Data.MySqlClient.MySqlCommand(queryCliente, objetoConexion.conectar);
                cmdCliente.ExecuteNonQuery();

                // B. REGISTRAR LA CABECERA DE LA FACTURA
                // Quitamos los símbolos de "$" y puntos para que MySQL entienda el número
                string totalLimpio = lblTotal.Text.Replace("$", "").Replace(".", "").Replace(",", "");

                // AQUÍ ESTÁ EL CAMBIO: Usamos total_final como está en tu base de datos
                string queryFactura = "INSERT INTO facturas (id_cliente, total_final, fecha) VALUES ('" +
                                       txtIdCliente.Text + "', " + totalLimpio + ", NOW());";

                MySql.Data.MySqlClient.MySqlCommand cmdFactura = new MySql.Data.MySqlClient.MySqlCommand(queryFactura, objetoConexion.conectar);
                cmdFactura.ExecuteNonQuery();

                // C. DESCONTAR STOCK (El ciclo para cada producto vendido)
                foreach (System.Windows.Forms.DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (fila.Cells["Producto"].Value != null)
                    {
                        string nombreProd = fila.Cells["Producto"].Value.ToString();
                        int cantVendida = Convert.ToInt32(fila.Cells["Cantidad"].Value);

                        string queryStock = "UPDATE Productos SET stock = stock - " + cantVendida +
                                            " WHERE nombre = '" + nombreProd + "';";
                        MySql.Data.MySqlClient.MySqlCommand cmdStock = new MySql.Data.MySqlClient.MySqlCommand(queryStock, objetoConexion.conectar);
                        cmdStock.ExecuteNonQuery();
                    }
                }

                System.Windows.Forms.MessageBox.Show("¡Factura Generada y Stock Actualizado con éxito!");

                // LIMPIEZA FINAL
                dgvDetalle.Rows.Clear();
                txtIdCliente.Clear();
                txtNombreCliente.Clear();
                lblSubtotal.Text = "$0";
                lblIva.Text = "$0";
                lblTotal.Text = "$0";

                objetoConexion.CerrarConexion();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al finalizar la venta: " + ex.Message);
            }
        }
    }
}
