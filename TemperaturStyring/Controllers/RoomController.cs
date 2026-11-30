using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Models;

namespace TemperaturStyring.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly RoomRepositoryDatabaseEF _repository;

        public RoomController(RoomRepositoryDatabaseEF repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<List<Room>> Get()
        {
            return Ok(_repository.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Room> GetById(int id)
        {
            Room? room = _repository.GetById(id);

            if (room == null)
            {
                return NotFound();
            }

            return Ok(room);
        }

        [HttpPost]
        public ActionResult<Room> Add(Room room)
        {
            if (string.IsNullOrWhiteSpace(room.Name))
            {
                return BadRequest("Room name is required.");
            }

            Room newRoom = _repository.Add(new Room
            {
                Name = room.Name
            });

            return CreatedAtAction(nameof(GetById),
                new { id = newRoom.RoomId }, newRoom);
        }

        [HttpPut("{id}")]
        public ActionResult<Room> Update(int id, Room room)
        {
            if (string.IsNullOrWhiteSpace(room.Name))
            {
                return BadRequest("Room name is required.");
            }

            Room? updatedRoom = _repository.Update(id, room.Name);

            if (updatedRoom == null)
            {
                return NotFound();
            }

            return Ok(updatedRoom);
        }

        [HttpDelete("{id}")]
        public ActionResult<Room> Delete(int id)
        {
            try
            {
                Room? deletedRoom = _repository.Delete(id);

                if (deletedRoom == null)
                {
                    return NotFound();
                }

                return Ok(deletedRoom);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }



    }
}