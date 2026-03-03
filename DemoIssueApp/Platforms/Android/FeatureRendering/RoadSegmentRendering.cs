using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using ThinRoadSegmentFeature = Isl.Mapbox.Thinbindings.Android.Features.RoadSegmentFeature;
using Java.Util;
using DemoIssueApp.Interfaces.FeatureRendering;
using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering.RoadSegmentProperties;

namespace DemoIssueApp.Platforms.Android.FeatureRendering
{
    public class RoadSegmentRendering : IRoadSegmentRendering
    {
        private Maprendererkotlin.IMapRendererKotlin theMapView;

        public RoadSegmentRendering(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        public bool AddRoadSegments(List<RoadSegmentFeature> roadSegments)
        {
            try
            {
                var convertedList = new List<ThinRoadSegmentFeature>();
                foreach (var segment in roadSegments)
                {
                    if (segment is RouteRoadSegmentFeature routeRoadSegmentFeature)
                    {
                        //var converted = routeRoadSegmentFeature.Conv();
                        //convertedList.Add(converted);
                    }
                    else if (segment is NavigationSegmentFeature navigationSegmentFeature)
                    {
                        //var converted = navigationSegmentFeature.Conv();
                        //convertedList.Add(converted);
                    }
                    else if (segment is RouteRoadSegmentNonServiceFeature routeRoadSegmentNonServiceFeature)
                    {
                        //var converted = routeRoadSegmentNonServiceFeature.Conv();
                        //convertedList.Add(converted);
                    }
                    else
                    {
                        //var converted = segment.Conv();
                        //convertedList.Add(converted);
                    }
                }
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                theMapView.MapStyle.RoadSegmentLayer.AddRoadSegments(convertedList, id);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool RemoveRoadSegments(List<RoadSegmentFeature> roadSegments)
        {
            try
            {
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                if (roadSegments == null)
                {
                    theMapView.MapStyle.RoadSegmentLayer.RemoveRoadSegments(null, id);
                }
                else
                {
                    var convertedList = new List<ThinRoadSegmentFeature>();
                    foreach (var segment in roadSegments)
                    {
                        convertedList.Add(new ThinRoadSegmentFeature() { UniqueGuid = UUID.FromString(segment.UniqueGuid.ToString()) });
                    }
                    theMapView.MapStyle.RoadSegmentLayer.RemoveRoadSegments(convertedList, id);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int ChangeRoadSegmentProperties(List<RoadSegmentPropertyBase> changesRequired)
        {
            int changes = 0;
            try
            {
                var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.RoadSegmentPropertyBase>();
                foreach (var changeRequired in changesRequired)
                {
                    if (changeRequired is RouteRoadSegmentServicedProperty servicedProperty)
                    {
                        var convertedServicedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.RouteRoadSegmentServicedProperty()
                        {
                            RouteOrRoadSegmentGuid = UUID.FromString(servicedProperty.RouteSegmentGuid.ToString()),
                            Serviced = servicedProperty.Serviced,
                            PassesCompleted = servicedProperty.PassesCompleted,
                            PassesTotal = servicedProperty.PassesTotal,
                        };
                        convertedList.Add(convertedServicedProperty);
                        changes++;
                    }
                    else if (changeRequired is A2BNavigationSegmentStageProperty navigationSegmentStageProperty)
                    {
                        //var convertedStageProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.A2BNavigationSegmentStageProperty()
                        //{
                        //    RouteOrRoadSegmentGuid = UUID.FromString(navigationSegmentStageProperty.RouteSegmentGuid.ToString()),
                        //    A2BNavigationSegment = navigationSegmentStageProperty.A2BNavigationSegment.Conv(),
                        //};
                        //convertedList.Add(convertedStageProperty);
                        changes++;
                    }
                    else if (changeRequired is A2BNavigationSegmentCompletedProperty navigationSegmentCompletedProperty)
                    {
                        var convertedCompletedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.A2BNavigationSegmentCompletedProperty()
                        {
                            RouteOrRoadSegmentGuid = UUID.FromString(navigationSegmentCompletedProperty.RouteSegmentGuid.ToString()),
                            Completed = navigationSegmentCompletedProperty.Completed,
                        };
                        convertedList.Add(convertedCompletedProperty);
                        changes++;
                    }
                    else if (changeRequired is RouteRoadSegmentNonServiceReportedProperty reportedProperty)
                    {
                        var convertedReportedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.RouteRoadSegmentNonServiceReportedProperty()
                        {
                            RouteOrRoadSegmentGuid = UUID.FromString(reportedProperty.RouteSegmentGuid.ToString()),
                            Reported = reportedProperty.Reported,
                        };
                        convertedList.Add(convertedReportedProperty);
                        changes++;
                    }
                    else if (changeRequired is RouteRoadSegmentNonServiceSnappedProperty snappedProperty)
                    {
                        var convertedSnappedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.RouteRoadSegmentNonServiceSnappedProperty()
                        {
                            RouteOrRoadSegmentGuid = UUID.FromString(snappedProperty.RouteSegmentGuid.ToString()),
                            Snapped = snappedProperty.Snapped,
                        };
                        convertedList.Add(convertedSnappedProperty);
                        changes++;
                    }
                    else if (changeRequired is ManoeuvreSegmentProperty manoeuvreSegmentProperty)
                    {
                        //var convertedManoeuvreProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ManoeuvreSegmentProperty()
                        //{
                        //    RouteOrRoadSegmentGuid = UUID.FromString(manoeuvreSegmentProperty.RouteSegmentGuid.ToString()),
                        //    ManoeuvreRouteSegment = manoeuvreSegmentProperty.ManoeuvreRouteSegment.Conv(),
                        //};
                        //convertedList.Add(convertedManoeuvreProperty);
                        //changes++;
                    }
                    else if (changeRequired is RoadSegmentHighlightedProperty roadSegmentHighlightedProperty)
                    {
                        var convertedHighlightedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.RoadSegmentHighlightedProperty()
                        {
                            RouteOrRoadSegmentGuid = UUID.FromString(roadSegmentHighlightedProperty.RouteSegmentGuid.ToString()),
                            Highlighted = roadSegmentHighlightedProperty.Highlighted,
                        };
                        convertedList.Add(convertedHighlightedProperty);
                        changes++;
                    }
                }
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                theMapView.MapStyle.RoadSegmentLayer.ChangeRoadSegmentProperties(convertedList, id);
                return changes;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool ChangeRoadSegmentProperty(RoadSegmentPropertyBase changeRequired)
        {
            var listOfChanges = new List<RoadSegmentPropertyBase>();
            listOfChanges.Add(changeRequired);
            var numberOfChanges = ChangeRoadSegmentProperties(listOfChanges);
            return numberOfChanges > 0;
        }

        public void SetSideOfRoad(bool driveOnRight, bool driveOnLeft)
        {
            theMapView.MapStyle.RoadSegmentLayer.SetSideOfRoad(driveOnRight, driveOnLeft);
        }

        public void SetRoadSegmentOpacity(double opacity)
        {
            theMapView.MapStyle.RoadSegmentLayer.SetRoadSegmentOpacity(opacity);
        }

        public void HideArrows(bool hide)
        {
            theMapView.MapStyle.RoadSegmentLayer.HideArrows(hide);
        }
    }
}
