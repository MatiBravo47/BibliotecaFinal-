using System.Windows.Forms;
using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Observers
{
    public class ObservadorEmail : IObservadorPrestamo
    {
        public void OnPrestamoConfirmado(Prestamo prestamo, Socio socio)
        {
            MessageBox.Show(
                $"📧 EMAIL ENVIADO a {socio.Email}\n\n" +
                $"Estimado/a {socio.NombreCompleto},\n" +
                $"Su préstamo #{prestamo.Id} fue confirmado.\n" +
                $"Libros: {prestamo.ISBNLibros.Count}\n" +
                $"Costo total: ${prestamo.CostoTotal}\n" +
                $"Fecha de devolución: {prestamo.FechaDevolucionEstimada:dd/MM/yyyy}",
                "Notificación por Email",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
