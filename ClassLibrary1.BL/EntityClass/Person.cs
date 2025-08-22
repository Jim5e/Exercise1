namespace Exercise1.BL.EntityClass
{
    public class Person
    {
        public int PersonId { get; private set; }
        public string Name { get; set; }
        public string School { get; set; }
        public int SuspensionCount { get; set; }

        public Person(): this (0)
        {
            
        }

        public Person(int personId)
        {
            PersonId = personId;
        }
    }
}
