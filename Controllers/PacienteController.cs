using ClinicaVitali.Autenticación;
using ClinicaVitali.Data;
using ClinicaVitali.Modelo;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {

        PacienteQuery pacQuery;

        public PacienteController()
        {
            pacQuery = new PacienteQuery();
        }


        // GET: api/<PacienteController>
        [HttpGet]
        public List<Paciente> Get()
        {
            List<Paciente> pacientes = pacQuery.GetPacientes();
            return pacientes;
        }


        // GET api/<PacienteController>/cedula
        [HttpGet("{cedula}")]
        public Paciente Get(string cedula)
        {
            Paciente paciente = pacQuery.BuscarPaciente(cedula);
            return paciente;
        }


        // POST api/<PacienteController>
        [HttpPost]
        public void Post([FromBody] Paciente paciente)
        {
            pacQuery.AgregarPaciente(paciente);
        }


        [HttpPut("{cedula}")]
        public void Put(string cedula, [FromBody] Paciente paciente)
        {
            pacQuery.ActualizarPaciente(cedula, paciente);
        }


        // DELETE api/<PacienteController>/cedula
        [HttpDelete("{cedula}")]
        public void Delete(string cedula)
        {
            pacQuery.EliminarPaciente(cedula);
        }

    }
}
