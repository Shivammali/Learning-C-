using System;

abstract class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eating");
    }

    public abstract void MakeSound();
    public abstract void MakeDance();
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
    public override void MakeDance()
    {
        Console.WriteLine("Im Dancing");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Animal myDog = new Dog();
        myDog.Eat();
        myDog.MakeSound();
    }
}