class Program
{
    static void Main()
    {
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        
        IGeoObject river = new River()
        {
            Name = "Буг",
            X = 50.4,
            Y = 26.5,
            Description = "Річка на заході України",
            FlowSpeed = 95,
            Length = 772
        };

        IGeoObject mountain = new Mountain()
        {
            Name = "Піп Іван",
            X = 48.079,
            Y = 24.627,
            Description = "Гора в Карпатах",
            HighestPoint = 2028
        };

        Console.WriteLine(river.GetInfo());
        Console.WriteLine("---------------------");
        Console.WriteLine(mountain.GetInfo());
    }
}