namespace Act1_Lenguajes3
{
    partial class Editar_Trabajadores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Titulo = new System.Windows.Forms.Label();
            this.TextBox_ID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Buscar_Empleado = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.Buscar_Directivo = new System.Windows.Forms.Button();
            this.Sí = new System.Windows.Forms.Label();
            this.TextBox_Nom_Centro = new System.Windows.Forms.TextBox();
            this.Uno = new System.Windows.Forms.Label();
            this.Cero = new System.Windows.Forms.Label();
            this.Directivo_Text = new System.Windows.Forms.Label();
            this.Empleado = new System.Windows.Forms.Label();
            this.No = new System.Windows.Forms.Label();
            this.TextBox_ID_Centro = new System.Windows.Forms.TextBox();
            this.TextBox_Presta_Combustible = new System.Windows.Forms.TextBox();
            this.Presta_Combustible = new System.Windows.Forms.Label();
            this.ID_Centro = new System.Windows.Forms.Label();
            this.Directivo = new System.Windows.Forms.Label();
            this.Desc_Puesto = new System.Windows.Forms.Label();
            this.ID_Puesto = new System.Windows.Forms.Label();
            this.Nom_Centro = new System.Windows.Forms.Label();
            this.TextBox_RFC = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TextBox_Fec_Nac = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBox_Apellido_M = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TextBox_Apellido_P = new System.Windows.Forms.TextBox();
            this.Apellido_P = new System.Windows.Forms.Label();
            this.TextBox_Nombre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Update_Directivo = new System.Windows.Forms.Button();
            this.Update_empleado = new System.Windows.Forms.Button();
            this.Solo_Directivos1 = new System.Windows.Forms.Label();
            this.Solo_Directivos2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(52, 329);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(315, 95);
            this.dataGridView1.TabIndex = 0;
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Titulo.Location = new System.Drawing.Point(181, 9);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(549, 39);
            this.Titulo.TabIndex = 56;
            this.Titulo.Text = "Formulario para editar trabajadores";
            // 
            // TextBox_ID
            // 
            this.TextBox_ID.Location = new System.Drawing.Point(224, 90);
            this.TextBox_ID.Name = "TextBox_ID";
            this.TextBox_ID.Size = new System.Drawing.Size(179, 22);
            this.TextBox_ID.TabIndex = 59;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 16);
            this.label1.TabIndex = 58;
            this.label1.Text = "Ingrese el ID del empleado";
            // 
            // Buscar_Empleado
            // 
            this.Buscar_Empleado.Location = new System.Drawing.Point(409, 82);
            this.Buscar_Empleado.Name = "Buscar_Empleado";
            this.Buscar_Empleado.Size = new System.Drawing.Size(136, 38);
            this.Buscar_Empleado.TabIndex = 60;
            this.Buscar_Empleado.Text = "Buscar Empleado";
            this.Buscar_Empleado.UseVisualStyleBackColor = true;
            this.Buscar_Empleado.Click += new System.EventHandler(this.Buscar_Trabajador_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(383, 394);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(250, 16);
            this.label2.TabIndex = 61;
            this.label2.Text = "¿Este es el trabajador que desea editar?";
            // 
            // Buscar_Directivo
            // 
            this.Buscar_Directivo.Location = new System.Drawing.Point(409, 82);
            this.Buscar_Directivo.Name = "Buscar_Directivo";
            this.Buscar_Directivo.Size = new System.Drawing.Size(136, 38);
            this.Buscar_Directivo.TabIndex = 64;
            this.Buscar_Directivo.Text = "Buscar Directivo";
            this.Buscar_Directivo.UseVisualStyleBackColor = true;
            this.Buscar_Directivo.Click += new System.EventHandler(this.Buscar_Directivo_Click);
            // 
            // Sí
            // 
            this.Sí.AutoSize = true;
            this.Sí.Location = new System.Drawing.Point(738, 267);
            this.Sí.Name = "Sí";
            this.Sí.Size = new System.Drawing.Size(19, 16);
            this.Sí.TabIndex = 101;
            this.Sí.Text = "Sí";
            // 
            // TextBox_Nom_Centro
            // 
            this.TextBox_Nom_Centro.Location = new System.Drawing.Point(578, 135);
            this.TextBox_Nom_Centro.Name = "TextBox_Nom_Centro";
            this.TextBox_Nom_Centro.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Nom_Centro.TabIndex = 100;
            // 
            // Uno
            // 
            this.Uno.AutoSize = true;
            this.Uno.Location = new System.Drawing.Point(743, 181);
            this.Uno.Name = "Uno";
            this.Uno.Size = new System.Drawing.Size(14, 16);
            this.Uno.TabIndex = 99;
            this.Uno.Text = "1";
            // 
            // Cero
            // 
            this.Cero.AutoSize = true;
            this.Cero.Location = new System.Drawing.Point(575, 181);
            this.Cero.Name = "Cero";
            this.Cero.Size = new System.Drawing.Size(14, 16);
            this.Cero.TabIndex = 98;
            this.Cero.Text = "0";
            // 
            // Directivo_Text
            // 
            this.Directivo_Text.AutoSize = true;
            this.Directivo_Text.Location = new System.Drawing.Point(697, 224);
            this.Directivo_Text.Name = "Directivo_Text";
            this.Directivo_Text.Size = new System.Drawing.Size(60, 16);
            this.Directivo_Text.TabIndex = 97;
            this.Directivo_Text.Text = "Directivo";
            // 
            // Empleado
            // 
            this.Empleado.AutoSize = true;
            this.Empleado.Location = new System.Drawing.Point(575, 224);
            this.Empleado.Name = "Empleado";
            this.Empleado.Size = new System.Drawing.Size(70, 16);
            this.Empleado.TabIndex = 96;
            this.Empleado.Text = "Empleado";
            // 
            // No
            // 
            this.No.AutoSize = true;
            this.No.Location = new System.Drawing.Point(575, 267);
            this.No.Name = "No";
            this.No.Size = new System.Drawing.Size(25, 16);
            this.No.TabIndex = 95;
            this.No.Text = "No";
            // 
            // TextBox_ID_Centro
            // 
            this.TextBox_ID_Centro.Location = new System.Drawing.Point(578, 300);
            this.TextBox_ID_Centro.Name = "TextBox_ID_Centro";
            this.TextBox_ID_Centro.Size = new System.Drawing.Size(179, 22);
            this.TextBox_ID_Centro.TabIndex = 94;
            // 
            // TextBox_Presta_Combustible
            // 
            this.TextBox_Presta_Combustible.Location = new System.Drawing.Point(578, 343);
            this.TextBox_Presta_Combustible.Name = "TextBox_Presta_Combustible";
            this.TextBox_Presta_Combustible.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Presta_Combustible.TabIndex = 93;
            // 
            // Presta_Combustible
            // 
            this.Presta_Combustible.AutoSize = true;
            this.Presta_Combustible.Location = new System.Drawing.Point(406, 343);
            this.Presta_Combustible.Name = "Presta_Combustible";
            this.Presta_Combustible.Size = new System.Drawing.Size(166, 16);
            this.Presta_Combustible.TabIndex = 92;
            this.Presta_Combustible.Text = "Prestación de combustible";
            // 
            // ID_Centro
            // 
            this.ID_Centro.AutoSize = true;
            this.ID_Centro.Location = new System.Drawing.Point(406, 306);
            this.ID_Centro.Name = "ID_Centro";
            this.ID_Centro.Size = new System.Drawing.Size(82, 16);
            this.ID_Centro.TabIndex = 91;
            this.ID_Centro.Text = "ID del centro";
            // 
            // Directivo
            // 
            this.Directivo.AutoSize = true;
            this.Directivo.Location = new System.Drawing.Point(406, 267);
            this.Directivo.Name = "Directivo";
            this.Directivo.Size = new System.Drawing.Size(60, 16);
            this.Directivo.TabIndex = 90;
            this.Directivo.Text = "Directivo";
            // 
            // Desc_Puesto
            // 
            this.Desc_Puesto.AutoSize = true;
            this.Desc_Puesto.Location = new System.Drawing.Point(406, 224);
            this.Desc_Puesto.Name = "Desc_Puesto";
            this.Desc_Puesto.Size = new System.Drawing.Size(145, 16);
            this.Desc_Puesto.TabIndex = 89;
            this.Desc_Puesto.Text = "Descripción del puesto";
            // 
            // ID_Puesto
            // 
            this.ID_Puesto.AutoSize = true;
            this.ID_Puesto.Location = new System.Drawing.Point(406, 181);
            this.ID_Puesto.Name = "ID_Puesto";
            this.ID_Puesto.Size = new System.Drawing.Size(86, 16);
            this.ID_Puesto.TabIndex = 88;
            this.ID_Puesto.Text = "ID del puesto";
            // 
            // Nom_Centro
            // 
            this.Nom_Centro.AutoSize = true;
            this.Nom_Centro.Location = new System.Drawing.Point(406, 138);
            this.Nom_Centro.Name = "Nom_Centro";
            this.Nom_Centro.Size = new System.Drawing.Size(118, 16);
            this.Nom_Centro.TabIndex = 87;
            this.Nom_Centro.Text = "Nombre del centro";
            // 
            // TextBox_RFC
            // 
            this.TextBox_RFC.Location = new System.Drawing.Point(188, 294);
            this.TextBox_RFC.Name = "TextBox_RFC";
            this.TextBox_RFC.Size = new System.Drawing.Size(179, 22);
            this.TextBox_RFC.TabIndex = 86;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(50, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 16);
            this.label5.TabIndex = 85;
            this.label5.Text = "RFC";
            // 
            // TextBox_Fec_Nac
            // 
            this.TextBox_Fec_Nac.Location = new System.Drawing.Point(188, 257);
            this.TextBox_Fec_Nac.Name = "TextBox_Fec_Nac";
            this.TextBox_Fec_Nac.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Fec_Nac.TabIndex = 84;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 263);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 16);
            this.label4.TabIndex = 83;
            this.label4.Text = "Fecha de nacimiento";
            // 
            // TextBox_Apellido_M
            // 
            this.TextBox_Apellido_M.Location = new System.Drawing.Point(188, 218);
            this.TextBox_Apellido_M.Name = "TextBox_Apellido_M";
            this.TextBox_Apellido_M.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Apellido_M.TabIndex = 82;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 16);
            this.label3.TabIndex = 81;
            this.label3.Text = "Apellido Materno";
            // 
            // TextBox_Apellido_P
            // 
            this.TextBox_Apellido_P.Location = new System.Drawing.Point(188, 175);
            this.TextBox_Apellido_P.Name = "TextBox_Apellido_P";
            this.TextBox_Apellido_P.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Apellido_P.TabIndex = 80;
            // 
            // Apellido_P
            // 
            this.Apellido_P.AutoSize = true;
            this.Apellido_P.Location = new System.Drawing.Point(50, 181);
            this.Apellido_P.Name = "Apellido_P";
            this.Apellido_P.Size = new System.Drawing.Size(107, 16);
            this.Apellido_P.TabIndex = 79;
            this.Apellido_P.Text = "Apellido Paterno";
            // 
            // TextBox_Nombre
            // 
            this.TextBox_Nombre.Location = new System.Drawing.Point(188, 132);
            this.TextBox_Nombre.Name = "TextBox_Nombre";
            this.TextBox_Nombre.Size = new System.Drawing.Size(179, 22);
            this.TextBox_Nombre.TabIndex = 78;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(50, 138);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 16);
            this.label6.TabIndex = 77;
            this.label6.Text = "Nombre";
            // 
            // Update_Directivo
            // 
            this.Update_Directivo.Location = new System.Drawing.Point(644, 380);
            this.Update_Directivo.Name = "Update_Directivo";
            this.Update_Directivo.Size = new System.Drawing.Size(144, 44);
            this.Update_Directivo.TabIndex = 103;
            this.Update_Directivo.Text = "Modificar Directivo";
            this.Update_Directivo.UseVisualStyleBackColor = true;
            this.Update_Directivo.Click += new System.EventHandler(this.Update_Directivo_Click_1);
            // 
            // Update_empleado
            // 
            this.Update_empleado.Location = new System.Drawing.Point(644, 380);
            this.Update_empleado.Name = "Update_empleado";
            this.Update_empleado.Size = new System.Drawing.Size(144, 44);
            this.Update_empleado.TabIndex = 102;
            this.Update_empleado.Text = "Modificar empleado";
            this.Update_empleado.UseVisualStyleBackColor = true;
            this.Update_empleado.Click += new System.EventHandler(this.Update_empleado_Click_1);
            // 
            // Solo_Directivos1
            // 
            this.Solo_Directivos1.AutoSize = true;
            this.Solo_Directivos1.Location = new System.Drawing.Point(578, 306);
            this.Solo_Directivos1.Name = "Solo_Directivos1";
            this.Solo_Directivos1.Size = new System.Drawing.Size(127, 16);
            this.Solo_Directivos1.TabIndex = 105;
            this.Solo_Directivos1.Text = "Solo para directivos";
            // 
            // Solo_Directivos2
            // 
            this.Solo_Directivos2.AutoSize = true;
            this.Solo_Directivos2.Location = new System.Drawing.Point(578, 343);
            this.Solo_Directivos2.Name = "Solo_Directivos2";
            this.Solo_Directivos2.Size = new System.Drawing.Size(127, 16);
            this.Solo_Directivos2.TabIndex = 104;
            this.Solo_Directivos2.Text = "Solo para directivos";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 57;
            this.pictureBox1.TabStop = false;
            // 
            // Editar_Trabajadores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Update_Directivo);
            this.Controls.Add(this.Update_empleado);
            this.Controls.Add(this.Sí);
            this.Controls.Add(this.TextBox_Nom_Centro);
            this.Controls.Add(this.Uno);
            this.Controls.Add(this.Cero);
            this.Controls.Add(this.Directivo_Text);
            this.Controls.Add(this.Empleado);
            this.Controls.Add(this.No);
            this.Controls.Add(this.TextBox_ID_Centro);
            this.Controls.Add(this.TextBox_Presta_Combustible);
            this.Controls.Add(this.Presta_Combustible);
            this.Controls.Add(this.ID_Centro);
            this.Controls.Add(this.Directivo);
            this.Controls.Add(this.Desc_Puesto);
            this.Controls.Add(this.ID_Puesto);
            this.Controls.Add(this.Nom_Centro);
            this.Controls.Add(this.TextBox_RFC);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextBox_Fec_Nac);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextBox_Apellido_M);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextBox_Apellido_P);
            this.Controls.Add(this.Apellido_P);
            this.Controls.Add(this.TextBox_Nombre);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Buscar_Directivo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Buscar_Empleado);
            this.Controls.Add(this.TextBox_ID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Titulo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Solo_Directivos1);
            this.Controls.Add(this.Solo_Directivos2);
            this.Name = "Editar_Trabajadores";
            this.Text = "Editar_Trabajadores";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox TextBox_ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Buscar_Empleado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Buscar_Directivo;
        private System.Windows.Forms.Label Sí;
        private System.Windows.Forms.TextBox TextBox_Nom_Centro;
        private System.Windows.Forms.Label Uno;
        private System.Windows.Forms.Label Cero;
        private System.Windows.Forms.Label Directivo_Text;
        private System.Windows.Forms.Label Empleado;
        private System.Windows.Forms.Label No;
        private System.Windows.Forms.TextBox TextBox_ID_Centro;
        private System.Windows.Forms.TextBox TextBox_Presta_Combustible;
        private System.Windows.Forms.Label Presta_Combustible;
        private System.Windows.Forms.Label ID_Centro;
        private System.Windows.Forms.Label Directivo;
        private System.Windows.Forms.Label Desc_Puesto;
        private System.Windows.Forms.Label ID_Puesto;
        private System.Windows.Forms.Label Nom_Centro;
        private System.Windows.Forms.TextBox TextBox_RFC;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TextBox_Fec_Nac;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBox_Apellido_M;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TextBox_Apellido_P;
        private System.Windows.Forms.Label Apellido_P;
        private System.Windows.Forms.TextBox TextBox_Nombre;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button Update_Directivo;
        private System.Windows.Forms.Button Update_empleado;
        private System.Windows.Forms.Label Solo_Directivos1;
        private System.Windows.Forms.Label Solo_Directivos2;
    }
}