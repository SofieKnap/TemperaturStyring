using Microsoft.EntityFrameworkCore;

namespace TemperaturStyring.Models

{
    public class RoomRepositoryDatabaseEF
    {
        private readonly ThermometerDbContext _context;

        public RoomRepositoryDatabaseEF(ThermometerDbContext context)
        {
            _context = context;
        }
        public List<Room> GetAll()
        {
            return _context.Rooms
                .Include(r => r.Heater)
                .Include(r => r.Window)
                .Include(r => r.Thermometer)
                .ToList();
        }
        public Room? GetById(int id)
        {
            return _context.Rooms
                .Include(r => r.Heater)
                .Include(r => r.Window)
                .Include(r => r.Thermometer)
                .FirstOrDefault(r => r.RoomId == id);
        }
        public Room Add(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
            return room;
        }
        public Room? Update(int id, string name)
        {
            Room? room = GetById(id);

            if (room == null)
            {
                return null;
            }

            room.Name = name;
            _context.SaveChanges();

            return room;
        }
        public Room? Delete(int id)
        {
            Room? room = GetById(id);

            if (room == null)
            {
                return null;
            }

            if (room.Heater != null ||
                room.Window != null ||
                room.Thermometer != null)
            {
                throw new InvalidOperationException(
                    "Cannot delete a room with connected devices.");
            }

            _context.Rooms.Remove(room);
            _context.SaveChanges();

            return room;
        }

    }
}