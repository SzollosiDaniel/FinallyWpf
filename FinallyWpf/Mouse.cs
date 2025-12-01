using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_17
{
    internal class Mouse : IAnimal, IProduct
    {
        public string type { get ; set ; }
        public int Age { get ; set ; }
        public string Species { get ; set ; }
        public int price { get ; set ; }
        public bool sold { get ; set ; }
        public string Gender { get ; set ; }
        public int EnclosureID { get; set ; }

        public Mouse(string sor)
        {
            string[] temp = sor.Split(',');
            type = temp[0];
            Age = int.Parse(temp[1]);
            Species = temp[2];
            price = int.Parse(temp[3]);
            sold = Convert.ToBoolean(temp[4]);
            Gender = temp[5];
        }
    }
}
