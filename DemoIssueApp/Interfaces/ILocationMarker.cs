namespace DemoIssueApp.Interfaces;

public interface ILocationMarker
{
    void SetOrChangeLocationMarkerPosition(double longitude, double latitude, string newText = "", double newBearing = 0.0, double newSpeed = 0.0);

    void ShowLocationMarker(bool show, bool includeText = false);

    void SetLocationMarkerType(LocationMarkerType locationMarkerType);

    void ShowLocationMarkerCrumbTrail(bool show, int numberOfCrumbs = 10, bool includeText = false);

}

public enum LocationMarkerType
{
    Location = 0,
    LocationWithDirection,
    LocationSearching,
    LocationDisabled,
}
