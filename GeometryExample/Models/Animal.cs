namespace GeometryExample;

public class Animal
{
    public int Weight { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public void SetMe(int weight, string name)
    {
        Weight = weight;
        Name = name;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Name: {Name}, Weight {Weight}");
    }
}
