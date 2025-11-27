using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q_3_Inheritance_Mapping.PAyment
{
    internal class CashPayment:Payment
    {
        public string Currency { get; set; } = null!;

    }
}
