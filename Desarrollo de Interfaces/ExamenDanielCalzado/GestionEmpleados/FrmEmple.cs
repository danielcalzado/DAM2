using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionEmpleados
{
    public partial class FrmEmple : Form
    {
        private Empleado empleadoEditar;

        public FrmEmple(Empleado e)
        {
            InitializeComponent();
            this.empleadoEditar = e;
        }

        private void FrmEmpleado_Load(object sender, EventArgs e)
        {
            List<string> puestosOrdenados = FrmBase.ListaEmpleados
                .Select(x => x.Puesto)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            cmbPuesto.Items.Clear();
            foreach (string p in puestosOrdenados)
            {
                cmbPuesto.Items.Add(p);
            }

            if (empleadoEditar != null)
            {
                this.Text = "Modificar Empleado";
                txtId.Text = empleadoEditar.Id;
                txtId.Enabled = false;
                txtApellidos.Text = empleadoEditar.Apellido;
                txtNombre.Text = empleadoEditar.Nombre;
                txtExtension.Text = empleadoEditar.Extension;
                cmbPuesto.SelectedItem = empleadoEditar.Puesto;
            }
            else
            {
                this.Text = "Nuevo Empleado";
                txtId.Enabled = true;
                if (cmbPuesto.Items.Count > 0) cmbPuesto.SelectedIndex = 0;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                cmbPuesto.SelectedItem == null)
            {
                MessageBox.Show("Rellena todos los campos obligatorios.");
                return;
            }

            if (empleadoEditar != null)
            {
                empleadoEditar.Apellido = txtApellidos.Text;
                empleadoEditar.Nombre = txtNombre.Text;
                empleadoEditar.Extension = txtExtension.Text;
                empleadoEditar.Puesto = cmbPuesto.SelectedItem.ToString();
            }
            else
            {
                string nuevoId = txtId.Text;
                if (FrmBase.ListaEmpleados.Any(x => x.Id == nuevoId))
                {
                    MessageBox.Show("Ya existe un empleado con ese ID.");
                    return;
                }

                Empleado nuevo = new Empleado(
                    nuevoId,
                    txtApellidos.Text,
                    txtNombre.Text,
                    cmbPuesto.SelectedItem.ToString(),
                    txtExtension.Text
                );
                FrmBase.ListaEmpleados.Add(nuevo);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
