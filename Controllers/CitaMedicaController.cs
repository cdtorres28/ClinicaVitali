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
    public class CitaMedicaController : ControllerBase
    {
        CitaMedicaQuery citaQuery;

        public CitaMedicaController()
        {
            citaQuery = new CitaMedicaQuery();
        }

        // GET: api/<CitaMedicaController>
        [HttpGet]
        public List<CitaMedica> Get()
        {
            List<CitaMedica> citas = citaQuery.GetCitas();
            return citas;
        }

        // GET api/<CitaMedicaController>/5
        [HttpGet("{id}")]
        public CitaMedica Get(int id)
        {
            CitaMedica cita = citaQuery.BuscarCita(id);
            return cita;
        }

        // POST api/<CitaMedicaController>
        [HttpPost]
        public void Post([FromBody] CitaMedica cita)
        {
            citaQuery.AgregarCita(cita);
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] CitaMedica cita)
        {
            citaQuery.ActualizarCita(id, cita);
        }

        // DELETE api/<CitaMedicaController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            citaQuery.EliminarCita(id);
        }
    }
}
