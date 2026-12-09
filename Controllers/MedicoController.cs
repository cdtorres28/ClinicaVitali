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
    public class MedicoController : ControllerBase
    {
        MedicoQuery medQuery;

        public MedicoController()
        {
            medQuery = new MedicoQuery();
        }

        // GET: api/<MedicoController>
        [HttpGet]
        public List<Medico> Get()
        {
            List<Medico> medicos = medQuery.GetMedicos();
            return medicos;
        }

        // GET api/<MedicoController>/5
        [HttpGet("{id}")]
        public Medico Get(int id)
        {
            Medico medico = medQuery.BuscarMedico(id);
            return medico;
        }

        // POST api/<MedicoController>
        [HttpPost]
        public void Post([FromBody] Medico medico)
        {
            medQuery.AgregarMedico(medico);
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Medico medico)
        {
            medQuery.ActualizarMedico(id, medico);
        }

        // DELETE api/<MedicoController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            medQuery.InactivarMedico(id);
        }
    }
}
