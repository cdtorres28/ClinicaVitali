namespace ClinicaVitali.Modelo
{
    public class Paciente
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Genero { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? EstadoClinico { get; set; }
        public DateTime FechaRegistro { get; set; }

        public Paciente(int id, string? nombre, string? cedula,
            DateTime fechaNacimiento, string? genero, string? direccion,
            string? telefono, string? correo, string? estadoClinico,
            DateTime fechaRegistro)
        {
            Id = id;
            Nombre = nombre;
            Cedula = cedula;
            FechaNacimiento = fechaNacimiento;
            Genero = genero;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
            EstadoClinico = estadoClinico;
            FechaRegistro = fechaRegistro;
        }
    }
}