using DesignPatterns.DependencyInyection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tools.Inyection
{
    public class DrinkWithBeer
    {
        private Beer _beer;
        private decimal _water;
        private decimal _sugar;

        public DrinkWithBeer(decimal water, decimal sugar, Beer beer)
        {
            _beer = beer;
            _water = water;
            _sugar = sugar;
        }

        public string BuildDrink()
        {
            return $"Bebida con {_water} ml de agua, {_sugar} gr de azúcar y cerveza {_beer}";
        }
    }
}
