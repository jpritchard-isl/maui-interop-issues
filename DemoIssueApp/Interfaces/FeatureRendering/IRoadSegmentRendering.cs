using DemoIssueApp.Features;
using DemoIssueApp.Interfaces.FeatureRendering.RoadSegmentProperties;

namespace DemoIssueApp.Interfaces.FeatureRendering
{
    public interface IRoadSegmentRendering
    {
        /// <summary>
        /// This determines which side of the road to indicate various adornments (initially this is just reports). By default this will be both sides.
        /// </summary>
        /// <param name="driveOnRight">Show adornments to road segment on the right hand side.</param>
        /// <param name="driveOnLeft">Show adornments to road segment on the laft hand side.</param>
        void SetSideOfRoad(bool driveOnRight, bool driveOnLeft);

        /// <summary>
        /// Add Road Segments to the MapRenderer for rendering on the map. Note that the road segments can be of type <see cref="RoadSegmentFeature"/>, <see cref="RouteRoadSegmentNonServiceFeature"/> or <see cref="RouteRoadSegmentFeature"/>
        /// </summary>
        /// <param name="roadSegments">The Road Segments.</param>
        /// <returns>Success</returns>
        bool AddRoadSegments(List<RoadSegmentFeature> roadSegments);

        /// <summary>
        /// Removes Road Segments from the map. Note that passing a null list results in all RoadSegmentFeature being removed.
        /// </summary>
        /// <param name="roadSegments">The Road Segments.</param>
        /// <returns>Success</returns>
        bool RemoveRoadSegments(List<RoadSegmentFeature> roadSegments);

        /// <summary>
        /// Changes properties for the road segments listed.
        /// </summary>
        /// <param name="changesRequired">The list of changes required.</param>
        /// <returns>The number of changes made.</returns>
        int ChangeRoadSegmentProperties(List<RoadSegmentPropertyBase> changesRequired);

        /// <summary>
        /// Changes property for the road segment.
        /// </summary>
        /// <param name="changeRequired">The change required.</param>
        /// <returns>Success.</returns>
        bool ChangeRoadSegmentProperty(RoadSegmentPropertyBase changeRequired);

        void SetRoadSegmentOpacity(double opacity);

        void HideArrows(bool hide);
    }

    namespace RoadSegmentProperties
    {
        //public enum RoadSegmentServiced
        //{
        //    Unserviced = 0,
        //    PartiallyServiced,
        //    Serviced
        //}

        /// <summary>
        /// Used to change CommentsPresent property of a <see cref="RoadSegmentFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class RoadSegmentCommentsProperty : RoadSegmentPropertyBase
        {
            public bool CommentsPresent;
        }

        /// <summary>
        /// Used to change Highlight property of a <see cref="RoadSegmentFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class RoadSegmentHighlightedProperty : RoadSegmentPropertyBase
        {
            public bool Highlighted;
        }

        /// <summary>
        /// Used to change Serviced, PassesTotal and PassesCompleted properties of a <see cref="RouteRoadSegmentFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class RouteRoadSegmentServicedProperty : RoadSegmentPropertyBase
        {
            public bool Serviced;
            public int PassesTotal;
            public int PassesCompleted;
        }

        /// <summary>
        /// Used to change Reported property of a <see cref="RouteRoadSegmentNonServiceFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class RouteRoadSegmentNonServiceReportedProperty : RoadSegmentPropertyBase
        {
            public bool Reported;
        }

        /// <summary>
        /// Used to change Snapped property of a <see cref="RouteRoadSegmentNonServiceFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class RouteRoadSegmentNonServiceSnappedProperty : RoadSegmentPropertyBase
        {
            public bool Snapped;
        }

        /// <summary>
        /// Used to change Manoeuvre property of a <see cref="RouteRoadSegmentNonServiceFeature"/>, see also <seealso cref="RoadSegmentPropertyBase"/>.
        /// </summary>
        public class ManoeuvreSegmentProperty : RoadSegmentPropertyBase
        {
            public ManoeuvreHighlightType ManoeuvreRouteSegment;

            public enum ManoeuvreHighlightType
            {
                None,
                Upto,
                After,
            }
        }

        public class A2BNavigationSegmentStageProperty : RoadSegmentPropertyBase
        {
            public A2BNavigationStage A2BNavigationSegment = A2BNavigationStage.Before;

            public enum A2BNavigationStage
            {
                Before,
                After,
            }
        }

        public class A2BNavigationSegmentCompletedProperty : RoadSegmentPropertyBase
        {
            public bool Completed;
        }

        /// <summary>
        /// Abstract base class for passing details of the route or road segment that is to have properties changed and the property change required. This is used in conjuncion with <see cref="IRoadSegmentRendering.ChangeRoadSegmentProperty"/>.
        /// </summary>
        public abstract class RoadSegmentPropertyBase : MapFeaturePropertyBase
        {
            public Guid RoadSegmentGuid = Guid.Empty;
            public Guid RouteSegmentGuid = Guid.Empty;
        }

        public abstract class MapFeaturePropertyBase
        {

        }
    }
}
