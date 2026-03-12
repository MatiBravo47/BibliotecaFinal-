using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Strategies
{
    public class EstrategiaPremium : IEstrategiaSocio
    {
        public TipoSocio TipoAplica => TipoSocio.Premium;
        public int MaximoDias => 30;
        public int MaximoLibros => 5;

        public decimal CalcularCosto(int cantidadLibros)
        {
            return 0m; // Gratis
        }
    }
}
