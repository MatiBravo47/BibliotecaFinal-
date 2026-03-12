using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Services
{
    public class PrestamoService
    {
        private readonly IRepositorio<Prestamo> _repoPrestamos;
        private readonly IRepositorio<Libro> _repoLibros;
        private readonly IRepositorio<Socio> _repoSocios;
        private readonly List<IEstrategiaSocio> _estrategias;
        private readonly List<IObservadorPrestamo> _observadores;

        public PrestamoService(
            IRepositorio<Prestamo> repoPrestamos,
            IRepositorio<Libro> repoLibros,
            IRepositorio<Socio> repoSocios,
            List<IEstrategiaSocio> estrategias)
        {
            _repoPrestamos = repoPrestamos;
            _repoLibros = repoLibros;
            _repoSocios = repoSocios;
            _estrategias = estrategias;
            _observadores = new List<IObservadorPrestamo>();
        }

        public void SuscribirObservador(IObservadorPrestamo observador)
        {
            _observadores.Add(observador);
        }

        public IEstrategiaSocio ObtenerEstrategia(TipoSocio tipo)
        {
            return _estrategias.FirstOrDefault(e => e.TipoAplica == tipo);
        }

        public Prestamo ConfirmarPrestamo(Socio socio, List<string> isbns)
        {
            // Validaciones de dominio
            if (socio == null)
                throw new ArgumentException("El socio no puede ser nulo.");

            if (isbns == null || isbns.Count == 0)
                throw new ArgumentException("Debe agregar al menos un libro.");

            var estrategia = ObtenerEstrategia(socio.Tipo);
            if (estrategia == null)
                throw new InvalidOperationException("No se encontró estrategia para el tipo de socio.");

            if (isbns.Count > estrategia.MaximoLibros)
                throw new ArgumentException($"El tipo {socio.Tipo} solo puede llevar hasta {estrategia.MaximoLibros} libros.");

            // Verificar disponibilidad de cada libro
            foreach (var isbn in isbns)
            {
                var libro = _repoLibros.ObtenerPorId(isbn);
                if (libro == null)
                    throw new ArgumentException($"El libro con ISBN {isbn} no existe.");
                if (!libro.Disponible)
                    throw new ArgumentException($"El libro '{libro.Titulo}' no está disponible.");
            }

            // Calcular costo y fechas
            decimal costo = estrategia.CalcularCosto(isbns.Count);
            DateTime fechaDevolucion = DateTime.Now.AddDays(estrategia.MaximoDias);
            string id = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            // Crear préstamo
            var prestamo = new Prestamo(id, socio.DNI, isbns, DateTime.Now, fechaDevolucion, costo);

            // Marcar libros como no disponibles
            foreach (var isbn in isbns)
            {
                var libro = _repoLibros.ObtenerPorId(isbn);
                libro.Disponible = false;
                _repoLibros.Actualizar(libro);
            }

            // Guardar préstamo
            _repoPrestamos.Guardar(prestamo);

            // Notificar observadores
            foreach (var obs in _observadores)
                obs.OnPrestamoConfirmado(prestamo, socio);

            return prestamo;
        }
    }
}
