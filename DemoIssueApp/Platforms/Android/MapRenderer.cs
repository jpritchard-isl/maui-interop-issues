using Android.Widget;
using AndroidX.AppCompat.Widget;
using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Controls.Compatibility;
using DemoIssueApp.Interfaces;

namespace DemoIssueApp
{
    public partial class MapForMauiHandler : ViewHandler<MapForMaui, FrameLayout>, IMapRenderer
    {
        private FrameLayout frameLayout;
        private Maprendererkotlin.IMapRendererKotlin mapRendererKotlin;
        private int instanceid;
        private static int instanceCount = 0;
        private static int numberOfInstances = 0;

        private ITheMap theMap;
        public ITheMap TheMap { get => theMap; }

        protected override FrameLayout CreatePlatformView()
        {
            frameLayout = new FrameLayout(Context);
            var tempMapRendererKotlinFrameLayout = new Maprendererkotlin.MapRendererKotlin(Context, /*Element.TextureView*/ false);
            mapRendererKotlin = tempMapRendererKotlinFrameLayout as Maprendererkotlin.IMapRendererKotlin;
            frameLayout.AddView(tempMapRendererKotlinFrameLayout);

            return frameLayout;
        }
        protected override void ConnectHandler(FrameLayout platformView)
        {
            instanceid = ++instanceCount;
            numberOfInstances++;

            theMap = new TheMap(mapRendererKotlin);
            mapRendererKotlin.RegisterForMapCallback(theMap as Maprendererkotlin.IMapCallback);
            mapRendererKotlin.RegisterForLoggingCallback(theMap as Maprendererkotlin.ILoggingCallback);
            mapRendererKotlin.RegisterForMapCameraCallback(theMap.MapCamera as Maprendererkotlin.IMapCameraCallback);
            mapRendererKotlin.RegisterForGestureCallback(theMap.MapCamera as Maprendererkotlin.IGestureCallback);
            mapRendererKotlin.RegisterForFeatureSelectionCallback(theMap.FeatureSelection as Maprendererkotlin.IFeatureSelectionCallback);
            mapRendererKotlin.StartInstance();

            base.ConnectHandler(platformView);
            // Perform any control setup here
        }

        protected override void DisconnectHandler(FrameLayout platformView) //  This doesn't get called automatically (but apparently will in .net MAUI 9)
        {
            // Perform any native view cleanup here
            platformView.Dispose();
            mapRendererKotlin?.DisposeOfInstance();
            mapRendererKotlin.Dispose();
            base.DisconnectHandler(platformView);
            numberOfInstances--; // ??? or in Dispose()
        }

        /// <summary>
        /// This static method is called according to the property mapper declared in MapForMauiHandler.cs when a viewmodel bound to the MapRenderer bindable property is 'used'.
        /// I've used this opportunity to set the maprenderer that exists in Android world as a reference back in MAUI world in the viewmodel.
        /// </summary>
        /// <param name="handler"></param>
        /// <param name="forms"></param>
        private static void MapRendererTest(MapForMauiHandler handler, MapForMaui forms)
        {
            //if (forms.MapRenderer == null || handler == null)
            {
                forms.MapRenderer = handler;
            }
        }

        private static void TestInt(MapForMauiHandler handler, MapForMaui forms)
        {
            forms.TestInt = 2;
        }

        public void Dispose() // This doesn't get called by MainPageViewModel.Dispose as this targetting the Dispose in MapCallback.cs, would need to have an interface at this level and then reference MapCallback.cs as the level down when used from the viewmodel.
        {
            mapRendererKotlin?.DisposeOfInstance();
            numberOfInstances--; // ??? or in DisconnectHandler()
        }

        public int Height
        {
            get => frameLayout.Height;
        }

        public int Width
        {
            get => frameLayout.Width;
        }

        public int InstanceId
        {
            get => instanceid;
        }

        public int NumberOfInstances
        {
            get => numberOfInstances;
        }
    }
}
