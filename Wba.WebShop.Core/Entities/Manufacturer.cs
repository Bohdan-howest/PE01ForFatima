using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wba.WebShop.Core.Entities
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; }   
        public string Country { get; set; } 
        public List<Cake> Cakes { get; set; } = new();
        public List<IceCream> IceCreams { get; set; } = new();
    }
}