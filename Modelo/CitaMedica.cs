namespace ClinicaVitali.Modelo
{
    public class CitaMedica
    {
        public int Id { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public DateTime Fecha { get; set; }
        public string? Hora { get; set; }
        public string? Especialidad { get; set; }
        public string? Estado { get; set; }

        public CitaMedica(
            int id,
            int idPaciente,
            int idMedico,
            DateTime fecha,
            string? hora,
            string? especialidad,
            string? estado)
        {
            Id = id;
            IdPaciente = idPaciente;
            IdMedico = idMedico;
            Fecha = fecha;
            Hora = hora;
            Especialidad = especialidad;
            Estado = estado;
        }
    }
}