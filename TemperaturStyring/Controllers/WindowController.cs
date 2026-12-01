using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Models;

namespace TemperaturStyring.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WindowController : ControllerBase
    {
        private readonly WindowRepositoryDatabaseEF _repository;

        public WindowController(WindowRepositoryDatabaseEF repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<Window> Get()
        {
            Window? window = _repository.GetAll().FirstOrDefault();

            if (window == null)
            {
                return NotFound();
            }

            return Ok(window);
        }

        [HttpPost]
        public ActionResult<Window> Add(Window window)
        {
            try
            {
                Window newWindow = _repository.Add(window);

                return Created("/api/window", newWindow);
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
        public ActionResult<Window> Update([FromBody] bool status)
        {
            Window? window = _repository.GetAll().FirstOrDefault();

            if (window == null)
            {
                return NotFound();
            }

            return Ok(_repository.Update(window.WindowId, status));
        }

        [HttpPut("{id}/room")]
        public ActionResult<Window> AssignRoom(int id, [FromBody] int? roomId)
        {
            try
            {
                Window? window = _repository.AssignRoom(id, roomId);

                if (window == null)
                {
                    return NotFound();
                }

                return Ok(window);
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