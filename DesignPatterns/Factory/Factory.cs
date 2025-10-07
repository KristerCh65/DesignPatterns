using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Factory
{
    public abstract class Factory
    {
        public abstract ISale GetSale();
    }
   
    public class StoreSaleFactory : Factory
    {
        private decimal _extra;

        public StoreSaleFactory(decimal extra)
        {
            _extra = extra;
        }
        public override ISale GetSale()
        {
            return new StoreSale(_extra);
        }
    }

    //venta en tienda
    public class StoreSale : ISale
    {
        private decimal _extra;

        public StoreSale(decimal extra)
        {
            _extra = extra;
        }

        public void Sell(decimal total)
        {
            Console.WriteLine($"Venta en tienda por {total}");
        }
    }
    //venta online
    public class OnlineSaleFactory : Factory
    {
        private decimal _discount;
        public OnlineSaleFactory(decimal discount)
        {
            _discount = discount;
        }
        public override ISale GetSale()
        {
            return new InternetSale(_discount);
        }
    }

    public class InternetSale : ISale
    {
        private decimal _discount;
        public InternetSale(decimal discount)
        {
            _discount = discount;
        }
        public void Sell(decimal total)
        {
            Console.WriteLine($"Venta por internet por {total - (total * _discount / 100)}");
        }
    }

    public interface ISale
    {
        public void Sell( decimal total);
    }
}
