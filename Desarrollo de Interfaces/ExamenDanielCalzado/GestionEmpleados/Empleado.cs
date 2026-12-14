namespace GestionEmpleados
{
    public class Empleado
    {
        public string Id { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public string Extension { get; set; }

        public Empleado(string id, string apellido, string nombre, string puesto, string extension)
        {
            this.Id = id;
            this.Apellido = apellido;
            this.Nombre = nombre;
            this.Puesto = puesto;
            this.Extension = extension;
        }
    }
}
