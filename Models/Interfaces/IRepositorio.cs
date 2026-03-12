using System.Collections.Generic;

namespace BibliotecaFinal.Models.Interfaces
{
    public interface IRepositorio<T>
    {
        void Guardar(T entidad);
        T ObtenerPorId(string id);
        List<T> ListarTodos();
        void Actualizar(T entidad);
        void Eliminar(string id);
    }
}
