namespace DemoIssueApp.Features;

/// <summary>
/// This class represents a PointMapFeature for a Job instance on the map.
/// </summary>
public class JobFeature : PointMapFeature
{
    /// <summary>
    /// This indicates if the job instance is overdue
    /// </summary>
    public bool Overdue { get; set; }

    /// <summary>
    /// This indicates if the job instance is not overdue
    /// </summary>
    public bool NotOverdue { get; set; }

    /// <summary>
    /// This indicates if the job instance is nearly
    /// </summary>
    public bool Nearlydue { get; set; }

    /// <summary>
    /// This indicates that a report has been raised for this feature.
    /// </summary>
    public bool Reported { get; set; }

    /// <summary>
    /// The Name of the job Instance
    /// </summary>
    public string Name { get; set; }


}
