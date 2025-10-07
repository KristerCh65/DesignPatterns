using DesignPatterns.Models;

namespace DesignPatterns.Repository
{
    public class BeerRepository : IBeerRepository
    {
        private DesignPatterns.Models.DesignPatternsContext _context;

        public BeerRepository(DesignPatterns.Models.DesignPatternsContext context)
        {
            _context = context;
        }
        public void AddBeer(BeerBrevage beer) => _context.BeerBrevages.Add(beer);


        public void DeleteBeer(int id)
        {
            var beer = _context.BeerBrevages.Find(id);

            if (beer != null)
            {
                _context.BeerBrevages.Remove(beer);
            }
        }

        public IEnumerable<BeerBrevage> GetAllBeers() => _context.BeerBrevages.ToList();

        public BeerBrevage GetBeerById(int id)
        {
            var beer = _context.BeerBrevages.Find(id);

            if (beer == null)
            {
                throw new Exception("Beer not found");
            }

            return beer;
        }

        public void Save() => _context.SaveChanges();

        public void UpdateBeer(BeerBrevage beer)
        {
            var existingBeer = _context.BeerBrevages.Find(beer.BeerId);

            if (existingBeer != null)
            {
                _context.BeerBrevages.Update(beer);
            }
        }
    }
}
