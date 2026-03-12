using System.Collections.Generic;
using System.Linq;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Models.Repositories
{
    public class RepositorioLibros : RepositorioJson<Libro>
    {
        public RepositorioLibros(string rutaArchivo) : base(rutaArchivo) { }

        public override void Guardar(Libro libro)
        {
            var lista = LeerTodos();
            lista.Add(libro);
            EscribirTodos(lista);
        }

        public override Libro ObtenerPorId(string isbn)
        {
            return LeerTodos().FirstOrDefault(l => l.ISBN == isbn);
        }

        public override void Actualizar(Libro libro)
        {
            var lista = LeerTodos();
            int idx = lista.FindIndex(l => l.ISBN == libro.ISBN);
            if (idx >= 0)
            {
                lista[idx] = libro;
                EscribirTodos(lista);
            }
        }

        public override void Eliminar(string isbn)
        {
            var lista = LeerTodos();
            lista.RemoveAll(l => l.ISBN == isbn);
            EscribirTodos(lista);
        }
    }
}
