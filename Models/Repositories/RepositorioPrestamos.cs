using System.Collections.Generic;
using System.Linq;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Models.Repositories
{
    public class RepositorioPrestamos : RepositorioJson<Prestamo>
    {
        public RepositorioPrestamos(string rutaArchivo) : base(rutaArchivo) { }

        public override void Guardar(Prestamo prestamo)
        {
            var lista = LeerTodos();
            lista.Add(prestamo);
            EscribirTodos(lista);
        }

        public override Prestamo ObtenerPorId(string id)
        {
            return LeerTodos().FirstOrDefault(p => p.Id == id);
        }

        public override void Actualizar(Prestamo prestamo)
        {
            var lista = LeerTodos();
            int idx = lista.FindIndex(p => p.Id == prestamo.Id);
            if (idx >= 0)
            {
                lista[idx] = prestamo;
                EscribirTodos(lista);
            }
        }

        public override void Eliminar(string id)
        {
            var lista = LeerTodos();
            lista.RemoveAll(p => p.Id == id);
            EscribirTodos(lista);
        }
    }
}
