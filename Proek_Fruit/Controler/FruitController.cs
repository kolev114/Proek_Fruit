using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Proek_Fruit.Models;

namespace Proek_Fruit.Controler
{
    public class FruitController
    {
        private FruitContext context;

        public FruitController()
        {
            context = new FruitContext();
        }

        public List<Fruit> GetAll()
        {
            return context.Fruits
                .Include(f => f.FruitTypes)
                .ToList();
        }

        public void Add(Fruit fruit)
        {
            context.Fruits.Add(fruit);
            context.SaveChanges();
        }

        public void Update(Fruit fruit)
        {
            Fruit dbFruit = context.Fruits.Find(fruit.Id);

            if (dbFruit != null)
            {
                dbFruit.Name = fruit.Name;
                dbFruit.Description = fruit.Description;
                dbFruit.Price = fruit.Price;
                dbFruit.FruitTupeId = fruit.FruitTupeId;

                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            Fruit fruit = context.Fruits.Find(id);

            if (fruit != null)
            {
                context.Fruits.Remove(fruit);
                context.SaveChanges();
            }
        }
    }
}
