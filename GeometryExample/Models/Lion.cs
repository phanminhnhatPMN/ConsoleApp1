namespace GeometryExample;

public class Lion : Animal
{
    public Lion(int weight, string name)
    {
        SetMe(weight, name);
    }

    public override void Show()
    {
        Console.WriteLine($"Name: {Name}, Weight {Weight}");
    }
}
