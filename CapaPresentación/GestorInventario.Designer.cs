namespace CapaPresentación
{
    partial class GestorInventario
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnUsuarios2 = new System.Windows.Forms.Button();
            this.btnInventario2 = new System.Windows.Forms.Button();
            this.btnVenta = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.imgInventario = new System.Windows.Forms.PictureBox();
            this.imgUsuarios = new System.Windows.Forms.PictureBox();
            this.imgVolver = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgInventario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgUsuarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgVolver)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(545, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(38, 217);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(203, 52);
            this.btnVolver.TabIndex = 4;
            this.btnVolver.Text = "Volver al Login";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnUsuarios2
            // 
            this.btnUsuarios2.Location = new System.Drawing.Point(296, 217);
            this.btnUsuarios2.Name = "btnUsuarios2";
            this.btnUsuarios2.Size = new System.Drawing.Size(203, 52);
            this.btnUsuarios2.TabIndex = 5;
            this.btnUsuarios2.Text = "Usuarios";
            this.btnUsuarios2.UseVisualStyleBackColor = true;
            this.btnUsuarios2.Click += new System.EventHandler(this.btnUsuarios2_Click);
            // 
            // btnInventario2
            // 
            this.btnInventario2.Location = new System.Drawing.Point(38, 491);
            this.btnInventario2.Name = "btnInventario2";
            this.btnInventario2.Size = new System.Drawing.Size(203, 52);
            this.btnInventario2.TabIndex = 6;
            this.btnInventario2.Text = "Inventario";
            this.btnInventario2.UseVisualStyleBackColor = true;
            this.btnInventario2.Click += new System.EventHandler(this.btnInventario2_Click);
            // 
            // btnVenta
            // 
            this.btnVenta.Location = new System.Drawing.Point(296, 491);
            this.btnVenta.Name = "btnVenta";
            this.btnVenta.Size = new System.Drawing.Size(203, 52);
            this.btnVenta.TabIndex = 8;
            this.btnVenta.Text = "Venta";
            this.btnVenta.UseVisualStyleBackColor = true;
            this.btnVenta.Click += new System.EventHandler(this.btnVenta_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::CapaPresentación.Properties.Resources.punto_de_venta;
            this.pictureBox1.Location = new System.Drawing.Point(296, 315);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(203, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // imgInventario
            // 
            this.imgInventario.Image = global::CapaPresentación.Properties.Resources.inventario;
            this.imgInventario.Location = new System.Drawing.Point(38, 315);
            this.imgInventario.Name = "imgInventario";
            this.imgInventario.Size = new System.Drawing.Size(203, 170);
            this.imgInventario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgInventario.TabIndex = 3;
            this.imgInventario.TabStop = false;
            // 
            // imgUsuarios
            // 
            this.imgUsuarios.Image = global::CapaPresentación.Properties.Resources.pngwing_com;
            this.imgUsuarios.Location = new System.Drawing.Point(296, 41);
            this.imgUsuarios.Name = "imgUsuarios";
            this.imgUsuarios.Size = new System.Drawing.Size(203, 170);
            this.imgUsuarios.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgUsuarios.TabIndex = 2;
            this.imgUsuarios.TabStop = false;
            // 
            // imgVolver
            // 
            this.imgVolver.Image = global::CapaPresentación.Properties.Resources.regreso;
            this.imgVolver.Location = new System.Drawing.Point(38, 41);
            this.imgVolver.Name = "imgVolver";
            this.imgVolver.Size = new System.Drawing.Size(203, 170);
            this.imgVolver.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgVolver.TabIndex = 1;
            this.imgVolver.TabStop = false;
            // 
            // GestorInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(545, 558);
            this.Controls.Add(this.btnVenta);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnInventario2);
            this.Controls.Add(this.btnUsuarios2);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.imgInventario);
            this.Controls.Add(this.imgUsuarios);
            this.Controls.Add(this.imgVolver);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "GestorInventario";
            this.Text = "Inicio";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgInventario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgUsuarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgVolver)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.PictureBox imgVolver;
        private System.Windows.Forms.PictureBox imgUsuarios;
        private System.Windows.Forms.PictureBox imgInventario;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnUsuarios2;
        private System.Windows.Forms.Button btnInventario2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnVenta;
    }
}