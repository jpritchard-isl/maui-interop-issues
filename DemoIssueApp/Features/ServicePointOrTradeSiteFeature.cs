namespace DemoIssueApp.Features;

public class ServicePointOrTradeSiteFeature : PointMapFeature
{
    /// <summary>
    /// This inicates the serviced status for this feature.
    /// </summary>
    public bool Serviced { get; set; }

    /// <summary>
    /// This indicates if a comment is present due to either the RouteServicePoint.ServiceComment or servicePoint.Note having a value.
    /// </summary>
    public bool Comments { get; set; }

    /// <summary>
    /// The ServiceComment obtained from the RouteServicePoint.
    /// </summary>
    public string ServiceComment { get; set; } = string.Empty;

    /// <summary>
    /// The Note obtained from the ServicePoint.
    /// </summary>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// This indicates that a report has been raised for this feature.
    /// </summary>
    public bool Reported { get; set; }

    /// <summary>
    /// This indicates that an action can be performed on this feature due to RouteServicePoint.Action having a value.
    /// </summary>
    public bool HasAction { get; set; }

    /// <summary>
    /// This indicates that the action has been performed for this feature.
    /// </summary>
    public bool Actioned { get; set; }

    /// <summary>
    /// The Action obtained from the RouteServicePoint.
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Where the service point is being used for trade and the site has a stop against it (usually for non-payment).
    /// </summary>
    public bool IsStopped { get; set; }

    /// <summary>
    /// A shortened form of the address (will initially just contain the Guid)
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// The name or number of the property.
    /// </summary>
    public string NameOrNumber { get; set; } = string.Empty;

    /// <summary>
    /// The sub building unit e.g. flat or apartment
    /// </summary>
    public string Flat { get; set; } = string.Empty;

    /// <summary>
    /// The (Guid of the) RouteSegment that this service point is on.
    /// </summary>
    public Guid? RouteSegmentId { get; set; }
}
