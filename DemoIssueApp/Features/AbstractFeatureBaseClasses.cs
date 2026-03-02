using DemoIssueApp.Positions;

namespace DemoIssueApp.Features;

public abstract class MapFeature
{
    /// <summary>
    /// The Guid of the map feature, currently this is the same as the Guid for the source item eg ServicePoint.UniqueId but may change this and have explicit members for this???
    /// </summary>
    public Guid UniqueGuid { get; set; }

    /// <summary>
    /// Organisation unique identity of this asset.
    /// </summary>
    public string Identity { get; set; } = string.Empty;

    /// <summary>
    /// This is used when the MapFeature is signalled by the MapRenderer due to operator interaction with the map.
    /// </summary>
    public MapPosition TappedPosition { get; set; }

    public bool DuplicatePosition { get; set; }
}

public abstract class PointMapFeature : MapFeature
{
    //public ISL.DataTypes.Geography.LongLatPoint Location;
    //We will implement as Lat and Long initially but before we can implement shape in LineMapFeature we will need to think about whether to represent this using GeoJSON???
    public double Longitude { get; set; }
    public double Latitude { get; set; }

    /// <summary>
    /// If the feature point is to be used to render for trade purposes eg a trade site, or the blue route sysmbol.
    /// </summary>
    public bool IsTrade { get; set; }

}

public abstract class LineMapFeature : MapFeature
{
    //public List<ISL.DataTypes.Geography.LongLatPoint> Shape { get; set; }

    /// <summary>
    /// Latitude and longitude coordinates that describe the shape of the road segment, represented in GeoJSON format.
    /// </summary>
    public string ShapeGeoJSON { get; set; } = string.Empty;

    /// <summary>
    /// The LongLatExtent that all the points of the shape fit within.
    /// </summary>
    //public ISL.DataTypes.Geography.LongLatExtent BoundingBox { get; set; }

    /// <summary>
    /// Normalised length in meters
    /// </summary>
    public double Length { get; set; }

}
