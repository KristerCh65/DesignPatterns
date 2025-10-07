
using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Repository
{
    public interface IBeerRepository
    {
        IEnumerable<BeerBrevage> GetAllBeers();
        BeerBrevage GetBeerById(int id);
        void AddBeer(BeerBrevage beer);
        void UpdateBeer(BeerBrevage beer);
        void DeleteBeer(int id);

        void Save();
    }
}
