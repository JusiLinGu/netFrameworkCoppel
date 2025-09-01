namespace Act1_Lenguajes3
{
    partial class Registros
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Read_Directivo2 = new System.Windows.Forms.Button();
            this.Read_Empleados2 = new System.Windows.Forms.Button();
            this.Read_Centros2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(37, 76);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(705, 294);
            this.dataGridView1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Act1_Lenguajes3.Properties.Resources.coppel_logo;
            this.pictureBox1.Location = new System.Drawing.Point(37, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(197, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.Location = new System.Drawing.Point(347, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 29);
            this.label1.TabIndex = 15;
            this.label1.Text = "Registros";
            // 
            // Read_Directivo2
            // 
            this.Read_Directivo2.Location = new System.Drawing.Point(339, 376);
            this.Read_Directivo2.Name = "Read_Directivo2";
            this.Read_Directivo2.Size = new System.Drawing.Size(108, 51);
            this.Read_Directivo2.TabIndex = 16;
            this.Read_Directivo2.Text = "Ver directivos";
            this.Read_Directivo2.UseVisualStyleBackColor = true;
            this.Read_Directivo2.Click += new System.EventHandler(this.Read_Directivo2_Click);
            // 
            // Read_Empleados2
            // 
            this.Read_Empleados2.Location = new System.Drawing.Point(37, 376);
            this.Read_Empleados2.Name = "Read_Empleados2";
            this.Read_Empleados2.Size = new System.Drawing.Size(108, 51);
            this.Read_Empleados2.TabIndex = 17;
            this.Read_Empleados2.Text = "Ver empleados";
            this.Read_Empleados2.UseVisualStyleBackColor = true;
            this.Read_Empleados2.Click += new System.EventHandler(this.Read_Empleados2_Click);
            // 
            // Read_Centros2
            // 
            this.Read_Centros2.Location = new System.Drawing.Point(634, 376);
            this.Read_Centros2.Name = "Read_Centros2";
            this.Read_Centros2.Size = new System.Drawing.Size(108, 51);
            this.Read_Centros2.TabIndex = 18;
            this.Read_Centros2.Text = "Ver centros";
            this.Read_Centros2.UseVisualStyleBackColor = true;
            this.Read_Centros2.Click += new System.EventHandler(this.Read_Centros2_Click);
            // 
            // Registros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Read_Centros2);
            this.Controls.Add(this.Read_Empleados2);
            this.Controls.Add(this.Read_Directivo2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Registros";
            this.Text = "Lectura de registros";
            this.Load += new System.EventHandler(this.Read_Empleados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Read_Directivo2;
        private System.Windows.Forms.Button Read_Empleados2;
        private System.Windows.Forms.Button Read_Centros2;
    }
}