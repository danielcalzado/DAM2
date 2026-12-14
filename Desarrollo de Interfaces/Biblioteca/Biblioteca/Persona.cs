namespace Biblioteca
{
    public abstract class Persona : IUsuario
    {
        private string nombre;
        private string departamento;
        private DateTime fechaSancion; // DateTime.MinValue = sin sancion

        public Persona(string nombre, string departamento, DateTime fechaSancion)
        {
            this.nombre = nombre;
            this.departamento = departamento;
            this.fechaSancion = fechaSancion;
        }

        public string getNombre()
        {
            return nombre;
        }

        public void setNombre(string nombre)
        {
            this.nombre = nombre;
        }

        public string getDepartamento()
        {
            return departamento;
        }

        public void setDepartamento(string departamento)
        {
            this.departamento = departamento;
        }

        public DateTime getFechaSancion()
        {
            return fechaSancion;
        }

        public void setFechaSancion(DateTime fechaSancion)
        {
            this.fechaSancion = fechaSancion;
        }

        public bool EstaSancionado(DateTime fecha)
        {
            return fechaSancion > fecha;
        }

        public abstract DateTime CalcularFechaDevolucion(DateTime fechaPrestamo, string ubicacion);
        public abstract DateTime CalcularSancion(DateTime fechaLimite, DateTime fechaDevolucion);
        public abstract string getTipo();
    }
}
