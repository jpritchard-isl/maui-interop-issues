using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering.JobProperties;
using DemoIssueApp.Interfaces.FeatureRendering.RoadSegmentProperties;

namespace DemoIssueApp.Interfaces.FeatureRendering
{
    public interface IJobRendering
    {
        /// <summary>
        /// Add Jobs to the MapRenderer for rendering on the map.
        /// </summary>
        /// <param name="jobs">The jobs.</param>
        /// <returns>Success</returns>
        bool AddJobs(List<JobFeature> jobs);

        /// <summary>
        ///  Removes Jobs from the map. Note that passing a null list results in all jobs being removed.
        /// </summary>
        /// <param name="jobs">The jobs.</param>
        /// <returns>Success</returns>
        bool RemoveJobs(List<JobFeature> jobs);

        /// <summary>
        /// Changes properties for the jobs listed.
        /// </summary>
        /// <param name="changesRequired">The list of changes required.</param>
        /// <returns>The number of changes made.</returns>
        int ChangeJobsProperties(List<JobPropertyBase> changesRequired);


        /// <summary>
        /// Changes a property for a job.
        /// </summary>
        /// <param name="changeRequired">The change required.</param>
        /// <returns>success</returns>
        bool ChangeJobProperty(JobPropertyBase changeRequired);

    }

    namespace JobProperties
    {
        public class JobHighlightedProperty : JobPropertyBase
        {
            public bool Highlighted;
        }

        /// <summary>
        /// Used to change Reported property of a <see cref="JobFeature"/>, see also <seealso cref="JobPropertyBase"/>.
        /// </summary>
        public class JobReportedProperty : JobPropertyBase
        {
            public bool Reported;
        }

        /// <summary>
        /// Used to change the status of a <see cref="JobFeature"/>, see also <seealso cref="JobPropertyBase"/>.
        /// </summary>
        public class JobStatusProperty : JobPropertyBase
        {
            public int jobState;
        }

        /// <summary>
        /// Abstract base class for passing details of the job that is to have properties changed and the property change required. This is used in conjuncion with <see cref="IJobRendering.ChangeJobsProperties(List{JobPropertyBase})"/>.
        /// </summary>
        public abstract class JobPropertyBase : MapFeaturePropertyBase
        {
            public Guid JobInstanceGuid = Guid.Empty;
        }
    }
}
