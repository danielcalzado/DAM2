namespace Biblioteca
{
    public interface IUsuario
    {
        DateTime CalcularFechaDevolucion(DateTime fechaPrestamo, string ubicacion);
        DateTime CalcularSancion(DateTime fechaLimite, DateTime fechaDevolucion);
    }
}
