using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tools.Earn
{
    public class ForeignEarrn : IEarn
    {
        private decimal _percentage;
        private decimal _extra;
        public ForeignEarrn(decimal percentage, decimal extra)
        {
            _percentage = percentage;
            _extra = extra;
        }
        public decimal Earn(decimal monto)
        {
            return (monto * _percentage) + _extra;
        }
    }
}
