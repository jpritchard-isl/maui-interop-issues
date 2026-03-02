using DemoIssueApp.Interfaces;
using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;

namespace DemoIssueApp.Platforms.Android
{
    public class LocationMarker : ILocationMarker
    {
        private Maprendererkotlin.IMapRendererKotlin theMapView;

        public LocationMarker(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        public void SetLocationMarkerType(LocationMarkerType locationMarkerType)
        {
            throw new NotImplementedException();
        }

        public void SetOrChangeLocationMarkerPosition(double longitude, double latitude, string newText = "", double newBearing = 0, double newSpeed = 0)
        {
            try
            {
                theMapView.LocationMarker.SetOrChangeLocationMarkerPosition(new Isl.Mapbox.Thinbindings.Android.Positions.GeographicPosition(longitude, latitude), newText, newBearing, newSpeed);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ShowLocationMarker(bool show, bool includeText = false)
        {
            try
            {
                theMapView.LocationMarker.ShowLocationMarker(show, includeText);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ShowLocationMarkerCrumbTrail(bool show, int numberOfCrumbs = 10, bool includeText = false)
        {
            try
            {
                theMapView.LocationMarker.ShowLocationMarkerCrumbTrail(show, numberOfCrumbs, includeText);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
