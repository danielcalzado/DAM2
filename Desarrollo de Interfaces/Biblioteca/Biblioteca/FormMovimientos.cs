namespace Biblioteca
{
    public partial class FormMovimientos : Form
    {
        private FormPrincipal frmPrincipal;

        // Movimientos que se ven en el listView, en el mismo orden
        private List<Movimiento> movimientosEnLista = new List<Movimiento>();

        public FormMovimientos()
        {
            InitializeComponent();
        }

        private void FormMovimientos_Load(object sender, EventArgs e)
        {
            frmPrincipal = (FormPrincipal)this.MdiParent;

            cmbCampo.Items.Add("Título");
            cmbCampo.Items.Add("Usuario");
            cmbCampo.Items.Add("Fecha");
            cmbCampo.Items.Add("Tipo");
            cmbCampo.Items.Add("Departamento");
            cmbCampo.SelectedIndex = 0;

            foreach (Persona u in frmPrincipal.listaUsuarios)
            {
                cmbUsuario.Items.Add(u.getNombre());
            }

            DesactivarModificar();
            CargarLista("", "");
        }

        private void CargarLista(String campo, String texto)
        {
            listView1.Items.Clear();
            movimientosEnLista.Clear();

            foreach (Movimiento m in frmPrincipal.listaMovimientos)
            {
                String titulo = "";
                Libro l = frmPrincipal.BuscarLibro(m.getIdLibro());
                if (l != null)
                {
                    titulo = l.getTitulo();
                }

                String departamento = "";
                Persona u = frmPrincipal.BuscarUsuario(m.getUsuario());
                if (u != null)
                {
                    departamento = u.getDepartamento();
                }

                String fecha = frmPrincipal.TextoFecha(m.getFecha());

                String valor = "";
                if (campo.Equals("Título"))
                {
                    valor = titulo;
                }
                else if (campo.Equals("Usuario"))
                {
                    valor = m.getUsuario();
                }
                else if (campo.Equals("Fecha"))
                {
                    valor = fecha;
                }
                else if (campo.Equals("Tipo"))
                {
                    valor = m.getTipo();
                }
                else if (campo.Equals("Departamento"))
                {
                    valor = departamento;
                }

                if (texto.Equals("") || valor.ToLower().Contains(texto.ToLower()))
                {
                    ListViewItem item = listView1.Items.Add(fecha);
                    item.SubItems.Add(m.getTipo());
                    item.SubItems.Add(m.getUsuario());
                    item.SubItems.Add(departamento);
                    item.SubItems.Add(m.getIdLibro() + " - " + titulo);
                    if (m.getTipo().Equals("prestamo"))
                    {
                        item.SubItems.Add(frmPrincipal.TextoFecha(m.getFechaLimite()));
                    }
                    else
                    {
                        item.SubItems.Add("");
                    }
                    movimientosEnLista.Add(m);
                }
            }

            lblTotal.Text = listView1.Items.Count + " movimientos";
        }

        private void DesactivarModificar()
        {
            dtpFecha.Enabled = false;
            cmbUsuario.Enabled = false;
            cmbUsuario.SelectedIndex = -1;
            dtpFechaLimite.Enabled = false;
            btnModificar.Enabled = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DesactivarModificar();
            CargarLista(cmbCampo.SelectedItem.ToString(), txtBuscar.Text.Trim());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            DesactivarModificar();
            CargarLista("", "");
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0)
            {
                DesactivarModificar();
                return;
            }

            Movimiento m = movimientosEnLista[listView1.SelectedIndices[0]];

            dtpFecha.Enabled = true;
            dtpFecha.Value = m.getFecha();
            btnModificar.Enabled = true;

            // En las devoluciones solo se puede cambiar la fecha
            if (m.getTipo().Equals("prestamo"))
            {
                cmbUsuario.Enabled = true;
                cmbUsuario.SelectedItem = m.getUsuario();
                dtpFechaLimite.Enabled = true;
                dtpFechaLimite.Value = m.getFechaLimite();
            }
            else
            {
                cmbUsuario.Enabled = false;
                cmbUsuario.SelectedIndex = -1;
                dtpFechaLimite.Enabled = false;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Selecciona un movimiento de la lista");
                return;
            }

            Movimiento m = movimientosEnLista[listView1.SelectedIndices[0]];

            if (m.getTipo().Equals("prestamo"))
            {
                if (cmbUsuario.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecciona un usuario");
                    return;
                }

                if (dtpFechaLimite.Value.Date < dtpFecha.Value.Date)
                {
                    MessageBox.Show("La fecha límite no puede ser anterior a la fecha del préstamo");
                    return;
                }

                m.setUsuario(cmbUsuario.SelectedItem.ToString());
                m.setFechaLimite(dtpFechaLimite.Value.Date);
            }

            m.setFecha(dtpFecha.Value.Date);

            frmPrincipal.movimientosModificados = true;
            frmPrincipal.RecalcularLibros();

            MessageBox.Show("Movimiento modificado correctamente");
            txtBuscar.Clear();
            DesactivarModificar();
            CargarLista("", "");
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("- Buscar: elige el campo (título, usuario, fecha, tipo o departamento), escribe el texto y pulsa Buscar.\n" +
                "  Las fechas se escriben como d/m/aaaa (por ejemplo 2/3/2022). El tipo es prestamo o devolucion.\n" +
                "- Todos: vuelve a mostrar el historial completo.\n" +
                "- Modificar: selecciona un movimiento, cambia los datos y pulsa Modificar.\n" +
                "  En las devoluciones solo se puede cambiar la fecha.",
                "Ayuda - Movimientos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
