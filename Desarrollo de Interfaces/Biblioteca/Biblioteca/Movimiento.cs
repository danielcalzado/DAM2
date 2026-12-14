namespace Biblioteca
{
    public class Movimiento
    {
        private string tipo; // "prestamo" o "devolucion"
        private DateTime fecha;
        private string usuario;
        private int idLibro;
        private DateTime fechaLimite;

        public Movimiento(string tipo, DateTime fecha, string usuario, int idLibro, DateTime fechaLimite)
        {
            this.tipo = tipo;
            this.fecha = fecha;
            this.usuario = usuario;
            this.idLibro = idLibro;
            this.fechaLimite = fechaLimite;
        }

        public string getTipo()
        {
            return tipo;
        }

        public void setTipo(string tipo)
        {
            this.tipo = tipo;
        }

        public DateTime getFecha()
        {
            return fecha;
        }

        public void setFecha(DateTime fecha)
        {
            this.fecha = fecha;
        }

        public string getUsuario()
        {
            return usuario;
        }

        public void setUsuario(string usuario)
        {
            this.usuario = usuario;
        }

        public int getIdLibro()
        {
            return idLibro;
        }

        public void setIdLibro(int idLibro)
        {
            this.idLibro = idLibro;
        }

        public DateTime getFechaLimite()
        {
            return fechaLimite;
        }

        public void setFechaLimite(DateTime fechaLimite)
        {
            this.fechaLimite = fechaLimite;
        }
    }
}
