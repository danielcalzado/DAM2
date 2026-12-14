namespace Biblioteca
{
    public partial class FormLibros : Form
    {
        private FormPrincipal frmPrincipal;
        private List<Libro> listaLibros;

        // Libros que se ven en el listBox, en el mismo orden
        private List<Libro> librosEnLista = new List<Libro>();

        public FormLibros()
        {
            InitializeComponent();
        }

        private void FormLibros_Load(object sender, EventArgs e)
        {
            frmPrincipal = (FormPrincipal)this.MdiParent;
            listaLibros = frmPrincipal.listaLibros;

            cmbUbicacion.Items.Add("sala");
            cmbUbicacion.Items.Add("almacen");

            CargarLista("");
        }

        private void CargarLista(String filtro)
        {
            listBox1.Items.Clear();
            librosEnLista.Clear();
            foreach (Libro l in listaLibros)
            {
                if (l.getTitulo().ToLower().Contains(filtro.ToLower()))
                {
                    listBox1.Items.Add(l.getId() + " - " + l.getTitulo());
                    librosEnLista.Add(l);
                }
            }
            lblTotal.Text = listBox1.Items.Count + " libros";
        }

        private void LimpiarCampos()
        {
            listBox1.ClearSelected();
            txtId.Clear();
            txtTitulo.Clear();
            cmbUbicacion.SelectedIndex = -1;
            lblEstado.Text = "";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }

            Libro l = librosEnLista[listBox1.SelectedIndex];
            txtId.Text = l.getId().ToString();
            txtTitulo.Text = l.getTitulo();
            cmbUbicacion.SelectedItem = l.getUbicacion();

            if (l.EstaPrestado())
            {
                lblEstado.Text = "Prestado a " + l.getPrestadoA() + " hasta el " + frmPrincipal.TextoFecha(l.getFechaLimite());
            }
            else
            {
                lblEstado.Text = "Disponible";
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
            txtId.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            String titulo = txtTitulo.Text.Trim();

            if (txtId.Text.Trim() == "" || titulo == "" || cmbUbicacion.SelectedIndex == -1)
            {
                MessageBox.Show("Faltan campos por rellenar");
                return;
            }

            if (titulo.Contains(","))
            {
                MessageBox.Show("El título no puede llevar comas");
                return;
            }

            int id;
            try
            {
                id = int.Parse(txtId.Text.Trim());
            }
            catch (Exception)
            {
                MessageBox.Show("El identificador tiene que ser un número");
                return;
            }

            Libro seleccionado = null;
            if (listBox1.SelectedIndex != -1)
            {
                seleccionado = librosEnLista[listBox1.SelectedIndex];
            }

            Libro existente = frmPrincipal.BuscarLibro(id);
            if (existente != null && existente != seleccionado)
            {
                MessageBox.Show("Ya existe un libro con ese identificador");
                return;
            }

            String ubicacion = cmbUbicacion.SelectedItem.ToString();

            if (seleccionado == null)
            {
                listaLibros.Add(new Libro(id, titulo, ubicacion));
                MessageBox.Show("Libro dado de alta correctamente");
            }
            else
            {
                if (seleccionado.getId() != id)
                {
                    frmPrincipal.CambiarIdLibro(seleccionado.getId(), id);
                }
                seleccionado.setId(id);
                seleccionado.setTitulo(titulo);
                seleccionado.setUbicacion(ubicacion);
                MessageBox.Show("Libro modificado correctamente");
            }

            txtBuscar.Clear();
            CargarLista("");
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un libro de la lista");
                return;
            }

            Libro l = librosEnLista[listBox1.SelectedIndex];

            if (l.EstaPrestado())
            {
                MessageBox.Show("No se puede borrar: el libro está prestado a " + l.getPrestadoA());
                return;
            }

            DialogResult respuesta = MessageBox.Show("Seguro que quieres borrar " + l.getTitulo() + "?", "Borrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                listaLibros.Remove(l);
                LimpiarCampos();
                CargarLista(txtBuscar.Text.Trim());
            }
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("- Para dar de alta: pulsa Nuevo, rellena los datos y pulsa Guardar.\n" +
                "- Para modificar: selecciona un libro de la lista, cambia los datos y pulsa Guardar.\n" +
                "- Para borrar: selecciona un libro y pulsa Borrar (no se puede si está prestado).\n" +
                "- Para buscar: escribe parte del título y pulsa Buscar (vacío muestra todos).\n\n" +
                "No puede haber dos libros con el mismo identificador.",
                "Ayuda - Libros", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
