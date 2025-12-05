namespace OOPBasic
{
    internal class Person
    {
        int age;
        public static int retirementAge = 65;
        public Person(int age)
        {
            this.age = age;
        }
        public void CheckAge()
        {
            if (age >= retirementAge)
                Console.WriteLine("Уже на пенсии");
            else
                Console.WriteLine($"Сколько лет осталось до пенсии: {retirementAge - age}");
        }
        static void Main(string[] args)
        {
            Person bob = new(68);
            bob.CheckAge();
            Person tom = new(37);
            tom.CheckAge();
            Console.WriteLine(Person.retirementAge);
            Person.retirementAge = 67;
        }
    }
}
