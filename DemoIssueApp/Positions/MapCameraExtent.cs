namespace  DemoIssueApp.Positions;

public class MapCameraExtent
{
    public double Longitude { get; set; }

    public double Latitude { get; set; }

    public MoveCameraTypeEnum? MoveType { get; set; }

    public long? MovementDuration { get; set; }
}
