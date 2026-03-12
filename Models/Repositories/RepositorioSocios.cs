using System.Collections.Generic;
using System.Linq;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Models.Repositories
{
    public class RepositorioSocios : RepositorioJson<Socio>
    {
        public RepositorioSocios(string rutaArchivo) : base(rutaArchivo) { }

        public override void Guardar(Socio socio)
        {
            var lista = LeerTodos();
            lista.Add(socio);
            EscribirTodos(lista);
        }

        public override Socio ObtenerPorId(string dni)
        {
            return LeerTodos().FirstOrDefault(s => s.DNI == dni);
        }

        public override void Actualizar(Socio socio)
        {
            var lista = LeerTodos();
            int idx = lista.FindIndex(s => s.DNI == socio.DNI);
            if (idx >= 0)
            {
                lista[idx] = socio;
                EscribirTodos(lista);
            }
        }

        public override void Eliminar(string dni)
        {
            var lista = LeerTodos();
            lista.RemoveAll(s => s.DNI == dni);
            EscribirTodos(lista);
        }
    }
}
