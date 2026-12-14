namespace Biblioteca
{
    public partial class FormUsuarios : Form
    {
        private FormPrincipal frmPrincipal;
        private List<Persona> listaUsuarios;

        public FormUsuarios()
        {
            InitializeComponent();
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            frmPrincipal = (FormPrincipal)this.MdiParent;
            listaUsuarios = frmPrincipal.listaUsuarios;

            cmbTipo.Items.Add("alumno");
            cmbTipo.Items.Add("profesor");
            cmbTipo.Items.Add("pas");

            CargarLista("");
        }

        private void CargarLista(String filtro)
        {
            listBox1.Items.Clear();
            foreach (Persona u in listaUsuarios)
            {
                if (u.getNombre().ToLower().Contains(filtro.ToLower()))
                {
                    listBox1.Items.Add(u.getNombre());
                }
            }
            lblTotal.Text = listBox1.Items.Count + " usuarios";
        }

        private void LimpiarCampos()
        {
            listBox1.ClearSelected();
            txtNombre.Clear();
            txtDepartamento.Clear();
            cmbTipo.SelectedIndex = -1;
            lblSancion.Text = "";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }

            Persona u = frmPrincipal.BuscarUsuario(listBox1.SelectedItem.ToString());
            txtNombre.Text = u.getNombre();
            txtDepartamento.Text = u.getDepartamento();
            cmbTipo.SelectedItem = u.getTipo();

            if (u.EstaSancionado(DateTime.Today))
            {
                lblSancion.Text = "Sancionado hasta el " + frmPrincipal.TextoFecha(u.getFechaSancion());
            }
            else
            {
                lblSancion.Text = "Sin sanción";
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarLista(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            String nombre = txtNombre.Text.Trim();
            String departamento = txtDepartamento.Text.Trim();

            if (nombre == "" || departamento == "" || cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Faltan campos por rellenar");
                return;
            }

            if (nombre.Contains(",") || departamento.Contains(","))
            {
                MessageBox.Show("El nombre y el departamento no pueden llevar comas");
                return;
            }

            Persona seleccionado = null;
            if (listBox1.SelectedIndex != -1)
            {
                seleccionado = frmPrincipal.BuscarUsuario(listBox1.SelectedItem.ToString());
            }

            Persona existente = frmPrincipal.BuscarUsuario(nombre);
            if (existente != null && existente != seleccionado)
            {
                MessageBox.Show("Ya existe un usuario con ese nombre");
                return;
            }

            String tipo = cmbTipo.SelectedItem.ToString();

            if (seleccionado == null)
            {
                listaUsuarios.Add(frmPrincipal.CrearUsuario(tipo, nombre, departamento, DateTime.MinValue));
                MessageBox.Show("Usuario dado de alta correctamente");
            }
            else
            {
                // Se crea un objeto nuevo por si ha cambiado el tipo (alumno, profesor, pas)
                Persona nuevo = frmPrincipal.CrearUsuario(tipo, nombre, departamento, seleccionado.getFechaSancion());
                int posicion = listaUsuarios.IndexOf(seleccionado);
                listaUsuarios[posicion] = nuevo;

                if (!seleccionado.getNombre().Equals(nombre))
                {
                    frmPrincipal.CambiarNombreUsuario(seleccionado.getNombre(), nombre);
                }
                MessageBox.Show("Usuario modificado correctamente");
            }

            txtBuscar.Clear();
            CargarLista("");
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un usuario de la lista");
                return;
            }

            Persona u = frmPrincipal.BuscarUsuario(listBox1.SelectedItem.ToString());

            if (frmPrincipal.TieneLibrosPrestados(u.getNombre()))
            {
                MessageBox.Show("No se puede borrar: " + u.getNombre() + " tiene libros sin devolver");
                return;
            }

            DialogResult respuesta = MessageBox.Show("Seguro que quieres borrar a " + u.getNombre() + "?", "Borrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                listaUsuarios.Remove(u);
                LimpiarCampos();
                CargarLista(txtBuscar.Text.Trim());
            }
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("- Para dar de alta: pulsa Nuevo, rellena los datos y pulsa Guardar.\n" +
                "- Para modificar: selecciona un usuario de la lista, cambia los datos y pulsa Guardar.\n" +
                "- Para borrar: selecciona un usuario y pulsa Borrar (no se puede si tiene libros sin devolver).\n" +
                "- Para buscar: escribe parte del nombre y pulsa Buscar (vacío muestra todos).\n\n" +
                "No puede haber dos usuarios con el mismo nombre.",
                "Ayuda - Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
