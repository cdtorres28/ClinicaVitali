using ClinicaVitali.Modelo;
using System.Text.Json;

namespace ClinicaVitali.Data
{
    public class PacienteQuery
    {
        private List<Paciente> pacientes;

        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoPacientes = Path.Combine(Directory.GetCurrentDirectory(), "Archivos", "pacientes.json");


        public PacienteQuery()
        {
            pacientes = new List<Paciente>();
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

        public List<Paciente> GetPacientes()
        {
            return pacientes;
        }

        public Paciente BuscarPaciente(string cedula)
        {
            foreach (var paciente in pacientes)
            {
                if (paciente.Cedula == cedula)
                {
                    return paciente;
                }
            }
            return null;
        }


        public void AgregarPaciente(Paciente paciente)
        {
            int id = paciente.Id;
            string nombre = paciente.Nombre;
            string cedula = paciente.Cedula;
            DateTime fechaNacimiento = paciente.FechaNacimiento;
            string genero = paciente.Genero;
            string direccion = paciente.Direccion;
            string telefono = paciente.Telefono;
            string correo = paciente.Correo;
            string estadoClinico = paciente.EstadoClinico;
            DateTime fechaRegistro = paciente.FechaRegistro;

            Paciente nuevoPaciente = new Paciente(id, nombre, cedula,
                fechaNacimiento, genero, direccion, telefono, correo,
                estadoClinico, fechaRegistro);

            pacientes.Add(nuevoPaciente);
            GuardarPacientes();
        }


        public void ActualizarPaciente(string cedula, Paciente paciente)
        {
            foreach (var pac in pacientes)
            {
                if (pac.Cedula == cedula)
                {
                    if (paciente.Nombre != null && paciente.Nombre != "")
                    {
                        pac.Nombre = paciente.Nombre;
                    }

                    if (paciente.FechaNacimiento != DateTime.MinValue)
                    {
                        pac.FechaNacimiento = paciente.FechaNacimiento;
                    }

                    if (paciente.Genero != null && paciente.Genero != "")
                    {
                        pac.Genero = paciente.Genero;
                    }

                    if (paciente.Direccion != null && paciente.Direccion != "")
                    {
                        pac.Direccion = paciente.Direccion;
                    }

                    if (paciente.Telefono != null && paciente.Telefono != "")
                    {
                        pac.Telefono = paciente.Telefono;
                    }

                    if (paciente.Correo != null && paciente.Correo != "")
                    {
                        pac.Correo = paciente.Correo;
                    }

                    if (paciente.EstadoClinico != null && paciente.EstadoClinico != "")
                    {
                        pac.EstadoClinico = paciente.EstadoClinico;
                    }

                    if (paciente.FechaRegistro != DateTime.MinValue)
                    {
                        pac.FechaRegistro = paciente.FechaRegistro;
                    }

                    GuardarPacientes();
                    break;
                }
            }
        }


        public void EliminarPaciente(string cedula)
        {
            foreach (var pac in pacientes)
            {
                if (pac.Cedula == cedula)
                {
                    pacientes.Remove(pac);
                    GuardarPacientes();
                    break;
                }
            }
        }


        private void GuardarPacientes()
        {
            string jsonString = JsonSerializer.Serialize(pacientes,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ArchivoPacientes, jsonString);
        }


        private void CargarDatos()
        {
            string jsonString;

            if (File.Exists(ArchivoPacientes))
            {
                jsonString = File.ReadAllText(ArchivoPacientes);

                pacientes = JsonSerializer.Deserialize<List<Paciente>>(jsonString)
                    ?? new List<Paciente>();
            }
        }
    }
}