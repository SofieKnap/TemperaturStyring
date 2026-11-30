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
    }
} 