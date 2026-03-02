using DemoIssueApp.Interfaces;

namespace DemoIssueApp;

public class MapStyle : IMapStyle
{
    Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.IMapStyle mapStyle;

    public MapStyle(Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.Map.IMapStyle mapStyle)
    {
        this.mapStyle = mapStyle;
    }

    public void LoadStyle(MapStyleEnum style)
    {
        switch (style)
        {
            case MapStyleEnum.Light:
                mapStyle.LoadStyle(mapStyle.MapStyleSmartSuiteLight);
                break;
            case MapStyleEnum.Dark:
                mapStyle.LoadStyle(mapStyle.MapStyleSmartSuiteDark);
                break;
            default:
                break;
        }

    }

    public void LoadStyle(string styleUri)
    {
        mapStyle.LoadStyle(styleUri);
    }
}
