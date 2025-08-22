using Exercise1.BL.EntityClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1.BL.RepoClasses
{
    public class PersonRepo
    {
        //setup
        public static List<Person> allPersons = new List<Person>()
        {
            new Person(1) {
                Name = "James",
                School = "USC",
                SuspensionCount = 0,
            },
            new Person(2) {
                Name = "Josh",
                School = "USJR",
                SuspensionCount = 0,
            },
            new Person(3) {
                Name = "Jensen",
                School = "UC",
                SuspensionCount = 0,
            }
        };

        public static Person InvalidPerson = new Person(-1)
        {
            Name = "Not Found",
            School = "Not Found",
            SuspensionCount = -1
        };


        //Methods
        public List<Person> GetAllPersons() => allPersons;

    }
}
