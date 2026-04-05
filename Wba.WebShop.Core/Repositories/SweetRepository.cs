using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wba.WebShop.Core.Entities;

namespace Wba.WebShop.Core.Repositories
{
    public class SweetRepository
    {
        public IEnumerable<Sweet> Sweets { get; set; }

        private readonly ManufacturerRepository _manufacturerRepository;

        public SweetRepository()
        {
            _manufacturerRepository = new ManufacturerRepository();

            Sweets = new List<Sweet>
            {
                new Sweet
                { 
                    Id = 1, 
                    Name = "Ferrero Rocher", 
                    Flavor = "Milk chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "ferreroRocher.jpg",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 2)
                },
                new Sweet
                { 
                    Id = 2, 
                    Name = "Raffaello", 
                    Flavor = "White chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "raffaello.jpg",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 3)
                },
                new Sweet
                { 
                    Id = 3, 
                    Name = "Roshen", 
                    Flavor = "Fine chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "roshen.jpg",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 1)
                }
            };
        }

        //gets a sweet by id
        public Sweet GetSweetById(int sweetId)
        {
            return Sweets.FirstOrDefault(s => s.Id == sweetId);
        }
    }
}