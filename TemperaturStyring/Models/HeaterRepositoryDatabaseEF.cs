namespace TemperaturStyring.Models
{
    public class HeaterRepositoryDatabaseEF
    {
        private readonly ThermometerDbContext _context;

        public HeaterRepositoryDatabaseEF(ThermometerDbContext context)
        {
            _context = context;
        }
        public List<Heater> GetAll()
        {
            return _context.Heaters.ToList();
        }
        public Heater Add(Heater heater)
        {
            if (heater.RoomId != null)
            {
                if (!_context.Rooms.Any(r => r.RoomId == heater.RoomId))
                {
                    throw new ArgumentException("Room does not exist.");
                }

                if (_context.Heaters.Any(h => h.RoomId == heater.RoomId))
                {
                    throw new InvalidOperationException(
                        "Room already has a heater.");
                }
            }

            _context.Heaters.Add(heater);
            _context.SaveChanges();

            return heater;
        }

        public Heater? GetById(int id)
        {
            return _context.Heaters.Find(id);
        }
        public Heater? Update(int id, bool status)
        {
            Heater? heater = GetById(id);

            if (heater == null)
            {
                return null;
            }

            if (status)
            {
                heater.TurnOnHeater();
            }
            else
            {
                heater.TurnOffHeater();
            }

            _context.SaveChanges();

            return heater;
        }

        public Heater? AssignRoom(int heaterId, int? roomId)
        {
            Heater? heater = GetById(heaterId);

            if (heater == null)
            {
                return null;
            }

            if (roomId != null)
            {
                if (!_context.Rooms.Any(r => r.RoomId == roomId))
                {
                    throw new ArgumentException("Room does not exist.");
                }

                if (_context.Heaters.Any(h =>
                    h.RoomId == roomId && h.HeaterId != heaterId))
                {
                    throw new InvalidOperationException(
                        "Room already has a heater.");
                }
            }

            heater.RoomId = roomId;
            _context.SaveChanges();

            return heater;
        }

    }
}