namespace Biblioteca
{
    public partial class FormPrestamos : Form
    {
        private FormPrincipal frmPrincipal;

        // Libros de cada comboBox, en el mismo orden
        private List<Libro> librosLibres = new List<Libro>();
        private List<Libro> librosPrestados = new List<Libro>();

        public FormPrestamos()
        {
            InitializeComponent();
        }

        private void FormPrestamos_Load(object sender, EventArgs e)
        {
            frmPrincipal = (FormPrincipal)this.MdiParent;
            dateTimePicker1.Value = DateTime.Today;
            CargarCombos();
        }

        private void CargarCombos()
        {
            cmbUsuario.Items.Clear();
            foreach (Persona u in frmPrincipal.listaUsuarios)
            {
                cmbUsuario.Items.Add(u.getNombre());
            }

            cmbLibroLibre.Items.Clear();
            cmbLibroPrestado.Items.Clear();
            librosLibres.Clear();
            librosPrestados.Clear();

            foreach (Libro l in frmPrincipal.listaLibros)
            {
                if (l.EstaPrestado())
                {
                    cmbLibroPrestado.Items.Add(l.getId() + " - " + l.getTitulo() + " (" + l.getPrestadoA() + ")");
                    librosPrestados.Add(l);
                }
                else
                {
                    cmbLibroLibre.Items.Add(l.getId() + " - " + l.getTitulo() + " (" + l.getUbicacion() + ")");
                    librosLibres.Add(l);
                }
            }

            lblInfoUsuario.Text = "";
            lblInfoDevolucion.Text = "";
        }

        private void cmbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedIndex == -1)
            {
                return;
            }

            Persona u = frmPrincipal.BuscarUsuario(cmbUsuario.SelectedItem.ToString());
            if (u.EstaSancionado(dateTimePicker1.Value.Date))
            {
                lblInfoUsuario.Text = u.getTipo() + " - SANCIONADO hasta el " + frmPrincipal.TextoFecha(u.getFechaSancion());
            }
            else
            {
                lblInfoUsuario.Text = u.getTipo() + " - " + u.getDepartamento();
            }
        }

        private void cmbLibroPrestado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLibroPrestado.SelectedIndex == -1)
            {
                return;
            }

            Libro l = librosPrestados[cmbLibroPrestado.SelectedIndex];
            lblInfoDevolucion.Text = "Prestado a " + l.getPrestadoA() + ". Fecha límite: " + frmPrincipal.TextoFecha(l.getFechaLimite());
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedIndex == -1 || cmbLibroLibre.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un usuario y un libro");
                return;
            }

            Persona u = frmPrincipal.BuscarUsuario(cmbUsuario.SelectedItem.ToString());
            Libro l = librosLibres[cmbLibroLibre.SelectedIndex];
            DateTime fecha = dateTimePicker1.Value.Date;

            if (u.EstaSancionado(fecha))
            {
                MessageBox.Show(u.getNombre() + " está sancionado hasta el " + frmPrincipal.TextoFecha(u.getFechaSancion()) + " y no puede sacar libros", "Usuario sancionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (l.EstaPrestado())
            {
                MessageBox.Show("El libro ya está prestado");
                return;
            }

            DateTime fechaLimite = u.CalcularFechaDevolucion(fecha, l.getUbicacion());

            l.setPrestadoA(u.getNombre());
            l.setFechaLimite(fechaLimite);
            frmPrincipal.listaMovimientos.Add(new Movimiento("prestamo", fecha, u.getNombre(), l.getId(), fechaLimite));

            MessageBox.Show("Préstamo realizado. Hay que devolverlo como muy tarde el " + frmPrincipal.TextoFecha(fechaLimite));
            CargarCombos();
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (cmbLibroPrestado.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona el libro que se devuelve");
                return;
            }

            Libro l = librosPrestados[cmbLibroPrestado.SelectedIndex];
            DateTime fecha = dateTimePicker1.Value.Date;
            Persona u = frmPrincipal.BuscarUsuario(l.getPrestadoA());

            frmPrincipal.listaMovimientos.Add(new Movimiento("devolucion", fecha, l.getPrestadoA(), l.getId(), DateTime.MinValue));

            String mensaje = "Libro devuelto a tiempo";
            if (u != null)
            {
                DateTime sancion = u.CalcularSancion(l.getFechaLimite(), fecha);
                if (sancion > u.getFechaSancion())
                {
                    u.setFechaSancion(sancion);
                    mensaje = "Libro devuelto con retraso. " + u.getNombre() + " queda sancionado hasta el " + frmPrincipal.TextoFecha(sancion);
                }
            }

            l.setPrestadoA("");
            l.setFechaLimite(DateTime.MinValue);

            MessageBox.Show(mensaje);
            CargarCombos();
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("- Fecha: día en que se hace la operación (por defecto hoy).\n" +
                "- Préstamo: elige usuario y libro disponible y pulsa Prestar. Los sancionados no pueden sacar libros.\n" +
                "- Devolución: elige el libro prestado y pulsa Devolver. Si se devuelve tarde se sanciona al usuario.\n\n" +
                "Días de préstamo (sala / almacén): Alumno 10 / 15, PAS 15 / 15, Profesor 30 / 45.\n" +
                "Sanción: días de retraso x 7 (alumno), x 3 (PAS), x 2 (profesor).",
                "Ayuda - Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
