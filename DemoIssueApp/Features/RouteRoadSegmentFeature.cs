namespace DemoIssueApp.Features;

/// <summary>
/// This class represents a LineMapFeature for the combinaton of a routeSegment and a roadSegment.
/// </summary>
public class RouteRoadSegmentFeature : RouteRoadSegmentNonServiceFeature
{
    /// <summary>
    /// This indicates the serviced status for this feature.
    /// </summary>
    public bool Serviced { get; set; }

    /// <summary>
    /// The number of passes that have been completed on the Road Segment this route segment over.
    /// </summary>
    public int PassesCompleted;

    /// <summary>
    /// Total number of passes expected on the Road Segment this route segment over.
    /// </summary>
    public int PassesTotal;

    /// <summary>
    /// The direction of travel along the RoadSegment topological direction in which the segment is allowed to be serviced., obtained from the RouteSegment
    /// </summary>
    //public DirectionsOfService DirectionOfService { get; set; }

}
