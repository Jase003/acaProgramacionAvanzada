namespace App.Presentacion.Formularios
{
    partial class IngresoFrm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblBodega = new Label();
            cboBodega = new ComboBox();
            lblProducto = new Label();
            cboProducto = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblObservacion = new Label();
            txtObservacion = new TextBox();
            btnGuardar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F);
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar ingreso";
            // 
            // lblBodega
            // 
            lblBodega.AutoSize = true;
            lblBodega.Location = new Point(20, 64);
            lblBodega.Name = "lblBodega";
            lblBodega.TabIndex = 1;
            lblBodega.Text = "Bodega";
            // 
            // cboBodega
            // 
            cboBodega.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBodega.Location = new Point(20, 86);
            cboBodega.Name = "cboBodega";
            cboBodega.Size = new Size(360, 25);
            cboBodega.TabIndex = 2;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(20, 124);
            lblProducto.Name = "lblProducto";
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto";
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Location = new Point(20, 146);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(360, 25);
            cboProducto.TabIndex = 4;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(20, 184);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 5;
            lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.DecimalPlaces = 2;
            nudCantidad.Location = new Point(20, 206);
            nudCantidad.Maximum = 99999999.99m;
            nudCantidad.Minimum = 0m;
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(160, 25);
            nudCantidad.TabIndex = 6;
            nudCantidad.ThousandsSeparator = true;
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.Location = new Point(20, 244);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.TabIndex = 7;
            lblObservacion.Text = "Observación (opcional)";
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(20, 266);
            txtObservacion.MaxLength = 255;
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(360, 25);
            txtObservacion.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(260, 316);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 32);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar ingreso";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(170, 316);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(84, 32);
            btnCerrar.TabIndex = 10;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // IngresoFrm
            // 
            AcceptButton = btnGuardar;
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(400, 366);
            Controls.Add(lblTitulo);
            Controls.Add(lblBodega);
            Controls.Add(cboBodega);
            Controls.Add(lblProducto);
            Controls.Add(cboProducto);
            Controls.Add(lblCantidad);
            Controls.Add(nudCantidad);
            Controls.Add(lblObservacion);
            Controls.Add(txtObservacion);
            Controls.Add(btnGuardar);
            Controls.Add(btnCerrar);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "IngresoFrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ingreso de inventario";
            Load += IngresoFrm_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBodega;
        private ComboBox cboBodega;
        private Label lblProducto;
        private ComboBox cboProducto;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblObservacion;
        private TextBox txtObservacion;
        private Button btnGuardar;
        private Button btnCerrar;
    }
}
