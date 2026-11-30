namespace Fauna;

public class Dog : Animal, IComparable
{
    public int CompareTo(object? obj)
    {
        if (obj == null)
            return 1;

        if (obj is not Dog secondDog)
            throw new ArgumentException("Expected a Dog.", nameof(obj));

        return Weight.CompareTo(secondDog.Weight);
    }

    public Dog(string name, double weight) : this(name)
    {
        Weight = weight;
    }

    public Dog() : base("dog")
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Dog was created!");
        Console.ResetColor();
    }

    public Dog(string name) : base(name)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Dog with name {name} was created!");
        Console.ResetColor();
    }

    public void Bark()
    {
        Console.WriteLine("Dog is barking");
    }

    protected override void Breath()
    {
        base.Breath();
        Console.WriteLine("Dog is breathing with lungs");
    }
}
