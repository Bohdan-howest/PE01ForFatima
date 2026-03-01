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

        public SweetRepository()
        {
            Sweets = new List<Sweet>
            {
                new Sweet
                { 
                    Id = 1, 
                    Name = "Ferrero Rosher", 
                    Flavor = "Milk chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "ferreroRocher.jpg"
                },
                new Sweet
                { 
                    Id = 2, 
                    Name = "Rafaello", 
                    Flavor = "White chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "rafaello.jpg"
                },
                new Sweet
                { 
                    Id = 3, 
                    Name = "Roshen", 
                    Flavor = "Fine chocolate", 
                    Price = 10m, 
                    IsAvailable = true,
                    SweetImage = "roshen.jpg"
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