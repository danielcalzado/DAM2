using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GestionEmpleados
{
    public partial class FrmBase : Form
    {
        public static List<Empleado> ListaEmpleados = new List<Empleado>();
        private string puestoSeleccionado = "";

        public FrmBase()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarFichero();
            GenerarRadioButtons();
        }

        private void CargarFichero()
        {
            ListaEmpleados.Clear();
            if (!File.Exists("Empleados.txt"))
            {
                MessageBox.Show("No se encuentra Empleados.txt");
                return;
            }

            foreach (string linea in File.ReadAllLines("Empleados.txt"))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string[] partes = linea.Split(';');
                if (partes.Length >= 5)
                {
                    ListaEmpleados.Add(new Empleado(partes[0], partes[1], partes[2], partes[3], partes[4]));
                }
            }
        }

        private void GenerarRadioButtons()
        {
            List<string> puestos = ListaEmpleados
                .Select(emp => emp.Puesto)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            int y = 25;
            foreach (string puesto in puestos)
            {
                RadioButton rb = new RadioButton();
                rb.Text = puesto;
                rb.AutoSize = true;
                rb.Location = new Point(15, y);
                rb.Click += RadioButtonPuesto_Click;
                gbTipos.Controls.Add(rb);
                y += 28;
            }

            if (gbTipos.Controls.Count > 0)
            {
                RadioButton primero = (RadioButton)gbTipos.Controls[0];
                primero.Checked = true;
                puestoSeleccionado = primero.Text;
                CargarListView(puestoSeleccionado);
            }
        }

        private void RadioButtonPuesto_Click(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            puestoSeleccionado = rb.Text;
            CargarListView(puestoSeleccionado);
        }

        private void CargarListView(string puesto)
        {
            gbEmpleados.Text = $"Empleados ({puesto})";
            lvEmpleados.Items.Clear();

            foreach (Empleado emp in ListaEmpleados)
            {
                if (emp.Puesto == puesto)
                {
                    ListViewItem item = new ListViewItem(emp.Id);
                    item.SubItems.Add(emp.Apellido);
                    item.SubItems.Add(emp.Nombre);
                    item.SubItems.Add(emp.Extension);
                    item.Tag = emp;
                    lvEmpleados.Items.Add(item);
                }
            }
        }

        private void lvEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvEmpleados.SelectedItems.Count == 0) return;

            Empleado empSeleccionado = (Empleado)lvEmpleados.SelectedItems[0].Tag;
            FrmEmple frm = new FrmEmple(empSeleccionado);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                GenerarRadioButtons();
                SeleccionarRadioButton(empSeleccionado.Puesto);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmEmple frm = new FrmEmple(null);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                GenerarRadioButtons();
                if (!string.IsNullOrEmpty(puestoSeleccionado))
                    SeleccionarRadioButton(puestoSeleccionado);
            }
        }

        private void SeleccionarRadioButton(string puesto)
        {
            foreach (Control c in gbTipos.Controls)
            {
                if (c is RadioButton rb && rb.Text == puesto)
                {
                    rb.Checked = true;
                    puestoSeleccionado = puesto;
                    CargarListView(puesto);
                    break;
                }
            }
        }
    }
}
