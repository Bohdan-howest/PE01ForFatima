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

        public CakeRepository()
        {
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
                    CakeImage = "napoleon.jpg"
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
                    CakeImage = "honeycake.png"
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
                    CakeImage = "mousse.jpg"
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