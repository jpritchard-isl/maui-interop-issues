using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering;
using DemoIssueApp.Interfaces.FeatureRendering.JobProperties;
using Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using Java.Util;


namespace DemoIssueApp.Platforms.Android.FeatureRendering
{
    public class JobRendering : IJobRendering
    {
        private IMapRendererKotlin theMapView;

        public JobRendering(IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        public bool AddJobs(List<JobFeature> jobs)
        {
            try
            {
                //var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Features.JobFeature>();
                //foreach (var job in jobs)
                //{
                //    if (job is JobFeature jobFeature)
                //    {
                        //var converted = jobFeature.Conv();
                        //convertedList.Add(converted);
                //    }
                //}
                //string id = null;
                //if (TheMap.includeIdInFeatureUpdates == true)
                //{
                //    id = Guid.NewGuid().ToString();
                //}
                //theMapView.MapStyle.JobLayer.AddJobsFunc(convertedList, id);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool ChangeJobProperty(JobPropertyBase changeRequired)
        {
            var listOfChanges = new List<JobPropertyBase>();
            listOfChanges.Add(changeRequired);
            var numberOfChanges = ChangeJobsProperties(listOfChanges);
            return numberOfChanges > 0;
        }

        public int ChangeJobsProperties(List<JobPropertyBase> changesRequired)
        {
            int changes = 0;
            try
            {
                //var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.JobPropertyBase>();
                //foreach (var changeRequired in changesRequired)
                //{
                //    if (changeRequired is JobReportedProperty reportedProperty)
                //    {
                //        var convertedReportedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.JobReportedProperty()
                //        {
                //            JobInstanceGuid = UUID.FromString(reportedProperty.JobInstanceGuid.ToString()),
                //            Reported = reportedProperty.Reported,
                //        };
                //        convertedList.Add(convertedReportedProperty);
                //        changes++;
                //    }
                //    else if (changeRequired is JobStatusProperty jobStatusProperty)
                //    {
                //        var convertedStatusProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.JobStatusProperty()
                //        {
                //            JobInstanceGuid = UUID.FromString(jobStatusProperty.JobInstanceGuid.ToString()),
                //            JobState = jobStatusProperty.jobState.Conv(),
                //        };
                //        convertedList.Add(convertedStatusProperty);
                //        changes++;
                //    }
                //    else if (changeRequired is JobHighlightedProperty jobHighlightedProperty)
                //    {
                //        var convertedHighlightProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.JobHighlightedProperty()
                //        {
                //            JobInstanceGuid = UUID.FromString(jobHighlightedProperty.JobInstanceGuid.ToString()),
                //            Highlighted = jobHighlightedProperty.Highlighted,
                //        };
                //        convertedList.Add(convertedHighlightProperty);
                //        changes++;
                //    }
                //}
                //string id = null;
                //if (TheMap.includeIdInFeatureUpdates == true)
                //{
                //    id = Guid.NewGuid().ToString();
                //}
                //theMapView.MapStyle.JobLayer.ChangeJobProperties(convertedList, id);
                return changes;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool RemoveJobs(List<JobFeature> jobs)
        {
            try
            {
                //string id = null;
                //if (TheMap.includeIdInFeatureUpdates == true)
                //{
                //    id = Guid.NewGuid().ToString();
                //}
                //if (jobs == null)
                //{
                //    theMapView.MapStyle.JobLayer.RemoveJobsFunc(null, id);
                //}
                //else
                //{
                //    var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Features.JobFeature>();
                //    foreach (var job in jobs)
                //    {
                //        convertedList.Add(new Isl.Mapbox.Thinbindings.Android.Features.JobFeature() { UniqueGuid = UUID.FromString(job.UniqueGuid.ToString()) });
                //    }
                //    theMapView.MapStyle.JobLayer.RemoveJobsFunc(convertedList, id);
                //}
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
