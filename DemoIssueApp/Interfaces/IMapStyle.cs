namespace DemoIssueApp.Interfaces;

public interface IMapStyle
{
    /// <summary>
    /// Loads a map style in the MapRendererKotlin object. Note that only Light and Dark are supported.
    /// </summary>
    /// <param name="style"></param>
    void LoadStyle(MapStyleEnum style);

    /// <summary>
    /// Loadds a map style in the MapRendererKotlin object using a URI.
    /// </summary>
    /// <param name="styleUri"></param>
    void LoadStyle(string styleUri);

}

public enum MapStyleEnum
{
    Streets,
    Outdoor,
    Light,
    Dark,
    Satellite,
    SatelliteStreets,
    TrafficDay,
    TrafficNight
}
