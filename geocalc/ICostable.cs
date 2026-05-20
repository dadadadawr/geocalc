using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geocalc
{
    internal interface ICostable
    {
        double CalculateMaterialCost(double pricePerUnit);
    }
}
