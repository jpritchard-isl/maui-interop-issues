namespace DemoIssueApp.Positions;

public class RoadPosition
{
    public string Classification { get; set; }
    public string Name { get; set; }
    public string Number { get; set; }
    public double CertaintyIndex { get; set; }
    public bool Accurate { get; set; }
    public double Longitude { get; set; }
    public double Latitude { get; set; }
}
