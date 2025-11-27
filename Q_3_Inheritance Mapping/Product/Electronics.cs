using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q_3_Inheritance_Mapping.Product
{
    internal class Electronics
    {
        [Key]
        public string Brand { get; set; } = null!;
    }
}
