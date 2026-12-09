using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P53_CSharp
{
    internal class Pracivnik
    {
        public string Name { get; set; }
        public int Rate { get; set; }
        public decimal HourRate { get; set; }
        public decimal Bonus { get; set; }


        public enum Info
        {
            Name,
            Rate,
            HourRate,
            Bonus
        }

        public (int, Info) calcSalary(int fixedRate)
        {
            return (fixedRate, Info.Rate);
        }

        public (decimal, Info) calcSalary(int hoursWorked, decimal hourlyRate)
        {
            if (hoursWorked <= 40)
            {
                return (hoursWorked * hourlyRate, Info.HourRate);
            }
            else
            {
                int overtimeHours = hoursWorked - 40;
                decimal overtimePay = overtimeHours * hourlyRate * 1.5m;
                return (40 * hourlyRate + overtimePay, Info.HourRate);
            }
        }

        public (decimal, Info) calcSalary(decimal baseSalary, decimal Bonus)
        {
            return (baseSalary + Bonus, Info.Bonus);
        }

        public (decimal, Info) calcSalary(int hoursWorked, decimal hourlyRate, decimal Bonus)
        {
            decimal baseSalary = calcSalary(hoursWorked, hourlyRate).Item1;
            return (baseSalary + Bonus, Info.Bonus);
        }

        public string GetInfo(Info info)
        {
            switch (info)
            {
                case Info.Name:
                    return Name;
                    Console.WriteLine(Name);
                case Info.Rate:
                    return Rate.ToString();
                    Console.WriteLine(Rate);
                case Info.HourRate:
                    return HourRate.ToString();
                    Console.WriteLine(HourRate);
                case Info.Bonus:
                    return Bonus.ToString();
                    Console.WriteLine(Bonus);
                default:
                    return "";
            }

            

        }
    }
}
