
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        River river = new River()
        {
            Name = "Дніпро",
            X = 49.0,
            Y = 31.5,
            Description = "Найбільша річка України",
            FlowSpeed = 120,
            Length = 2201
        };

        Mountain mountain = new Mountain()
        {
            Name = "Говерла",
            X = 48.160,
            Y = 24.499,
            Description = "Найвища гора України",
            HighestPoint = 2061
        };

        
        Console.WriteLine(river.GetInfo());
        Console.WriteLine("---------------------");
        Console.WriteLine(mountain.GetInfo());
    }
}