namespace Act1_Lenguajes3
{
    partial class Registro_Centros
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Titulo = new System.Windows.Forms.Label();
            this.TextBox = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TextBox_Nom_Centro = new System.Windows.Forms.TextBox();
            this.TextBox_ID_Centro = new System.Windows.Forms.TextBox();
            this.TextBox_Ciudad = new System.Windows.Forms.TextBox();
            this.add_centro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Titulo.Location = new System.Drawing.Point(221, 13);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(377, 39);
            this.Titulo.TabIndex = 22;
            this.Titulo.Text = "Formulario para centros";
            // 
            // TextBox
            // 
            this.TextBox.AutoSize = true;
            this.TextBox.Location = new System.Drawing.Point(51, 115);
            this.TextBox.Name = "TextBox";
            this.TextBox.Size = new System.Drawing.Size(66, 16);
            this.TextBox.TabIndex = 23;
            this.TextBox.Text = "ID_Centro";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 167);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 16);
            this.label1.TabIndex = 24;
            this.label1.Text = "Nombre del centro";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 219);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 25;
            this.label2.Text = "Ciudad";
            // 
            // TextBox_Nom_Centro
            // 
            this.TextBox_Nom_Centro.Location = new System.Drawing.Point(194, 164);
            this.TextBox_Nom_Centro.Name = "TextBox_Nom_Centro";
            this.TextBox_Nom_Centro.Size = new System.Drawing.Size(149, 22);
            this.TextBox_Nom_Centro.TabIndex = 26;
            // 
            // TextBox_ID_Centro
            // 
            this.TextBox_ID_Centro.Location = new System.Drawing.Point(194, 112);
            this.TextBox_ID_Centro.Name = "TextBox_ID_Centro";
            this.TextBox_ID_Centro.Size = new System.Drawing.Size(149, 22);
            this.TextBox_ID_Centro.TabIndex = 27;
            // 
            // TextBox_Ciudad
            // 
            this.TextBox_Ciudad.Location = new System.Drawing.Point(194, 216);
            this.TextBox_Ciudad.Name = "TextBox_Ciudad";
            this.TextBox_Ciudad.Size = new System.Drawing.Size(149, 22);
            this.TextBox_Ciudad.TabIndex = 28;
            // 
            // add_centro
            // 
            this.add_centro.Location = new System.Drawing.Point(533, 153);
            this.add_centro.Name = "add_centro";
            this.add_centro.Size = new System.Drawing.Size(144, 44);
            this.add_centro.TabIndex = 46;
            this.add_centro.Text = "Registrar Centro";
            this.add_centro.UseVisualStyleBackColor = true;
            this.add_centro.Click += new System.EventHandler(this.add_centro_Click);
            // 
            // Registro_Centros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.add_centro);
            this.Controls.Add(this.TextBox_Ciudad);
            this.Controls.Add(this.TextBox_ID_Centro);
            this.Controls.Add(this.TextBox_Nom_Centro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox);
            this.Controls.Add(this.Titulo);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Registro_Centros";
            this.Text = "Registro_Centros";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Label TextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TextBox_Nom_Centro;
        private System.Windows.Forms.TextBox TextBox_ID_Centro;
        private System.Windows.Forms.TextBox TextBox_Ciudad;
        private System.Windows.Forms.Button add_centro;
    }
}