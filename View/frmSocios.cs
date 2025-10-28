using Controller; // Para usar nuestro SocioController
using Model; // Para usar la clase Socio
using System;
using System.Windows.Forms;

namespace View
{
    public partial class frmSocios : Form
    {
        private readonly SocioController _socioController = new SocioController();
        private readonly LocalidadController _localidadController = new LocalidadController(); // <-- NUEVA LÍNEA
        private bool _esNuevo = true;

        public frmSocios()
        {
            InitializeComponent();
        }

        private void frmSocios_Load(object sender, EventArgs e)
        {
            CargarSocios();
            CargarLocalidades();
            LimpiarCampos();
        }

        private void CargarSocios()
        {
            // Usamos el controlador para obtener los datos y los asignamos a la grilla
            dgvSocios.DataSource = _socioController.GetAllSocios();
            dgvSocios.Columns["IdLocalidad"].Visible = false; // Ocultamos la columna del ID de localidad
        }

        private void LimpiarCampos()
        {
            txtIdSocio.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            cmbLocalidad.SelectedIndex = -1; // Deselecciona cualquier item

            txtIdSocio.Enabled = true; // Habilitamos el campo ID para nuevos socios
            _esNuevo = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Recolectamos los datos del formulario
                int idSocio = Convert.ToInt32(txtIdSocio.Text);
                string nombres = txtNombres.Text;
                string apellidos = txtApellidos.Text;
                string email = txtEmail.Text;
                string telefono = txtTelefono.Text;
                // Por ahora, usamos un valor fijo para la localidad. Más adelante lo cargaremos dinámicamente.
                int idLocalidad = (int)cmbLocalidad.SelectedValue;

                if (_esNuevo)
                {
                    // Llamamos al método del controlador para agregar
                    _socioController.AddSocio(idSocio, nombres, apellidos, email, telefono, idLocalidad);
                    MessageBox.Show("Socio agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Llamamos al método del controlador para actualizar
                    _socioController.UpdateSocio(idSocio, nombres, apellidos, email, telefono, idLocalidad);
                    MessageBox.Show("Socio modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Recargamos la grilla y limpiamos los campos
                CargarSocios();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                // Si ocurre un error (de validación o de base de datos), lo mostramos al usuario
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvSocios.SelectedRows.Count > 0)
            {
                // Pedimos confirmación antes de eliminar
                var confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar este socio?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.Yes)
                {
                    try
                    {
                        int idSocio = Convert.ToInt32(dgvSocios.SelectedRows[0].Cells["IdSocio"].Value);
                        _socioController.DeleteSocio(idSocio);
                        MessageBox.Show("Socio eliminado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarSocios();
                        LimpiarCampos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un socio para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvSocios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSocios.SelectedRows.Count > 0)
            {
                // Obtenemos la fila seleccionada
                DataGridViewRow filaSeleccionada = dgvSocios.SelectedRows[0];

                // Pasamos los datos de la fila a los campos de texto
                txtIdSocio.Text = filaSeleccionada.Cells["IdSocio"].Value.ToString();
                txtNombres.Text = filaSeleccionada.Cells["Nombres"].Value.ToString();
                txtApellidos.Text = filaSeleccionada.Cells["Apellidos"].Value.ToString();
                txtEmail.Text = filaSeleccionada.Cells["Email"].Value.ToString();
                txtTelefono.Text = filaSeleccionada.Cells["Telefono"].Value.ToString();
                cmbLocalidad.SelectedValue = filaSeleccionada.Cells["IdLocalidad"].Value;
                // Aquí iría la lógica para seleccionar la localidad en el ComboBox

                txtIdSocio.Enabled = false; // Deshabilitamos el ID para evitar que se modifique
                _esNuevo = false; // Cambiamos la bandera a modo edición
            }
        }
        private void CargarLocalidades()
        {
            cmbLocalidad.DataSource = _localidadController.GetAllLocalidades();
            cmbLocalidad.DisplayMember = "NombreLocalidad"; // Lo que el usuario ve
            cmbLocalidad.ValueMember = "IdLocalidad";       // El valor oculto que usamos (el ID)
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            // Obtenemos el texto que el usuario está escribiendo.
            string filtro = txtFiltro.Text;

            // Llamamos al método del controlador para obtener la lista filtrada
            // y la asignamos directamente al DataSource de la grilla.
            dgvSocios.DataSource = _socioController.GetSociosByFilter(filtro);
        }

        private void btnGestionarPrestamos_Click(object sender, EventArgs e)
        {
            frmPrestamos formPrestamos = new frmPrestamos();

            // Lo mostramos.
            formPrestamos.Show();
        }
    }
}