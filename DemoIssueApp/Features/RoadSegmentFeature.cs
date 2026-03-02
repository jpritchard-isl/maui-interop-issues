namespace DemoIssueApp.Features;

public class RoadSegmentFeature : LineMapFeature
{
    /// <summary>
    /// The Name obtained from the RoadSegment.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The UniqueGuid taken from the RoadSegment, note that the RoadSegment.UniqueGuid will be used for UniqueGuid of this feature.
    /// </summary>
    public Guid RoadGuid { get; set; }

    /// <summary>
    /// The Note obtained from the RoadSegment.
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// This indicates if a comment is present due to either the RoadSegment.Note or RouteSegment.ServiceNote having a value.
    /// </summary>
    public bool Comments { get; set; }

    /// <summary>
    /// Annotation required on the map. (probably only for debugging purposes?
    /// </summary>
    public string Text { get; set; }
}
