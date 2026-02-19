using System;

namespace Inheritance
{

    // base class
    class Animal
    {
        public string name;

        // constructor
        public Animal()
        {
            name = "";

        }
        //parameterized constructor
        public Animal(string name)
        {
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine($"I am an animal, my name is {name}");
        }

    }

    // derived class of Animal 
    class Pig : Animal
    {
        public int age;
        public bool clean;

        public Pig() : base()
        {
            age = 0;
            clean = true;
        }

        public Pig(string name, int age, bool clean) : base(name)
        {
            this.age = age;
            this.clean = clean;
        }
        public void DisplayPigInfo()
        {
            Console.WriteLine($"\nPig Information:\n Pig Name: {name}\n Age: {age}\n Clean: {clean}");
        }
    }

    //Second class derived from animal
    class Bird : Animal
    {
        public string name;
        public int age;
        public string breed;

        public Bird() : base()
        {
            name = "";
            age = 0;
            breed = "";
        }
        public Bird(string name, int age, string breed) : base(name)
        {
            this.name = name;
            this.age = age;
            this.breed = breed;
        }
        public void DisplayBirdInfo()
        {
            Console.WriteLine($"\nBird Information:\n Bird name: {name}\n Age: {age}\n Breed: {breed}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // object of base class
            Animal myPet = new Animal();
            myPet.name = "Sparky";
            myPet.display();

            // derived class object using default constructor
            Pig pig1 = new Pig();
            pig1.name = "Inky";
            pig1.age = 3;
            pig1.clean = true;
            pig1.DisplayPigInfo();

            //derived class object using parameterized constructor
            Pig pig2 = new Pig("Spots", 4, false);
            pig2.DisplayPigInfo();

            //second derived class object using default constructor
            Bird bird1 = new Bird();
            bird1.name = "Carrot";
            bird1.age = 3;
            bird1.breed = "Parrot";
            bird1.DisplayBirdInfo();

            //second derived class object using parameterized construcotr
            Bird bird2 = new Bird("Polly", 4, "Partridge");
            bird2.DisplayBirdInfo();
        }

    }
}
