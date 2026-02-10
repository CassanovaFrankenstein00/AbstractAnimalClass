namespace AbstractAnimalClass
{
    abstract class Animal
    {
        // Property
        public abstract string Name { get; set; }
        // Methods
        public abstract string Describe();
        public string whatAmI()
        {
            return "I am an animal";
        }
        internal class Program
        {
            class Wolf : Animal
            {
                public override string Name { get; set; }
                public int Age { get; set; }
                public string Gender { get; set; }
                public Wolf()
                {
                    Name = string.Empty;
                    Age = 0;
                    Gender = string.Empty;
                }
                public Wolf(string name, int age, string gender)
                {
                    Name = name;
                    Age = age;
                    Gender = gender;
                }
                public override string Describe()
                {
                    return $"I am a {Gender} wolf named {Name} and I am {Age} years old.";
                }
                static void Main(string[] args)
                {
                    Wolf myWolf = new Wolf();
                    myWolf.Name = "Luna";
                    myWolf.Age = 5;
                    myWolf.Gender = "Female";
                    Console.WriteLine(myWolf.whatAmI());
                    Console.WriteLine($"{myWolf.Describe()}\n");
                    Wolf anotherWolf = new Wolf("Shadow", 3, "Male");
                    Console.WriteLine(anotherWolf.whatAmI());
                    Console.WriteLine($"{anotherWolf.Describe()}");

                }
            }
        }
    }
}
