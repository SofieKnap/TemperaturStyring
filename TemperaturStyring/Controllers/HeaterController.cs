using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Models;

namespace TemperaturStyring.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeaterController : ControllerBase
    {
        private readonly HeaterRepositoryDatabaseEF _repository;

        public HeaterController(HeaterRepositoryDatabaseEF repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public ActionResult<Heater> Get()
        {
            Heater? heater = _repository.GetAll().FirstOrDefault();

            if (heater == null)
            {
                return NotFound();
            }

            return Ok(heater);
        } 
        [HttpPost]
        public ActionResult<Heater> Add(Heater heater)
        {
            if (_repository.GetAll().Count > 0)
            {
                return Conflict("A heater already exists.");
            }

            Heater newHeater = _repository.Add(heater);

            return Created("/api/heater", newHeater);
        }
        [HttpPut]
        public ActionResult<Heater> Update([FromBody] bool status)
        {
            Heater? heater = _repository.GetAll().FirstOrDefault();

            if (heater == null)
            {
                return NotFound();
            }

            return Ok(_repository.Update(heater.HeaterId, status));
        } 
    }
} 