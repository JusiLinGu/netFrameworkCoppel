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
    public partial class Registro_Centros : Form
    {

        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";

        public Registro_Centros()
        {
            InitializeComponent();
        }

        private void add_centro_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdInsertar = "INSERT INTO Centros (ID_Centro, Nom_Centro, Ciudad) VALUES (@ID_Centro, @Nom_Centro, @Ciudad)";
                SqlCommand cmdSQL = new SqlCommand(cmdInsertar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Ciudad", TextBox_Ciudad.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron agregados con exito");
            }
        }
    }
}
