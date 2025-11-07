
public class Mountain : GeoObject
{
    public double HighestPoint { get; set; } 

    public override string GetInfo()
    {
        return base.GetInfo() +
               $"\nТип: Гора\nНайвища точка: {HighestPoint} м";
    }
}