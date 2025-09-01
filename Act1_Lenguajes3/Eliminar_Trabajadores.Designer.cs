namespace Act1_Lenguajes3
{
    partial class Eliminar_Trabajadores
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
            this.Buscar_Directivo = new System.Windows.Forms.Button();
            this.TextBox_ID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Titulo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Buscar_Empleado = new System.Windows.Forms.Button();
            this.msj_confirmacion = new System.Windows.Forms.Label();
            this.Delete_Empleado = new System.Windows.Forms.Button();
            this.Delete_Directivo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Buscar_Directivo
            // 
            this.Buscar_Directivo.Location = new System.Drawing.Point(409, 82);
            this.Buscar_Directivo.Name = "Buscar_Directivo";
            this.Buscar_Directivo.Size = new System.Drawing.Size(136, 38);
            this.Buscar_Directivo.TabIndex = 69;
            this.Buscar_Directivo.Text = "Buscar Directivo";
            this.Buscar_Directivo.UseVisualStyleBackColor = true;
            this.Buscar_Directivo.Click += new System.EventHandler(this.Buscar_Directivo_Click);
            // 
            // TextBox_ID
            // 
            this.TextBox_ID.Location = new System.Drawing.Point(224, 90);
            this.TextBox_ID.Name = "TextBox_ID";
            this.TextBox_ID.Size = new System.Drawing.Size(179, 22);
            this.TextBox_ID.TabIndex = 68;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 16);
            this.label1.TabIndex = 67;
            this.label1.Text = "Ingrese el ID del empleado";
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Titulo.Location = new System.Drawing.Point(264, 9);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(339, 39);
            this.Titulo.TabIndex = 65;
            this.Titulo.Text = "Eliminar trabajadores";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 66;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(52, 135);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(678, 264);
            this.dataGridView1.TabIndex = 70;
            // 
            // Buscar_Empleado
            // 
            this.Buscar_Empleado.Location = new System.Drawing.Point(409, 82);
            this.Buscar_Empleado.Name = "Buscar_Empleado";
            this.Buscar_Empleado.Size = new System.Drawing.Size(136, 38);
            this.Buscar_Empleado.TabIndex = 71;
            this.Buscar_Empleado.Text = "Buscar Empleado";
            this.Buscar_Empleado.UseVisualStyleBackColor = true;
            this.Buscar_Empleado.Click += new System.EventHandler(this.Buscar_Empleado_Click);
            // 
            // msj_confirmacion
            // 
            this.msj_confirmacion.AutoSize = true;
            this.msj_confirmacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.msj_confirmacion.Location = new System.Drawing.Point(47, 409);
            this.msj_confirmacion.Name = "msj_confirmacion";
            this.msj_confirmacion.Size = new System.Drawing.Size(352, 25);
            this.msj_confirmacion.TabIndex = 73;
            this.msj_confirmacion.Text = "¿Este es el registro que deseas borrar?";
            // 
            // Delete_Empleado
            // 
            this.Delete_Empleado.Location = new System.Drawing.Point(441, 405);
            this.Delete_Empleado.Name = "Delete_Empleado";
            this.Delete_Empleado.Size = new System.Drawing.Size(136, 38);
            this.Delete_Empleado.TabIndex = 74;
            this.Delete_Empleado.Text = "Eliminar Empleado";
            this.Delete_Empleado.UseVisualStyleBackColor = true;
            this.Delete_Empleado.Click += new System.EventHandler(this.Delete_Empleado_Click);
            // 
            // Delete_Directivo
            // 
            this.Delete_Directivo.Location = new System.Drawing.Point(441, 405);
            this.Delete_Directivo.Name = "Delete_Directivo";
            this.Delete_Directivo.Size = new System.Drawing.Size(136, 38);
            this.Delete_Directivo.TabIndex = 75;
            this.Delete_Directivo.Text = "Eliminar Directivo";
            this.Delete_Directivo.UseVisualStyleBackColor = true;
            this.Delete_Directivo.Click += new System.EventHandler(this.Delete_Directivo_Click);
            // 
            // Eliminar_Trabajadores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Delete_Directivo);
            this.Controls.Add(this.Delete_Empleado);
            this.Controls.Add(this.msj_confirmacion);
            this.Controls.Add(this.Buscar_Empleado);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Buscar_Directivo);
            this.Controls.Add(this.TextBox_ID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Titulo);
            this.Name = "Eliminar_Trabajadores";
            this.Text = "Eliminar_Trabajadores";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Buscar_Directivo;
        private System.Windows.Forms.TextBox TextBox_ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Buscar_Empleado;
        private System.Windows.Forms.Label msj_confirmacion;
        private System.Windows.Forms.Button Delete_Empleado;
        private System.Windows.Forms.Button Delete_Directivo;
    }
}