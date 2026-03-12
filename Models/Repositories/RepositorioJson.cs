using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using BibliotecaFinal.Models.Interfaces;

namespace BibliotecaFinal.Models.Repositories
{
    public abstract class RepositorioJson<T> : IRepositorio<T>
    {
        protected readonly string _rutaArchivo;
        private readonly object _lock = new object();

        protected RepositorioJson(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
            AsegurarDirectorio();
        }

        private void AsegurarDirectorio()
        {
            try
            {
                string directorio = Path.GetDirectoryName(_rutaArchivo);
                if (!Directory.Exists(directorio))
                    Directory.CreateDirectory(directorio);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear directorio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected List<T> LeerTodos()
        {
            lock (_lock)
            {
                try
                {
                    if (!File.Exists(_rutaArchivo))
                        return new List<T>();

                    string json = File.ReadAllText(_rutaArchivo);
                    return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<T>();
                }
            }
        }

        protected void EscribirTodos(List<T> lista)
        {
            lock (_lock)
            {
                try
                {
                    string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(_rutaArchivo, json);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public List<T> ListarTodos() => LeerTodos();

        public abstract void Guardar(T entidad);
        public abstract T ObtenerPorId(string id);
        public abstract void Actualizar(T entidad);
        public abstract void Eliminar(string id);
    }
}
