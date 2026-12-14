namespace Biblioteca
{
    public partial class FormPrincipal : Form
    {
        private const String RUTA_USUARIOS = "usuarios.txt";
        private const String RUTA_LIBROS = "libros.txt";
        private const String RUTA_TRANSACCIONES = "transacciones.txt";

        public List<Persona> listaUsuarios = new List<Persona>();
        public List<Libro> listaLibros = new List<Libro>();
        public List<Movimiento> listaMovimientos = new List<Movimiento>();

        // Al salir solo se añaden al fichero los movimientos nuevos,
        // salvo que se haya modificado alguno antiguo (entonces se reescribe entero)
        private int movimientosLeidos = 0;
        public bool movimientosModificados = false;

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            LeerUsuarios();
            LeerLibros();
            LeerTransacciones();
        }

        // ---------- LECTURA DE FICHEROS ----------

        private void LeerUsuarios()
        {
            if (!File.Exists(RUTA_USUARIOS))
            {
                MessageBox.Show("No se ha encontrado el fichero " + RUTA_USUARIOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int errores = 0;
            try
            {
                String[] lineas = File.ReadAllLines(RUTA_USUARIOS);

                foreach (String linea in lineas)
                {
                    if (linea.Trim().Equals(""))
                    {
                        continue;
                    }

                    try
                    {
                        // tipo Nombre, Departamento[, #fecha#]
                        String l = linea.Trim();
                        int espacio = l.IndexOf(' ');
                        String tipo = l.Substring(0, espacio).ToLower();
                        String[] campos = l.Substring(espacio + 1).Split(',');

                        String nombre = campos[0].Trim();
                        String departamento = campos[1].Trim();
                        DateTime fechaSancion = DateTime.MinValue;
                        if (campos.Length > 2)
                        {
                            fechaSancion = LeerFecha(campos[2]);
                        }

                        if (BuscarUsuario(nombre) != null)
                        {
                            errores++;
                            continue;
                        }

                        listaUsuarios.Add(CrearUsuario(tipo, nombre, departamento, fechaSancion));
                    }
                    catch (Exception)
                    {
                        errores++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer " + RUTA_USUARIOS + ": " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (errores > 0)
            {
                MessageBox.Show("Se han ignorado " + errores + " líneas incorrectas o repetidas en " + RUTA_USUARIOS, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LeerLibros()
        {
            if (!File.Exists(RUTA_LIBROS))
            {
                MessageBox.Show("No se ha encontrado el fichero " + RUTA_LIBROS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int errores = 0;
            try
            {
                String[] lineas = File.ReadAllLines(RUTA_LIBROS);

                foreach (String linea in lineas)
                {
                    if (linea.Trim().Equals(""))
                    {
                        continue;
                    }

                    try
                    {
                        // ubicacion Titulo, Identificador
                        String l = linea.Trim();
                        int espacio = l.IndexOf(' ');
                        String ubicacion = l.Substring(0, espacio).ToLower().Replace("é", "e");
                        String[] campos = l.Substring(espacio + 1).Split(',');

                        String titulo = campos[0].Trim();
                        int id = int.Parse(campos[1].Trim());

                        if (!ubicacion.Equals("sala") && !ubicacion.Equals("almacen"))
                        {
                            errores++;
                            continue;
                        }

                        if (BuscarLibro(id) != null)
                        {
                            errores++;
                            continue;
                        }

                        listaLibros.Add(new Libro(id, titulo, ubicacion));
                    }
                    catch (Exception)
                    {
                        errores++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer " + RUTA_LIBROS + ": " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (errores > 0)
            {
                MessageBox.Show("Se han ignorado " + errores + " líneas incorrectas o repetidas en " + RUTA_LIBROS, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LeerTransacciones()
        {
            if (!File.Exists(RUTA_TRANSACCIONES))
            {
                MessageBox.Show("No se ha encontrado el fichero " + RUTA_TRANSACCIONES, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int errores = 0;
            try
            {
                String[] lineas = File.ReadAllLines(RUTA_TRANSACCIONES);

                // Las lineas "fecha" indican el dia de los movimientos que vienen detras
                DateTime fechaActual = DateTime.Today;

                foreach (String linea in lineas)
                {
                    if (linea.Trim().Equals(""))
                    {
                        continue;
                    }

                    try
                    {
                        String l = linea.Trim();
                        int espacio = l.IndexOf(' ');
                        String tipo = l.Substring(0, espacio).ToLower();
                        String resto = l.Substring(espacio + 1);
                        String[] campos = resto.Split(',');

                        if (tipo.Equals("fecha"))
                        {
                            int dia = int.Parse(campos[0].Trim());
                            int mes = int.Parse(campos[1].Trim());
                            int anio = int.Parse(campos[2].Trim());
                            fechaActual = new DateTime(anio, mes, dia);
                        }
                        else if (tipo.Equals("prestamo"))
                        {
                            String usuario = campos[0].Trim();
                            int id = int.Parse(campos[1].Trim());
                            DateTime fechaLimite = LeerFecha(campos[2]);
                            listaMovimientos.Add(new Movimiento("prestamo", fechaActual, usuario, id, fechaLimite));
                        }
                        else if (tipo.Equals("devolucion"))
                        {
                            int id = int.Parse(resto.Trim());
                            listaMovimientos.Add(new Movimiento("devolucion", fechaActual, "", id, DateTime.MinValue));
                        }
                        else
                        {
                            errores++;
                        }
                    }
                    catch (Exception)
                    {
                        errores++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer " + RUTA_TRANSACCIONES + ": " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            movimientosLeidos = listaMovimientos.Count;
            RecalcularLibros();

            if (errores > 0)
            {
                MessageBox.Show("Se han ignorado " + errores + " líneas incorrectas en " + RUTA_TRANSACCIONES, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Convierte "#1/12/2021#" en una fecha
        private DateTime LeerFecha(String texto)
        {
            texto = texto.Trim().Replace("#", "");
            String[] partes = texto.Split('/');
            int dia = int.Parse(partes[0].Trim());
            int mes = int.Parse(partes[1].Trim());
            int anio = int.Parse(partes[2].Trim());
            return new DateTime(anio, mes, dia);
        }

        // Recorre el historial para saber que libros estan prestados y a quien
        public void RecalcularLibros()
        {
            foreach (Libro l in listaLibros)
            {
                l.setPrestadoA("");
                l.setFechaLimite(DateTime.MinValue);
            }

            foreach (Movimiento m in listaMovimientos)
            {
                Libro l = BuscarLibro(m.getIdLibro());
                if (l == null)
                {
                    continue;
                }

                if (m.getTipo().Equals("prestamo"))
                {
                    l.setPrestadoA(m.getUsuario());
                    l.setFechaLimite(m.getFechaLimite());
                }
                else if (l.EstaPrestado())
                {
                    // En el fichero la devolucion no lleva usuario: es quien tenia el libro
                    m.setUsuario(l.getPrestadoA());
                    l.setPrestadoA("");
                    l.setFechaLimite(DateTime.MinValue);
                }
            }
        }

        // ---------- GUARDADO DE FICHEROS ----------

        private void GuardarUsuarios()
        {
            List<String> lineas = new List<String>();

            foreach (Persona u in listaUsuarios)
            {
                String linea = u.getTipo() + " " + u.getNombre() + ", " + u.getDepartamento();
                if (u.getFechaSancion() != DateTime.MinValue)
                {
                    linea = linea + ", #" + TextoFecha(u.getFechaSancion()) + "#";
                }
                lineas.Add(linea);
            }

            File.WriteAllLines(RUTA_USUARIOS, lineas);
        }

        private void GuardarLibros()
        {
            List<String> lineas = new List<String>();

            foreach (Libro l in listaLibros)
            {
                lineas.Add(l.getUbicacion() + " " + l.getTitulo() + ", " + l.getId());
            }

            File.WriteAllLines(RUTA_LIBROS, lineas);
        }

        private void GuardarTransacciones()
        {
            int desde = movimientosLeidos;
            if (movimientosModificados)
            {
                desde = 0;
            }

            List<String> lineas = new List<String>();
            DateTime ultimaFecha = DateTime.MinValue;

            for (int i = desde; i < listaMovimientos.Count; i++)
            {
                Movimiento m = listaMovimientos[i];

                if (m.getFecha() != ultimaFecha)
                {
                    DateTime f = m.getFecha();
                    lineas.Add("fecha " + f.Day + ", " + f.Month + ", " + f.Year);
                    ultimaFecha = f;
                }

                if (m.getTipo().Equals("prestamo"))
                {
                    lineas.Add("prestamo " + m.getUsuario() + ", " + m.getIdLibro() + ", #" + TextoFecha(m.getFechaLimite()) + "#");
                }
                else
                {
                    lineas.Add("devolucion " + m.getIdLibro());
                }
            }

            if (movimientosModificados)
            {
                File.WriteAllLines(RUTA_TRANSACCIONES, lineas);
            }
            else if (lineas.Count > 0)
            {
                // Si el fichero no acaba en salto de linea se añade uno para no pegar las lineas
                if (File.Exists(RUTA_TRANSACCIONES))
                {
                    String contenido = File.ReadAllText(RUTA_TRANSACCIONES);
                    if (contenido.Length > 0 && !contenido.EndsWith("\n"))
                    {
                        File.AppendAllText(RUTA_TRANSACCIONES, Environment.NewLine);
                    }
                }
                File.AppendAllLines(RUTA_TRANSACCIONES, lineas);
            }
        }

        // ---------- METODOS QUE USAN LOS DEMAS FORMULARIOS ----------

        public Persona CrearUsuario(String tipo, String nombre, String departamento, DateTime fechaSancion)
        {
            if (tipo.Equals("alumno"))
            {
                return new Alumno(nombre, departamento, fechaSancion);
            }
            else if (tipo.Equals("profesor"))
            {
                return new Profesor(nombre, departamento, fechaSancion);
            }
            else if (tipo.Equals("pas"))
            {
                return new Pas(nombre, departamento, fechaSancion);
            }
            else
            {
                throw new Exception("Tipo de usuario no válido: " + tipo);
            }
        }

        public Persona BuscarUsuario(String nombre)
        {
            foreach (Persona u in listaUsuarios)
            {
                if (u.getNombre().ToLower().Equals(nombre.ToLower()))
                {
                    return u;
                }
            }
            return null;
        }

        public Libro BuscarLibro(int id)
        {
            foreach (Libro l in listaLibros)
            {
                if (l.getId() == id)
                {
                    return l;
                }
            }
            return null;
        }

        public bool TieneLibrosPrestados(String nombre)
        {
            foreach (Libro l in listaLibros)
            {
                if (l.getPrestadoA().ToLower().Equals(nombre.ToLower()))
                {
                    return true;
                }
            }
            return false;
        }

        public void CambiarNombreUsuario(String nombreViejo, String nombreNuevo)
        {
            foreach (Libro l in listaLibros)
            {
                if (l.getPrestadoA().Equals(nombreViejo))
                {
                    l.setPrestadoA(nombreNuevo);
                }
            }

            foreach (Movimiento m in listaMovimientos)
            {
                if (m.getUsuario().Equals(nombreViejo))
                {
                    m.setUsuario(nombreNuevo);
                    movimientosModificados = true;
                }
            }
        }

        public void CambiarIdLibro(int idViejo, int idNuevo)
        {
            foreach (Movimiento m in listaMovimientos)
            {
                if (m.getIdLibro() == idViejo)
                {
                    m.setIdLibro(idNuevo);
                    movimientosModificados = true;
                }
            }
        }

        public String TextoFecha(DateTime fecha)
        {
            return fecha.Day + "/" + fecha.Month + "/" + fecha.Year;
        }

        // ---------- MENU ----------

        private void AbrirFormulario(Form nuevo)
        {
            foreach (Form f in MdiChildren)
            {
                f.Close();
            }

            nuevo.MdiParent = this;
            nuevo.WindowState = FormWindowState.Maximized;
            nuevo.Show();
        }

        private void mnuUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormUsuarios());
        }

        private void mnuLibros_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormLibros());
        }

        private void mnuPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormPrestamos());
        }

        private void mnuMovimientos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormMovimientos());
        }

        private void mnuAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gestión de la biblioteca del centro.\n\n" +
                "- Usuarios: alta, baja, modificación y búsqueda de alumnos, profesores y PAS.\n" +
                "- Libros: alta, baja, modificación y búsqueda de libros de sala y almacén.\n" +
                "- Préstamos: prestar y devolver libros. Los usuarios sancionados no pueden sacar libros.\n" +
                "- Movimientos: historial de préstamos y devoluciones, con búsqueda y modificación.\n\n" +
                "Los datos se cargan de los ficheros .txt al abrir y se guardan al salir.\n" +
                "En cada pantalla puedes pulsar F1 sobre un campo o el botón Ayuda.",
                "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("Seguro que quieres salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            try
            {
                GuardarUsuarios();
                GuardarLibros();
                GuardarTransacciones();
            }
            catch (Exception ex)
            {
                DialogResult salir = MessageBox.Show("No se han podido guardar los datos: " + ex.Message + "\n\n¿Quieres salir sin guardar?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                if (salir == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
