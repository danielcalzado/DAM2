namespace Biblioteca
{
    public class Pas : Persona
    {
        public Pas(string nombre, string departamento, DateTime fechaSancion)
            : base(nombre, departamento, fechaSancion)
        {
        }

        public override DateTime CalcularFechaDevolucion(DateTime fechaPrestamo, string ubicacion)
        {
            return fechaPrestamo.AddDays(15);
        }

        public override DateTime CalcularSancion(DateTime fechaLimite, DateTime fechaDevolucion)
        {
            int diasRetraso = (fechaDevolucion - fechaLimite).Days;
            if (diasRetraso <= 0)
            {
                return DateTime.MinValue;
            }
            return fechaDevolucion.AddDays(diasRetraso * 3);
        }

        public override string getTipo()
        {
            return "pas";
        }
    }
}
