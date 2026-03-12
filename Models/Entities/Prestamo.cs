using System;
using System.Collections.Generic;

namespace BibliotecaFinal.Models.Entities
{
    public enum EstadoPrestamo
    {
        Activo,
        Devuelto,
        Vencido
    }

    public class Prestamo
    {
        public string Id { get; set; }
        public string DNISocio { get; set; }
        public List<string> ISBNLibros { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEstimada { get; set; }
        public decimal CostoTotal { get; set; }
        public EstadoPrestamo Estado { get; set; }

        public Prestamo()
        {
            ISBNLibros = new List<string>();
        }

        public Prestamo(string id, string dniSocio, List<string> isbnLibros,
                        DateTime fechaPrestamo, DateTime fechaDevolucion, decimal costoTotal)
        {
            Id = id;
            DNISocio = dniSocio;
            ISBNLibros = isbnLibros;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucionEstimada = fechaDevolucion;
            CostoTotal = costoTotal;
            Estado = EstadoPrestamo.Activo;
        }
    }
}
