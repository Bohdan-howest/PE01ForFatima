using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wba.WebShop.Core.Entities;

namespace Wba.WebShop.Core.Repositories
{
    public class IceCreamRepository
    {
        private readonly ManufacturerRepository _manufacturerRepository;
        public IEnumerable<IceCream> IceCreams { get; set; }

        public IceCreamRepository()
        {
            _manufacturerRepository = new ManufacturerRepository();

            IceCreams = new List<IceCream>
            {
                new IceCream
                {
                    Id = 1,
                    Name = "Classic Vanilla",
                    Flavor = "Vanilla",
                    Calories = 210,
                    Price = 3.50m,
                    IsAvailable = true,
                    IceCreamImage = "classicvanilla.jpg",
                    Manufacturers = _manufacturerRepository.Manufacturers
                        .Where(m => m.Id == 1 || m.Id == 2)
                },
                new IceCream
                {
                    Id = 2,
                    Name = "Belgian Chocolate",
                    Flavor = "Dark Chocolate",
                    Calories = 250,
                    Price = 4.00m,
                    IsAvailable = true,
                    IceCreamImage = "belgiumChocolate.jpg",

                    Manufacturers = _manufacturerRepository.Manufacturers
                        .Where(m => m.Id == 2 || m.Id == 3)
                },
                new IceCream
                {
                    Id = 3,
                    Name = "Strawberry Dream",
                    Flavor = "Strawberry",
                    Calories = 190,
                    Price = 3.80m,
                    IsAvailable = false,
                    IceCreamImage = "strawberryDream.jpg",

                    Manufacturers = _manufacturerRepository.Manufacturers
                        .Where(m => m.Id == 1)
                },
                new IceCream
                {
                    Id = 4,
                    Name = "Pistachio Deluxe",
                    Flavor = "Pistachio",
                    Calories = 230,
                    Price = 4.50m,
                    IsAvailable = true,
                    IceCreamImage = "deluxe.png",

                    Manufacturers = _manufacturerRepository.Manufacturers
                        .Where(m => m.Id == 3)
                },
                new IceCream
                {
                    Id = 5,
                    Name = "Salted Caramel",
                    Flavor = "Caramel",
                    Calories = 240,
                    Price = 4.20m,
                    IsAvailable = true,
                    IceCreamImage = "caramel.jpg",

                    Manufacturers = _manufacturerRepository.Manufacturers
                        .Where(m => m.Id == 1 || m.Id == 3)
                }
            };
        }
    }
}