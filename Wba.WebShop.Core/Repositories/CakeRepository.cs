using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wba.WebShop.Core.Entities;

namespace Wba.WebShop.Core.Repositories
{
    public class CakeRepository
    {
        public IEnumerable<Cake> Cakes { get; set; }

        private readonly ManufacturerRepository _manufacturerRepository;

        public CakeRepository()
        {
            _manufacturerRepository = new ManufacturerRepository();

            Cakes = new List<Cake>
            {
                new Cake
                {
                    Id = 1,
                    Name = "Napoleon",
                    Flavor = "Vanilla cream",
                    Calories = 670,
                    Weight = 150,
                    Price = 5m,
                    IsAvailable = true,
                    CakeImage = "napoleon.jpg",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 1)
                },
                new Cake
                {
                    Id = 2,
                    Name = "Honey cake",
                    Flavor = "Honey",
                    Calories = 650,
                    Weight = 150,
                    Price = 5m,
                    IsAvailable = true,
                    CakeImage = "honeycake.png",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 1)
                },
                new Cake
                {
                    Id = 3,
                    Name = "Mousse",
                    Flavor = "Raspberry",
                    Calories = 300,
                    Weight = 100,
                    Price = 7m,
                    IsAvailable = true,
                    CakeImage = "mousse.jpg",
                    Manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == 2)
                },
            };
        }

        //gets a cake by id
        public Cake GetCakeById(int cakeId)
        {
            return Cakes.FirstOrDefault(c => c.Id == cakeId);
        }
    }
}