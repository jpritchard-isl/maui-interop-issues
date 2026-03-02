using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering.RoadSegmentProperties;

namespace DemoIssueApp.Interfaces.FeatureRendering
{
    public interface IServicePointAndTradeSiteRendering
    {
        /// <summary>
        /// Add Service Points and Trade SItes to the MapRenderer for rendering on the map.
        /// </summary>
        /// <param name="servicePointsOrTradeSites">The service points or trade sites.</param>
        /// <returns>Success</returns>
        bool AddServicePointsAndTradeSites(List<ServicePointOrTradeSiteFeature> servicePointsOrTradeSites);

        /// <summary>
        ///  Removes Service Points and Trade Sites from the map. Note that passing a null list results in all points being removed.
        /// </summary>
        /// <param name="servicePointsOrTradeSites">The service points or trade sites.</param>
        /// <returns>Success</returns>
        bool RemoveServicePointsAndTradeSites(List<ServicePointOrTradeSiteFeature> servicePointsOrTradeSites);

        /// <summary>
        /// Changes properties for the service points or trade sites listed.
        /// </summary>
        /// <param name="changesRequired">The list of changes required.</param>
        /// <returns>The number of changes made.</returns>
        int ChangeServicePointsAndTradeSitesProperties(List<ServicePointAndTradeSiteProperties.ServicePointOrTradeSitePropertyBase> changesRequired);

        /// <summary>
        /// Changes a property for the service point or trade site.
        /// </summary>
        /// <param name="changeRequired">The change required.</param>
        /// <returns>Success.</returns>
        bool ChangeServicePointAndTradeSiteProperty(ServicePointAndTradeSiteProperties.ServicePointOrTradeSitePropertyBase changeRequired);

        void SetServicePointOpacity(double opacity);
    }

    namespace ServicePointAndTradeSiteProperties
    {
        /// <summary>
        /// Used to change Serviced property of a <see cref="ServicePointOrTradeSiteFeature"/>, see also <seealso cref="ServicePointOrTradeSitePropertyBase"/>.
        /// </summary>
        public class ServicePointServicedProperty : ServicePointOrTradeSitePropertyBase
        {
            public bool Serviced;
        }

        /// <summary>
        /// Used to change Reported property of a <see cref="ServicePointOrTradeSiteFeature"/>, see also <seealso cref="ServicePointOrTradeSitePropertyBase"/>.
        /// </summary>
        public class ServicePointReportedProperty : ServicePointOrTradeSitePropertyBase
        {
            public bool Reported;
        }

        /// <summary>
        /// Used to change Actioned property of a <see cref="ServicePointOrTradeSiteFeature"/>, see also <seealso cref="ServicePointOrTradeSitePropertyBase"/>.
        /// </summary>
        public class ServicePointActionedProperty : ServicePointOrTradeSitePropertyBase
        {
            public bool Actioned;
        }

        /// <summary>
        /// Used to change InProximity property of a <see cref="ServicePointOrTradeSiteFeature"/>, see also <seealso cref="ServicePointOrTradeSitePropertyBase"/>.
        /// </summary>
        public class ServicePointProximityProperty : ServicePointOrTradeSitePropertyBase
        {
            public bool InProximity;
        }

        /// <summary>
        /// Abstract base class for passing details of the service point (or trade site) that is to have properties changed and the property change required. This is used in conjuncion with <see cref="IServicePointAndTradeSiteRendering.ChangeServicePointsAndTradeSitesProperties(List{ServicePointOrTradeSitePropertyBase})"/>.
        /// </summary>
        public abstract class ServicePointOrTradeSitePropertyBase : MapFeaturePropertyBase
        {
            public Guid ServicePointGuid = Guid.Empty;
        }
    }

}
