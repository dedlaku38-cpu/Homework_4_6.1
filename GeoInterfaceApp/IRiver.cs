
public class River : IGeoObject
{
    
    public double X { get; set; }
    public double Y { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    
    public double FlowSpeed { get; set; }
    public double Length { get; set; }

    
    public string GetInfo()
    {
        return $"Назва: {Name}\nКоординати: ({X}, {Y})\nОпис: {Description}" +
               $"\nТип: Річка\nШвидкість течії: {FlowSpeed} см/с\nДовжина: {Length} км";
    }
}