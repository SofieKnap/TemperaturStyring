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
            if (_repository.GetAll().Count > 0)
            {
                return Conflict("A window already exists.");
            }

            Window newWindow = _repository.Add(window);

            return Created("/api/window", newWindow);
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
    }
}