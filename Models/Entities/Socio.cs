namespace BibliotecaFinal.Models.Entities
{
    public enum TipoSocio
    {
        Estandar,
        Premium,
        Estudiante
    }

    public class Socio
    {
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public TipoSocio Tipo { get; set; }

        public Socio() { }

        public Socio(string dni, string nombreCompleto, string email, TipoSocio tipo)
        {
            DNI = dni;
            NombreCompleto = nombreCompleto;
            Email = email;
            Tipo = tipo;
        }

        public override string ToString()
        {
            return $"{NombreCompleto} (DNI: {DNI}) - {Tipo}";
        }
    }
}
