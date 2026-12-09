using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domasnoponomera
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Plant rose = new Plant("rose", 20);
            Plant cactus = new Plant("cactus", 12);

            
            rose.Grow(5);
            Console.WriteLine(rose.Name + " = " + rose.HeightCm + " cm");
            Console.WriteLine(cactus.Name + " = " + cactus.HeightCm + " cm");

          
            bool result = cactus.Grow(-2);
            if (result)
            {
                Console.WriteLine("Растението порасна.");
            }
            else
            {
                Console.WriteLine("Невалидна стойност, височината не е променена.");
            }

            Console.WriteLine(cactus.Name + " = " + cactus.HeightCm + " cm");
        }
    }
}
