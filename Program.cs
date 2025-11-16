using System;

public class Animal
{
    public string Name;
    public int Age;

    public void Speak()
    {
        Console.WriteLine($"The Animal is {Name} and it is {Age} old");
    }
}
public class Dog : Animal
{
    public string Breed;

    public void Speak()
    {
        Console.WriteLine($"{Name} is a {Breed} and {Age} years old.");
    }
}
public class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine("Meow!");
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Dog dog = new Dog();
        dog.Name = "Buddy";
        dog.Age = 3;
        dog.Breed = "Golden Retriever";
        dog.Speak();

        Cat cat = new Cat();
        cat.Name = "Whiskers";
        cat.Age = 2;
        cat.Speak();
        cat.Meow();

    }
}
