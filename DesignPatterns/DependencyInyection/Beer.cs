using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.DependencyInyection
{
    public class Beer
    {
        private string _Name { get; set; }
        private string _Brewery { get; set; }

        public string Name { get { return _Name; } }

        public Beer(string name, string brewery)
        {
            _Name = name;
            _Brewery = brewery;
        }
    }
}
