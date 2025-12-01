using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_17
{
    internal interface IEnclosure
    {
        
        public List <string> animalType { get; set; }
        public bool NeedsCleaning { get; set; }
        public int Capacity { get; set; }
        public int ID { get; set; }
        public string type { get; set; }
    }
}
