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
    public partial class Eliminar_Trabajadores : Form
    {
        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";
        public Eliminar_Trabajadores(string condicionBoton)
        {
            InitializeComponent();
            Delete_Directivo.Visible = false;
            Delete_Empleado.Visible = false;
            msj_confirmacion.Visible = false;
            if (condicionBoton == "DE")
            {
                Buscar_Empleado.Visible = true;
            } else {
                Buscar_Empleado.Visible = false;
            }

            if (condicionBoton == "DD")
            {
                Buscar_Directivo.Visible = true;
            } else {
                Buscar_Directivo.Visible = false;
            }
        }

        private void Buscar_Directivo_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection cd = new SqlConnection(conexion))
            {
                String busqueda = TextBox_ID.Text;
                SqlDataAdapter dae = new SqlDataAdapter("select * from empleados where id_empleado = " + busqueda + " and directivo = 'Si'", cd);
                dae.SelectCommand.CommandType = CommandType.Text;
                cd.Open();
                dae.Fill(de);
                dataGridView1.DataSource = de;
                if (de.Rows.Count == 0)
                {
                    MessageBox.Show("El ID no existe o pertenece a un empleado no directivo");
                }
                else
                {
                    msj_confirmacion.Visible = true;
                    Delete_Directivo.Visible = true;
                }
            }
        }

        private void Buscar_Empleado_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection cd = new SqlConnection(conexion))
            {
                String busqueda = TextBox_ID.Text;
                SqlDataAdapter dae = new SqlDataAdapter("select * from empleados where id_empleado = " + busqueda + " and directivo = 'No'", cd);
                dae.SelectCommand.CommandType = CommandType.Text;
                cd.Open();
                dae.Fill(de);
                dataGridView1.DataSource = de;
                if (de.Rows.Count == 0)
                {
                    MessageBox.Show("El ID no existe o pertenece a un empleado no directivo");
                }
                else
                {
                    msj_confirmacion.Visible = true;
                    Delete_Empleado.Visible = true;
                }
            }
        }

        private void Delete_Empleado_Click(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdEliminar = "DELETE FROM empleados WHERE ID_Empleado = @ID_Empleado and directivo = 'No'";
                SqlCommand cmdSQL = new SqlCommand(cmdEliminar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron eliminados con exito");
            }
        }

        private void Delete_Directivo_Click(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdEliminar = "DELETE FROM empleados WHERE ID_Empleado = @ID_Empleado and directivo = 'Si'";
                SqlCommand cmdSQL = new SqlCommand(cmdEliminar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron eliminados con exito");
            }
        }
    }
}
