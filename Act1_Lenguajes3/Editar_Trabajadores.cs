using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Act1_Lenguajes3
{
    public partial class Editar_Trabajadores : Form
    {
        static string InvertirFecha(string fecha)
        {
            // Obtener los elementos de la fecha usando el método Split
            string[] elementos = fecha.Split('/');
            string dia = elementos[0];
            string mes = elementos[1];
            string anio = elementos[2];

            // Concatenar los elementos en el formato deseado
            string fechaInvertida = anio + "-" + mes + "-" + dia;
            return fechaInvertida;
        }

        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";

        public Editar_Trabajadores(String condicionBoton)
        {
            InitializeComponent();
            Update_empleado.Visible = false;
            Update_Directivo.Visible = false;
            if (condicionBoton == "UE") { //Condicion para mostrar los campos de editar empleados
                Buscar_Empleado.Visible = true;
                Cero.Visible = true;
                Empleado.Visible = true;
                No.Visible = true;
                Solo_Directivos1.Visible = true;
                Solo_Directivos2.Visible = true;
            } else {
                Buscar_Empleado.Visible = false;
                Cero.Visible = false;
                Empleado.Visible = false;
                No.Visible = false;
                Solo_Directivos1.Visible = false;
                Solo_Directivos2.Visible = false;
            }

            if (condicionBoton == "UD")
            { //Condicion para mostrar los campos de editar directivos
                Buscar_Directivo.Visible = true;
                Uno.Visible = true;
                Directivo_Text.Visible = true;
                Sí.Visible = true;
                TextBox_ID_Centro.Visible = true;
                TextBox_Presta_Combustible.Visible = true;
            }
            else
            {
                Buscar_Directivo.Visible = false;
                Uno.Visible = false;
                Directivo_Text.Visible = false;
                Sí.Visible = false;
                TextBox_ID_Centro.Visible = false;
                TextBox_Presta_Combustible.Visible = false;
            }
        }

        private void Buscar_Trabajador_Click(object sender, EventArgs e)
        {
            DataTable de = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                String busqueda = TextBox_ID.Text;
                SqlDataAdapter dae = new SqlDataAdapter("select * from empleados where id_empleado = " + busqueda + " and directivo = 'No'", ce);
                dae.SelectCommand.CommandType = CommandType.Text;
                ce.Open();
                dae.Fill(de);

                dataGridView1.DataSource = de;
                if (de.Rows.Count == 0)
                {
                    MessageBox.Show("El ID no existe o pertenece a un directivo");
                } else {
                    Update_empleado.Visible = true;
                }
            }

            if (Update_empleado.Visible)
            {
                DataTable de2 = new DataTable();
                using (SqlConnection ce = new SqlConnection(conexion))
                {
                    string cmdBuscarNombre = "SELECT nombre FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdNombre = new SqlCommand(cmdBuscarNombre, ce);
                    ce.Open();
                    cmdNombre.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdNombre.ExecuteNonQuery();
                    string nombreConsulta = Convert.ToString(cmdNombre.ExecuteScalar());
                    TextBox_Nombre.Text = nombreConsulta;

                    string cmdBuscarApellidoP = "SELECT apellido_p FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdApellidoP = new SqlCommand(cmdBuscarApellidoP, ce);
                    cmdApellidoP.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdApellidoP.ExecuteNonQuery();
                    string apellidoPaConsulta = Convert.ToString(cmdApellidoP.ExecuteScalar());
                    TextBox_Apellido_P.Text = apellidoPaConsulta;

                    string cmdBuscarApellidoM = "SELECT apellido_m FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdApellidoM = new SqlCommand(cmdBuscarApellidoM, ce);
                    cmdApellidoM.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdApellidoM.ExecuteNonQuery();
                    string apellidoMaConsulta = Convert.ToString(cmdApellidoM.ExecuteScalar());
                    TextBox_Apellido_M.Text = apellidoMaConsulta;

                    string cmdBuscarFecNac = "SELECT Fec_Nac FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdFecNac = new SqlCommand(cmdBuscarFecNac, ce);
                    cmdFecNac.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdFecNac.ExecuteNonQuery();
                    string FecNacConsulta = Convert.ToString(cmdFecNac.ExecuteScalar());
                    string fechaVisible = FecNacConsulta.Remove(10, 15);
                    fechaVisible = (InvertirFecha(fechaVisible));
                    TextBox_Fec_Nac.Text = fechaVisible;

                    string cmdBuscarRFC = "SELECT rfc FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdRFC = new SqlCommand(cmdBuscarRFC, ce);
                    cmdRFC.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdRFC.ExecuteNonQuery();
                    string rfcConsulta = Convert.ToString(cmdRFC.ExecuteScalar());
                    TextBox_RFC.Text = rfcConsulta;

                    string cmdBuscarNomCentro = "SELECT Nom_Centro FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'No'";
                    SqlCommand cmdNomCentro = new SqlCommand(cmdBuscarNomCentro, ce);
                    cmdNomCentro.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                    cmdNomCentro.ExecuteNonQuery();
                    string NomCentroConsulta = Convert.ToString(cmdNomCentro.ExecuteScalar());
                    TextBox_Nom_Centro.Text = NomCentroConsulta;

                }
            }
        }

        private void Update_empleado_Click(object sender, EventArgs e)
        {
            
        }

        private void Update_Directivo_Click(object sender, EventArgs e)
        {
           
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
                } else {
                    Update_Directivo.Visible = true;
                }

                if (Update_Directivo.Visible)
                {
                    DataTable de2 = new DataTable();
                    using (SqlConnection ce = new SqlConnection(conexion))
                    {
                        string cmdBuscarNombre = "SELECT nombre FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdNombre = new SqlCommand(cmdBuscarNombre, ce);
                        ce.Open();
                        cmdNombre.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdNombre.ExecuteNonQuery();
                        string nombreConsulta = Convert.ToString(cmdNombre.ExecuteScalar());
                        TextBox_Nombre.Text = nombreConsulta;

                        string cmdBuscarApellidoP = "SELECT apellido_p FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdApellidoP = new SqlCommand(cmdBuscarApellidoP, ce);
                        cmdApellidoP.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdApellidoP.ExecuteNonQuery();
                        string apellidoPaConsulta = Convert.ToString(cmdApellidoP.ExecuteScalar());
                        TextBox_Apellido_P.Text = apellidoPaConsulta;

                        string cmdBuscarApellidoM = "SELECT apellido_m FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdApellidoM = new SqlCommand(cmdBuscarApellidoM, ce);
                        cmdApellidoM.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdApellidoM.ExecuteNonQuery();
                        string apellidoMaConsulta = Convert.ToString(cmdApellidoM.ExecuteScalar());
                        TextBox_Apellido_M.Text = apellidoMaConsulta;

                        string cmdBuscarFecNac = "SELECT Fec_Nac FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdFecNac = new SqlCommand(cmdBuscarFecNac, ce);
                        cmdFecNac.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdFecNac.ExecuteNonQuery();
                        string FecNacConsulta = Convert.ToString(cmdFecNac.ExecuteScalar());
                        string fechaVisible = FecNacConsulta.Remove(10, 15);
                        fechaVisible = (InvertirFecha(fechaVisible));
                        TextBox_Fec_Nac.Text = fechaVisible;

                        string cmdBuscarRFC = "SELECT rfc FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdRFC = new SqlCommand(cmdBuscarRFC, ce);
                        cmdRFC.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdRFC.ExecuteNonQuery();
                        string rfcConsulta = Convert.ToString(cmdRFC.ExecuteScalar());
                        TextBox_RFC.Text = rfcConsulta;

                        string cmdBuscarNomCentro = "SELECT Nom_Centro FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdNomCentro = new SqlCommand(cmdBuscarNomCentro, ce);
                        cmdNomCentro.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdNomCentro.ExecuteNonQuery();
                        string NomCentroConsulta = Convert.ToString(cmdNomCentro.ExecuteScalar());
                        TextBox_Nom_Centro.Text = NomCentroConsulta;

                        string cmdBuscarIdCentro = "SELECT ID_Centro FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdIdCentro = new SqlCommand(cmdBuscarIdCentro, ce);
                        cmdIdCentro.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdIdCentro.ExecuteNonQuery();
                        string IdCentroConsulta = Convert.ToString(cmdIdCentro.ExecuteScalar());
                        TextBox_ID_Centro.Text = IdCentroConsulta;

                        string cmdBuscarCombustible = "SELECT presta_combustible FROM empleados WHERE ID_Empleado = @ID_Empleado AND directivo = 'Si'";
                        SqlCommand cmdCombustible = new SqlCommand(cmdBuscarCombustible, ce);
                        cmdCombustible.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                        cmdCombustible.ExecuteNonQuery();
                        string CombustibleConsulta = Convert.ToString(cmdCombustible.ExecuteScalar());
                        TextBox_Presta_Combustible.Text = CombustibleConsulta;
                    }
                }
            }
        }

        private void Update_Directivo_Click_1(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdActualizar = "UPDATE empleados SET nombre = @Nombre, apellido_p = @Apellido_P, apellido_m = @Apellido_M, fec_nac = @Fec_Nac, rfc = @RFC, nom_centro = @Nom_Centro, ID_Centro = @ID_Centro, presta_combustible = @Presta_Combustible WHERE id_empleado = @ID_Empleado and directivo = 'Si'";
                SqlCommand cmdSQL = new SqlCommand(cmdActualizar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                cmdSQL.Parameters.AddWithValue("@Nombre", TextBox_Nombre.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_P", TextBox_Apellido_P.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_M", TextBox_Apellido_M.Text);
                cmdSQL.Parameters.AddWithValue("@Fec_Nac", TextBox_Fec_Nac.Text);
                cmdSQL.Parameters.AddWithValue("@RFC", TextBox_RFC.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@ID_Centro", TextBox_ID_Centro.Text);
                cmdSQL.Parameters.AddWithValue("@Presta_Combustible", TextBox_Presta_Combustible.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron actualizados con exito");
            }
        }

        private void Update_empleado_Click_1(object sender, EventArgs e)
        {
            DataTable ue = new DataTable();
            using (SqlConnection ce = new SqlConnection(conexion))
            {
                string cmdActualizar = "UPDATE empleados SET nombre = @Nombre, apellido_p = @Apellido_P, apellido_m = @Apellido_M, fec_nac = @Fec_Nac, rfc = @RFC, nom_centro = @Nom_Centro WHERE id_empleado = @ID_Empleado and directivo = 'No'";
                SqlCommand cmdSQL = new SqlCommand(cmdActualizar, ce);
                ce.Open();
                cmdSQL.Parameters.AddWithValue("@ID_Empleado", TextBox_ID.Text);
                cmdSQL.Parameters.AddWithValue("@Nombre", TextBox_Nombre.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_P", TextBox_Apellido_P.Text);
                cmdSQL.Parameters.AddWithValue("@Apellido_M", TextBox_Apellido_M.Text);
                cmdSQL.Parameters.AddWithValue("@Fec_Nac", TextBox_Fec_Nac.Text);
                cmdSQL.Parameters.AddWithValue("@RFC", TextBox_RFC.Text);
                cmdSQL.Parameters.AddWithValue("@Nom_Centro", TextBox_Nom_Centro.Text);
                cmdSQL.ExecuteNonQuery();
                MessageBox.Show("Los datos fueron actualizados con exito");
            }
        }
    }
}
