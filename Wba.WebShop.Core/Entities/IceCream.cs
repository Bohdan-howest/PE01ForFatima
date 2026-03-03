using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wba.WebShop.Core.Entities
{
    public class IceCream
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Flavor { get; set; }
        public int Calories { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string IceCreamImage { get; set; }
        public IEnumerable<Manufacturer> Manufacturers { get; set; }
    }
}