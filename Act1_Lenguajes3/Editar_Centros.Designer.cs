namespace Act1_Lenguajes3
{
    partial class Editar_Centros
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
            this.label1 = new System.Windows.Forms.Label();
            this.TextBox_Ciudad = new System.Windows.Forms.TextBox();
            this.TextBox_ID_Centro = new System.Windows.Forms.TextBox();
            this.TextBox_Nom_Centro = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TextBox = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Buscar_Centro = new System.Windows.Forms.Button();
            this.Actualizar_Centro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.Location = new System.Drawing.Point(256, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 29);
            this.label1.TabIndex = 14;
            this.label1.Text = "Actualización de centros";
            // 
            // TextBox_Ciudad
            // 
            this.TextBox_Ciudad.Location = new System.Drawing.Point(211, 169);
            this.TextBox_Ciudad.Name = "TextBox_Ciudad";
            this.TextBox_Ciudad.Size = new System.Drawing.Size(245, 22);
            this.TextBox_Ciudad.TabIndex = 34;
            // 
            // TextBox_ID_Centro
            // 
            this.TextBox_ID_Centro.Location = new System.Drawing.Point(211, 96);
            this.TextBox_ID_Centro.Name = "TextBox_ID_Centro";
            this.TextBox_ID_Centro.Size = new System.Drawing.Size(245, 22);
            this.TextBox_ID_Centro.TabIndex = 33;
            // 
            // TextBox_Nom_Centro
            // 
            this.TextBox_Nom_Centro.Location = new System.Drawing.Point(211, 133);
            this.TextBox_Nom_Centro.Name = "TextBox_Nom_Centro";
            this.TextBox_Nom_Centro.Size = new System.Drawing.Size(245, 22);
            this.TextBox_Nom_Centro.TabIndex = 32;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 31;
            this.label2.Text = "Ciudad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 16);
            this.label3.TabIndex = 30;
            this.label3.Text = "Nombre del centro";
            // 
            // TextBox
            // 
            this.TextBox.AutoSize = true;
            this.TextBox.Location = new System.Drawing.Point(33, 99);
            this.TextBox.Name = "TextBox";
            this.TextBox.Size = new System.Drawing.Size(144, 16);
            this.TextBox.TabIndex = 29;
            this.TextBox.Text = "Ingresa el ID del centro";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(23, 214);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(765, 224);
            this.dataGridView1.TabIndex = 35;
            // 
            // Buscar_Centro
            // 
            this.Buscar_Centro.Location = new System.Drawing.Point(508, 83);
            this.Buscar_Centro.Name = "Buscar_Centro";
            this.Buscar_Centro.Size = new System.Drawing.Size(96, 48);
            this.Buscar_Centro.TabIndex = 36;
            this.Buscar_Centro.Text = "Buscar Centro";
            this.Buscar_Centro.UseVisualStyleBackColor = true;
            this.Buscar_Centro.Click += new System.EventHandler(this.Buscar_Centro_Click);
            // 
            // Actualizar_Centro
            // 
            this.Actualizar_Centro.Location = new System.Drawing.Point(508, 143);
            this.Actualizar_Centro.Name = "Actualizar_Centro";
            this.Actualizar_Centro.Size = new System.Drawing.Size(96, 48);
            this.Actualizar_Centro.TabIndex = 37;
            this.Actualizar_Centro.Text = "Actualizar Centro";
            this.Actualizar_Centro.UseVisualStyleBackColor = true;
            this.Actualizar_Centro.Click += new System.EventHandler(this.Actualizar_Centro_Click);
            // 
            // Editar_Centros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Actualizar_Centro);
            this.Controls.Add(this.Buscar_Centro);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TextBox_Ciudad);
            this.Controls.Add(this.TextBox_ID_Centro);
            this.Controls.Add(this.TextBox_Nom_Centro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextBox);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "Editar_Centros";
            this.Text = "Editar_Centros";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TextBox_Ciudad;
        private System.Windows.Forms.TextBox TextBox_ID_Centro;
        private System.Windows.Forms.TextBox TextBox_Nom_Centro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label TextBox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Buscar_Centro;
        private System.Windows.Forms.Button Actualizar_Centro;
    }
}