using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Models.Interfaces
{
    public interface IObservadorPrestamo
    {
        void OnPrestamoConfirmado(Prestamo prestamo, Socio socio);
    }
}
