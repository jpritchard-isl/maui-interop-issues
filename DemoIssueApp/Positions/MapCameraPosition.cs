namespace DemoIssueApp.Positions;

public class MapCameraPosition
{
    public double Longitude { get; set; }

    public double Latitude { get; set; }

    public double? Bearing { get; set; }

    public double? Tilt { get; set; }

    public double? Zoom { get; set; }

    public MoveCameraTypeEnum? MoveType { get; set; }

    public long? MovementDuration { get; set; }

}

public enum MoveCameraTypeEnum
{
    Move,
    Ease,
    Animate
}
