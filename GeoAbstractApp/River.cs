
public class River : GeoObject
{
    public double FlowSpeed { get; set; } 
    public double Length { get; set; } 

    
    public override string GetInfo()
    {
        
        return base.GetInfo() +
               $"\nТип: Річка\nШвидкість течії: {FlowSpeed} см/с\nДовжина: {Length} км";
    }
}