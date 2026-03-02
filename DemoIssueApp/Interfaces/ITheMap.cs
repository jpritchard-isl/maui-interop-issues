using DemoIssueApp.Interfaces.FeatureRendering;

namespace DemoIssueApp.Interfaces;

public interface ITheMap : IDisposable
{
    event EventHandler<bool> OnMapLoaded;

    IMapStyle MapStyle { get; }

    IMapCamera MapCamera { get; }
    ILocationMarker LocationMarker { get; }
    IFeatureSelection FeatureSelection { get; }

    bool MetricUnits { get; set; }

    bool ShowMapScale { set; }

    bool IncludeIdInFeatureUpdates { set; }
    IServicePointAndTradeSiteRendering ServicePointAndTradeSiteRendering { get; }
    IRoadSegmentRendering RoadSegmentRendering { get; }
    IJobRendering JobRendering { get; }
    ISymbolRendering SymbolRendering { get; }
    string AarVersion { get; }
    string ThinBindingsVersion { get; }
    string CustomRendererVersion { get; }

    void OnLowMemory();

    public struct GestureType
    {
        public bool Move;
        public bool Rotate;
        public bool Shove;
        public bool Fling;
        public bool Scale;
    }

}
