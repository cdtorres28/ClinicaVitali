using ClinicaVitali.Modelo;
using System.Text.Json;

namespace ClinicaVitali.Data
{
    public class CitaMedicaQuery
    {
        private List<CitaMedica> citas;

        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoCitas = Path.Combine(Directory.GetCurrentDirectory(), "Archivos", "citas.json");


        public CitaMedicaQuery()
        {
            citas = new List<CitaMedica>();
            VerificarCarpeta();
            CargarDatos();
        }

        private void VerificarCarpeta()
        {
            if (!Directory.Exists(RutaBase))
            {
                Directory.CreateDirectory(RutaBase);
            }
        }

        public List<CitaMedica> GetCitas()
        {
            return citas;
        }

        public CitaMedica BuscarCita(int id)
        {
            foreach (var cita in citas)
            {
                if (cita.Id == id)
                {
                    return cita;
                }
            }
            return null;
        }


        public void AgregarCita(CitaMedica cita)
        {
            int id = cita.Id;
            int idPaciente = cita.IdPaciente;
            int idMedico = cita.IdMedico;
            DateTime fecha = cita.Fecha;
            string hora = cita.Hora;
            string especialidad = cita.Especialidad;
            string estado = cita.Estado;

            CitaMedica nuevaCita = new CitaMedica(id, idPaciente, idMedico,
                fecha, hora, especialidad, estado);

            citas.Add(nuevaCita);
            GuardarCitas();
        }


        public void ActualizarCita(int id, CitaMedica cita)
        {
            foreach (var cit in citas)
            {
                if (cit.Id == id)
                {
                    if (cita.IdPaciente > 0)
                    {
                        cit.IdPaciente = cita.IdPaciente;
                    }

                    if (cita.IdMedico > 0)
                    {
                        cit.IdMedico = cita.IdMedico;
                    }

                    if (cita.Fecha != DateTime.MinValue)
                    {
                        cit.Fecha = cita.Fecha;
                    }

                    if (cita.Hora != null && cita.Hora != "")
                    {
                        cit.Hora = cita.Hora;
                    }

                    if (cita.Especialidad != null && cita.Especialidad != "")
                    {
                        cit.Especialidad = cita.Especialidad;
                    }

                    if (cita.Estado != null && cita.Estado != "")
                    {
                        cit.Estado = cita.Estado;
                    }

                    GuardarCitas();
                    break;
                }
            }
        }


        public void EliminarCita(int id)
        {
            foreach (var cit in citas)
            {
                if (cit.Id == id)
                {
                    cit.Estado = "Cancelada";
                    GuardarCitas();
                    break;
                }
            }
        }


        private void GuardarCitas()
        {
            string jsonString = JsonSerializer.Serialize(citas,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ArchivoCitas, jsonString);
        }


        private void CargarDatos()
        {
            string jsonString;

            if (File.Exists(ArchivoCitas))
            {
                jsonString = File.ReadAllText(ArchivoCitas);

                citas = JsonSerializer.Deserialize<List<CitaMedica>>(jsonString)
                    ?? new List<CitaMedica>();
            }
        }
    }
}
