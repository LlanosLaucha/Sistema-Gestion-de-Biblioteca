namespace View
{
    partial class frmPrestamos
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
            groupBox1 = new GroupBox();
            cmbBibliotecario = new ComboBox();
            label8 = new Label();
            cmbCopia = new ComboBox();
            txtObservacion = new TextBox();
            dtpFechaPrestamo = new DateTimePicker();
            label6 = new Label();
            dtpFechaDevolucion = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            cmbLibro = new ComboBox();
            label2 = new Label();
            cmbSocio = new ComboBox();
            label1 = new Label();
            dgvPrestamos = new DataGridView();
            label7 = new Label();
            txtFiltroPrestamos = new TextBox();
            btnRegistrarDevolucion = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbBibliotecario);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cmbCopia);
            groupBox1.Controls.Add(txtObservacion);
            groupBox1.Controls.Add(dtpFechaPrestamo);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dtpFechaDevolucion);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbLibro);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbSocio);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1282, 70);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Préstamo";
            // 
            // cmbBibliotecario
            // 
            cmbBibliotecario.FormattingEnabled = true;
            cmbBibliotecario.Location = new Point(538, 26);
            cmbBibliotecario.Name = "cmbBibliotecario";
            cmbBibliotecario.Size = new Size(100, 23);
            cmbBibliotecario.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(456, 29);
            label8.Name = "label8";
            label8.Size = new Size(76, 15);
            label8.TabIndex = 14;
            label8.Text = "Bibliotecario:";
            // 
            // cmbCopia
            // 
            cmbCopia.FormattingEnabled = true;
            cmbCopia.Location = new Point(350, 26);
            cmbCopia.Name = "cmbCopia";
            cmbCopia.Size = new Size(100, 23);
            cmbCopia.TabIndex = 13;
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(1170, 26);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(100, 23);
            txtObservacion.TabIndex = 12;
            // 
            // dtpFechaPrestamo
            // 
            dtpFechaPrestamo.Format = DateTimePickerFormat.Short;
            dtpFechaPrestamo.Location = new Point(760, 26);
            dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            dtpFechaPrestamo.Size = new Size(95, 23);
            dtpFechaPrestamo.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1088, 29);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 11;
            label6.Text = "Observación:";
            // 
            // dtpFechaDevolucion
            // 
            dtpFechaDevolucion.Format = DateTimePickerFormat.Short;
            dtpFechaDevolucion.Location = new Point(987, 26);
            dtpFechaDevolucion.Name = "dtpFechaDevolucion";
            dtpFechaDevolucion.Size = new Size(95, 23);
            dtpFechaDevolucion.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(861, 29);
            label5.Name = "label5";
            label5.Size = new Size(120, 15);
            label5.TabIndex = 9;
            label5.Text = "Fecha de Devolución:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(644, 29);
            label4.Name = "label4";
            label4.Size = new Size(110, 15);
            label4.TabIndex = 7;
            label4.Text = "Fecha de Préstamo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(286, 29);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 5;
            label3.Text = "N° Copia:";
            // 
            // cmbLibro
            // 
            cmbLibro.FormattingEnabled = true;
            cmbLibro.Location = new Point(189, 26);
            cmbLibro.Name = "cmbLibro";
            cmbLibro.Size = new Size(91, 23);
            cmbLibro.TabIndex = 3;
            cmbLibro.SelectedIndexChanged += cmbLibro_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(146, 29);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 2;
            label2.Text = "Libro:";
            // 
            // cmbSocio
            // 
            cmbSocio.FormattingEnabled = true;
            cmbSocio.Location = new Point(51, 26);
            cmbSocio.Name = "cmbSocio";
            cmbSocio.Size = new Size(89, 23);
            cmbSocio.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Socio:";
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(12, 88);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.Size = new Size(1282, 350);
            dgvPrestamos.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 459);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.TabIndex = 2;
            label7.Text = "Buscar Préstamo:";
            // 
            // txtFiltroPrestamos
            // 
            txtFiltroPrestamos.Location = new Point(116, 457);
            txtFiltroPrestamos.Name = "txtFiltroPrestamos";
            txtFiltroPrestamos.Size = new Size(100, 23);
            txtFiltroPrestamos.TabIndex = 3;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Location = new Point(975, 455);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(127, 23);
            btnRegistrarDevolucion.TabIndex = 4;
            btnRegistrarDevolucion.Text = "Registrar Devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(894, 455);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(813, 455);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "Nuevo Préstamo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1306, 492);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            Controls.Add(btnRegistrarDevolucion);
            Controls.Add(txtFiltroPrestamos);
            Controls.Add(label7);
            Controls.Add(dgvPrestamos);
            Controls.Add(groupBox1);
            Name = "frmPrestamos";
            Text = "frmPrestamos";
            Load += frmPrestamos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cmbLibro;
        private Label label2;
        private ComboBox cmbSocio;
        private Label label1;
        private TextBox txtObservacion;
        private Label label6;
        private DateTimePicker dtpFechaDevolucion;
        private Label label5;
        private DateTimePicker dtpFechaPrestamo;
        private Label label4;
        private Label label3;
        private DataGridView dgvPrestamos;
        private Label label7;
        private TextBox txtFiltroPrestamos;
        private Button btnRegistrarDevolucion;
        private Button btnGuardar;
        private Button btnNuevo;
        private ComboBox cmbCopia;
        private ComboBox cmbBibliotecario;
        private Label label8;
    }
}