using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Models.Interfaces
{
    public interface IEstrategiaSocio
    {
        TipoSocio TipoAplica { get; }
        int MaximoDias { get; }
        int MaximoLibros { get; }
        decimal CalcularCosto(int cantidadLibros);
    }
}
