using Maprendererkotlin = Isl.Mapbox.Thinbindings.Android.Maprendererkotlin;
using ThinSymbolMapFeature = Isl.Mapbox.Thinbindings.Android.Features.SymbolMapFeature;
using Java.Util;
using DemoIssueApp.Interfaces.FeatureRendering;
using DemoIssueApp.Features;
using Isl.Mapbox.Thinbindings.Android.Positions;

namespace DemoIssueApp.Platforms.Android.FeatureRendering
{
    public class SymbolRendering : ISymbolRendering
    {
        private Maprendererkotlin.IMapRendererKotlin theMapView;

        public SymbolRendering(Maprendererkotlin.IMapRendererKotlin mapRendererKotlin)
        {
            theMapView = mapRendererKotlin;
        }

        public bool AddSymbols(List<SymbolMapFeature> symbols)
        {
            try
            {
                var convertedList = new List<ThinSymbolMapFeature>();
                foreach (var symbol in symbols)
                {
                    if (symbol is SymbolMapFeature symbolFeature)
                    {
                        //var converted = symbolFeature.Conv();
                        //convertedList.Add(converted);
                    }
                }
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                bool success = theMapView.MapStyle.SymbolsLayer.AddSymbols(convertedList, id);
                return success;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool ChangeSymbolPosition(Guid UniqueId, double longitude, double latitude, String newText = null, Double bearing = 0.0)
        {
            try
            {
                bool success = theMapView.MapStyle.SymbolsLayer.ChangeSymbolPosition(UUID.FromString(UniqueId.ToString()), new GeographicPosition(longitude, latitude), null, newText, bearing);
                return success;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool RemoveSymbols(List<SymbolMapFeature> symbols)
        {
            try
            {
                string id = null;
                if (TheMap.includeIdInFeatureUpdates == true)
                {
                    id = Guid.NewGuid().ToString();
                }
                bool success = false;
                if (symbols == null)
                {
                    success = theMapView.MapStyle.SymbolsLayer.RemoveSymbols(null, id);
                }
                else
                {
                    var convertedList = new List<ThinSymbolMapFeature>();
                    foreach (var symbol in symbols)
                    {
                        convertedList.Add(new ThinSymbolMapFeature() { UniqueGuid = UUID.FromString(symbol.UniqueGuid.ToString()) });
                    }
                    success = theMapView.MapStyle.SymbolsLayer.RemoveSymbols(convertedList, id);
                }
                return success;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
