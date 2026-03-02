using DemoIssueApp.Features;
using DemoIssueApp.Interfaces;
using DemoIssueApp.Positions;
using static DemoIssueApp.Interfaces.ITheMap;
using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;

namespace DemoIssueApp.Platforms.Android
{
    public class MapCamera : Java.Lang.Object, IMapCamera, Maprendererkotlin.IGestureCallback, Maprendererkotlin.IMapCameraCallback
    {
        private Maprendererkotlin.IMapRendererKotlin theMapView;

        public event EventHandler<GestureType> OnGesture;
        public event EventHandler<MapCameraPosition> OnMapCameraPositionChanged;
        public event EventHandler<ExtentType> OnExtentTypeChanged;


        public MapCamera(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        event EventHandler<ITheMap.GestureType> IMapCamera.OnGesture
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        event EventHandler<MapCameraPosition> IMapCamera.OnMapCameraPositionChanged
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        public double MaxZoom
        {
            get
            {
                return theMapView.MapCamera.MaxZoom;
            }
            set
            {
                theMapView.MapCamera.MaxZoom = value;
            }
        }
        public double DefaultZoom
        {
            get
            {
                return theMapView.MapCamera.DefaultZoom;
            }
            set
            {
                theMapView.MapCamera.DefaultZoom = value;
            }
        }

        public double DefaultExtentPadding
        {
            get
            {
                return theMapView.MapCamera.DefaultExtentPadding;
            }
            set
            {
                theMapView.MapCamera.DefaultExtentPadding = value;
            }
        }

        public bool OrientateToBearing
        {
            get
            {
                return theMapView.MapCamera.OrientateToBearing;
            }
            set
            {
                theMapView.MapCamera.OrientateToBearing = value;
            }
        }

        public bool ShowPathInTargetedExtentMode
        {
            get
            {
                return theMapView.MapCamera.ShowPathInTargetedExtentMode;
            }
            set
            {
                theMapView.MapCamera.ShowPathInTargetedExtentMode = value;
            }
        }

        public bool ShowPathToTargetFeature
        {
            get
            {
                return theMapView.MapCamera.ShowPathToTargetFeature;
            }
            set
            {
                theMapView.MapCamera.ShowPathToTargetFeature = value;
            }
        }


        public bool IncludeJobsInFullExtent
        {
            get
            {
                return theMapView.MapCamera.IncludeJobsInFullExtent;
            }
            set
            {
                theMapView.MapCamera.IncludeJobsInFullExtent = value;
            }
        }

        public bool IncludeNonServiceSegmentsInFullExtent
        {
            get
            {
                return theMapView.MapCamera.IncludeNonServiceSegmentsInFullExtent;
            }
            set
            {
                theMapView.MapCamera.IncludeNonServiceSegmentsInFullExtent = value;
            }
        }


        public bool IncludeServicePointsInFullExtent
        {
            get
            {
                return theMapView.MapCamera.IncludeServicePointsInFullExtent;
            }
            set
            {
                theMapView.MapCamera.IncludeServicePointsInFullExtent = value;
            }
        }

        public void SetTargetedExtentInclusions(List<MapFeature> targetedMapFeatures, MoveCameraTypeEnum? initialMoveType = null)
        {
        }

        public List<MapFeature> GetTargetedExtentInclusions()
        {
            throw new NotImplementedException();
        }

        public void SetMapCameraExtent(MapCameraExtent mapCameraExtent)
        {
        }

        public void SetMapCameraPosition(MapCameraPosition mapCameraPosition)
        {
        }

        public MapCameraPosition GetMapCameraPosition()
        {
            throw new NotImplementedException();
        }

        public void ConfigureMarkerOffsetDueToSpeed(double speedForMaxOffset, double maxOffsetAtMaxSpeed, double filterCoeff)
        {
            theMapView.MapCamera.ConfigureMarkerOffsetDueToSpeed(speedForMaxOffset, maxOffsetAtMaxSpeed, filterCoeff);
        }

        void IMapCamera.SetMapCameraPaddingInPixels(MapPadding mapPadding)
        {
            throw new NotImplementedException();
        }

        public MapPadding GetMapCameraPaddingInPixels()
        {
            var padding = theMapView.MapCamera.MapPaddingInPixels;
            var convertedPadding = new MapPadding() { LeftPadding = padding.LeftPadding, TopPadding = padding.TopPadding, RightPadding = padding.RightPadding, BottomPadding = padding.BottomPadding };

            return convertedPadding;
        }

        public void SetExtentType(ExtentType extentType, MoveCameraTypeEnum? initialMoveType = null)
        {
            Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.MoveCameraTypeEnum convertedMoveType = null;
        }

        public ExtentType GetExtentType()
        {
            throw new NotImplementedException();
        }

        public void GestureFromMapRendererKotlin(bool moveDetected, bool rotateDetected, bool shoveDetected, bool flingDetected, bool scaleDetected)
        {
            OnGesture?.Invoke(this, new GestureType() { Move = moveDetected, Rotate = rotateDetected, Shove = shoveDetected, Fling = flingDetected, Scale = scaleDetected });
        }

        public void MapCameraExtentUpdateFromMapRendererKotlin(Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.ExtentType newExtent)
        {
        }

        public void MapCameraPositionUpdateFromMapRendererKotlin(Isl.Mapbox.Thinbindings.Android.Positions.MapCameraPosition newMapCameraPosition)
        {
        }

        public void EnableDisableGestures(bool enable)
        {
            theMapView.MapCamera.EnableDisableGestures(enable);
        }

        public void EnableDisableClickDetection(bool enable)
        {
            theMapView.FeatureSelection.EnableDisableClickDetection(enable);
        }

        //public void SetMapCameraPosition(MapCameraPosition mapCameraPosition)
        //{
        //    throw new NotImplementedException();
        //}

        MapCameraPosition IMapCamera.GetMapCameraPosition()
        {
            throw new NotImplementedException();
        }

        //public void SetMapCameraExtent(MapCameraExtent mapCameraExtent)
        //{
        //    throw new NotImplementedException();
        //}

        public void SetMapCameraPaddingInPixels(MapPadding mapPadding)
        {
            throw new NotImplementedException();
        }

        MapPadding IMapCamera.GetMapCameraPaddingInPixels()
        {
            throw new NotImplementedException();
        }

        //public void SetExtentType(ExtentType extentType, MoveCameraTypeEnum? initialMoveType = null)
        //{
        //    throw new NotImplementedException();
        //}

        //public void SetTargetedExtentInclusions(List<MapFeature> targetedMapFeatures, MoveCameraTypeEnum? initialMoveType = null)
        //{
        //    throw new NotImplementedException();
        //}

        List<MapFeature> IMapCamera.GetTargetedExtentInclusions()
        {
            throw new NotImplementedException();
        }
    }
}
