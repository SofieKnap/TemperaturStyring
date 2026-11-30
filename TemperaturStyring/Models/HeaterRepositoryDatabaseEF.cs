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
    }
}