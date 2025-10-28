using Controller;
using Model;
using System;
using System.Windows.Forms;

namespace View
{
    public partial class frmPrestamos : Form
    {
        private readonly PrestamoController _prestamoController = new PrestamoController();
        private readonly SocioController _socioController = new SocioController();
        private readonly LibroController _libroController = new LibroController();
        private readonly CopiaLibroController _copiaLibroController = new CopiaLibroController();
        private readonly BibliotecarioController _bibliotecarioController = new BibliotecarioController(); // <-- NUEVO

        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void frmPrestamos_Load(object sender, EventArgs e)
        {
            CargarPrestamos();
            CargarSociosComboBox();
            CargarLibrosComboBox();
            CargarBibliotecariosComboBox(); // <-- NUEVO
        }

        private void CargarPrestamos()
        {
            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = _prestamoController.GetAllPrestamosDetalle();

            if (dgvPrestamos.Columns["IdLibro"] != null)
                dgvPrestamos.Columns["IdLibro"].Visible = false;
            if (dgvPrestamos.Columns["IdCopia"] != null)
                dgvPrestamos.Columns["IdCopia"].Visible = false;
        }

        private void CargarSociosComboBox()
        {
            cmbSocio.DataSource = _socioController.GetAllSocios();
            cmbSocio.DisplayMember = "Nombres";
            cmbSocio.ValueMember = "IdSocio";
        }

        private void CargarLibrosComboBox()
        {
            cmbLibro.DataSource = _libroController.GetAllLibros();
            cmbLibro.DisplayMember = "Titulo";
            cmbLibro.ValueMember = "IdLibro";
        }

        // ----- MÉTODO NUEVO -----
        private void CargarBibliotecariosComboBox()
        {
            cmbBibliotecario.DataSource = _bibliotecarioController.GetAllBibliotecarios();
            cmbBibliotecario.DisplayMember = "NombreCompleto"; // Usamos la propiedad calculada
            cmbBibliotecario.ValueMember = "IdBibliotecario";
        }
        // ------------------------

        private void cmbLibro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLibro.SelectedItem is Libro libroSeleccionado)
            {
                int idLibroSeleccionado = libroSeleccionado.IdLibro;
                cmbCopia.DataSource = _copiaLibroController.GetCopiasDisponiblesDeLibro(idLibroSeleccionado);
                cmbCopia.DisplayMember = "IdCopia";
                cmbCopia.ValueMember = "IdCopia";
            }
            else
            {
                cmbCopia.DataSource = null;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSocio.SelectedValue == null || cmbLibro.SelectedValue == null || cmbCopia.SelectedValue == null || cmbBibliotecario.SelectedValue == null)
                {
                    MessageBox.Show("Por favor, seleccione todos los datos requeridos.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idSocio = (int)cmbSocio.SelectedValue;
                int idLibro = (int)cmbLibro.SelectedValue;
                int idCopia = (int)cmbCopia.SelectedValue;
                DateTime fechaPrestamo = dtpFechaPrestamo.Value;
                DateTime fechaDevolucion = dtpFechaDevolucion.Value;
                string observacion = txtObservacion.Text;
                int idBibliotecario = (int)cmbBibliotecario.SelectedValue; // <-- MODIFICADO

                // Pasamos el nuevo parámetro al controlador
                _prestamoController.AddPrestamo(idSocio, idLibro, idCopia, fechaPrestamo, fechaDevolucion, observacion, idBibliotecario);

                MessageBox.Show("Préstamo registrado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPrestamos();
                cmbLibro_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count > 0)
            {
                var confirmacion = MessageBox.Show("¿Está seguro de que desea registrar la devolución de este préstamo?", "Confirmar Devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    try
                    {
                        int idPrestamo = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["IdPrestamo"].Value);
                        int idLibro = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["IdLibro"].Value);
                        int idCopia = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["IdCopia"].Value);

                        _prestamoController.RegistrarDevolucion(idPrestamo, idLibro, idCopia);

                        MessageBox.Show("Devolución registrada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarPrestamos();
                        cmbLibro_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un préstamo de la lista para registrar su devolución.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}