namespace Biblioteca
{
    public class Alumno : Persona
    {
        public Alumno(string nombre, string departamento, DateTime fechaSancion)
            : base(nombre, departamento, fechaSancion)
        {
        }

        public override DateTime CalcularFechaDevolucion(DateTime fechaPrestamo, string ubicacion)
        {
            if (ubicacion.Equals("sala"))
            {
                return fechaPrestamo.AddDays(10);
            }
            else
            {
                return fechaPrestamo.AddDays(15);
            }
        }

        public override DateTime CalcularSancion(DateTime fechaLimite, DateTime fechaDevolucion)
        {
            int diasRetraso = (fechaDevolucion - fechaLimite).Days;
            if (diasRetraso <= 0)
            {
                return DateTime.MinValue;
            }
            return fechaDevolucion.AddDays(diasRetraso * 7);
        }

        public override string getTipo()
        {
            return "alumno";
        }
    }
}
