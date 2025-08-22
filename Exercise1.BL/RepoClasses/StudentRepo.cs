using Exercise1.BL.EntityClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1.BL.RepoClasses
{
    public class StudentRepo : PersonRepo
    {
        public static List<Person> allStudents = new List<Person>() { };
        public static List<Person> allSuspendedStudents = new List<Person>() { };

        //grab methods
        public List<Person> GetAllStudents() => allStudents;
        public List<Person> GetAllSuspendedStudents() => allSuspendedStudents;

        //Manipulate
        public void MakeStudent(string personName)
        {
            var value = searchPersonName(personName);
            if (value != null || value.PersonId != -1)
            {
                allStudents.Add(value);
            }
        }

        public Person searchPersonName(string personName)
        {
            string Name = GetValidPersonName(personName);

            //Method
            var result = allPersons.FirstOrDefault(c => c.Name == Name);
            if (result == null)
            {
                return InvalidPerson;
            }
            else
            {
                return result;
            }
        }

        public string GetValidPersonName(string contactName)
        {
            while (true)
            {
                if (string.IsNullOrWhiteSpace(contactName))
                {
                    Console.Write("Invalid Input! Please provide a valid name: ");
                    contactName = Console.ReadLine();
                }
                else
                {
                    break;
                }
            }
            return contactName;
        }

        public void SuspendStudent(string studentName)
        {
            var value = allStudents.FirstOrDefault(x => x.Name == studentName);
            if (value != null)
            {
                value.SuspensionCount++;
                allSuspendedStudents.Add(value);
                allStudents.Remove(value);
            }
        }

        public void UnSuspendStudent(string studentName)
        {
            var value = allSuspendedStudents.FirstOrDefault(x => x.Name == studentName);
            if (value != null)
            {
                allStudents.Add(value);
                allSuspendedStudents.Remove(value);
            }
        }
    }
}
