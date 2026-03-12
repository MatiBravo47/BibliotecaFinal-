using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using BibliotecaFinal.Controllers;
using BibliotecaFinal.Models;
using BibliotecaFinal.Models.Observers;
using BibliotecaFinal.Models.Repositories;
using BibliotecaFinal.Models.Services;
using BibliotecaFinal.Models.Strategies;
using BibliotecaFinal.Views;

namespace BibliotecaFinal
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // === SINGLETON: Configuración ===
            var config = ConfiguracionSistema.Instancia;
            string rutaDatos = config.RutaDatos;

            // === REPOSITORIOS (inyectados por constructor) ===
            var repoLibros = new RepositorioLibros(Path.Combine(rutaDatos, "libros.json"));
            var repoSocios = new RepositorioSocios(Path.Combine(rutaDatos, "socios.json"));
            var repoPrestamos = new RepositorioPrestamos(Path.Combine(rutaDatos, "prestamos.json"));

            // === ESTRATEGIAS (Strategy Pattern) ===
            var estrategias = new List<Models.Interfaces.IEstrategiaSocio>
            {
                new EstrategiaEstandar(),
                new EstrategiaPremium(),
                new EstrategiaEstudiante()
            };

            // === SERVICIO ===
            var prestamoService = new PrestamoService(repoPrestamos, repoLibros, repoSocios, estrategias);

            // === OBSERVADORES (Observer Pattern) - suscritos ANTES de mostrar el formulario ===
            prestamoService.SuscribirObservador(new ObservadorEmail());
            prestamoService.SuscribirObservador(new ObservadorAuditoria(config.RutaLog));

            // === CONTROLADOR ===
            var controller = new PrestamoController(repoSocios, repoLibros, prestamoService);

            // === VISTA ===
            Application.Run(new FormularioPrestamo(controller));
        }
    }
}
