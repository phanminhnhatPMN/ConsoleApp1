using System.Globalization;
using GeometryExample;

var radius = ReadDouble("Radius");
var height = ReadDouble("Height");

var cylinder = new Cylinder(radius, height);
cylinder.Process();

Console.WriteLine();
Console.WriteLine("Cylinder Characteristics");
Console.WriteLine(
    $"Radius: {cylinder.Radius.ToString("0.00", CultureInfo.InvariantCulture)}, Height: {cylinder.Height.ToString("0.00", CultureInfo.InvariantCulture)}");
Console.WriteLine(cylinder.Result());

Console.WriteLine();

Animal[] animals =
[
    new Tiger(100, "tiger"),
    new Lion(200, "lion")
];

foreach (var animal in animals)
{
    animal.Show();
}

return;

static double ReadDouble(string label)
{
    if (label == "Radius")
    {
        Console.WriteLine("Enter the dimentions of the cylinder");
    }

    while (true)
    {
        Console.Write($"{label}: ");
        var input = Console.ReadLine()?.Trim() ?? string.Empty;

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out value))
        {
            return value;
        }

        if (double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            return value;
        }

        Console.WriteLine("Please enter a valid number.");
    }
}
