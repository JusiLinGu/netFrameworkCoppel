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
    public partial class Eliminar_Centros : Form
    {
        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";
        public Eliminar_Centros()
        {
            InitializeComponent();
            msj_confirmacion.Visible = false;
            Delete_Centro.Visible = false;
        }

        private void Buscar_Centro_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection cd = new SqlConnection(conexion))
            {
                String busqueda = TextBox_ID.Text;
                SqlDataAdapter dae = new SqlDataAdapter("select * from centros where id_centro = " + busqueda, cd);
                dae.SelectCommand.CommandType = CommandType.Text;
                cd.Open();
                dae.Fill(de);
                dataGridView1.DataSource = de;
                if (de.Rows.Count == 0)
                {
                    MessageBox.Show("El ID no existe");
                }
                else
                {
                    msj_confirmacion.Visible = true;
                    Delete_Centro.Visible = true;
                }
            }
        }

        private void Delete_Centro_Click(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdEliminar = "DELETE FROM centros WHERE ID_Centro = @ID_Centro";
                SqlCommand cmdSQL = new SqlCommand(cmdEliminar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Centro", TextBox_ID.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron eliminados con exito");
            }
        }
    }
}
