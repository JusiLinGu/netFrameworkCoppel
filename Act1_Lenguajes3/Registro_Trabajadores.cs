using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Act1_Lenguajes3
{
    public partial class Registro_Trabajadores : Form
    {

        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";

        public Registro_Trabajadores(String botonRegistros)
        {
            InitializeComponent();
            if (botonRegistros == "CE") { //Condicion para mostrar el boton de crear empleados y lo necesario para registrar un empleado
                add_empleado.Visible = true;
                Cero.Visible = true;
                Empleado.Visible = true;
                No.Visible = true;
                Solo_Directivos1.Visible = true;
                Solo_Directivos2.Visible = true;
            } else {
                add_empleado.Visible = false;
                Cero.Visible = false;
                Empleado.Visible = false;
                No.Visible = false;
                Solo_Directivos1.Visible = false;
                Solo_Directivos2.Visible = false;
            }

            if (botonRegistros == "CD") { //Condicion para mostrar el boton de crear directivo y lo necesario para registrar un directivo
                add_directivo.Visible = true;
                Uno.Visible = true;
                Directivo_Text.Visible= true;
                Sí.Visible= true;
                TextBox_ID_Centro.Visible= true;
                TextBox_Presta_Combustible.Visible= true;
            } else {
                add_directivo.Visible = false;
                Uno.Visible = false;
                Directivo_Text.Visible = false;
                Sí.Visible = false;
                TextBox_ID_Centro.Visible = false;
                TextBox_Presta_Combustible.Visible = false;
            }
        }

        private void add_empleado_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdInsertar = "INSERT INTO empleados (Nombre, Apellido_P, Apellido_M, Fec_Nac, RFC, Nom_Centro, ID_Puesto, Desc_Puesto, Directivo) VALUES (@Nombre, @Apellido_P, @Apellido_M, @Fec_Nac, @RFC, @Nom_Centro, 0, 'Empleado Normal', 'No')";
                SqlCommand cmdSQL = new SqlCommand(cmdInsertar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@Nombre", TextBox_Nombre.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_P", TextBox_Apellido_P.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_M", TextBox_Apellido_M.Text);
                cmdSQL.Parameters.AddWithValue("@Fec_Nac", TextBox_Fec_Nac.Text);
                cmdSQL.Parameters.AddWithValue("@RFC", TextBox_RFC.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron agregados con exito");
            }
        }

        private void add_directivo_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdInsertar = "INSERT INTO empleados (Nombre, Apellido_P, Apellido_M, Fec_Nac, RFC, Nom_Centro, ID_Puesto, Desc_Puesto, Directivo, ID_Centro, Presta_Combustible) VALUES (@Nombre, @Apellido_P, @Apellido_M, @Fec_Nac, @RFC, @Nom_Centro, 1, 'Directivo', 'Si', @ID_Centro, @Presta_Combustible)";
                SqlCommand cmdSQL = new SqlCommand(cmdInsertar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@Nombre", TextBox_Nombre.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_P", TextBox_Apellido_P.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_M", TextBox_Apellido_M.Text);
                cmdSQL.Parameters.AddWithValue("@Fec_Nac", TextBox_Fec_Nac.Text);
                cmdSQL.Parameters.AddWithValue("@RFC", TextBox_RFC.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Presta_Combustible", TextBox_Presta_Combustible.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron agregados con exito");
            }
        }

        private void Registro_Trabajadores_Load(object sender, EventArgs e)
        {

        }
    }
}
