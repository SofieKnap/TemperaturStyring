namespace TemperaturStyring.Models
{
    public class WindowRepositoryDatabaseEF
    {
        private readonly ThermometerDbContext _context;

        public WindowRepositoryDatabaseEF(ThermometerDbContext context)
        {
            _context = context;
        }
        public List<Window> GetAll()
        {
            return _context.Windows.ToList();
        }
        public Window Add(Window window)
        {
            if (window.RoomId != null)
            {
                if (!_context.Rooms.Any(r => r.RoomId == window.RoomId))
                {
                    throw new ArgumentException("Room does not exist.");
                }

                if (_context.Windows.Any(w => w.RoomId == window.RoomId))
                {
                    throw new InvalidOperationException(
                        "Room already has a window.");
                }
            }

            _context.Windows.Add(window);
            _context.SaveChanges();

            return window;
        }
        public Window? GetById(int id)
        {
            return _context.Windows.Find(id);
        }
        public Window? Update(int id, bool status)
        {
            Window? window = GetById(id);

            if (window == null)
            {
                return null;
            }

            if (status)
            {
                window.OpenWindow();
            }
            else
            {
                window.CloseWindow();
            }

            _context.SaveChanges();

            return window;
        }

        public Window? AssignRoom(int windowId, int? roomId)
        {
            Window? window = GetById(windowId);

            if (window == null)
            {
                return null;
            }

            if (roomId != null)
            {
                if (!_context.Rooms.Any(r => r.RoomId == roomId))
                {
                    throw new ArgumentException("Room does not exist.");
                }

                if (_context.Windows.Any(w =>
                    w.RoomId == roomId && w.WindowId != windowId))
                {
                    throw new InvalidOperationException(
                        "Room already has a window.");
                }
            }

            window.RoomId = roomId;
            _context.SaveChanges();

            return window;
        }

    }
} 