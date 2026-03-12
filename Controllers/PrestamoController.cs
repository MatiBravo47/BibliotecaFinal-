using System;
using System.Collections.Generic;
using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;
using BibliotecaFinal.Models.Services;

namespace BibliotecaFinal.Controllers
{
    public class PrestamoController
    {
        private readonly IRepositorio<Socio> _repoSocios;
        private readonly IRepositorio<Libro> _repoLibros;
        private readonly PrestamoService _prestamoService;

        public PrestamoController(
            IRepositorio<Socio> repoSocios,
            IRepositorio<Libro> repoLibros,
            PrestamoService prestamoService)
        {
            _repoSocios = repoSocios;
            _repoLibros = repoLibros;
            _prestamoService = prestamoService;
        }

        public Socio BuscarSocio(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI no puede estar vacío.");
            return _repoSocios.ObtenerPorId(dni.Trim());
        }

        public Socio CrearSocio(string dni, string nombre, string email, TipoSocio tipo)
        {
            if (string.IsNullOrWhiteSpace(dni)) throw new ArgumentException("El DNI es obligatorio.");
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("El email es obligatorio.");

            if (_repoSocios.ObtenerPorId(dni) != null)
                throw new InvalidOperationException("Ya existe un socio con ese DNI.");

            var socio = new Socio(dni.Trim(), nombre.Trim(), email.Trim(), tipo);
            _repoSocios.Guardar(socio);
            return socio;
        }

        public Libro BuscarLibro(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("El ISBN no puede estar vacío.");
            return _repoLibros.ObtenerPorId(isbn.Trim());
        }

        public Libro CrearLibro(string isbn, string titulo, string autor, CategoriaLibro categoria)
        {
            if (string.IsNullOrWhiteSpace(isbn)) throw new ArgumentException("El ISBN es obligatorio.");
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("El título es obligatorio.");
            if (string.IsNullOrWhiteSpace(autor)) throw new ArgumentException("El autor es obligatorio.");

            if (_repoLibros.ObtenerPorId(isbn) != null)
                throw new InvalidOperationException("Ya existe un libro con ese ISBN.");

            var libro = new Libro(isbn.Trim(), titulo.Trim(), autor.Trim(), categoria);
            _repoLibros.Guardar(libro);
            return libro;
        }

        public int ObtenerMaximoLibros(TipoSocio tipo)
        {
            var estrategia = _prestamoService.ObtenerEstrategia(tipo);
            return estrategia?.MaximoLibros ?? 0;
        }

        public Prestamo ConfirmarPrestamo(Socio socio, List<string> isbns)
        {
            return _prestamoService.ConfirmarPrestamo(socio, isbns);
        }
    }
}
