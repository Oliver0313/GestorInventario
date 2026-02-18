namespace CapaPresentación
{
    partial class Inventario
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
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.Cantidad = new System.Windows.Forms.Label();
            this.precio = new System.Windows.Forms.Label();
            this.producto = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.codigo = new System.Windows.Forms.Label();
            this.btnEliminar3 = new FontAwesome.Sharp.IconButton();
            this.btnEditar3 = new FontAwesome.Sharp.IconButton();
            this.btnGuardar3 = new FontAwesome.Sharp.IconButton();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(429, 46);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(659, 343);
            this.dataGridView2.TabIndex = 1;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(43, 258);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(201, 22);
            this.txtPrecio.TabIndex = 14;
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(43, 350);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(201, 22);
            this.txtCantidad.TabIndex = 13;
            // 
            // txtProducto
            // 
            this.txtProducto.Location = new System.Drawing.Point(43, 58);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.Size = new System.Drawing.Size(201, 22);
            this.txtProducto.TabIndex = 12;
            // 
            // Cantidad
            // 
            this.Cantidad.AutoSize = true;
            this.Cantidad.Location = new System.Drawing.Point(40, 319);
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.Size = new System.Drawing.Size(64, 16);
            this.Cantidad.TabIndex = 11;
            this.Cantidad.Text = "Cantidad:";
            // 
            // precio
            // 
            this.precio.AutoSize = true;
            this.precio.Location = new System.Drawing.Point(40, 227);
            this.precio.Name = "precio";
            this.precio.Size = new System.Drawing.Size(49, 16);
            this.precio.TabIndex = 10;
            this.precio.Text = "Precio:";
            // 
            // producto
            // 
            this.producto.AutoSize = true;
            this.producto.Location = new System.Drawing.Point(43, 30);
            this.producto.Name = "producto";
            this.producto.Size = new System.Drawing.Size(64, 16);
            this.producto.TabIndex = 9;
            this.producto.Text = "Producto:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(46, 157);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(201, 22);
            this.txtCodigo.TabIndex = 27;
            // 
            // codigo
            // 
            this.codigo.AutoSize = true;
            this.codigo.Location = new System.Drawing.Point(43, 126);
            this.codigo.Name = "codigo";
            this.codigo.Size = new System.Drawing.Size(54, 16);
            this.codigo.TabIndex = 26;
            this.codigo.Text = "Codigo:";
            // 
            // btnEliminar3
            // 
            this.btnEliminar3.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnEliminar3.IconColor = System.Drawing.Color.Black;
            this.btnEliminar3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnEliminar3.Location = new System.Drawing.Point(286, 238);
            this.btnEliminar3.Name = "btnEliminar3";
            this.btnEliminar3.Size = new System.Drawing.Size(116, 63);
            this.btnEliminar3.TabIndex = 25;
            this.btnEliminar3.UseVisualStyleBackColor = true;
            this.btnEliminar3.Click += new System.EventHandler(this.btnEliminar3_Click);
            // 
            // btnEditar3
            // 
            this.btnEditar3.IconChar = FontAwesome.Sharp.IconChar.PencilAlt;
            this.btnEditar3.IconColor = System.Drawing.Color.Black;
            this.btnEditar3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnEditar3.Location = new System.Drawing.Point(286, 146);
            this.btnEditar3.Name = "btnEditar3";
            this.btnEditar3.Size = new System.Drawing.Size(116, 63);
            this.btnEditar3.TabIndex = 24;
            this.btnEditar3.UseVisualStyleBackColor = true;
            this.btnEditar3.Click += new System.EventHandler(this.btnEditar3_Click);
            // 
            // btnGuardar3
            // 
            this.btnGuardar3.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.btnGuardar3.IconColor = System.Drawing.Color.Black;
            this.btnGuardar3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGuardar3.Location = new System.Drawing.Point(286, 45);
            this.btnGuardar3.Name = "btnGuardar3";
            this.btnGuardar3.Size = new System.Drawing.Size(116, 63);
            this.btnGuardar3.TabIndex = 23;
            this.btnGuardar3.UseVisualStyleBackColor = true;
            this.btnGuardar3.Click += new System.EventHandler(this.btnGuardar3_Click);
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(941, 412);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(147, 56);
            this.btnRegresar.TabIndex = 28;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(286, 330);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(116, 63);
            this.btnLimpiar.TabIndex = 29;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(430, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 20;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(1078, 429);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(10, 22);
            this.txtBuscar.TabIndex = 21;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // Inventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 478);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.codigo);
            this.Controls.Add(this.btnEliminar3);
            this.Controls.Add(this.btnEditar3);
            this.Controls.Add(this.btnGuardar3);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtProducto);
            this.Controls.Add(this.Cantidad);
            this.Controls.Add(this.precio);
            this.Controls.Add(this.producto);
            this.Controls.Add(this.dataGridView2);
            this.Name = "Inventario";
            this.Text = "Inventario";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label Cantidad;
        private System.Windows.Forms.Label precio;
        private System.Windows.Forms.Label producto;
        private FontAwesome.Sharp.IconButton btnEliminar3;
        private FontAwesome.Sharp.IconButton btnEditar3;
        private FontAwesome.Sharp.IconButton btnGuardar3;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label codigo;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBuscar;
    }
}