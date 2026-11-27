using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{

    public abstract class Person
    {
        public static Random rnd = new Random();
        public int Hours { get; set; }
        public string Name { get; set; }
        public double Money { get; set; }
        public double Salary = 0;
        protected int salaryPerHour = 30;
        protected int defaultNumbersHour = 160;
        public abstract double CalculateSalary(int hour);
        static string[] names = { "Mykola", "Dima", "Misha", "Slavik", "Georgiy", "Oleg", "Maks", "Makar", "Bob", "John" };
        public Person()
        {
            Name = names[rnd.Next(names.Length)];
        }
    }

    public class Professor : Person
    {
        public override double CalculateSalary(int hour)
        {
            double CoffProfessor = 3;
            double overTimeProfessor = 5;
            int a = Math.Min(hour, defaultNumbersHour);
            int b = Math.Max(0, hour - defaultNumbersHour);
            Salary = (salaryPerHour * CoffProfessor * a) + (overTimeProfessor * b * salaryPerHour);
            Salary += 2000;
            return Salary;
        }
    }
    public class Student : Person
    {
        static Random random = new Random();
        public override double CalculateSalary(int hour)
        {

            double CoffStudent = 0.5;
            double overTimeStudent = 1;
            int a = Math.Min(hour, defaultNumbersHour);
            int b = Math.Max(0, hour - defaultNumbersHour);
            Salary = (salaryPerHour * CoffStudent * a) + (overTimeStudent * b * salaryPerHour);
            Salary += random.Next(-700, 701);
            return Salary;
        }
    }
    public class Staff : Person
    {

        public override double CalculateSalary(int hour)
        {
            double overTimeSraff = 2;
            double CoffStaff = 1.2;
            int a = Math.Min(hour, defaultNumbersHour);
            int b = Math.Max(0, hour - defaultNumbersHour);
            Salary = (salaryPerHour * CoffStaff * a) + (overTimeSraff * b * salaryPerHour);
            return Salary;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int workDay = 22;
            Person[] people = new Person[16];
            for (int i = 0; i < 3; i++)
            {
                people[i] = new Professor();
            }
            for (int i = 3; i < 13; i++)
            {
                people[i] = new Student();
            }
            for (int i = 13; i < 16; i++)
            {
                people[i] = new Staff();
            }
            for (int month = 0; month < 12; month++)
            {
                for (int day = 0; day < workDay; day++)
                {
                    for(int i = 0; i < people.Length; i++)
                    {
                        people[i].Hours += 8 + Person.rnd.Next(-1, 4);
                    }
                }
                for (int i = 0; i < people.Length; i++)
                {
                    people[i].Money += people[i].CalculateSalary(people[i].Hours);
                    people[i].Hours = 0;
                }
            }


            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine(people[i].GetType().Name);
                Console.WriteLine(people[i].Money);

            }
            
        }
    }
}
