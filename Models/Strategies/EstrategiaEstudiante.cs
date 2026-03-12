using BibliotecaFinal.Models.Entities;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Strategies
{
    public class EstrategiaEstudiante : IEstrategiaSocio
    {
        public TipoSocio TipoAplica => TipoSocio.Estudiante;
        public int MaximoDias => 21;
        public int MaximoLibros => 4;

        public decimal CalcularCosto(int cantidadLibros)
        {
            return cantidadLibros * 200m;
        }
    }
}
