using System;

namespace CsharpLight
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Salary Calculator");
            Console.Write("Enter your hourly wage: ");
            int hourWage = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your day worked hours: ");
            int dayHours = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("hourly wage increase:");
            int increase = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the start time: ");
            int startTime = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the end time: ");
            int endTime = Convert.ToInt32(Console.ReadLine());
            int totalSalary = 0;
            int currentWage = hourWage;
            for (int i = startTime; i <= endTime; i++)
            {
                totalSalary += currentWage;
                currentWage += increase;
            }

            Console.WriteLine("Your total salary: " + totalSalary);

        }
    }
}