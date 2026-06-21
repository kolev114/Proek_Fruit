using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proek_Fruit.Models;

namespace Proek_Fruit.Controler
{
    public class FruitTypeController
    {
        private FruitContext context;

        public FruitTypeController()
        {
            context = new FruitContext();
        }

        public List<FruitType> GetAll()
        {
            return context.FruitTypes.ToList();
        }
    }
}
