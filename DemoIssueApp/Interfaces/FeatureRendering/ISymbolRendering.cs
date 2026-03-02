using DemoIssueApp.Features;

namespace DemoIssueApp.Interfaces.FeatureRendering;

public interface ISymbolRendering
{
    /// <summary>
    /// Add Symbols to the MapRenderer for rendering on the map.
    /// </summary>
    /// <param name="symbols">The symbols.</param>
    /// <returns>Success</returns>
    bool AddSymbols(List<SymbolMapFeature> symbols);

    /// <summary>
    ///  Removes Symbols from the map. Note that passing a null list results in all symbols being removed.
    /// </summary>
    /// <param name="symbols">The Symbols.</param>
    /// <returns>Success</returns>
    bool RemoveSymbols(List<SymbolMapFeature> symbols);

    /// <summary>
    /// Changes position for the symbol identified.
    /// </summary>
    /// <param name="UniqueId">The UniqueId of the symbol to move.</param>
    /// <param name="newPositiion">The new position of the symbol.</param>
    /// <returns>Success.</returns>
    bool ChangeSymbolPosition(Guid UniqueId, double longitude, double latitude, String newText = null, Double bearing = 0.0);

}
