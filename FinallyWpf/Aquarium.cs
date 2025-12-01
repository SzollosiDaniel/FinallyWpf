using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_17
{
    internal class Aquarium : IEnclosure
    {
        public string animalType { get; set; }
        public bool NeedsCleaning { get; set; }
        public int Capacity { get; set; }
        public int ID { get ; set ; }
        public string type { get ; set ; }
        List<string> IEnclosure.animalType { get ; set ; }

        public Aquarium(string sor)
        {
            string[] temp = sor.Split(',');
            animalType = temp[0];
            NeedsCleaning = Convert.ToBoolean(temp[1]);
            Capacity = int.Parse(temp[2]);
            ID = int.Parse(temp[3]);
            type = temp[4];
        }
    }
}
