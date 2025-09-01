namespace Act1_Lenguajes3
{
    partial class Menu
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.labelEmpleados = new System.Windows.Forms.Label();
            this.labelDirectivo = new System.Windows.Forms.Label();
            this.labelCentros = new System.Windows.Forms.Label();
            this.Create_Directivo = new System.Windows.Forms.Button();
            this.Create_Empleados = new System.Windows.Forms.Button();
            this.Create_Centro = new System.Windows.Forms.Button();
            this.Read_Empleados = new System.Windows.Forms.Button();
            this.Read_Directivo = new System.Windows.Forms.Button();
            this.Read_Centro = new System.Windows.Forms.Button();
            this.Update_Empleados = new System.Windows.Forms.Button();
            this.Delete_Empleados = new System.Windows.Forms.Button();
            this.Update_Directivos = new System.Windows.Forms.Button();
            this.Delete_Directivos = new System.Windows.Forms.Button();
            this.Delete_Centros = new System.Windows.Forms.Button();
            this.Update_Centro = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.Location = new System.Drawing.Point(256, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Menú de opciones Coppel";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelEmpleados
            // 
            this.labelEmpleados.AutoSize = true;
            this.labelEmpleados.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelEmpleados.Location = new System.Drawing.Point(84, 104);
            this.labelEmpleados.Name = "labelEmpleados";
            this.labelEmpleados.Size = new System.Drawing.Size(136, 29);
            this.labelEmpleados.TabIndex = 1;
            this.labelEmpleados.Text = "Empleados";
            this.labelEmpleados.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelDirectivo
            // 
            this.labelDirectivo.AutoSize = true;
            this.labelDirectivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelDirectivo.Location = new System.Drawing.Point(331, 104);
            this.labelDirectivo.Name = "labelDirectivo";
            this.labelDirectivo.Size = new System.Drawing.Size(119, 29);
            this.labelDirectivo.TabIndex = 4;
            this.labelDirectivo.Text = "Directivos";
            this.labelDirectivo.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelCentros
            // 
            this.labelCentros.AutoSize = true;
            this.labelCentros.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelCentros.Location = new System.Drawing.Point(587, 104);
            this.labelCentros.Name = "labelCentros";
            this.labelCentros.Size = new System.Drawing.Size(97, 29);
            this.labelCentros.TabIndex = 5;
            this.labelCentros.Text = "Centros";
            this.labelCentros.Click += new System.EventHandler(this.label4_Click);
            // 
            // Create_Directivo
            // 
            this.Create_Directivo.Location = new System.Drawing.Point(308, 136);
            this.Create_Directivo.Name = "Create_Directivo";
            this.Create_Directivo.Size = new System.Drawing.Size(162, 53);
            this.Create_Directivo.TabIndex = 6;
            this.Create_Directivo.Text = "Agregar Directivo";
            this.Create_Directivo.UseVisualStyleBackColor = true;
            this.Create_Directivo.Click += new System.EventHandler(this.Create_Directivo_Click);
            // 
            // Create_Empleados
            // 
            this.Create_Empleados.Location = new System.Drawing.Point(69, 136);
            this.Create_Empleados.Name = "Create_Empleados";
            this.Create_Empleados.Size = new System.Drawing.Size(162, 53);
            this.Create_Empleados.TabIndex = 8;
            this.Create_Empleados.Text = "Agregar Empleados";
            this.Create_Empleados.UseVisualStyleBackColor = true;
            this.Create_Empleados.Click += new System.EventHandler(this.Create_Empleados_Click);
            // 
            // Create_Centro
            // 
            this.Create_Centro.Location = new System.Drawing.Point(552, 136);
            this.Create_Centro.Name = "Create_Centro";
            this.Create_Centro.Size = new System.Drawing.Size(162, 53);
            this.Create_Centro.TabIndex = 11;
            this.Create_Centro.Text = "Agregar Centro";
            this.Create_Centro.UseVisualStyleBackColor = true;
            this.Create_Centro.Click += new System.EventHandler(this.Create_Centro_Click);
            // 
            // Read_Empleados
            // 
            this.Read_Empleados.Location = new System.Drawing.Point(69, 195);
            this.Read_Empleados.Name = "Read_Empleados";
            this.Read_Empleados.Size = new System.Drawing.Size(162, 53);
            this.Read_Empleados.TabIndex = 14;
            this.Read_Empleados.Text = "Ver Empleados";
            this.Read_Empleados.UseVisualStyleBackColor = true;
            this.Read_Empleados.Click += new System.EventHandler(this.Read_Empleados_Click);
            // 
            // Read_Directivo
            // 
            this.Read_Directivo.Location = new System.Drawing.Point(308, 195);
            this.Read_Directivo.Name = "Read_Directivo";
            this.Read_Directivo.Size = new System.Drawing.Size(162, 53);
            this.Read_Directivo.TabIndex = 15;
            this.Read_Directivo.Text = "Ver Directivo";
            this.Read_Directivo.UseVisualStyleBackColor = true;
            this.Read_Directivo.Click += new System.EventHandler(this.Read_Directivo_Click);
            // 
            // Read_Centro
            // 
            this.Read_Centro.Location = new System.Drawing.Point(552, 195);
            this.Read_Centro.Name = "Read_Centro";
            this.Read_Centro.Size = new System.Drawing.Size(162, 53);
            this.Read_Centro.TabIndex = 16;
            this.Read_Centro.Text = "Ver Centro";
            this.Read_Centro.UseVisualStyleBackColor = true;
            this.Read_Centro.Click += new System.EventHandler(this.Read_Centro_Click);
            // 
            // Update_Empleados
            // 
            this.Update_Empleados.Location = new System.Drawing.Point(69, 254);
            this.Update_Empleados.Name = "Update_Empleados";
            this.Update_Empleados.Size = new System.Drawing.Size(162, 53);
            this.Update_Empleados.TabIndex = 17;
            this.Update_Empleados.Text = "Modificar Empleados";
            this.Update_Empleados.UseVisualStyleBackColor = true;
            this.Update_Empleados.Click += new System.EventHandler(this.Update_Empleados_Click);
            // 
            // Delete_Empleados
            // 
            this.Delete_Empleados.Location = new System.Drawing.Point(69, 313);
            this.Delete_Empleados.Name = "Delete_Empleados";
            this.Delete_Empleados.Size = new System.Drawing.Size(162, 53);
            this.Delete_Empleados.TabIndex = 18;
            this.Delete_Empleados.Text = "Eliminar Empleados";
            this.Delete_Empleados.UseVisualStyleBackColor = true;
            this.Delete_Empleados.Click += new System.EventHandler(this.Delete_Empleados_Click);
            // 
            // Update_Directivos
            // 
            this.Update_Directivos.Location = new System.Drawing.Point(308, 254);
            this.Update_Directivos.Name = "Update_Directivos";
            this.Update_Directivos.Size = new System.Drawing.Size(162, 53);
            this.Update_Directivos.TabIndex = 19;
            this.Update_Directivos.Text = "Modificar Directivos";
            this.Update_Directivos.UseVisualStyleBackColor = true;
            this.Update_Directivos.Click += new System.EventHandler(this.Update_Directivos_Click);
            // 
            // Delete_Directivos
            // 
            this.Delete_Directivos.Location = new System.Drawing.Point(308, 313);
            this.Delete_Directivos.Name = "Delete_Directivos";
            this.Delete_Directivos.Size = new System.Drawing.Size(162, 53);
            this.Delete_Directivos.TabIndex = 20;
            this.Delete_Directivos.Text = "Eliminar Directivos";
            this.Delete_Directivos.UseVisualStyleBackColor = true;
            this.Delete_Directivos.Click += new System.EventHandler(this.Delete_Directivos_Click);
            // 
            // Delete_Centros
            // 
            this.Delete_Centros.Location = new System.Drawing.Point(552, 313);
            this.Delete_Centros.Name = "Delete_Centros";
            this.Delete_Centros.Size = new System.Drawing.Size(162, 53);
            this.Delete_Centros.TabIndex = 22;
            this.Delete_Centros.Text = "Eliminar centros";
            this.Delete_Centros.UseVisualStyleBackColor = true;
            this.Delete_Centros.Click += new System.EventHandler(this.Delete_Centros_Click);
            // 
            // Update_Centro
            // 
            this.Update_Centro.Location = new System.Drawing.Point(552, 254);
            this.Update_Centro.Name = "Update_Centro";
            this.Update_Centro.Size = new System.Drawing.Size(162, 53);
            this.Update_Centro.TabIndex = 21;
            this.Update_Centro.Text = "Modificar Centro";
            this.Update_Centro.UseVisualStyleBackColor = true;
            this.Update_Centro.Click += new System.EventHandler(this.Update_Centro_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Delete_Centros);
            this.Controls.Add(this.Update_Centro);
            this.Controls.Add(this.Delete_Directivos);
            this.Controls.Add(this.Update_Directivos);
            this.Controls.Add(this.Delete_Empleados);
            this.Controls.Add(this.Update_Empleados);
            this.Controls.Add(this.Read_Centro);
            this.Controls.Add(this.Read_Directivo);
            this.Controls.Add(this.Read_Empleados);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Create_Centro);
            this.Controls.Add(this.Create_Empleados);
            this.Controls.Add(this.Create_Directivo);
            this.Controls.Add(this.labelCentros);
            this.Controls.Add(this.labelDirectivo);
            this.Controls.Add(this.labelEmpleados);
            this.Controls.Add(this.label1);
            this.Name = "Menu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelEmpleados;
        private System.Windows.Forms.Label labelDirectivo;
        private System.Windows.Forms.Label labelCentros;
        private System.Windows.Forms.Button Create_Directivo;
        private System.Windows.Forms.Button Create_Empleados;
        private System.Windows.Forms.Button Create_Centro;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button Read_Empleados;
        private System.Windows.Forms.Button Read_Directivo;
        private System.Windows.Forms.Button Read_Centro;
        private System.Windows.Forms.Button Update_Empleados;
        private System.Windows.Forms.Button Delete_Empleados;
        private System.Windows.Forms.Button Update_Directivos;
        private System.Windows.Forms.Button Delete_Directivos;
        private System.Windows.Forms.Button Delete_Centros;
        private System.Windows.Forms.Button Update_Centro;
    }
}

