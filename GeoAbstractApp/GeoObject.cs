public abstract class GeoObject
{
    public double X { get; set; }
    public double Y { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    
    public virtual string GetInfo()
    {
        return $"Назва: {Name}\nКоординати: ({X}, {Y})\nОпис: {Description}";
    }
}