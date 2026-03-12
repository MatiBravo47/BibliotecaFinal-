using System.IO;

namespace BibliotecaFinal.Models
{
    public class ConfiguracionSistema
    {
        private static ConfiguracionSistema _instancia;
        private static readonly object _lock = new object();

        public string NombreBiblioteca { get; private set; }
        public string RutaDatos { get; private set; }
        public string RutaLog { get; private set; }

        private ConfiguracionSistema()
        {
            NombreBiblioteca = "Biblioteca Central";
            RutaDatos = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
                "BibliotecaFinal", "Data"
            );
            RutaLog = Path.Combine(RutaDatos, "auditoria.log");
        }

        public static ConfiguracionSistema Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                        _instancia = new ConfiguracionSistema();
                    return _instancia;
                }
            }
        }
    }
}
