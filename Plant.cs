using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domasnoponomera
{
    class Plant
    {
        public string Name;
        public int HeightCm;

        public Plant(string name, int heightCm)
        {
            Name = name;
            HeightCm = heightCm;
        }

        public bool Grow(int centimeters)
        {
            if (centimeters <= 0)
            {
                return false;
            }

            HeightCm += centimeters;
            return true;
        }
    }
}
