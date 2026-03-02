using DemoIssueApp.Features;
using DemoIssueApp.Positions;

namespace DemoIssueApp.Interfaces;

public interface IFeatureSelection
{
    event EventHandler<MapPosition> OnClickDetected;
    event EventHandler<MapPosition> OnLongClickDetected;
    event EventHandler<RoadPosition> OnRoadPosition;
    event EventHandler<List<MapFeature>> OnFeaturesTapped;
    event EventHandler<featuresSelected> OnFeaturesSelected;

    // This enable feature selection by tapping.
    bool featureSelectionAllowed { get; set; }

    double servicePointSelectionThreshold { get; set; }

    // This will contain the map features that were detected due to the last map click. Note that duplicates will have been removed and the list will be sorted.
    List<MapFeature> tappedMapFeatures { get; }

    // This will contain the most significant map feature detected due to the last map click.
    MapFeature selectedMapFeature { get; }

    // This will contain a subset of the last tapped map features combined with previous ones where multipleSelectionAllowed is true.
    List<MapFeature> selectedMapFeatures { get; }

    // This will clear the selectedMapFeature, selectedMapFeatures and associate highlights on the map, and also any current adhoc report.
    void ClearSelectedMapFeatures();

    void ToggleSelectedMapFeature(MapFeature mapFeature);

    // This will enable accumulated selection of multiple map features of the same type.
    bool MultipleSelectionAllowed { get; set; }

    // If set true then every so often a call to update the location marker position will also result in a call to GetRoadPosition, with the result signalled using the IFeatureSelectionCallback interface to any object registered using the RegisterForFeatureSelectionCallback method of the IMapRendererKotlin Interface. The default value is true.
    bool autoDetectRoadPosition { get; set; }

    // This sets the rate at which the auto detect road position is performed. The default value is 5.
    int autoRoadPositionDetectRate { get; set; }

    // If wait is true then method will return the road position once it is known, if false then returns sooner and road position notified in registered callback.
    RoadPosition GetRoadPosition(double longitude, double latitude, bool wait = false);
}

public struct featuresSelected
{
    public List<MapFeature> features;
    public MapFeature keyFeature;
}
