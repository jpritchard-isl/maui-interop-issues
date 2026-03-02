using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using Java.Util;
using DemoIssueApp.Interfaces.FeatureRendering;
using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering.ServicePointAndTradeSiteProperties;

namespace DemoIssueApp.Platforms.Android.FeatureRendering
{
    public class ServicePointAndTradeSiteRendering : IServicePointAndTradeSiteRendering
    {
        private Maprendererkotlin.IMapRendererKotlin theMapView;

        public ServicePointAndTradeSiteRendering(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        public bool AddServicePointsAndTradeSites(List<ServicePointOrTradeSiteFeature> servicePointsOrTradeSites)
        {
            try
            {
                var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Features.ServicePointAndTradeSiteFeature>();
                foreach (var servicePointsOrTradeSite in servicePointsOrTradeSites)
                {
                    if (servicePointsOrTradeSite is ServicePointOrTradeSiteFeature servicePointOrTradeSiteFeature)
                    {
                        //var converted = servicePointOrTradeSiteFeature.Conv();
                        //convertedList.Add(converted);
                    }
                }
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                theMapView.MapStyle.ServicePointAndTradeSiteLayer.AddServicePointsAndTradeSites(convertedList, id);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int ChangeServicePointsAndTradeSitesProperties(List<ServicePointOrTradeSitePropertyBase> changesRequired)
        {
            int changes = 0;
            try
            {
                var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ServicePointAndTradeSitePropertyBase>();
                foreach (var changeRequired in changesRequired)
                {
                    if (changeRequired is ServicePointServicedProperty servicedProperty)
                    {
                        var convertedServicedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ServicePointServicedProperty()
                        {
                            ServicePointAndTradeSiteGuid = UUID.FromString(servicedProperty.ServicePointGuid.ToString()),
                            Serviced = servicedProperty.Serviced,
                        };
                        convertedList.Add(convertedServicedProperty);
                        changes++;
                    }
                    else if (changeRequired is ServicePointReportedProperty reportedProperty)
                    {
                        var convertedReportedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ServicePointReportedProperty()
                        {
                            ServicePointAndTradeSiteGuid = UUID.FromString(reportedProperty.ServicePointGuid.ToString()),
                            Reported = reportedProperty.Reported,
                        };
                        convertedList.Add(convertedReportedProperty);
                        changes++;
                    }
                    else if (changeRequired is ServicePointActionedProperty actionedProperty)
                    {
                        var convertedSnappedProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ServicePointActionedProperty()
                        {
                            ServicePointAndTradeSiteGuid = UUID.FromString(actionedProperty.ServicePointGuid.ToString()),
                            Actioned = actionedProperty.Actioned,
                        };
                        convertedList.Add(convertedSnappedProperty);
                        changes++;
                    }
                    else if (changeRequired is ServicePointProximityProperty proximityProperty)
                    {
                        var convertedProximityProperty = new Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.Layers.ServicePointProximityProperty()
                        {
                            ServicePointAndTradeSiteGuid = UUID.FromString(proximityProperty.ServicePointGuid.ToString()),
                            InProximity = proximityProperty.InProximity,
                        };
                        convertedList.Add(convertedProximityProperty);
                        changes++;
                    }
                }
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                theMapView.MapStyle.ServicePointAndTradeSiteLayer.ChangeServicePointAndTradeSiteProperties(convertedList, id);
                return changes;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool ChangeServicePointAndTradeSiteProperty(ServicePointOrTradeSitePropertyBase changeRequired)
        {
            var listOfChanges = new List<ServicePointOrTradeSitePropertyBase>();
            listOfChanges.Add(changeRequired);
            var numberOfChanges = ChangeServicePointsAndTradeSitesProperties(listOfChanges);
            return numberOfChanges > 0;
        }

        public bool RemoveServicePointsAndTradeSites(List<ServicePointOrTradeSiteFeature> servicePointsAndTradeSites)
        {
            try
            {
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                if (servicePointsAndTradeSites == null)
                {
                    theMapView.MapStyle.ServicePointAndTradeSiteLayer.RemoveServicePointsAndTradeSites(null, id);
                }
                else
                {
                    var convertedList = new List<Isl.Mapbox.Thinbindings.Android.Features.ServicePointAndTradeSiteFeature>();
                    foreach (var servicePointsAndTradeSite in servicePointsAndTradeSites)
                    {
                        convertedList.Add(new Isl.Mapbox.Thinbindings.Android.Features.ServicePointAndTradeSiteFeature() { UniqueGuid = UUID.FromString(servicePointsAndTradeSite.UniqueGuid.ToString()) });
                    }
                    theMapView.MapStyle.ServicePointAndTradeSiteLayer.RemoveServicePointsAndTradeSites(convertedList, id);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SetServicePointOpacity(double opacity)
        {
            theMapView.MapStyle.ServicePointAndTradeSiteLayer.SetServicePointOpacity(opacity);
        }
    }
}
