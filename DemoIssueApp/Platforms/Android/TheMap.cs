using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using static Android.Renderscripts.Program;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Reflection;
using DemoIssueApp.Interfaces;
using DemoIssueApp.Interfaces.FeatureRendering;
using DemoIssueApp.Platforms.Android;
using DemoIssueApp.Platforms.Android.FeatureRendering;

namespace DemoIssueApp
{

    /// <summary>
    /// This class needs to derive from Java.Lang.Object in order to support the callback interfaces.
    /// Previously (in the Xamarin Forms thin bindings) this had been done by the MapRenderer class as this derived from ViewRenderer which in turn eventually derived from Java.Lang.Object.
    /// Now though, ViewHandler doesn't derive from Java.Lang.Object and C# doesn;t support multiple inheritance. So have introduced an extra level in the hierarchy so SS Mobile will
    /// use mapRenderer?.TheMap.Whatever. This also facilitates the calling of dispose() on MapRenderer when unloading a page.
    /// </summary>
    public class TheMap : Java.Lang.Object, ITheMap, Maprendererkotlin.IMapCallback, Maprendererkotlin.ILoggingCallback
    {
        private readonly Maprendererkotlin.IMapRendererKotlin mapRendererKotlin;
        private readonly MapStyle mapStyle;
        private readonly IMapCamera mapCamera;
        private readonly ILocationMarker locationMarker;
        private readonly IFeatureSelection featureSelection;
        private readonly IRoadSegmentRendering roadSegmentRendering;
        private readonly IServicePointAndTradeSiteRendering servicePointAndTradeSiteRendering;
        private readonly IJobRendering jobRendering;
        private readonly ISymbolRendering symbolRendering;

        public event EventHandler<bool> OnMapLoaded;

        public TheMap(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            this.mapRendererKotlin = mapRendererKotlin;

            aarVersion = Isl.Mapbox.Thinbindings.Android.BuildConfig.Version;
            thinBindingsVersion = Assembly.GetAssembly(typeof(Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.MapRendererKotlin)).GetName().Version.ToString();
            customRendererVersion = Assembly.GetAssembly(typeof(MapForMauiHandler)).GetName().Version.ToString();
            string expectedVersionOfAar = "0.72.0";
            if (aarVersion != expectedVersionOfAar)
            {
                string message = $"Expected aar version {expectedVersionOfAar} but found {aarVersion}";
                throw new Exception(message);
            }

            mapStyle = new MapStyle(mapRendererKotlin.MapStyle);
            mapCamera = new MapCamera(mapRendererKotlin);
            locationMarker = new LocationMarker(mapRendererKotlin);
            featureSelection = new FeatureSelection(mapRendererKotlin);

            roadSegmentRendering = new RoadSegmentRendering(mapRendererKotlin);
            servicePointAndTradeSiteRendering = new ServicePointAndTradeSiteRendering(mapRendererKotlin);
            jobRendering = new JobRendering(mapRendererKotlin);
            symbolRendering = new SymbolRendering(mapRendererKotlin);
        }

        private string aarVersion = "NK";
        private string thinBindingsVersion = "NK";
        private string customRendererVersion = "NK";
        public string AarVersion
        {
            get => aarVersion;
        }
        public string ThinBindingsVersion
        {
            get => thinBindingsVersion;
        }

        public string CustomRendererVersion
        {
            get => customRendererVersion;
        }

        public IMapStyle MapStyle
        {
            get { return mapStyle as IMapStyle; }
        }

        public IMapCamera MapCamera
        {
            get => mapCamera;
        }

        public IRoadSegmentRendering RoadSegmentRendering
        {
            get => roadSegmentRendering;
        }

        public IServicePointAndTradeSiteRendering ServicePointAndTradeSiteRendering
        {
            get => servicePointAndTradeSiteRendering;
        }

        public IJobRendering JobRendering
        {
            get => jobRendering;
        }

        public ISymbolRendering SymbolRendering
        {
            get => symbolRendering;
        }

        public ILocationMarker LocationMarker
        {
            get => locationMarker;
        }

        public IFeatureSelection FeatureSelection
        {
            get => featureSelection;
        }

        public void LogFromMapRendererKotlin(Maprendererkotlin.LogLevel level, string filename, string classname, string method, int linenumber, string message, string threadname, long threadid)
        {
        }

        public void MapIdleFromMapRendererKotlin()
        {
        }

        public void MapLoadedFromMapRendererKotlin()
        {
            OnMapLoaded?.Invoke(this, true);
        }

        public void StyleLoadedFromMapRendererKotlin()
        {
        }

        public bool MetricUnits
        {
            get => mapRendererKotlin.MetricUnits;
            set => mapRendererKotlin.MetricUnits = value;
        }
        public bool ShowMapScale
        {
            set => mapRendererKotlin.MapStyle.ShowScalebar(value);
        }

        internal static bool includeIdInFeatureUpdates = false;
        public bool IncludeIdInFeatureUpdates
        {
            set => includeIdInFeatureUpdates = value;
        }

        public void OnLowMemory()
        {
            mapRendererKotlin.OnLowMemory();
        }

        static double? GetNullableAsDouble(Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.NullableType nullableType)
        {
            double? converted = null;
            if (nullableType != null)
            {
                converted = (double)nullableType?.Value;
            }
            return converted;
        }

        static long? GetNullableAsLong(Isl.Mapbox.Thinbindings.Android.Maprendererkotlin.NullableType nullableType)
        {
            long? converted = null;
            if (nullableType != null)
            {
                converted = (long)nullableType?.Value;
            }
            return converted;
        }

        public enum MoveCameraTypeEnum
        {
            Move,
            Ease,
            Animate
        }

    }
}
