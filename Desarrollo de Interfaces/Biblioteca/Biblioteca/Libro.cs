namespace Biblioteca
{
    public class Libro
    {
        private int id;
        private string titulo;
        private string ubicacion;
        private string prestadoA; // "" si esta disponible
        private DateTime fechaLimite;

        public Libro(int id, string titulo, string ubicacion)
        {
            this.id = id;
            this.titulo = titulo;
            this.ubicacion = ubicacion;
            this.prestadoA = "";
            this.fechaLimite = DateTime.MinValue;
        }

        public int getId()
        {
            return id;
        }

        public void setId(int id)
        {
            this.id = id;
        }

        public string getTitulo()
        {
            return titulo;
        }

        public void setTitulo(string titulo)
        {
            this.titulo = titulo;
        }

        public string getUbicacion()
        {
            return ubicacion;
        }

        public void setUbicacion(string ubicacion)
        {
            this.ubicacion = ubicacion;
        }

        public string getPrestadoA()
        {
            return prestadoA;
        }

        public void setPrestadoA(string prestadoA)
        {
            this.prestadoA = prestadoA;
        }

        public DateTime getFechaLimite()
        {
            return fechaLimite;
        }

        public void setFechaLimite(DateTime fechaLimite)
        {
            this.fechaLimite = fechaLimite;
        }

        public bool EstaPrestado()
        {
            return !prestadoA.Equals("");
        }
    }
}
