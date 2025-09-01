using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Act1_Lenguajes3
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        string conexion = "Data Source=SPLINTERINO\\SQLEXPRESS;Initial Catalog=Coppel_Tienda;Integrated Security=True";

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e) //Label de menu de opciones coppel
        {
            
        }

        private void label2_Click(object sender, EventArgs e) //Label texto empleados
        {

        }

        private void Create_Empleados_Click(object sender, EventArgs e) //Boton crear empleados
        {
            using (Registro_Trabajadores ventanaRegistros_Trabajadores = new Registro_Trabajadores("CE")) //CE = Create Empleados
            ventanaRegistros_Trabajadores.ShowDialog();
        }

        private void Read_Empleados_Click(object sender, EventArgs e) //Boton leer empleados
        {
            using (Registros ventanaRegistros = new Registros("RE")) //RE = Read Empleados
            ventanaRegistros.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e) //Label texto DIrectivo
        {

        }

        private void label4_Click(object sender, EventArgs e) //Label texto Centros
        {

        }

        private void Create_Directivo_Click(object sender, EventArgs e) //Boton crear directivo
        {
            using (Registro_Trabajadores ventanaRegistros_Trabajadores = new Registro_Trabajadores("CD")) //CD = Create Directivo
            ventanaRegistros_Trabajadores.ShowDialog();
        }

        private void Read_Directivo_Click(object sender, EventArgs e) //Boton leer directivo
        {
            using (Registros ventanaRegistros = new Registros("RD")) //RD = Read Directivos
            ventanaRegistros.ShowDialog();
        }

        private void Create_Centro_Click(object sender, EventArgs e) //Boton crear centro
        {
            using (Registro_Centros ventanaregistrosCentros = new Registro_Centros()) //RE = Read Empleados
            ventanaregistrosCentros.ShowDialog();
        }

        private void Read_Centro_Click(object sender, EventArgs e) //Boton leer centro
        {
            using (Registros ventanaRegistros = new Registros("RC")) //RC = Read Centros
            ventanaRegistros.ShowDialog();
        }

        private void Update_Empleados_Click(object sender, EventArgs e)
        {
            using (Editar_Trabajadores ventanaEdit_Trabajadores = new Editar_Trabajadores("UE")) //UE = Update Empleados
            ventanaEdit_Trabajadores.ShowDialog();
        }

        private void Update_Directivos_Click(object sender, EventArgs e)
        {
            using (Editar_Trabajadores ventanaEdit_Trabajadores = new Editar_Trabajadores("UD")) //UD = Update Directivos
            ventanaEdit_Trabajadores.ShowDialog();
        }

        private void Update_Centro_Click(object sender, EventArgs e)
        {
            using (Editar_Centros ventanaEdit_Centros = new Editar_Centros())
            ventanaEdit_Centros.ShowDialog();
        }

        private void Delete_Empleados_Click(object sender, EventArgs e)
        {
            using (Eliminar_Trabajadores ventanaDelete_Trabajadores = new Eliminar_Trabajadores("DE")) //DE = Delete Empleados
            ventanaDelete_Trabajadores.ShowDialog();
        }

        private void Delete_Directivos_Click(object sender, EventArgs e)
        {
            using (Eliminar_Trabajadores ventanaDelete_Trabajadores = new Eliminar_Trabajadores("DD")) //DD = Delete Directivos
            ventanaDelete_Trabajadores.ShowDialog();
        }

        private void Delete_Centros_Click(object sender, EventArgs e)
        {
            using (Eliminar_Centros ventanaDelete_Centros = new Eliminar_Centros())
                ventanaDelete_Centros.ShowDialog();
        }
    }
}
