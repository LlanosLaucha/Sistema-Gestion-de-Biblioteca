namespace View
{
    partial class frmSocios
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            cmbLocalidad = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            txtTelefono = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            txtApellidos = new TextBox();
            label3 = new Label();
            txtNombres = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtIdSocio = new TextBox();
            dgvSocios = new DataGridView();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            label7 = new Label();
            txtFiltro = new TextBox();
            btnGestionarPrestamos = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSocios).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbLocalidad);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTelefono);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtApellidos);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNombres);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtIdSocio);
            groupBox1.Location = new Point(12, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1023, 56);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Socio";
            // 
            // cmbLocalidad
            // 
            cmbLocalidad.FormattingEnabled = true;
            cmbLocalidad.Location = new Point(886, 18);
            cmbLocalidad.Name = "cmbLocalidad";
            cmbLocalidad.Size = new Size(121, 23);
            cmbLocalidad.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(819, 21);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 10;
            label6.Text = "Localidad:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(652, 21);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 9;
            label5.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(713, 18);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(501, 21);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 7;
            label4.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(546, 18);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 6;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(395, 18);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(100, 23);
            txtApellidos.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(336, 21);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 4;
            label3.Text = "Apellidos:";
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(230, 18);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(100, 23);
            txtNombres.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 21);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 2;
            label2.Text = "Nombres:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 21);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 1;
            label1.Text = "ID Socio:";
            // 
            // txtIdSocio
            // 
            txtIdSocio.Location = new Point(65, 18);
            txtIdSocio.Name = "txtIdSocio";
            txtIdSocio.Size = new Size(100, 23);
            txtIdSocio.TabIndex = 0;
            // 
            // dgvSocios
            // 
            dgvSocios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSocios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocios.Location = new Point(12, 65);
            dgvSocios.Name = "dgvSocios";
            dgvSocios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSocios.Size = new Size(1023, 302);
            dgvSocios.TabIndex = 1;
            dgvSocios.SelectionChanged += dgvSocios_SelectionChanged;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(798, 389);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(879, 389);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(960, 389);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 393);
            label7.Name = "label7";
            label7.Size = new Size(77, 15);
            label7.TabIndex = 5;
            label7.Text = "Buscar Socio:";
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(95, 390);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.Size = new Size(100, 23);
            txtFiltro.TabIndex = 6;
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            // 
            // btnGestionarPrestamos
            // 
            btnGestionarPrestamos.Location = new Point(658, 389);
            btnGestionarPrestamos.Name = "btnGestionarPrestamos";
            btnGestionarPrestamos.Size = new Size(134, 23);
            btnGestionarPrestamos.TabIndex = 7;
            btnGestionarPrestamos.Text = "Gestionar Préstamos";
            btnGestionarPrestamos.UseVisualStyleBackColor = true;
            btnGestionarPrestamos.Click += btnGestionarPrestamos_Click;
            // 
            // frmSocios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1047, 424);
            Controls.Add(btnGestionarPrestamos);
            Controls.Add(txtFiltro);
            Controls.Add(label7);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvSocios);
            Controls.Add(groupBox1);
            Name = "frmSocios";
            Text = "Form1";
            Load += frmSocios_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSocios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtIdSocio;
        private TextBox txtTelefono;
        private Label label4;
        private TextBox txtEmail;
        private TextBox txtApellidos;
        private Label label3;
        private TextBox txtNombres;
        private Label label2;
        private Label label5;
        private ComboBox cmbLocalidad;
        private Label label6;
        private DataGridView dgvSocios;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label label7;
        private TextBox txtFiltro;
        private Button btnGestionarPrestamos;
    }
}
