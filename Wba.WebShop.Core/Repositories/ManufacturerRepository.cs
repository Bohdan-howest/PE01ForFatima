using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wba.WebShop.Core.Entities;

namespace Wba.WebShop.Core.Repositories
{
    public class ManufacturerRepository
    {
        public IEnumerable<Manufacturer> Manufacturers { get; set; }

        public ManufacturerRepository()
        {
            Manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Id = 1, Name = "Roshen", Country = "Ukraine" },
                new Manufacturer { Id = 2, Name = "Ferrero", Country = "Italy" },
                new Manufacturer { Id = 3, Name = "Raffaello", Country = "Italy" }
            };
        }
    }
}