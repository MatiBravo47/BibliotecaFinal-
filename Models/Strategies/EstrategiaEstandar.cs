using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Strategies
{
    public class EstrategiaEstandar : IEstrategiaSocio
    {
        public TipoSocio TipoAplica => TipoSocio.Estandar;
        public int MaximoDias => 14;
        public int MaximoLibros => 3;

        public decimal CalcularCosto(int cantidadLibros)
        {
            return cantidadLibros * 500m;
        }
    }
}
