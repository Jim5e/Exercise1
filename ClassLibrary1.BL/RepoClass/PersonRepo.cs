using Exercise1.BL.EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1.BL.RepoClass
{
    public class PersonRepo
    {
        public static List<Person> allContacts = new List<Person>()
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


    }
}
