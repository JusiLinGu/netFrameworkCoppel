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
    public partial class Registros : Form
    {
        public Registros(String botonConsulta)
        {
            InitializeComponent();
            if (botonConsulta == "RE") { //Condicion para mostrar el boton de ver empleados y los registros
                Read_Empleados2.Visible = true;
                DataTable de = new DataTable();
                using (SqlConnection ce = new SqlConnection(conexion))
                {
                    SqlDataAdapter dae = new SqlDataAdapter("select * from empleados where directivo = 'no'", ce);
                    dae.SelectCommand.CommandType = CommandType.Text;
                    ce.Open();
                    dae.Fill(de);

                    dataGridView1.DataSource = de;
                }
            } else {
                Read_Empleados2.Visible = false;
            }

            if (botonConsulta == "RD") { //Condicion para mostrar el boton de ver directivos y los registros
                Read_Directivo2.Visible = true;
                DataTable dd = new DataTable();
                using (SqlConnection cd = new SqlConnection(conexion))
                {
                    SqlDataAdapter dad = new SqlDataAdapter("select * from empleados where directivo = 'si'", cd);
                    dad.SelectCommand.CommandType = CommandType.Text;
                    cd.Open();
                    dad.Fill(dd);

                    dataGridView1.DataSource = dd;
                }
            } else {
                Read_Directivo2.Visible = false;
            }

            if (botonConsulta == "RC")
            { //Condicion para mostrar el boton de ver centros y sus registros
                Read_Centros2.Visible = true;
                DataTable dc = new DataTable();
                using (SqlConnection cc = new SqlConnection(conexion))
                {
                    SqlDataAdapter dac = new SqlDataAdapter("select * from centros", cc);
                    dac.SelectCommand.CommandType = CommandType.Text;
                    cc.Open();
                    dac.Fill(dc);

                    dataGridView1.DataSource = dc;
                }
            } else {
                Read_Centros2.Visible = false;
            }
        }

        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";

        private void Read_Empleados_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Read_Empleados2_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                SqlDataAdapter dae = new SqlDataAdapter("select * from empleados where directivo = 'no'", ce);
                dae.SelectCommand.CommandType = CommandType.Text;
                ce.Open();
                dae.Fill(de);

                dataGridView1.DataSource = de;
            }
        }

        private void Read_Directivo2_Click(object sender, EventArgs e)
        {
            DataTable dd = new DataTable();
            using (SqlConnection cd = new SqlConnection(conexion))
            {
                SqlDataAdapter dad = new SqlDataAdapter("select * from empleados where directivo = 'si'", cd);
                dad.SelectCommand.CommandType = CommandType.Text;
                cd.Open();
                dad.Fill(dd);

                dataGridView1.DataSource = dd;
            }
        }

        private void Read_Centros2_Click(object sender, EventArgs e)
        {
            DataTable dc = new DataTable();
            using (SqlConnection cc = new SqlConnection(conexion))
            {
                SqlDataAdapter dac = new SqlDataAdapter("select * from centros", cc);
                dac.SelectCommand.CommandType = CommandType.Text;
                cc.Open();
                dac.Fill(dc);

                dataGridView1.DataSource = dc;
            }
        }
    }
}
