using ClinicaVitali.Modelo;
using System.Text.Json;

namespace ClinicaVitali.Data
{
    public class MedicoQuery
    {
        private List<Medico> medicos;

        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoMedicos = Path.Combine(Directory.GetCurrentDirectory(), "Archivos", "medicos.json");


        public MedicoQuery()
        {
            medicos = new List<Medico>();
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

        public List<Medico> GetMedicos()
        {
            return medicos;
        }

        public Medico BuscarMedico(int id)
        {
            foreach (var medico in medicos)
            {
                if (medico.Id == id)
                {
                    return medico;
                }
            }
            return null;
        }


        public void AgregarMedico(Medico medico)
        {
            int id = medico.Id;
            string nombre = medico.Nombre;
            string cedulaProfesional = medico.CedulaProfesional;
            string especialidad = medico.Especialidad;
            string telefono = medico.Telefono;
            string correo = medico.Correo;
            string horarioConsulta = medico.HorarioConsulta;
            string estado = medico.Estado;

            Medico nuevoMedico = new Medico(id, nombre, cedulaProfesional,
                especialidad, telefono, correo, horarioConsulta, estado);

            medicos.Add(nuevoMedico);
            GuardarMedicos();
        }


        public void ActualizarMedico(int id, Medico medico)
        {
            foreach (var med in medicos)
            {
                if (med.Id == id)
                {
                    if (medico.Nombre != null && medico.Nombre != "")
                    {
                        med.Nombre = medico.Nombre;
                    }

                    if (medico.CedulaProfesional != null && medico.CedulaProfesional != "")
                    {
                        med.CedulaProfesional = medico.CedulaProfesional;
                    }

                    if (medico.Especialidad != null && medico.Especialidad != "")
                    {
                        med.Especialidad = medico.Especialidad;
                    }

                    if (medico.Telefono != null && medico.Telefono != "")
                    {
                        med.Telefono = medico.Telefono;
                    }

                    if (medico.Correo != null && medico.Correo != "")
                    {
                        med.Correo = medico.Correo;
                    }

                    if (medico.HorarioConsulta != null && medico.HorarioConsulta != "")
                    {
                        med.HorarioConsulta = medico.HorarioConsulta;
                    }

                    if (medico.Estado != null && medico.Estado != "")
                    {
                        med.Estado = medico.Estado;
                    }

                    GuardarMedicos();
                    break;
                }
            }
        }


        public void InactivarMedico(int id)
        {
            foreach (var med in medicos)
            {
                if (med.Id == id)
                {
                    med.Estado = "Inactivo";
                    GuardarMedicos();
                    break;
                }
            }
        }


        private void GuardarMedicos()
        {
            string jsonString = JsonSerializer.Serialize(medicos,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ArchivoMedicos, jsonString);
        }


        private void CargarDatos()
        {
            string jsonString;

            if (File.Exists(ArchivoMedicos))
            {
                jsonString = File.ReadAllText(ArchivoMedicos);

                medicos = JsonSerializer.Deserialize<List<Medico>>(jsonString)
                    ?? new List<Medico>();
            }
        }
    }
}
