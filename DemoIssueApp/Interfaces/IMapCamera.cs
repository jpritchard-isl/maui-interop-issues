using DemoIssueApp.Features;
using DemoIssueApp.Positions;
using static DemoIssueApp.Interfaces.ITheMap;

namespace DemoIssueApp;

public interface IMapCamera
{
    event EventHandler<GestureType> OnGesture;
    event EventHandler<MapCameraPosition> OnMapCameraPositionChanged;
    event EventHandler<ExtentType> OnExtentTypeChanged;

    double MaxZoom { get; set; }

    double DefaultZoom { get; set; }

    double DefaultExtentPadding { get; set; }

    bool OrientateToBearing { set; }

    void SetMapCameraPosition(MapCameraPosition mapCameraPosition);

    MapCameraPosition GetMapCameraPosition();

    void SetMapCameraExtent(MapCameraExtent mapCameraExtent);

    void SetMapCameraPaddingInPixels(MapPadding mapPadding);

    MapPadding GetMapCameraPaddingInPixels();

    void SetExtentType(ExtentType extentType, MoveCameraTypeEnum? initialMoveType = null);

    ExtentType GetExtentType();

    void SetTargetedExtentInclusions(List<MapFeature> targetedMapFeatures, MoveCameraTypeEnum? initialMoveType = null);

    List<MapFeature> GetTargetedExtentInclusions();

    void ConfigureMarkerOffsetDueToSpeed(double speedForMaxOffset, double maxOffsetAtMaxSpeed, double filterCoeff);

    bool ShowPathInTargetedExtentMode { set; get; }

    bool ShowPathToTargetFeature { set; get; }

    bool IncludeJobsInFullExtent { set; get; }

    bool IncludeNonServiceSegmentsInFullExtent { set; get; }

    bool IncludeServicePointsInFullExtent { set; get; }

    void EnableDisableGestures(bool enable);

    // This will move to IFeatureSelection later.
    void EnableDisableClickDetection(bool enable);

}

public enum ExtentType
{
    None,
    CentreOnLocation,
    CentreOnSelectedFeatures,
    FullExtent,
    FullExtentAndLocation,
    TargetedExtent,
    TargetedExtentAndLocation,
}
