using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace obshtodomashno
{
  
    class Program
    {
        static Caravan FindById(List<Caravan> caravans, int id)
        {
            foreach (Caravan c in caravans)
            {
                if (c.Id == id)
                {
                    return c;
                }
            }
            return null;
        }

        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            List<Caravan> result = new List<Caravan>();
            foreach (Caravan c in caravans)
            {
                if (c.IsAvailable)
                {
                    result.Add(c);
                }
            }
            return result;
        }


        static List<Caravan> SearchByModel(List<Caravan> caravans, string searchedText)
        {
            List<Caravan> result = new List<Caravan>();
            if (string.IsNullOrWhiteSpace(searchedText))
            {
                return result;
            }
            foreach (Caravan c in caravans)
            {
                if (c.Model.ToLower().Contains(searchedText.ToLower()))
                {
                    result.Add(c);
                }
            }
            return result;
        }

        static void Main()
        {

            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);

            caravan1.PrintInfo();
            caravan2.PrintInfo();

            Console.WriteLine(caravan1.CanAccommodate(2));
            Console.WriteLine(caravan1.CanAccommodate(5));
            Console.WriteLine(caravan1.CanAccommodate(1));
            Console.WriteLine(caravan2.CanAccommodate(3));

            bool r1 = caravan1.Reserve();
            Console.WriteLine("Reserve 1: " + r1);
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            bool r2 = caravan1.Reserve();
            Console.WriteLine("Reserve 2: " + r2);
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            caravan1.Release();
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            Caravan caravan3 = new Caravan(3, "Family Plus", 3, 6, true);
            List<Caravan> caravans = new List<Caravan>();
            caravans.Add(caravan1);
            caravans.Add(caravan2);
            caravans.Add(caravan3);

            Console.WriteLine("Всички каравани:");
            foreach (Caravan c in caravans)
            {
                c.PrintInfo();
            }

            Console.Write("Въведи Id: ");
            string idText = Console.ReadLine();
            int id;

            if (!int.TryParse(idText, out id))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan found = FindById(caravans, id);
                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    found.PrintInfo();

                    Console.Write("Въведи брой гости: ");
                    string guestsText = Console.ReadLine();
                    int guests;

                    if (!int.TryParse(guestsText, out guests))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положителен");
                    }
                    else
                    {
                        bool fits = found.CanAccommodate(guests);
                        if (fits)
                        {
                            Console.WriteLine("Караваната е подходяща.");
                            bool reserved = found.Reserve();
                            Console.WriteLine("Reserve: " + reserved);
                            found.PrintInfo();
                        }
                        else
                        {
                            Console.WriteLine("Караваната не е подходяща.");
                        }
                    }
                }
            }

            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);
            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани");
            }
            else
            {
                Console.WriteLine("Свободни каравани:");
                foreach (Caravan c in availableCaravans)
                {
                    c.PrintInfo();
                }
            }

            bool changed = caravan1.ChangeGuestsRange(3, 6);
            Console.WriteLine("ChangeGuestsRange: " + changed);
            caravan1.PrintInfo();

            List<Caravan> searchResult = SearchByModel(caravans, "Family");
            if (searchResult.Count == 0)
            {
                Console.WriteLine("Няма намерени каравани");
            }
            else
            {
                foreach (Caravan c in searchResult)
                {
                    c.PrintInfo();
                }
            }
        }
    }
}
