using System.Windows.Forms.Design;
using RRHH_App.Modelos;
using RRHH_App.Servicios;

namespace RRHH_App
{
    public partial class Form1 : Form
    {
        private ServicioLiquidacion _liquidacion = new ServicioLiquidacion();

        public Form1()
        {
            InitializeComponent();
            CargarDatos();
            txtSueldoLiquido.ReadOnly = true;
        }

        private void CargarDatos()
        {
            using (var context = new RRHHContext())
            {
                dataGridView1.DataSource = context.Personas.ToList();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!VerificacionRUT.ValidarRut(txtRut.Text))
            {
                MessageBox.Show("RUT inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtSueldo.Text, out decimal sueldo) || sueldo <= 0)
            {
                MessageBox.Show("Sueldo inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var persona = new Persona
            {
                RUT = txtRut.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Nacionalidad = txtNacionalidad.Text.Trim(),
                Sueldo = sueldo,
                FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text)
            };

            using (var context = new RRHHContext())
            {
                context.Personas.Add(persona);
                context.SaveChanges();
            }
            MessageBox.Show("Persona guardada correctamente.");
            LimpiarCampos();
            CargarDatos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            using (var context = new RRHHContext())
            {
                var persona = context.Personas.Find(txtRut.Text.Trim());
                if (persona == null)
                {
                    MessageBox.Show("RUT no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                persona.Nombre = txtNombre.Text.Trim();
                persona.Apellido = txtApellido.Text.Trim();
                persona.Nacionalidad = txtNacionalidad.Text.Trim();
                persona.Sueldo = decimal.Parse(txtSueldo.Text);
                persona.FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text);

                context.SaveChanges();
            }
            MessageBox.Show("Persona modificada correctamente.");
            LimpiarCampos();
            CargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (var context = new RRHHContext())
            {
                var persona = context.Personas.Find(txtRut.Text.Trim());
                if (persona == null)
                {
                    MessageBox.Show("RUT no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                context.Personas.Remove(persona);
                context.SaveChanges();
            }
            MessageBox.Show("Persona eliminada correctamente.");
            LimpiarCampos();
            CargarDatos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            using (var context = new RRHHContext())
            {
                string nacionalidad = txtBuscarNacionalidad.Text.Trim();
                dataGridView1.DataSource = context.Personas
                    .Where(p => p.Nacionalidad.Contains(nacionalidad))
                    .ToList();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void txtSueldo_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtSueldo.Text, out decimal sueldo))
            {
                txtSueldoLiquido.Text = _liquidacion.CalcularSueldoLiquido(sueldo).ToString("N2");
            }
            else
            {
                txtSueldoLiquido.Text = "";
            }
        }

        private void LimpiarCampos()
        {
            txtRut.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtNacionalidad.Text = "";
            txtSueldo.Text = "";
            txtFechaNacimiento.Text = "";
            txtSueldoLiquido.Text = "";
        }

        private void txtSueldo_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtSueldoLiquido_TextChanged(object sender, EventArgs e)
        {

        }
    }
}