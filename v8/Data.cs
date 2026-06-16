public class Data
{
    public Subject Sub { get; set; }
    public double Grd { get; set; }
    public bool Pass { get; set; }

    public override string ToString() => $"{Sub,-8} | {Grd,-8} | {Pass,-5}";
}