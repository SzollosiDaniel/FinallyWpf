using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows;

namespace _11_17
{
    internal class FileManager
    {
        public static List<IAnimal> ReadAnimal(string fileName)
        {
            List<IAnimal> zoos = new List<IAnimal>();
            try
            {
                StreamReader read = new StreamReader(fileName);
                while (!read.EndOfStream)
                {
                    string[] line = read.ReadLine().Split(',');
                    if (line[0].ToLower() == "fish")
                    {
                        zoos.Add(new Fish(read.ReadLine()));
                    }
                    if (line[0].ToLower() == "mouse")
                    {
                        zoos.Add(new Mouse(read.ReadLine()));
                    }
                    else { Console.WriteLine(" no species found"); }
                }
                read.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                
            }
            return zoos;
        }
        public static List<IEnclosure> ReadEnclosure(string fileName)
        {
            List<IEnclosure> enclosures = new List<IEnclosure>();
            try
            {
                StreamReader read = new StreamReader(fileName);
                while (!read.EndOfStream)
                {
                    string[] line = read.ReadLine().Split(',');
                    if (line[0].ToLower() == "aquarium")
                    {
                        enclosures.Add(new Aquarium(read.ReadLine()));
                    }
                    if (line[0].ToLower() == "cage")
                    {
                        enclosures.Add(new Cage(read.ReadLine()));
                    }
                    else { Console.WriteLine("igen"); }
                }
                read.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);

            }
            return enclosures;
        }
        public static int ReadMoney(string filename)
        {
            int money = 0;
            try
            {
                StreamReader read = new StreamReader(filename, Encoding.UTF8);
                money = Convert.ToInt32(read.ReadLine());
                read.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            return money;
        }
        public static void updateMoney(int money, string filename)
        {
            try
            {
                StreamWriter writer = new StreamWriter(filename, false, Encoding.UTF8);
                writer.WriteLine(money);
                writer.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public static void updateAnimals(List<IAnimal> animals, string filename)
        {
            try
            {
                StreamWriter writer = new StreamWriter(filename, false, Encoding.UTF8);
                foreach (IAnimal item in animals)
                {
                    writer.WriteLine($"{item.type}, {item.Age}, {item.Gender}, {item.Species}, {item.EnclosureID}");
                }
                writer.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public static void updateEnclosures(List<IEnclosure> enclosures, string filename)
        {
            try
            {
                StreamWriter writer = new StreamWriter(filename, false, Encoding.UTF8);
                foreach (IEnclosure item in enclosures)
                {
                    writer.WriteLine($"{item.animalType}, {item.NeedsCleaning}, {item.Capacity}, {item.ID}, {item.type}");
                }
                writer.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}
