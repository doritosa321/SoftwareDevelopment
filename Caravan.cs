using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace obshtodomashno
{
    class Caravan
    {
        public int Id;
        public string Model;
        public int MinGuests;
        public int MaxGuests;
        public bool IsAvailable;

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            IsAvailable = isAvailable;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Id: " + Id + ", Model: " + Model + ", Guests: " + MinGuests + "-" + MaxGuests + ", Available: " + IsAvailable);
        }

        public bool CanAccommodate(int guests)
        {
            return guests >= MinGuests && guests <= MaxGuests;
        }

        public bool Reserve()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                return true;
            }
            return false;
        }

        public void Release()
        {
            IsAvailable = true;
        }


        public static bool IsValidGuestsRange(int min, int max)
        {
            return min > 0 && max >= min;
        }

        public bool ChangeGuestsRange(int newMin, int newMax)
        {
            if (!IsValidGuestsRange(newMin, newMax))
            {
                return false;
            }
            MinGuests = newMin;
            MaxGuests = newMax;
            return true;
        }
    }
}
