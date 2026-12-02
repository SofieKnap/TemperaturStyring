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

        [HttpGet("{id}")]
        public ActionResult<Heater> GetById(int id)
        {
            Heater? heater = _repository.GetById(id);

            if (heater == null)
            {
                return NotFound();
            }

            return Ok(heater);
        }

        [HttpPost]
        public ActionResult<Heater> Add(Heater heater)
        {
            try
            {
                Heater newHeater = _repository.Add(heater);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newHeater.HeaterId },
                    newHeater);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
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

        [HttpPut("{id}")]
        public ActionResult<Heater> UpdateById(int id, [FromBody] bool status)
        {
            Heater? heater = _repository.Update(id, status);

            if (heater == null)
            {
                return NotFound();
            }

            return Ok(heater);
        }

        [HttpPut("{id}/room")]
        public ActionResult<Heater> AssignRoom(int id, [FromBody] int? roomId)
        {
            try
            {
                Heater? heater = _repository.AssignRoom(id, roomId);

                if (heater == null)
                {
                    return NotFound();
                }

                return Ok(heater);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
} 