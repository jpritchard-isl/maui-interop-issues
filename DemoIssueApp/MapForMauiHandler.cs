#if IOS || MACCATALYST
//using PlatformView = Microsoft.Maui.Platform.MauiTextField;
#elif ANDROID
//using PlatformView = AndroidX.AppCompat.Widget.AppCompatEditText;
//using PlatformView = AndroidX.AppCompat.Widget.ContentFrameLayout;
using PlatformView = Android.Widget.FrameLayout;
#elif WINDOWS
//using PlatformView = Microsoft.UI.Xaml.Controls.TextBox;
#elif (NETSTANDARD || !PLATFORM) || (NET6_0_OR_GREATER && !IOS && !ANDROID)
using PlatformView = System.Object;
#endif

using Microsoft.Maui.Handlers;

namespace DemoIssueApp
{
    public partial class MapForMauiHandler
    {
        public static PropertyMapper<MapForMaui, MapForMauiHandler> PropertyMapper = new PropertyMapper<MapForMaui, MapForMauiHandler>(ViewHandler.ViewMapper)
        {
            [nameof(MapForMaui.MapRenderer)] = MapRendererTest,
            [nameof(MapForMaui.TestInt)] = TestInt
        };

        public MapForMauiHandler() : base(PropertyMapper)
        {
        }
    }
}