using Exercise1.BL.EntityClasses;
using Exercise1.BL.RepoClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1
{
    public class SampleViewModel
    {
        public void UserStart()
        {
            Console.WriteLine("What operation would you like to do?");
            Console.WriteLine("0. [View] List of PEOPLE.");
            Console.WriteLine("1. [View] List of Active Students.");
            Console.WriteLine("2. [View] List of Suspended Students.");
            Console.WriteLine("3. [Add] Person to List of Active Students.");
            Console.WriteLine("4. [Suspend] a Student.");
            Console.WriteLine("5. [UN-suspend] a Student.");
            Console.WriteLine("To exit the program type \"exit\"");
            UserOptions();
        }

        public void UserOptions()
        {
            var flag = true;

            while (flag)
            {
                Console.Write("Operation: ");
                var personRepo = new PersonRepo();
                var studentRepo = new StudentRepo();
                var students = studentRepo.GetAllStudents();
                var suspended = studentRepo.GetAllSuspendedStudents();

                switch (Console.ReadLine())
                {
                    case "0":
                        var peoples = personRepo.GetAllPersons();
                        Console.WriteLine("\tList of All PEOPLE:");
                        Display(peoples);
                        break;
                    case "1":
                        Console.WriteLine("\tList of All Students:");
                        Display(students);
                        break;
                    case "2":
                        Console.WriteLine("\tList of All Suspended Students:");
                        Display(suspended);
                        break;
                    case "3":
                        Console.Write("Which person would you like to make student? ");
                        var selected = Console.ReadLine();
                        studentRepo.MakeStudent(selected);
                        Console.WriteLine($"Person {selected} is now a student.");
                        Console.WriteLine("\tList of All Students:");
                        Display(students);
                        break;
                    case "4":
                        Console.Write("Which student would you like to SUSPEND? ");
                        var suspendedStudent = Console.ReadLine();
                        studentRepo.SuspendStudent(suspendedStudent);
                        Console.WriteLine($"Student {suspendedStudent} is now suspended.");
                        Console.WriteLine("\tList of All Suspended Students:");
                        Display(suspended);
                        break;
                    case "5":
                        Console.Write("Which student would you like to UN_SUSPEND? ");
                        var removeSuspension = Console.ReadLine();
                        studentRepo.SuspendStudent(removeSuspension);
                        Console.WriteLine($"Student {removeSuspension} is no longer suspended.");
                        Console.WriteLine("\tList of All Suspended Students:");
                        Display(suspended);
                        break;
                    case "exit":
                        Console.WriteLine("Exiting the application.");
                        flag = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        UserStart();
                        break;
                }
            }
        }

        public void Display(List<Person> persons)
        {
            foreach (var person in persons)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine($"Person ID: {person.PersonId}");
                Console.WriteLine($"Name: {person.Name}");
                Console.WriteLine($"School: {person.School}");
                Console.WriteLine($"Suspension Count: {person.SuspensionCount}");
                Console.WriteLine("-------------------------------\n");
            }
        }
    }
}
