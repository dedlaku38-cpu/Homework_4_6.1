
public class Mountain : IGeoObject
{
    
    public double X { get; set; }
    public double Y { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    
    public double HighestPoint { get; set; }

    
    public string GetInfo()
    {
        return $"Назва: {Name}\nКоординати: ({X}, {Y})\nОпис: {Description}" +
               $"\nТип: Гора\nНайвища точка: {HighestPoint} м";
    }
}