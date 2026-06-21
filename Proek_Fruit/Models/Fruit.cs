using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proek_Fruit.Models
{
    public class Fruit
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string Type { get; set; }
        public int FruitTupeId { get; set; }
        public FruitType FruitTypes { get; set; }

    }
}
