using System;
using System.IO;
using System.Windows.Forms;
using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Observers
{
    public class ObservadorAuditoria : IObservadorPrestamo
    {
        private readonly string _rutaLog;

        public ObservadorAuditoria(string rutaLog)
        {
            _rutaLog = rutaLog;
        }

        public void OnPrestamoConfirmado(Prestamo prestamo, Socio socio)
        {
            try
            {
                string entrada = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] " +
                                 $"PRÉSTAMO CONFIRMADO - ID: {prestamo.Id} | " +
                                 $"Socio: {socio.NombreCompleto} (DNI: {socio.DNI}) | " +
                                 $"Libros: {string.Join(", ", prestamo.ISBNLibros)} | " +
                                 $"Costo: ${prestamo.CostoTotal}";

                File.AppendAllText(_rutaLog, entrada + Environment.NewLine);

                MessageBox.Show(
                    $"📋 AUDITORÍA REGISTRADA\n\n{entrada}",
                    "Registro de Auditoría",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar auditoría: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
