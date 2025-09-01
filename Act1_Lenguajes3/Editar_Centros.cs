using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Act1_Lenguajes3
{
    public partial class Editar_Centros : Form
    {
        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";
        public Editar_Centros()
        {
            InitializeComponent();
            Actualizar_Centro.Visible = false;
        }

        private void Buscar_Centro_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection cc = new SqlConnection(conexion))
            {
                String busqueda = TextBox_ID_Centro.Text;
                SqlDataAdapter dae = new SqlDataAdapter("select * from centros where id_centro = " + busqueda, cc);
                dae.SelectCommand.CommandType = CommandType.Text;
                cc.Open();
                dae.Fill(de);
                dataGridView1.DataSource = de;
                if (de.Rows.Count == 0)
                {
                    MessageBox.Show("El ID no existe");
                }
                else
                {
                    Actualizar_Centro.Visible = true;
                }

                if (Actualizar_Centro.Visible)
                {
                    DataTable de2 = new DataTable();
                    using (SqlConnection ce = new SqlConnection(conexion))
                    {
                        string cmdBuscarNombre = "select nom_centro from centros where id_centro = @ID_Centro";
                        SqlCommand cmdNombre = new SqlCommand(cmdBuscarNombre, ce);
                        ce.Open();
                        cmdNombre.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                        cmdNombre.ExecuteNonQuery();
                        string nombreConsulta = Convert.ToString(cmdNombre.ExecuteScalar());
                        TextBox_Nom_Centro.Text = nombreConsulta;

                        string cmdBuscarCiudad = "select ciudad from centros where id_centro = @ID_Centro";
                        SqlCommand cmdCiudad = new SqlCommand(cmdBuscarCiudad, ce);
                        cmdCiudad.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                        cmdCiudad.ExecuteNonQuery();
                        string ciudadConsulta = Convert.ToString(cmdCiudad.ExecuteScalar());
                        TextBox_Ciudad.Text = ciudadConsulta;
                    }
                }
            }
        }

        private void Actualizar_Centro_Click(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdActualizar = "UPDATE centros SET nom_centro = @Nom_Centro, ciudad = @Ciudad WHERE id_centro = @ID_Centro";
                SqlCommand cmdSQL = new SqlCommand(cmdActualizar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Ciudad", TextBox_Ciudad.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron actualizados con exito");
            }
        }
    }
}
