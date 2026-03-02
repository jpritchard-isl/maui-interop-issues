namespace DemoIssueApp.Features;

public class SymbolMapFeature : PointMapFeature
{
    /// <summary>
    /// The type of the icon to be used. If custom is selected then also set the friendly name in CustomSymbol.
    /// </summary>
    public SymbolType Symbol { get; set; }

    /// <summary>
    /// The 'friendly name' of the custom symbol to be used.
    /// </summary>
    public string CustomSymbol { get; set; }

    /// <summary>
    /// Optional supporting text to be displayed with the icon.
    /// </summary>
    public string Text { get; set; }

    public enum SymbolType
    {
        PoI,
        RouteOutline,
        TradeOutline,
        SymbolText,
        SnappedLocation,
        ManoeuvreLocation,
        CrumbTrail,
        Location,
        LocationWithDirection,
        LocationSearching,
        LocationDisabled,
        Adhoc,
        Custom,
    };

}
