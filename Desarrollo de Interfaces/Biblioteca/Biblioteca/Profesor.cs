namespace Biblioteca
{
    public class Profesor : Persona
    {
        public Profesor(string nombre, string departamento, DateTime fechaSancion)
            : base(nombre, departamento, fechaSancion)
        {
        }

        public override DateTime CalcularFechaDevolucion(DateTime fechaPrestamo, string ubicacion)
        {
            if (ubicacion.Equals("sala"))
            {
                return fechaPrestamo.AddDays(30);
            }
            else
            {
                return fechaPrestamo.AddDays(45);
            }
        }

        public override DateTime CalcularSancion(DateTime fechaLimite, DateTime fechaDevolucion)
        {
            int diasRetraso = (fechaDevolucion - fechaLimite).Days;
            if (diasRetraso <= 0)
            {
                return DateTime.MinValue;
            }
            return fechaDevolucion.AddDays(diasRetraso * 2);
        }

        public override string getTipo()
        {
            return "profesor";
        }
    }
}
