namespace Act1_Lenguajes3
{
    partial class Eliminar_Centros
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
            this.Delete_Centro = new System.Windows.Forms.Button();
            this.msj_confirmacion = new System.Windows.Forms.Label();
            this.Buscar_Centro = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.TextBox_ID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Titulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Delete_Centro
            // 
            this.Delete_Centro.Location = new System.Drawing.Point(468, 405);
            this.Delete_Centro.Name = "Delete_Centro";
            this.Delete_Centro.Size = new System.Drawing.Size(136, 38);
            this.Delete_Centro.TabIndex = 91;
            this.Delete_Centro.Text = "Eliminar Centro";
            this.Delete_Centro.UseVisualStyleBackColor = true;
            this.Delete_Centro.Click += new System.EventHandler(this.Delete_Centro_Click);
            // 
            // msj_confirmacion
            // 
            this.msj_confirmacion.AutoSize = true;
            this.msj_confirmacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.msj_confirmacion.Location = new System.Drawing.Point(47, 409);
            this.msj_confirmacion.Name = "msj_confirmacion";
            this.msj_confirmacion.Size = new System.Drawing.Size(352, 25);
            this.msj_confirmacion.TabIndex = 90;
            this.msj_confirmacion.Text = "¿Este es el registro que deseas borrar?";
            // 
            // Buscar_Centro
            // 
            this.Buscar_Centro.Location = new System.Drawing.Point(409, 79);
            this.Buscar_Centro.Name = "Buscar_Centro";
            this.Buscar_Centro.Size = new System.Drawing.Size(136, 38);
            this.Buscar_Centro.TabIndex = 89;
            this.Buscar_Centro.Text = "Buscar Centro";
            this.Buscar_Centro.UseVisualStyleBackColor = true;
            this.Buscar_Centro.Click += new System.EventHandler(this.Buscar_Centro_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(52, 135);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(678, 264);
            this.dataGridView1.TabIndex = 88;
            // 
            // TextBox_ID
            // 
            this.TextBox_ID.Location = new System.Drawing.Point(210, 87);
            this.TextBox_ID.Name = "TextBox_ID";
            this.TextBox_ID.Size = new System.Drawing.Size(179, 22);
            this.TextBox_ID.TabIndex = 87;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 16);
            this.label1.TabIndex = 86;
            this.label1.Text = "Ingrese el ID del centro";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 85;
            this.pictureBox1.TabStop = false;
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Titulo.Location = new System.Drawing.Point(264, 9);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(269, 39);
            this.Titulo.TabIndex = 84;
            this.Titulo.Text = "Eliminar Centros";
            // 
            // Eliminar_Centros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Delete_Centro);
            this.Controls.Add(this.msj_confirmacion);
            this.Controls.Add(this.Buscar_Centro);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TextBox_ID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Titulo);
            this.Name = "Eliminar_Centros";
            this.Text = "Eliminar_Centros";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Delete_Centro;
        private System.Windows.Forms.Label msj_confirmacion;
        private System.Windows.Forms.Button Buscar_Centro;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox TextBox_ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Titulo;
    }
}