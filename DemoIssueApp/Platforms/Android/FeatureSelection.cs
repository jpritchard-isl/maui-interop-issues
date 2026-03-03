using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using DemoIssueApp.Positions;
using DemoIssueApp.Features;
using DemoIssueApp.Interfaces;

namespace DemoIssueApp.Platforms.Android
{
    public class FeatureSelection : Java.Lang.Object, IFeatureSelection, Maprendererkotlin.IFeatureSelectionCallback
    {
        private IMapRendererKotlin theMapView;

        public event EventHandler<MapPosition> OnClickDetected;
        public event EventHandler<MapPosition> OnLongClickDetected;
        public event EventHandler<RoadPosition> OnRoadPosition;
        public event EventHandler<List<MapFeature>> OnFeaturesTapped;
        public event EventHandler<featuresSelected> OnFeaturesSelected;

        public FeatureSelection(IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
            theMapView.RegisterForFeatureSelectionCallback(this);
        }

        public bool autoDetectRoadPosition
        {
            get => theMapView.FeatureSelection.AutoDetectRoadPosition;
            set => theMapView.FeatureSelection.AutoDetectRoadPosition = value;
        }

        public int autoRoadPositionDetectRate
        {
            get => theMapView.FeatureSelection.AutoRoadPositionDetectRate;
            set => theMapView.FeatureSelection.AutoRoadPositionDetectRate = value;
        }
        public bool featureSelectionAllowed
        {
            get => theMapView.FeatureSelection.FeatureSelectionAllowed;
            set => theMapView.FeatureSelection.FeatureSelectionAllowed = value;
        }

        public double servicePointSelectionThreshold
        {
            get => theMapView.FeatureSelection.ServicePointSelectionThreshold;
            set => theMapView.FeatureSelection.ServicePointSelectionThreshold = value;
        }

        public List<MapFeature> tappedMapFeatures
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public MapFeature selectedMapFeature
        {
            get
            {
                throw new NotImplementedException();
            }
        }


        public List<MapFeature> selectedMapFeatures
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public bool MultipleSelectionAllowed
        {
            get => theMapView.FeatureSelection.MultipleSelectionAllowed;
            set => theMapView.FeatureSelection.MultipleSelectionAllowed = value;
        }


        public void ClearSelectedMapFeatures()
        {
            theMapView.FeatureSelection.ClearSelectedMapFeatures();
        }

        public RoadPosition GetRoadPosition(double longitude, double latitude, bool wait = false)
        {
            throw new NotImplementedException();
            //var roadPosition = theMapView.FeatureSelection.GetRoadPosition(new Isl.Mapbox.Thinbindings.Android.Positions.GeographicPosition(longitude, latitude), wait).Conv();
            //return roadPosition;
        }

        public void MapClickDetected(Isl.Mapbox.Thinbindings.Android.Positions.MapPosition clickDetected)
        {
            throw new NotImplementedException();
        }

        public void MapLongClickDetected(Isl.Mapbox.Thinbindings.Android.Positions.MapPosition longClickDetected)
        {
            throw new NotImplementedException();
        }

        public void RoadPositionDetected(Isl.Mapbox.Thinbindings.Android.Positions.RoadPosition roadPosition)
        {
            throw new NotImplementedException();
        }

        public void ToggleSelectedMapFeature(MapFeature mapFeature)
        {
            throw new NotImplementedException();
        }

        public void FeaturesSelected(Isl.Mapbox.Thinbindings.Android.Features.MapFeature selectedMapFeature, IList<Isl.Mapbox.Thinbindings.Android.Features.MapFeature> selectedMapFeatures)
        {
            throw new NotImplementedException();
        }

        public void FeaturesTapped(IList<Isl.Mapbox.Thinbindings.Android.Features.MapFeature> tappedMapFeatures)
        {
            throw new NotImplementedException();
        }
    }
}
