using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P53_CSharp
{
    class City
    {
        string name;
        string country;
        int population;
        int tel_kod;

        string[] rayon = { "Rayon 1", "Rayon 2", "Rayon 3" };

        public void setName(string name)
        {
            this.name = name;
        }

        public void setCountry(string country)
        {
            this.country = country;
        }   

        public void setPopulation(int population)
        {
            this.population = population;
        }

        public void setTelKod(int tel_kod)
        {
            this.tel_kod = tel_kod;
        }

        public string getName()
        {
            return name;
        }
        
        public string getCountry()
        {
            return country;
        }

        public int getPopulation()
        {
            return population;
        }


        private int myVar;

        public int MyProperty
        {
            get { return myVar; }
            set { myVar = value; }
        }



        public int getTelKod()
        {
            return tel_kod;
        }

        public void print()
        {
            Console.WriteLine($"name: {name}, country: {country}, population: {population}, Tel Kod: {tel_kod}");
            Console.WriteLine("rayons:");
            foreach (var r in rayon)
            {
                Console.WriteLine(r);
            }
        }

        public void printRayon(int index)
        {
            if (index >= 0 && index < rayon.Length)
            {
                Console.WriteLine($"rayon: {index}: {rayon[index]}");
            }
            else
            {
                Console.WriteLine("err.");
            }
        }

        public void addRayon(string newRayon)
        {
            Array.Resize(ref rayon, rayon.Length + 1);
            rayon[rayon.Length - 1] = newRayon;
        }
    }
}
