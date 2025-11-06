using System;

namespace AnimalApp
{
    public class Animal
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Animal(string name)
        {
            Name = name;
        }
        public void Speak()
        {
            Console.WriteLine($"{name} издаёт звук");
        }
    }
    public class Cat : Animal
    {
        private int lives;
        public int Lives
        {
            get { return lives; }
            set
            {
                if (value < 1 || value > 9)
                    throw new ArgumentException("Жизни должны быть от 1 до 9");
                lives = value;
            }
        }
        public Cat(string name, int lives) : base(name)
        {
            Lives = lives;
        }

        public Cat(string name) : this(name, 9)
        {
        }
        public void Meow()
        {
            if (lives > 1)
            {
                lives--;
            }
            Console.WriteLine($"{Name} мяукнул осталось жизней: {lives}.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Cat cat1 = new Cat("Мурзик", 9);
            Cat cat2 = new Cat("Барсик");

            cat1.Speak();
            cat1.Meow();

            cat2.Speak();
            cat2.Meow();

            cat1.Speak();
            cat1.Meow();

        }
    }
}
