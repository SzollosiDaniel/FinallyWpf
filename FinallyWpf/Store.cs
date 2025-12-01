using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_17
{
    internal class Store
    {
        private List<IAnimal> animals { get; set; }
        private List<IEnclosure> enclosure {get;set;}
        private int money { get; set; }
        public Store()
        {
            animals = FileManager.ReadAnimal("animals.txt");
            enclosure = FileManager.ReadEnclosure("enclosures.txt");
            money = FileManager.ReadMoney("money.txt");
        }
    }
}
