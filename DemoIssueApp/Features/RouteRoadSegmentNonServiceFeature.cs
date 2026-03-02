namespace DemoIssueApp.Features;

public class RouteRoadSegmentNonServiceFeature : RoadSegmentFeature
{
    /// <summary>
    /// Numeric order this road segment should be visited in.
    /// </summary>
    public long Sequence { get; set; }

    /// <summary>
    /// The planned direction of travel along the RoadSegment topological direction.  May only be With or Against, must never be Both., obtained from the RouteSegment
    /// </summary>
    //public DirectionOfTravel RouteDirectionOfTravel { get; set; } = DirectionOfTravel.With;

    /// <summary>
    /// The description of the bearing (e.g. NorthWest).
    /// </summary>
    public string BearingDescription { get; set; }

    /// <summary>
    /// This indicates that a report has been raised for this feature.
    /// </summary>
    public bool Reported { get; set; }

    /// <summary>
    /// The ServiceNote obtained from the RouteSegment.
    /// </summary>
    public string ServiceNote { get; set; }

    /// <summary>
    /// The UniqueGuid taken from the RouteSegment. This will be also be used for UniqueGuid.
    /// </summary>
    public Guid RouteGuid { get; set; }

    // Summary:
    //     The manoeuvrer at the end of this route segment if travelled in the planned direction
    //     of service, to move onto the next route segment.
    //public ManoeuvreType ManoeuvreAtEnd { get; set; }

}
